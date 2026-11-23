$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

Add-Type -AssemblyName System.Drawing

$ProjectRoot = Split-Path -Parent $PSScriptRoot
$RuntimeDir = Join-Path $env:LOCALAPPDATA "PromptOptimizer"
New-Item -ItemType Directory -Path $RuntimeDir -Force | Out-Null

$ExePath = Join-Path $RuntimeDir "PromptOptimizer.exe"
Get-ChildItem $RuntimeDir -Filter "PromptOptimizer-whale*.ico" -ErrorAction SilentlyContinue | Remove-Item -Force -ErrorAction SilentlyContinue
$WhaleIcoPath = Join-Path $RuntimeDir "PromptOptimizer-whale-v2.ico"
$LegacyIcoPath = Join-Path $RuntimeDir "PromptOptimizer.ico"
$DesktopDir = [Environment]::GetFolderPath("Desktop")

function New-RoundedRectPath([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
  $d = $r * 2.0
  $gp = New-Object System.Drawing.Drawing2D.GraphicsPath
  $gp.AddArc($x, $y, $d, $d, 180, 90)
  $gp.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
  $gp.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
  $gp.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
  $gp.CloseFigure()
  return $gp
}

# Render supersampled 512x512 Fat Whale mascot icon inside soft glacier blue-white rounded tile
$masterPx = 512
$master = New-Object System.Drawing.Bitmap($masterPx, $masterPx, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($master)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.Clear([System.Drawing.Color]::Transparent)

# 1. Soft Glacier Blue-White Squircle Tile (subtle sky gradient so white belly pops crisply)
$pad = 24.0
$tileSize = $masterPx - $pad * 2.0
$tilePath = New-RoundedRectPath $pad $pad $tileSize $tileSize 112.0
$tileGrad = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
  (New-Object System.Drawing.RectangleF($pad, $pad, $tileSize, $tileSize)),
  [System.Drawing.Color]::FromArgb(255, 248, 253, 255),
  [System.Drawing.Color]::FromArgb(255, 212, 238, 252),
  90.0
)
$tileRim = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 134, 194, 230), 10.0)
$g.FillPath($tileGrad, $tilePath)
$g.DrawPath($tileRim, $tilePath)

# Subtle ocean reflection shadow below the whale
$shadowBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(40, 2, 132, 199))
$g.FillEllipse($shadowBrush, 104.0, 386.0, 276.0, 34.0)

# Coordinate system: original whale design lives in ~[9..118, 0..82]; balanced vertical centering with water spout
$sc = ($masterPx * 0.80) / 112.0
$ox = ($masterPx - 118.0 * $sc) * 0.5 - 3.0 * $sc
$oy = ($masterPx - 84.0 * $sc) * 0.5 + 8.0 * $sc
$st = $g.Save()
$g.TranslateTransform([float]$ox, [float]$oy)
$g.ScaleTransform([float]$sc, [float]$sc)

# 2. Cute Twin Water Spout above blowhole (makes it unmistakably a whale even at 32px/48px!)
$spoutPenL = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 14, 165, 233), 4.0)
$spoutPenL.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$spoutPenL.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$g.DrawBezier($spoutPenL, 42.5, 21.5, 42.0, 9.0, 35.5, 2.0, 27.5, 5.8)

$spoutPenR = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 56, 189, 248), 4.0)
$spoutPenR.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$spoutPenR.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$g.DrawBezier($spoutPenR, 45.0, 21.5, 45.8, 8.8, 52.8, 2.0, 60.5, 6.0)

$dropDark = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 2, 132, 199))
$dropLight = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 56, 189, 248))
$g.FillEllipse($dropDark, 19.2, 10.0, 4.8, 4.8)
$g.FillEllipse($dropLight, 63.0, 10.2, 4.6, 4.6)
$g.FillEllipse($dropLight, 41.4, -2.5, 4.4, 4.4)

$outlinePen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 42, 78, 214), 2.1)
$outlinePen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round

# 3. Tail fluke
$tail = New-Object System.Drawing.Drawing2D.GraphicsPath
$tail.AddBezier(78, 47, 89, 46, 98, 34, 109, 29)
$tail.AddBezier(109, 29, 117, 26, 119, 36, 112, 45)
$tail.AddBezier(112, 45, 106, 51, 103, 52, 103, 53)
$tail.AddBezier(103, 53, 105, 55, 113, 58, 116, 65)
$tail.AddBezier(116, 65, 118, 72, 109, 74, 101, 69)
$tail.AddBezier(101, 69, 93, 63, 86, 60, 78, 60)
$tail.CloseFigure()
$tailGrad = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
  (New-Object System.Drawing.RectangleF(78, 26, 42, 49)),
  [System.Drawing.Color]::FromArgb(255, 76, 126, 255),
  [System.Drawing.Color]::FromArgb(255, 43, 84, 232),
  75.0
)
$g.FillPath($tailGrad, $tail)
$g.DrawPath($outlinePen, $tail)

