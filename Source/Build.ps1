[CmdletBinding()]
param(
    [string]$RimWorldRoot,
    [string]$WorkshopRoot
)

$ErrorActionPreference = 'Stop'
$modRoot = Split-Path -Parent $PSScriptRoot
if (-not $RimWorldRoot) {
    $RimWorldRoot = (Resolve-Path -LiteralPath (Join-Path $modRoot '../..')).Path
}
if (-not $WorkshopRoot) {
    $WorkshopRoot = (Resolve-Path -LiteralPath (Join-Path $RimWorldRoot '../../workshop/content/294100')).Path
}

$assetSource = Join-Path $modRoot 'design/Shiroko/build'
$assetDestination = Join-Path $modRoot '1.7/Assets/Spine/Shiroko'
$assetFiles = @(
    foreach ($stem in 'shiroko', 'Draft/shiroko-combat', 'Draft/shiroko-north', 'Draft/shiroko-south') {
        foreach ($extension in '.spine.json', '.atlas.txt', '.png') {
            $relative = $stem + $extension
            [pscustomobject]@{
                Source = (Resolve-Path -LiteralPath (Join-Path $assetSource $relative)).Path
                Destination = Join-Path $assetDestination $relative
            }
        }
    }
)

$referenceDirectory = Join-Path $PSHOME 'ref'
$references = @(
    (Join-Path $referenceDirectory 'System.Runtime.dll')
    (Join-Path $referenceDirectory 'System.Collections.dll')
    (Join-Path $referenceDirectory 'System.Linq.Expressions.dll')
    (Join-Path $referenceDirectory 'System.Reflection.Emit.ILGeneration.dll')
    (Join-Path $referenceDirectory 'System.Reflection.Primitives.dll')
    (Join-Path $referenceDirectory 'netstandard.dll')
    (Join-Path $RimWorldRoot 'Assembly-CSharp.dll')
    (Join-Path $RimWorldRoot 'UnityStubs.dll')
    (Join-Path $WorkshopRoot '2009463077/1.7/Assemblies/0Harmony.dll')
    (Join-Path $WorkshopRoot '3852456615/1.7/Assemblies/SpriteEvo.dll')
    (Join-Path $WorkshopRoot '3852456615/1.7/Assemblies/Spine42.dll')
)

Add-Type -Path (Join-Path $PSHOME 'Microsoft.CodeAnalysis.dll')
Add-Type -Path (Join-Path $PSHOME 'Microsoft.CodeAnalysis.CSharp.dll')
$metadata = [Microsoft.CodeAnalysis.MetadataReference[]] @(
    foreach ($reference in $references) {
        [Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile((Resolve-Path -LiteralPath $reference).Path)
    }
)
$syntax = [Microsoft.CodeAnalysis.SyntaxTree[]] @(
    foreach ($source in Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs' -File | Sort-Object Name) {
        $code = Get-Content -Raw -LiteralPath $source.FullName
        [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText($code, $null, $source.FullName)
    }
)
$options = [Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new('DynamicallyLinkedLibrary')
$options = $options.WithOptimizationLevel('Release').WithDeterministic($true)
$compilation = [Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('BlueArchive.SpineAnimation', $syntax, $metadata, $options)

$stream = [System.IO.MemoryStream]::new()
try {
    $result = $compilation.Emit($stream)
    $result.Diagnostics | Where-Object Severity -ne 'Hidden' | ForEach-Object ToString | Select-Object -Unique | Write-Host
    if (-not $result.Success) {
        throw 'Compilation failed.'
    }

    foreach ($directory in ($assetFiles.Destination | ForEach-Object { Split-Path -Parent $_ } | Sort-Object -Unique)) {
        New-Item -ItemType Directory -Path $directory -Force | Out-Null
    }
    foreach ($asset in $assetFiles) {
        Copy-Item -LiteralPath $asset.Source -Destination $asset.Destination -Force
    }

    $outputDirectory = Join-Path $modRoot '1.7/Assemblies'
    New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
    $output = Join-Path $outputDirectory 'BlueArchive.SpineAnimation.dll'
    [System.IO.File]::WriteAllBytes($output, $stream.ToArray())
    Write-Output $output
}
finally {
    $stream.Dispose()
}
