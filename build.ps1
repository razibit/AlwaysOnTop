# Build script for Always On Top Manager (PowerShell version)
# This script compiles the application into a single executable

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Always On Top Manager - Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if .NET SDK is installed
try {
    $dotnetVersion = dotnet --version
    Write-Host "[1/4] .NET SDK version: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "ERROR: .NET SDK not found!" -ForegroundColor Red
    Write-Host "Please install .NET 8.0 SDK from: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "[2/4] Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to restore packages" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "[3/4] Building Release configuration..." -ForegroundColor Yellow
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Build failed" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "[4/4] Locating output..." -ForegroundColor Yellow
$outputPath = "bin\Release\net8.0-windows\win-x64\publish\AlwaysOnTop.exe"

if (Test-Path $outputPath) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "BUILD SUCCESSFUL!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    
    $fullPath = Resolve-Path $outputPath
    Write-Host "Executable location:" -ForegroundColor Cyan
    Write-Host $fullPath -ForegroundColor White
    Write-Host ""
    
    $fileSize = (Get-Item $outputPath).Length / 1MB
    Write-Host "File size: $([math]::Round($fileSize, 2)) MB" -ForegroundColor Cyan
    Write-Host ""
    
    Write-Host "Opening output folder..." -ForegroundColor Yellow
    Start-Process explorer.exe -ArgumentList "/select,`"$fullPath`""
} else {
    Write-Host "ERROR: Output file not found at expected location" -ForegroundColor Red
    Write-Host "Expected: $outputPath" -ForegroundColor Yellow
}

Write-Host ""
Read-Host "Press Enter to exit"
