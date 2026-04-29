# SQLApp - Lab 8 setup script
# Installs prerequisites and builds the project on a fresh Windows machine.
#
# Usage (PowerShell, as Administrator):
#   Set-ExecutionPolicy -Scope Process Bypass -Force
#   .\install.ps1
#
# What it does:
#   1. Verifies winget is available
#   2. Installs .NET 8 SDK (if missing)
#   3. Installs XAMPP 8.2 (Apache + MariaDB/MySQL) (if missing)
#   4. Starts the MySQL service
#   5. Restores NuGet packages and builds SQLApp

$ErrorActionPreference = "Stop"

function Write-Step($msg) {
    Write-Host ""
    Write-Host "==> $msg" -ForegroundColor Cyan
}

function Test-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = New-Object Security.Principal.WindowsPrincipal($id)
    return $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

if (-not (Test-Admin)) {
    Write-Host "ERROR: This script must be run as Administrator." -ForegroundColor Red
    Write-Host "Right-click PowerShell -> 'Run as Administrator', then re-run this script."
    exit 1
}

# --- 1. winget check ---
Write-Step "Checking for winget"
if (-not (Get-Command winget -ErrorAction SilentlyContinue)) {
    Write-Host "winget not found. Install 'App Installer' from the Microsoft Store, then retry." -ForegroundColor Red
    exit 1
}
Write-Host "winget OK"

# --- 2. .NET 8 SDK ---
Write-Step "Checking .NET 8 SDK"
$hasNet8 = $false
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    $sdks = & dotnet --list-sdks 2>$null
    if ($sdks -match "^8\.") { $hasNet8 = $true }
}
if (-not $hasNet8) {
    Write-Host "Installing Microsoft.DotNet.SDK.8 ..."
    winget install --id Microsoft.DotNet.SDK.8 --silent `
        --accept-package-agreements --accept-source-agreements
} else {
    Write-Host ".NET 8 SDK already installed"
}

# --- 3. XAMPP 8.2 ---
Write-Step "Checking XAMPP"
$xamppPath = "C:\xampp"
if (-not (Test-Path "$xamppPath\xampp-control.exe")) {
    Write-Host "Installing XAMPP 8.2 (this can take a few minutes) ..."
    winget install --id ApacheFriends.Xampp.8.2 --silent `
        --accept-package-agreements --accept-source-agreements
    if (-not (Test-Path "$xamppPath\xampp-control.exe")) {
        Write-Host "XAMPP did not install to C:\xampp. If you chose another path, edit this script." -ForegroundColor Yellow
    }
} else {
    Write-Host "XAMPP already installed at $xamppPath"
}

# --- 4. Start MySQL ---
Write-Step "Starting MySQL"
$mysqlStart = Join-Path $xamppPath "mysql_start.bat"
if (Test-Path $mysqlStart) {
    if (Test-NetConnection -ComputerName localhost -Port 3306 -WarningAction SilentlyContinue `
            | Select-Object -ExpandProperty TcpTestSucceeded) {
        Write-Host "MySQL already listening on 3306"
    } else {
        Start-Process -FilePath $mysqlStart -WindowStyle Hidden
        Write-Host "Waiting for MySQL to come up ..."
        $ok = $false
        for ($i = 0; $i -lt 20; $i++) {
            Start-Sleep -Seconds 1
            if (Test-NetConnection -ComputerName localhost -Port 3306 -WarningAction SilentlyContinue `
                    | Select-Object -ExpandProperty TcpTestSucceeded) {
                $ok = $true; break
            }
        }
        if ($ok) {
            Write-Host "MySQL is up on port 3306"
        } else {
            Write-Host "WARNING: MySQL did not start. Open XAMPP Control Panel manually." -ForegroundColor Yellow
        }
    }
} else {
    Write-Host "WARNING: $mysqlStart not found, skip MySQL start." -ForegroundColor Yellow
}

# --- 5. Build SQLApp ---
Write-Step "Building SQLApp"
$slnPath = Join-Path $PSScriptRoot "SQLApp.sln"
if (-not (Test-Path $slnPath)) {
    Write-Host "ERROR: SQLApp.sln not found next to install.ps1" -ForegroundColor Red
    exit 1
}
Push-Location $PSScriptRoot
try {
    & dotnet restore $slnPath
    & dotnet build $slnPath -c Debug -nologo
} finally {
    Pop-Location
}

Write-Step "Done"
Write-Host "Run the app:"
Write-Host "    dotnet run --project SQLApp\SQLApp.csproj" -ForegroundColor Green
Write-Host ""
Write-Host "phpMyAdmin: http://localhost/phpmyadmin (start Apache in XAMPP for this)"
Write-Host "Default MySQL creds: user=root  password=(empty)"