# 4. Dorsal fin
$dorsal = New-Object System.Drawing.Drawing2D.GraphicsPath
$dorsal.AddBezier(53, 25, 59, 13, 72, 12, 73, 20)
$dorsal.AddBezier(73, 20, 74, 25, 68, 29, 65, 31)
$dorsal.CloseFigure()
$dorsalBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 59, 108, 248))
$g.FillPath($dorsalBrush, $dorsal)
$g.DrawPath($outlinePen, $dorsal)

# 5. Chubby Whale Body + Crisp Pure-White Belly + Clean Outline (no blue anti-alias fringe!)
$body = New-Object System.Drawing.Drawing2D.GraphicsPath
$body.AddBezier(88, 48, 82, 33, 68, 21, 46, 21)
$body.AddBezier(46, 21, 21, 21, 9, 36, 9, 53)
$body.AddBezier(9, 53, 9, 72, 26, 82, 48, 82)
$body.AddBezier(48, 82, 68, 82, 81, 71, 89, 58)
$body.AddBezier(89, 58, 91, 54, 90, 51, 88, 48)
$body.CloseFigure()

$bodyGrad = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
  (New-Object System.Drawing.RectangleF(9, 21, 82, 62)),
  [System.Drawing.Color]::FromArgb(255, 86, 138, 255),
  [System.Drawing.Color]::FromArgb(255, 48, 86, 238),
  90.0
)
$g.FillPath($bodyGrad, $body)

$clip = $g.Save()
$g.SetClip($body)
$belly = New-Object System.Drawing.Drawing2D.GraphicsPath
$belly.AddBezier(5, 58, 15, 65, 27, 65, 39, 63)
$belly.AddBezier(39, 63, 56, 61, 73, 65, 89, 61)
$belly.AddBezier(89, 61, 88, 90, 12, 92, 5, 58)
$belly.CloseFigure()
$bellyBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 255, 255, 255))
$g.FillPath($bellyBrush, $belly)
$sheen = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(52, 255, 255, 255))
$g.FillEllipse($sheen, 23.0, 23.5, 34.0, 8.8)
$g.Restore($clip)

# Clean crisp contour around body so white belly stands out cleanly at 32px/48px
$g.DrawPath($outlinePen, $body)

# 6. White killer-whale brow patch
$browSt = $g.Save()
$g.TranslateTransform(42.5, 39.2)
$g.RotateTransform(-12.0)
$browBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(248, 255, 255, 255))
$g.FillEllipse($browBrush, -6.5, -3.0, 13.0, 5.8)
$g.Restore($browSt)

# 7. Expressive eye + double catchlight + blush + smile
$eyeBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 18, 28, 72))
$glintBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
$blushBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(145, 255, 134, 178))
$g.FillEllipse($eyeBrush, 22.5, 44.0, 10.8, 11.4)
$g.FillEllipse($glintBrush, 24.8, 45.8, 4.1, 4.1)
$g.FillEllipse($glintBrush, 29.1, 50.8, 2.0, 2.0)
$g.FillEllipse($blushBrush, 32.0, 54.4, 9.6, 5.2)

$smilePen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 34, 62, 182), 2.3)
$smilePen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$smilePen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$g.DrawBezier($smilePen, 11.5, 59.8, 17.0, 64.8, 24.5, 64.5, 29.2, 61.2)

# 8. Pectoral fin
$fin = New-Object System.Drawing.Drawing2D.GraphicsPath
$fin.AddBezier(47, 60, 56, 58, 66, 65, 65, 72)
$fin.AddBezier(65, 72, 63, 79, 50, 76, 45, 67)
$fin.AddBezier(45, 67, 44, 63, 45, 61, 47, 60)
$fin.CloseFigure()
$finBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 54, 96, 245))
$g.FillPath($finBrush, $fin)
$g.DrawPath($outlinePen, $fin)

$g.Restore($st)

# Build proper multi-resolution ICO (16, 24, 32, 48, 64, 256) so Windows Explorer renders crisply at all DPI scales
$sizes = @(16, 24, 32, 48, 64, 256)
$frames = New-Object System.Collections.Generic.List[object]

