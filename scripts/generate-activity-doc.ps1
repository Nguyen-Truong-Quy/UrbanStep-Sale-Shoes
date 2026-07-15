$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$sourcePath = Join-Path $root "docs\usecases\activity-flows-shopping-3-swimlanes.md"
$outputDir = Join-Path $root "docs\usecases"
$htmlPath = Join-Path $outputDir "activity-flows-shopping-3-swimlanes.html"
$docxPath = Join-Path $outputDir "activity-flows-shopping-3-swimlanes.docx"

function Convert-MarkdownToHtml {
    param([string[]]$Lines)

    $html = [System.Collections.Generic.List[string]]::new()
    $html.Add('<!DOCTYPE html>')
    $html.Add('<html lang="vi">')
    $html.Add('<head>')
    $html.Add('  <meta charset="utf-8" />')
    $html.Add('  <title>Activity Flows Shopping 3 Swimlanes</title>')
    $html.Add('  <style>')
    $html.Add('    body { font-family: Arial, sans-serif; line-height: 1.4; font-size: 11pt; margin: 24px; color: #111827; }')
    $html.Add('    h1 { font-size: 20pt; text-align: center; margin-bottom: 18px; }')
    $html.Add('    h2 { font-size: 15pt; margin-top: 22px; margin-bottom: 10px; color: #1d4ed8; page-break-after: avoid; }')
    $html.Add('    h3 { font-size: 12pt; margin-top: 14px; margin-bottom: 6px; color: #111827; page-break-after: avoid; }')
    $html.Add('    p, li { margin: 4px 0; }')
    $html.Add('    ul { margin-top: 2px; margin-bottom: 8px; }')
    $html.Add('  </style>')
    $html.Add('</head>')
    $html.Add('<body>')

    $inList = $false

    foreach ($rawLine in $Lines) {
        $line = [System.Net.WebUtility]::HtmlEncode($rawLine)

        if ($line -match '^### (.+)$') {
            if ($inList) {
                $html.Add('</ul>')
                $inList = $false
            }
            $html.Add(('<h3>{0}</h3>' -f $Matches[1]))
            continue
        }

        if ($line -match '^## (.+)$') {
            if ($inList) {
                $html.Add('</ul>')
                $inList = $false
            }
            $html.Add(('<h2>{0}</h2>' -f $Matches[1]))
            continue
        }

        if ($line -match '^# (.+)$') {
            if ($inList) {
                $html.Add('</ul>')
                $inList = $false
            }
            $html.Add(('<h1>{0}</h1>' -f $Matches[1]))
            continue
        }

        if ($line -match '^\- (.+)$') {
            if (-not $inList) {
                $html.Add('<ul>')
                $inList = $true
            }
            $html.Add(('<li>{0}</li>' -f $Matches[1]))
            continue
        }

        if ($inList) {
            $html.Add('</ul>')
            $inList = $false
        }

        if ([string]::IsNullOrWhiteSpace($rawLine)) {
            $html.Add('<p></p>')
        } else {
            $html.Add(('<p>{0}</p>' -f $line))
        }
    }

    if ($inList) {
        $html.Add('</ul>')
    }

    $html.Add('</body>')
    $html.Add('</html>')
    return $html
}

New-Item -ItemType Directory -Path $outputDir -Force | Out-Null

$content = [System.IO.File]::ReadAllLines($sourcePath, [System.Text.Encoding]::UTF8)
$htmlLines = Convert-MarkdownToHtml -Lines $content
[System.IO.File]::WriteAllLines($htmlPath, $htmlLines, [System.Text.Encoding]::UTF8)

$word = $null
$document = $null
try {
    $word = New-Object -ComObject Word.Application
    $word.Visible = $false
    $document = $word.Documents.Open($htmlPath)
    $document.SaveAs([string]$docxPath, 16)
} finally {
    if ($null -ne $document) {
        $document.Close()
    }
    if ($null -ne $word) {
        $word.Quit()
    }
}

Write-Output "Generated:"
Write-Output $sourcePath
Write-Output $htmlPath
Write-Output $docxPath
