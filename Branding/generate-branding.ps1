# Renders the Tandem brand mark without external image tools.
# Output: tandem-logo.png (1024), tandem-logo-512.png, tandem.ico, tandem-lockup.png
Add-Type -AssemblyName System.Drawing

$ErrorActionPreference = 'Stop'
$outDir = $PSScriptRoot

function New-RoundedPath([single]$x, [single]$y, [single]$w, [single]$h, [single]$r) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = [single]($r * 2)
    $p.AddArc($x, $y, $d, $d, 180, 90)
    $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    return $p
}

function New-Color([int]$a, [int]$r, [int]$g, [int]$b) {
    return [System.Drawing.Color]::FromArgb($a, $r, $g, $b)
}

function Add-Pane($g, [single]$x, [single]$y, [single]$w, [single]$h, [single]$r, $c1, $c2) {
    $path = New-RoundedPath $x $y $w $h $r
    $rect = New-Object System.Drawing.RectangleF($x, $y, $w, $h)
    $brush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($rect, $c1, $c2, [single]45)
    $g.FillPath($brush, $path)
    $pen = New-Object System.Drawing.Pen((New-Color 56 255 255 255), [single]2)
    $g.DrawPath($pen, $path)
    $pen.Dispose()
    $brush.Dispose()
    $path.Dispose()
}

function Add-PaneShadow($g, [single]$x, [single]$y, [single]$w, [single]$h, [single]$r) {
    for ($i = 7; $i -ge 1; $i--) {
        $pad = [single]($i * 9)
        $path = New-RoundedPath ($x - $pad) ($y - $pad + 26) ($w + 2 * $pad) ($h + 2 * $pad) ($r + $pad)
        $alpha = 6 + (7 - $i) * 2
        $brush = New-Object System.Drawing.SolidBrush((New-Color $alpha 2 6 23))
        $g.FillPath($brush, $path)
        $brush.Dispose()
        $path.Dispose()
    }
}

# ---------- 1024 master ----------
$size = 1024
$bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
$g.Clear([System.Drawing.Color]::Transparent)

# tile background
$bgPath = New-RoundedPath 0 0 $size $size 220
$bgRect = New-Object System.Drawing.RectangleF(0, 0, $size, $size)
$bgBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($bgRect, (New-Color 255 11 18 32), (New-Color 255 27 39 64), [single]45)
$g.FillPath($bgBrush, $bgPath)
$bgBrush.Dispose()
$bgPath.Dispose()

# soft radial glow
$glowPath = New-Object System.Drawing.Drawing2D.GraphicsPath
$glowPath.AddEllipse(92, 52, 840, 840)
$glow = New-Object System.Drawing.Drawing2D.PathGradientBrush($glowPath)
$glow.CenterColor = New-Color 40 125 211 252
$glow.SurroundColors = @((New-Color 0 125 211 252))
$g.FillPath($glow, $glowPath)
$glow.Dispose()
$glowPath.Dispose()

# tile edge
$edgePath = New-RoundedPath 6 6 1012 1012 214
$edgePen = New-Object System.Drawing.Pen((New-Color 15 255 255 255), [single]2)
$g.DrawPath($edgePen, $edgePath)
$edgePen.Dispose()
$edgePath.Dispose()

# panes
$teal1 = New-Color 255 94 234 212
$teal2 = New-Color 255 14 165 233
$violet1 = New-Color 255 196 181 253
$violet2 = New-Color 255 99 102 241

Add-PaneShadow $g 168 244 312 536 88
Add-PaneShadow $g 544 244 312 536 88
Add-Pane $g 168 244 312 536 88 $teal1 $teal2
Add-Pane $g 544 244 312 536 88 $violet1 $violet2

# folder glyph (left)
$dark = New-Color 210 11 18 32
$folderTab = New-RoundedPath 240 404 88 52 16
$folderBody = New-RoundedPath 228 432 192 148 24
$darkBrush = New-Object System.Drawing.SolidBrush($dark)
$g.FillPath($darkBrush, $folderTab)
$g.FillPath($darkBrush, $folderBody)
$darkBrush.Dispose()
$folderTab.Dispose()
$folderBody.Dispose()

# document glyph (right)
$page = New-RoundedPath 648 434 128 180 24
$pageBrush = New-Object System.Drawing.SolidBrush($dark)
$g.FillPath($pageBrush, $page)
$pageBrush.Dispose()
$page.Dispose()

$foldPoints = @(
    (New-Object System.Drawing.PointF(736, 434)),
    (New-Object System.Drawing.PointF(776, 474)),
    (New-Object System.Drawing.PointF(736, 474))
)
$foldBrush = New-Object System.Drawing.SolidBrush((New-Color 72 255 255 255))
$g.FillPolygon($foldBrush, [System.Drawing.PointF[]]$foldPoints)
$foldBrush.Dispose()

$line1 = New-RoundedPath 672 508 76 10 5
$line2 = New-RoundedPath 672 536 52 10 5
$lineBrush = New-Object System.Drawing.SolidBrush((New-Color 166 255 255 255))
$g.FillPath($lineBrush, $line1)
$lineBrush.Color = New-Color 115 255 255 255
$g.FillPath($lineBrush, $line2)
$lineBrush.Dispose()
$line1.Dispose()
$line2.Dispose()