foreach ($sz in $sizes) {
  $frameBmp = New-Object System.Drawing.Bitmap($sz, $sz, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $fg = [System.Drawing.Graphics]::FromImage($frameBmp)
  $fg.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
  $fg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  $fg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
  $fg.Clear([System.Drawing.Color]::Transparent)
  $fg.DrawImage($master, 0, 0, $sz, $sz)
  $fg.Dispose()

  $ms = New-Object System.IO.MemoryStream
  $frameBmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
  $bytes = $ms.ToArray()
  $ms.Dispose()
  $frameBmp.Dispose()

  $frames.Add([PSCustomObject]@{ Size = $sz; Bytes = $bytes })
}

$g.Dispose(); $master.Dispose(); $tilePath.Dispose(); $tileGrad.Dispose(); $tileRim.Dispose()
$shadowBrush.Dispose(); $spoutPenL.Dispose(); $spoutPenR.Dispose(); $dropDark.Dispose(); $dropLight.Dispose()
$tail.Dispose(); $tailGrad.Dispose(); $dorsal.Dispose(); $dorsalBrush.Dispose()
$body.Dispose(); $bodyGrad.Dispose(); $belly.Dispose(); $bellyBrush.Dispose(); $sheen.Dispose(); $outlinePen.Dispose()
$browBrush.Dispose(); $eyeBrush.Dispose(); $glintBrush.Dispose(); $blushBrush.Dispose(); $smilePen.Dispose()
$fin.Dispose(); $finBrush.Dispose()

function Write-MultiSizeIco([string]$path, $frameList) {
  $fs = [System.IO.File]::Open($path, [System.IO.FileMode]::Create)
  $bw = New-Object System.IO.BinaryWriter($fs)
  $bw.Write([UInt16]0)
  $bw.Write([UInt16]1)
  $bw.Write([UInt16]$frameList.Count)

  $offset = [UInt32](6 + 16 * $frameList.Count)
  foreach ($f in $frameList) {
    $dimByte = if ($f.Size -ge 256) { [Byte]0 } else { [Byte]$f.Size }
    $bw.Write($dimByte)
    $bw.Write($dimByte)
    $bw.Write([Byte]0)
    $bw.Write([Byte]0)
    $bw.Write([UInt16]1)
    $bw.Write([UInt16]32)
    $bw.Write([UInt32]$f.Bytes.Length)
    $bw.Write($offset)
    $offset += [UInt32]$f.Bytes.Length
  }
  foreach ($f in $frameList) {
    $bw.Write($f.Bytes)
  }
  $bw.Dispose()
  $fs.Dispose()
}

Write-MultiSizeIco $WhaleIcoPath $frames
Copy-Item $WhaleIcoPath $LegacyIcoPath -Force

if (-not (Test-Path $ExePath)) {
  $BuildPs1 = Join-Path $ProjectRoot "native\build.ps1"
  & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $BuildPs1
}

$LnkPath = Join-Path $DesktopDir "提示词整理.lnk"
if (Test-Path $LnkPath) {
  Remove-Item -Force $LnkPath
}
$shell = New-Object -ComObject WScript.Shell
$sc = $shell.CreateShortcut($LnkPath)
$sc.TargetPath = $ExePath
$sc.Arguments = "--project-root `"$ProjectRoot`""
$sc.WorkingDirectory = $RuntimeDir
$sc.IconLocation = "$WhaleIcoPath,0"
$sc.Description = "大肥鱼提示词整理桌宠（点击整理 · 悬停常用词 · 6套蓝白风格 · Alt+O）"
$sc.Save()

# Notify Windows Shell to immediately refresh the desktop shortcut icon cache (no Explorer restart needed)
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class ShellIconRefresh {
  [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
  public static extern void SHChangeNotify(int wEventId, uint uFlags, string dwItem1, IntPtr dwItem2);
  [DllImport("shell32.dll")]
  public static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);
}
"@
[ShellIconRefresh]::SHChangeNotify(0x00002000, 0x0005, $LnkPath, [IntPtr]::Zero)
[ShellIconRefresh]::SHChangeNotify(0x08000000, 0x0000, [IntPtr]::Zero, [IntPtr]::Zero)

try {
  Start-Process -FilePath "$env:SystemRoot\System32\ie4uinit.exe" -ArgumentList "-show" -WindowStyle Hidden -Wait -ErrorAction SilentlyContinue
} catch {}

Write-Output ("UPDATED_LNK=" + $LnkPath)
Write-Output ("UPDATED_ICO=" + $WhaleIcoPath + " (" + (Get-Item $WhaleIcoPath).Length + " bytes, 6 sizes)")
