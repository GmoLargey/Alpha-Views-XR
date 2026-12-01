# Draws injector.ico (Alpha Views XR Injector's icon): a dark rounded square with a passthrough "window"
# cut into a game scene, and an arrow into it. PNG images at 16-256 px in one .ico.
# SPDX-License-Identifier: GPL-3.0-only - Copyright (C) 2026 GmoLargey
Add-Type -AssemblyName System.Drawing
$out = Join-Path $PSScriptRoot 'injector.ico'
$sizes = 16, 24, 32, 48, 64, 128, 256
function RoundRect([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $p = New-Object Drawing.Drawing2D.GraphicsPath
    $p.AddArc($x, $y, 2 * $r, 2 * $r, 180, 90); $p.AddArc($x + $w - 2 * $r, $y, 2 * $r, 2 * $r, 270, 90)
    $p.AddArc($x + $w - 2 * $r, $y + $h - 2 * $r, 2 * $r, 2 * $r, 0, 90); $p.AddArc($x, $y + $h - 2 * $r, 2 * $r, 2 * $r, 90, 90)
    $p.CloseFigure(); $p
}
$pngs = foreach ($s in $sizes) {
    $bmp = New-Object Drawing.Bitmap $s, $s, ([Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'; $g.Clear([Drawing.Color]::Transparent)
    $k = $s / 256.0
    # background: the game (dark blue to purple)
    $bg = New-Object Drawing.Drawing2D.LinearGradientBrush ([Drawing.PointF]::new(0, 0)), ([Drawing.PointF]::new($s, $s)), ([Drawing.Color]::FromArgb(30, 44, 90)), ([Drawing.Color]::FromArgb(90, 40, 120))
    $g.FillPath($bg, (RoundRect 0 0 $s $s (44 * $k)))
    # the window: the room showing through (green-grey), white frame
    $win = RoundRect (52 * $k) (60 * $k) (152 * $k) (112 * $k) (14 * $k)
    $g.FillPath((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(150, 200, 170))), $win)
    $g.DrawPath((New-Object Drawing.Pen ([Drawing.Color]::White), ([float][Math]::Max(1, 10 * $k))), $win)
    # arrow down into it (injecting)
    $a = New-Object Drawing.Drawing2D.GraphicsPath
    $a.AddPolygon([Drawing.PointF[]]@(
        [Drawing.PointF]::new(112 * $k, 20 * $k), [Drawing.PointF]::new(144 * $k, 20 * $k), [Drawing.PointF]::new(144 * $k, 120 * $k),
        [Drawing.PointF]::new(176 * $k, 120 * $k), [Drawing.PointF]::new(128 * $k, 176 * $k), [Drawing.PointF]::new(80 * $k, 120 * $k),
        [Drawing.PointF]::new(112 * $k, 120 * $k)))
    $g.FillPath((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 170, 40))), $a)
    $g.DrawPath((New-Object Drawing.Pen ([Drawing.Color]::FromArgb(60, 30, 10)), ([float][Math]::Max(1, 5 * $k))), $a)
    # "XR" under the window
    if ($s -ge 48) {
        $f = New-Object Drawing.Font 'Segoe UI', ([float](52 * $k)), ([Drawing.FontStyle]::Bold), ([Drawing.GraphicsUnit]::Pixel)
        $sf = New-Object Drawing.StringFormat; $sf.Alignment = 'Center'
        $g.DrawString('XR', $f, [Drawing.Brushes]::White, (New-Object Drawing.RectangleF 0, (180 * $k), $s, (70 * $k)), $sf)
    }
    $g.Dispose()
    $ms = New-Object IO.MemoryStream
    $bmp.Save($ms, [Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
    , $ms.ToArray()
}
$f = New-Object IO.MemoryStream
$w = New-Object IO.BinaryWriter $f
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $s = $sizes[$i]; $d = $s % 256
    $w.Write([byte]$d); $w.Write([byte]$d); $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$pngs[$i].Length); $w.Write([uint32]$offset)
    $offset += $pngs[$i].Length
}
foreach ($p in $pngs) { $w.Write($p) }
$w.Flush()
[IO.File]::WriteAllBytes($out, $f.ToArray())
"Wrote $out"
