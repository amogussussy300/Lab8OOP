using System.Data.Common;
using System.Data.SQLite;
using System.IO;
using System.Net;
using System.Xml;
using MySql.Data.MySqlClient;

namespace SQLApp
{
    public partial class Form1 : Form
    {
        private record NewsItem(string Title, string Link, string Description, string PubDate);

        private readonly List<NewsItem> _items = new();

        // MySQL connection string for XAMPP defaults. Adjust if needed.
        private const string MySqlConn =
            "Server=localhost;Port=3306;Uid=root;Pwd=;Convert Zero Datetime=True;";
        private const string MySqlDb = "rss";

        private static readonly string SqliteFile =
            Path.Combine(AppContext.BaseDirectory, "dataBase.db");

        public Form1()
        {
            InitializeComponent();
        }

        // ---------- 1. Load RSS ----------
        private void btnLoad_Click(object? sender, EventArgs e)
        {
            try
            {
                string url = txtUrl.Text.Trim();
                string strNews;

                // Per lab spec: HttpWebRequest / HttpWebResponse
#pragma warning disable SYSLIB0014
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    strNews = reader.ReadToEnd();
                }
#pragma warning restore SYSLIB0014

                txtRaw.Text = strNews;

                // Parse XML
                XmlDocument xml = new XmlDocument();
                xml.LoadXml(strNews);

                XmlNodeList? itemNodes =
                    xml.DocumentElement?.SelectSingleNode("channel")?.SelectNodes("item");

                _items.Clear();
                if (itemNodes != null)
                {
                    foreach (XmlNode node in itemNodes)
                    {
                        string title = node.SelectSingleNode("title")?.InnerText ?? "";
                        string link = node.SelectSingleNode("link")?.InnerText ?? "";
                        string desc = node.SelectSingleNode("description")?.InnerText ?? "";
                        string pub = node.SelectSingleNode("pubDate")?.InnerText ?? "";
                        _items.Add(new NewsItem(title, link, desc, pub));
                    }
                }

                BindGrid(_items);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load feed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindGrid(IEnumerable<NewsItem> items)
        {
            grid.DataSource = null;
            grid.DataSource = items.Select(i => new
            {
                i.Title,
                i.PubDate,
                i.Link,
                i.Description
            }).ToList();
        }

        // ---------- 2. Save to DB ----------
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("Nothing to save. Load a feed first.");
                return;
            }

            try
            {
                if (rbSqlite.Checked) SaveSqlite();
                else SaveMySql();

                MessageBox.Show($"Saved {_items.Count} items.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB save failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 3. Load from DB ----------
        private void btnLoadDb_Click(object? sender, EventArgs e)
        {
            try
            {
                List<NewsItem> loaded = rbSqlite.Checked ? LoadSqlite() : LoadMySql();
                _items.Clear();
                _items.AddRange(loaded);
                BindGrid(_items);
                MessageBox.Show($"Loaded {loaded.Count} items from DB.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB load failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== SQLite =====================
        private void SaveSqlite()
        {
            using var db = new SQLiteConnection($"Data Source={SqliteFile};");
            db.Open();

            using (var cmd = new SQLiteCommand(
                "PRAGMA synchronous = 1; " +
                "CREATE TABLE IF NOT EXISTS News (" +
                "Id INTEGER PRIMARY KEY AUTOINCREMENT," +
                "Title,Link,Description,PubDate);", db))
            {
                cmd.ExecuteNonQuery();
            }

            using (var del = new SQLiteCommand("DELETE FROM News", db))
                del.ExecuteNonQuery();

            using var tx = db.BeginTransaction();
            foreach (var it in _items)
            {
                using var ins = new SQLiteCommand(
                    "INSERT INTO News(Title,Link,Description,PubDate) " +
                    "VALUES(@title,@link,@description,@pubDate)", db);
                ins.Parameters.AddWithValue("@title", it.Title);
                ins.Parameters.AddWithValue("@link", it.Link);
                ins.Parameters.AddWithValue("@description", it.Description);
                ins.Parameters.AddWithValue("@pubDate", it.PubDate);
                ins.ExecuteNonQuery();
            }
            tx.Commit();
        }

        private List<NewsItem> LoadSqlite()
        {
            var result = new List<NewsItem>();
            using var db = new SQLiteConnection($"Data Source={SqliteFile};");
            db.Open();

            using (var ensure = new SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS News (" +
                "Id INTEGER PRIMARY KEY AUTOINCREMENT," +
                "Title,Link,Description,PubDate);", db))
            {
                ensure.ExecuteNonQuery();
            }

            using var cmd = new SQLiteCommand("SELECT * FROM News", db);
            using var reader = cmd.ExecuteReader();
            foreach (DbDataRecord row in reader)
            {
                result.Add(new NewsItem(
                    row["Title"]?.ToString() ?? "",
                    row["Link"]?.ToString() ?? "",
                    row["Description"]?.ToString() ?? "",
                    row["PubDate"]?.ToString() ?? ""));
            }
            return result;
        }

        // ===================== MySQL ======================
        private void SaveMySql()
        {
            // 1. Create database if missing (server-level connection)
            using (var server = new MySqlConnection(MySqlConn))
            {
                server.Open();
                using var create = new MySqlCommand(
                    $"CREATE DATABASE IF NOT EXISTS `{MySqlDb}` " +
                    "CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", server);
                create.ExecuteNonQuery();
            }

            // 2. Connect to that database
            using var db = new MySqlConnection(MySqlConn + $"Database={MySqlDb};");
            db.Open();

            using (var cmd = new MySqlCommand(
                "CREATE TABLE IF NOT EXISTS News (" +
                "Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY," +
                "Title TEXT, Link TEXT, Description TEXT, PubDate TEXT" +
                ") CHARACTER SET utf8mb4;", db))
            {
                cmd.ExecuteNonQuery();
            }

            using (var del = new MySqlCommand("DELETE FROM News", db))
                del.ExecuteNonQuery();

            using var tx = db.BeginTransaction();
            foreach (var it in _items)
            {
                using var ins = new MySqlCommand(
                    "INSERT INTO News(Title,Link,Description,PubDate) " +
                    "VALUES(@title,@link,@description,@pubDate)", db, tx);
                ins.Parameters.AddWithValue("@title", it.Title);
                ins.Parameters.AddWithValue("@link", it.Link);
                ins.Parameters.AddWithValue("@description", it.Description);
                ins.Parameters.AddWithValue("@pubDate", it.PubDate);
                ins.ExecuteNonQuery();
            }
            tx.Commit();
        }

        private List<NewsItem> LoadMySql()
        {
            var result = new List<NewsItem>();
            using var db = new MySqlConnection(MySqlConn + $"Database={MySqlDb};");
            db.Open();

            using (var ensure = new MySqlCommand(
                "CREATE TABLE IF NOT EXISTS News (" +
                "Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY," +
                "Title TEXT, Link TEXT, Description TEXT, PubDate TEXT" +
                ") CHARACTER SET utf8mb4;", db))
            {
                ensure.ExecuteNonQuery();
            }

            using var cmd = new MySqlCommand("SELECT * FROM News", db);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new NewsItem(
                    reader["Title"]?.ToString() ?? "",
                    reader["Link"]?.ToString() ?? "",
                    reader["Description"]?.ToString() ?? "",
                    reader["PubDate"]?.ToString() ?? ""));
            }
            return result;
        }
    }
}
