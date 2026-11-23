$ErrorActionPreference = 'Stop'

$ProjectRoot = Split-Path -Parent $PSScriptRoot
$BinDir = Join-Path $ProjectRoot "bin"
$RuntimeDir = Join-Path $env:LOCALAPPDATA "PromptOptimizer"

New-Item -ItemType Directory -Path $BinDir -Force | Out-Null
New-Item -ItemType Directory -Path $RuntimeDir -Force | Out-Null

$FwDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$WpfDir = Join-Path $FwDir "WPF"
$Csc = Join-Path $FwDir "csc.exe"
$Src = Join-Path $PSScriptRoot "PromptOptimizerWidget.cs"
$RuntimeExe = Join-Path $RuntimeDir "PromptOptimizer.exe"
$RepoExe = Join-Path $BinDir "PromptOptimizer.exe"
$RootTxt = Join-Path $RuntimeDir "root.txt"
$WhaleIco = Get-ChildItem $RuntimeDir -Filter "PromptOptimizer-whale*.ico" -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName
$LegacyIco = Join-Path $RuntimeDir "PromptOptimizer.ico"
$Win32IconPath = if ($WhaleIco -and (Test-Path $WhaleIco)) { $WhaleIco } elseif (Test-Path $LegacyIco) { $LegacyIco } else { $null }

Write-Host "正在编译 Windows 原生跨应用悬浮微件: $RuntimeExe ..."

# Stop running widget if present before overwriting exe
Get-Process PromptOptimizer -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 250

$CscArgs = @(
  "/nologo",
  "/codepage:65001",
  "/platform:x64",
  "/target:winexe",
  "/optimize+",
  "/out:$RuntimeExe"
)
if ($Win32IconPath) {
  $CscArgs += "/win32icon:$Win32IconPath"
}
$CscArgs += @(
  "/r:$FwDir\System.dll",
  "/r:$FwDir\System.Core.dll",
  "/r:$FwDir\System.Drawing.dll",
  "/r:$FwDir\System.Windows.Forms.dll",
  "/r:$FwDir\System.Web.Extensions.dll",
  "/r:$FwDir\System.Xaml.dll",
  "/r:$WpfDir\WindowsBase.dll",
  "/r:$WpfDir\PresentationCore.dll",
  "/r:$WpfDir\PresentationFramework.dll",
  "/r:$WpfDir\UIAutomationClient.dll",
  "/r:$WpfDir\UIAutomationTypes.dll",
  $Src
)

& $Csc @CscArgs

if ($LASTEXITCODE -ne 0) {
  throw "编译失败，退出码: $LASTEXITCODE"
}

[System.IO.File]::WriteAllText($RootTxt, $ProjectRoot, [System.Text.UTF8Encoding]::new($false))
Copy-Item $RuntimeExe $RepoExe -Force

Write-Host "编译并安装成功:"
Write-Host "  运行时 EXE: $RuntimeExe"
Write-Host "  工作区指向: $ProjectRoot"
