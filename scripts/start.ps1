$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$ProjectRoot = Split-Path -Parent $PSScriptRoot
$RuntimeExe = Join-Path $env:LOCALAPPDATA "PromptOptimizer\PromptOptimizer.exe"
$BuildPs1 = Join-Path $ProjectRoot "native\build.ps1"

if (-not (Test-Path $RuntimeExe)) {
  Write-Host "[PromptOptimizer] 首次启动，正在编译并安装原生悬浮组件..."
  & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $BuildPs1
  if ($LASTEXITCODE -ne 0) {
    Write-Host "[PromptOptimizer] 编译失败，按任意键退出..."
    Read-Host | Out-Null
    exit 1
  }
}

$existing = Get-Process PromptOptimizer -ErrorAction SilentlyContinue
if (-not $existing) {
  Start-Process -FilePath $RuntimeExe -ArgumentList "--project-root `"$ProjectRoot`""
}

# Wait briefly for local HTTP server & widget to initialize
$healthy = $false
for ($i = 0; $i -lt 16; $i++) {
  Start-Sleep -Milliseconds 300
  $proc = Get-Process PromptOptimizer -ErrorAction SilentlyContinue
  $nodeExe = "C:\Program Files\nodejs\node.exe"
  if (-not (Test-Path $nodeExe)) { $nodeExe = "node" }
  $check = & $nodeExe -e "fetch('http://127.0.0.1:17890/api/health',{signal:AbortSignal.timeout(800)}).then(r=>process.exit(r.ok?0:1)).catch(()=>process.exit(1))" 2>$null
  if ($proc -and $LASTEXITCODE -eq 0) {
    $healthy = $true
    break
  }
}

if ($healthy) {
  Write-Host "[PromptOptimizer] 已启动并运行就绪！"
  Write-Host "  - 输入框旁点击「✨ 优化」或按 Alt+O 即可预览优化"
  Write-Host "  - Web 控制台与历史草稿箱: http://127.0.0.1:17890"
} else {
  Write-Host "[PromptOptimizer] 进程已触发启动，请检查右下角系统托盘图标是否出现。"
}