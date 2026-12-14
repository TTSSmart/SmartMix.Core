param(
    [Parameter(Mandatory = $true)]
    [string]$Source,

    [Parameter(Mandatory = $true)]
    [string]$Destination,

    [string[]]$ExcludeFiles = @(),

    [string[]]$ExcludeDirs = @('bin', 'obj', '.vs', 'packages')
)

$ErrorActionPreference = 'Stop'

$textExtensions = @('.cs', '.xaml', '.resx', '.config', '.settings', '.manifest', '.txt', '.ps1', '.fx', '.xml', '.json', '.props', '.targets')
$utf8Strict = [System.Text.UTF8Encoding]::new($false, $true)
$utf8Bom = [System.Text.UTF8Encoding]::new($true)
$cp866 = [System.Text.Encoding]::GetEncoding(866)
$cp1251 = [System.Text.Encoding]::GetEncoding(1251)
$unicode = [System.Text.Encoding]::Unicode

# Частые русские слова, собранные из code points, чтобы не зависеть от кодировки самого скрипта.
$wordCodePoints = @(
    @(0x434, 0x43B, 0x44F),                         # для
    @(0x438, 0x43B, 0x438),                         # или
    @(0x44D, 0x442, 0x43E),                         # это
    @(0x43A, 0x430, 0x43A),                         # как
    @(0x447, 0x442, 0x43E),                         # что
    @(0x43F, 0x440, 0x438),                         # при
    @(0x435, 0x441, 0x43B, 0x438),                  # если
    @(0x43C, 0x43E, 0x436, 0x435, 0x442),           # может
    @(0x442, 0x43E, 0x43B, 0x44C, 0x43A, 0x43E),    # только
    @(0x432, 0x441, 0x435, 0x445),                  # всех
    @(0x43D, 0x435, 0x433, 0x43E),                  # него
    @(0x431, 0x44B, 0x442, 0x44C),                  # быть
    @(0x43A, 0x43E, 0x433, 0x434, 0x430),           # когда
    @(0x43F, 0x43E, 0x441, 0x43B, 0x435)            # после
)

$words = $wordCodePoints | ForEach-Object {
    -join ($_ | ForEach-Object { [char]$_ })
}

function Count-Bytes([byte[]]$haystack, [byte[]]$needle) {
    if ($needle.Length -eq 0 -or $haystack.Length -lt $needle.Length) { return 0 }
    $count = 0
    $limit = $haystack.Length - $needle.Length
    for ($i = 0; $i -le $limit; $i++) {
        $match = $true
        for ($j = 0; $j -lt $needle.Length; $j++) {
            if ($haystack[$i + $j] -ne $needle[$j]) { $match = $false; break }
        }
        if ($match) { $count++ }
    }
    return $count
}

function Measure-Encoding([byte[]]$bytes, [System.Text.Encoding]$encoding) {
    $score = 0
    foreach ($word in $words) {
        $needle = $encoding.GetBytes($word)
        $score += Count-Bytes $bytes $needle
    }
    return $score
}

function Test-Utf8([byte[]]$bytes) {
    try {
        [void]$utf8Strict.GetString($bytes)
        return $true
    }
    catch {
        return $false
    }
}

function Test-Bom([byte[]]$bytes, [byte[]]$bom) {
    if ($bytes.Length -lt $bom.Length) { return $false }
    for ($i = 0; $i -lt $bom.Length; $i++) {
        if ($bytes[$i] -ne $bom[$i]) { return $false }
    }
    return $true
}

New-Item -ItemType Directory -Path $Destination -Force | Out-Null

$sourceRoot = (Resolve-Path $Source).Path
$copied = 0
$converted866 = 0
$converted1251 = 0
$convertedUtf16 = 0

Get-ChildItem -Path $sourceRoot -Recurse -File | ForEach-Object {
    $relative = $_.FullName.Substring($sourceRoot.Length).TrimStart('\', '/')

    $parts = $relative -split '[\\/]'
    if ($parts | Where-Object { $ExcludeDirs -contains $_ }) {
        return
    }

    if ($ExcludeFiles -contains $_.Name) {
        return
    }

    $target = Join-Path $Destination $relative
    $targetDir = Split-Path $target -Parent
    if (-not (Test-Path $targetDir)) {
        New-Item -ItemType Directory -Path $targetDir -Force | Out-Null
    }

    $extension = $_.Extension.ToLowerInvariant()

    if ($textExtensions -contains $extension) {
        $bytes = [System.IO.File]::ReadAllBytes($_.FullName)

        if (Test-Bom $bytes ([byte[]](0xEF, 0xBB, 0xBF))) {
            [System.IO.File]::WriteAllBytes($target, $bytes)
        }
        elseif (Test-Bom $bytes ([byte[]](0xFF, 0xFE))) {
            $text = $unicode.GetString($bytes, 2, $bytes.Length - 2)
            [System.IO.File]::WriteAllText($target, $text, $utf8Bom)
            $convertedUtf16++
        }
        elseif (Test-Utf8 $bytes) {
            $text = $utf8Strict.GetString($bytes)
            [System.IO.File]::WriteAllText($target, $text, $utf8Bom)
        }
        else {
            $score866 = Measure-Encoding $bytes $cp866
            $score1251 = Measure-Encoding $bytes $cp1251

            if ($score866 -gt $score1251) {
                $text = $cp866.GetString($bytes)
                $converted866++
                Write-Host "CP866: $relative (score866=$score866, score1251=$score1251)"
            }
            else {
                $text = $cp1251.GetString($bytes)
                $converted1251++
            }

            [System.IO.File]::WriteAllText($target, $text, $utf8Bom)
        }
    }
    else {
        Copy-Item -LiteralPath $_.FullName -Destination $target -Force
    }

    $copied++
}

Write-Host "Imported files: $copied, CP866: $converted866, CP1251: $converted1251, UTF16: $convertedUtf16"