$g.Dispose()

$bmp.Save((Join-Path $outDir 'tandem-logo.png'), [System.Drawing.Imaging.ImageFormat]::Png)

# 512 preview
$b512 = New-Object System.Drawing.Bitmap(512, 512, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g512 = [System.Drawing.Graphics]::FromImage($b512)
$g512.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g512.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g512.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
$g512.DrawImage($bmp, (New-Object System.Drawing.Rectangle(0, 0, 512, 512)))
$g512.Dispose()
$b512.Save((Join-Path $outDir 'tandem-logo-512.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$b512.Dispose()

# ---------- multi-size ICO ----------
$sizes = @(16, 24, 32, 48, 64, 128, 256)
$pngs = @()
foreach ($s in $sizes) {
    $sb = New-Object System.Drawing.Bitmap($s, $s, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $sg = [System.Drawing.Graphics]::FromImage($sb)
    $sg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $sg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $sg.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
    $sg.DrawImage($bmp, (New-Object System.Drawing.Rectangle(0, 0, $s, $s)))
    $sg.Dispose()
    $ms = New-Object System.IO.MemoryStream
    $sb.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $pngs += [pscustomobject]@{ Size = $s; Data = $ms.ToArray() }
    $ms.Dispose()
    $sb.Dispose()
}

$icoPath = Join-Path $outDir 'tandem.ico'
$fs = [System.IO.File]::Create($icoPath)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([uint16]0)
$bw.Write([uint16]1)
$bw.Write([uint16]$pngs.Count)
$offset = 6 + 16 * $pngs.Count
foreach ($entry in $pngs) {
    $s = $entry.Size
    $data = $entry.Data
    $dim = if ($s -ge 256) { 0 } else { $s }
    $bw.Write([byte]$dim)
    $bw.Write([byte]$dim)
    $bw.Write([byte]0)
    $bw.Write([byte]0)
    $bw.Write([uint16]1)
    $bw.Write([uint16]32)
    $bw.Write([uint32]$data.Length)
    $bw.Write([uint32]$offset)
    $offset += $data.Length
}
foreach ($entry in $pngs) {
    $bw.Write([byte[]]$entry.Data)
}
$bw.Flush()
$bw.Dispose()
$fs.Dispose()

# ---------- horizontal lockup ----------
$lw = 1600
$lh = 600
$lock = New-Object System.Drawing.Bitmap($lw, $lh, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$lg = [System.Drawing.Graphics]::FromImage($lock)
$lg.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$lg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$lg.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$lg.Clear([System.Drawing.Color]::Transparent)

# banner background so the wordmark works on any page
$lockBgPath = New-RoundedPath 0 0 $lw $lh 64
$lockRect = New-Object System.Drawing.RectangleF(0, 0, $lw, $lh)
$lockBg = New-Object System.Drawing.Drawing2D.LinearGradientBrush($lockRect, (New-Color 255 11 18 32), (New-Color 255 27 39 64), [single]20)
$lg.FillPath($lockBg, $lockBgPath)
$lockBg.Dispose()
$lockBgPath.Dispose()
$lockEdge = New-RoundedPath 4 4 ($lw - 8) ($lh - 8) 60
$lockPen = New-Object System.Drawing.Pen((New-Color 18 255 255 255), [single]2)
$lg.DrawPath($lockPen, $lockEdge)
$lockPen.Dispose()
$lockEdge.Dispose()

$lg.DrawImage($bmp, (New-Object System.Drawing.Rectangle(90, 100, 400, 400)))

$titleFont = New-Object System.Drawing.Font('Segoe UI', [single]128, [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
$titleBrush = New-Object System.Drawing.SolidBrush((New-Color 255 248 250 252))
$titleRect = New-Object System.Drawing.RectangleF(570, 60, 960, 340)
$titleFormat = New-Object System.Drawing.StringFormat
$titleFormat.Alignment = [System.Drawing.StringAlignment]::Near
$titleFormat.LineAlignment = [System.Drawing.StringAlignment]::Center
$lg.DrawString('TANDEM', $titleFont, $titleBrush, $titleRect, $titleFormat)

$subFont = New-Object System.Drawing.Font('Segoe UI', [single]30, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
$subBrush = New-Object System.Drawing.SolidBrush((New-Color 255 125 211 252))
$subText = 'FILE MANAGER'
$x = [single]576
$y = [single]404
foreach ($ch in $subText.ToCharArray()) {
    $str = [string]$ch
    if ($str -eq ' ') {
        $x += [single]18
        continue
    }
    $lg.DrawString($str, $subFont, $subBrush, $x, $y)
    $m = $lg.MeasureString($str, $subFont)
    $x += [single]($m.Width + 6)
}
$lg.Dispose()
$lock.Save((Join-Path $outDir 'tandem-lockup.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$lock.Dispose()
$bmp.Dispose()

Write-Output 'Brand assets written to:'
Get-ChildItem $outDir -File | Where-Object { $_.Name -match '^tandem' } | Select-Object Name, Length
