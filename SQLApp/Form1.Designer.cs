namespace SQLApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private Label lblUrl;
        private TextBox txtUrl;
        private Button btnLoad;
        private RadioButton rbSqlite;
        private RadioButton rbMySql;
        private Label lblBackend;
        private TextBox txtRaw;
        private DataGridView grid;
        private Button btnSave;
        private Button btnLoadDb;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblUrl = new Label();
            this.txtUrl = new TextBox();
            this.btnLoad = new Button();
            this.lblBackend = new Label();
            this.rbSqlite = new RadioButton();
            this.rbMySql = new RadioButton();
            this.txtRaw = new TextBox();
            this.grid = new DataGridView();
            this.btnSave = new Button();
            this.btnLoadDb = new Button();

            // lblUrl
            this.lblUrl.Text = "RSS URL:";
            this.lblUrl.Location = new System.Drawing.Point(12, 15);
            this.lblUrl.AutoSize = true;

            // txtUrl
            this.txtUrl.Location = new System.Drawing.Point(80, 12);
            this.txtUrl.Size = new System.Drawing.Size(450, 23);
            this.txtUrl.Text = "https://lenta.ru/rss/news";

            // btnLoad
            this.btnLoad.Text = "Load";
            this.btnLoad.Location = new System.Drawing.Point(540, 11);
            this.btnLoad.Size = new System.Drawing.Size(120, 25);
            this.btnLoad.Click += new EventHandler(this.btnLoad_Click);

            // lblBackend
            this.lblBackend.Text = "Backend:";
            this.lblBackend.Location = new System.Drawing.Point(12, 45);
            this.lblBackend.AutoSize = true;

            // rbSqlite
            this.rbSqlite.Text = "SQLite";
            this.rbSqlite.Location = new System.Drawing.Point(80, 43);
            this.rbSqlite.AutoSize = true;
            this.rbSqlite.Checked = true;

            // rbMySql
            this.rbMySql.Text = "MySQL (XAMPP)";
            this.rbMySql.Location = new System.Drawing.Point(160, 43);
            this.rbMySql.AutoSize = true;

            // txtRaw
            this.txtRaw.Location = new System.Drawing.Point(12, 75);
            this.txtRaw.Size = new System.Drawing.Size(648, 100);
            this.txtRaw.Multiline = true;
            this.txtRaw.ScrollBars = ScrollBars.Vertical;
            this.txtRaw.WordWrap = false;
            this.txtRaw.ReadOnly = true;

            // grid
            this.grid.Location = new System.Drawing.Point(12, 185);
            this.grid.Size = new System.Drawing.Size(648, 280);
            this.grid.AllowUserToAddRows = false;
            this.grid.ReadOnly = true;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // btnSave
            this.btnSave.Text = "Save to DB";
            this.btnSave.Location = new System.Drawing.Point(12, 475);
            this.btnSave.Size = new System.Drawing.Size(150, 30);
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            // btnLoadDb
            this.btnLoadDb.Text = "Load from DB";
            this.btnLoadDb.Location = new System.Drawing.Point(170, 475);
            this.btnLoadDb.Size = new System.Drawing.Size(150, 30);
            this.btnLoadDb.Click += new EventHandler(this.btnLoadDb_Click);

            // Form1
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 520);
            this.Controls.Add(this.lblUrl);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lblBackend);
            this.Controls.Add(this.rbSqlite);
            this.Controls.Add(this.rbMySql);
            this.Controls.Add(this.txtRaw);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnLoadDb);
            this.Text = "RSS Reader (Lab 8)";
        }

        #endregion
    }
}
