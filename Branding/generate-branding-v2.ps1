# Renders the alternative Tandem mark (overlapping folders).
# Output: tandem-v2-logo.png, tandem-v2-logo-512.png, tandem-v2.ico, tandem-v2-lockup.png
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

function Add-SoftShadow($g, [single]$x, [single]$y, [single]$w, [single]$h, [single]$r) {
    for ($i = 7; $i -ge 1; $i--) {
        $pad = [single]($i * 9)
        $path = New-RoundedPath ($x - $pad) ($y - $pad + 24) ($w + 2 * $pad) ($h + 2 * $pad) ($r + $pad)
        $alpha = 6 + (7 - $i) * 2
        $brush = New-Object System.Drawing.SolidBrush((New-Color $alpha 2 6 23))
        $g.FillPath($brush, $path)
        $brush.Dispose()
        $path.Dispose()
    }
}

function Add-Folder($g, [single]$x, [single]$tabY, [single]$bodyY, [single]$w, [single]$h, $c1, $c2, [bool]$sheen) {
    $tabPath = New-RoundedPath $x $tabY 190 90 32
    $bodyPath = New-RoundedPath $x $bodyY $w $h 48

    Add-SoftShadow $g $x $bodyY $w $h 48

    $tabRect = New-Object System.Drawing.RectangleF($x, $tabY, 190, 90)
    $tabBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($tabRect, $c1, $c2, [single]45)
    $g.FillPath($tabBrush, $tabPath)
    $tabBrush.Dispose()

    $bodyRect = New-Object System.Drawing.RectangleF($x, $bodyY, $w, $h)
    $bodyBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($bodyRect, $c1, $c2, [single]45)
    $g.FillPath($bodyBrush, $bodyPath)
    $bodyBrush.Dispose()

    if ($sheen) {
        $sheenRect = New-Object System.Drawing.RectangleF($x, $bodyY, $w, $h)
        $sheenBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($sheenRect, (New-Color 56 255 255 255), (New-Color 0 255 255 255), [single]90)
        $g.FillPath($sheenBrush, $bodyPath)
        $sheenBrush.Dispose()
    }

    $pen = New-Object System.Drawing.Pen((New-Color 60 255 255 255), [single]2)
    $g.DrawPath($pen, $tabPath)
    $g.DrawPath($pen, $bodyPath)
    $pen.Dispose()
    $tabPath.Dispose()
    $bodyPath.Dispose()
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

$bgPath = New-RoundedPath 0 0 $size $size 220
$bgRect = New-Object System.Drawing.RectangleF(0, 0, $size, $size)
$bgBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($bgRect, (New-Color 255 12 16 36), (New-Color 255 36 27 74), [single]45)
$g.FillPath($bgBrush, $bgPath)
$bgBrush.Dispose()
$bgPath.Dispose()

$glowPath = New-Object System.Drawing.Drawing2D.GraphicsPath
$glowPath.AddEllipse(112, 112, 800, 800)
$glow = New-Object System.Drawing.Drawing2D.PathGradientBrush($glowPath)
$glow.CenterColor = New-Color 48 167 139 250
$glow.SurroundColors = @((New-Color 0 167 139 250))
$g.FillPath($glow, $glowPath)
$glow.Dispose()
$glowPath.Dispose()

$edgePath = New-RoundedPath 6 6 1012 1012 214
$edgePen = New-Object System.Drawing.Pen((New-Color 15 255 255 255), [single]2)
$g.DrawPath($edgePen, $edgePath)
$edgePen.Dispose()
$edgePath.Dispose()

$violet1 = New-Color 255 196 181 253
$violet2 = New-Color 255 99 102 241
$teal1 = New-Color 255 94 234 212
$teal2 = New-Color 255 14 165 233

# back folder
Add-Folder $g 240 230 292 500 380 $violet1 $violet2 $false

# document peeking out
Add-SoftShadow $g 560 336 172 250 22
$pagePath = New-RoundedPath 560 336 172 250 22
$pageBrush = New-Object System.Drawing.SolidBrush((New-Color 255 248 250 252))
$g.FillPath($pageBrush, $pagePath)
$pageBrush.Dispose()
$pagePath.Dispose()
$line1 = New-RoundedPath 586 364 120 12 6
$line2 = New-RoundedPath 586 392 84 12 6
$lineBrush = New-Object System.Drawing.SolidBrush((New-Color 255 203 213 225))
$g.FillPath($lineBrush, $line1)
$lineBrush.Color = New-Color 255 226 232 240
$g.FillPath($lineBrush, $line2)
$lineBrush.Dispose()
$line1.Dispose()
$line2.Dispose()

# front folder
Add-Folder $g 300 340 402 500 380 $teal1 $teal2 $true

$g.Dispose()
$bmp.Save((Join-Path $outDir 'tandem-v2-logo.png'), [System.Drawing.Imaging.ImageFormat]::Png)

# 512 preview
$b512 = New-Object System.Drawing.Bitmap(512, 512, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g512 = [System.Drawing.Graphics]::FromImage($b512)
$g512.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g512.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g512.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
$g512.DrawImage($bmp, (New-Object System.Drawing.Rectangle(0, 0, 512, 512)))
$g512.Dispose()
$b512.Save((Join-Path $outDir 'tandem-v2-logo-512.png'), [System.Drawing.Imaging.ImageFormat]::Png)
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

$icoPath = Join-Path $outDir 'tandem-v2.ico'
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

$lockBgPath = New-RoundedPath 0 0 $lw $lh 64
$lockRect = New-Object System.Drawing.RectangleF(0, 0, $lw, $lh)
$lockBg = New-Object System.Drawing.Drawing2D.LinearGradientBrush($lockRect, (New-Color 255 12 16 36), (New-Color 255 36 27 74), [single]20)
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
$lock.Save((Join-Path $outDir 'tandem-v2-lockup.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$lock.Dispose()
$bmp.Dispose()

Write-Output 'Alternative brand assets written to:'
Get-ChildItem $outDir -File | Where-Object { $_.Name -match '^tandem-v2' } | Select-Object Name, Length
