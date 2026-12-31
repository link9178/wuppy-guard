param(
    [Parameter(Mandatory)][string]$GameDir,
    [Parameter(Mandatory)][string]$RitsuLibDir,
    [string]$Dotnet = 'dotnet'
)
$ErrorActionPreference='Stop'
$data=Join-Path $GameDir 'data_sts2_windows_x86_64'
foreach($lib in 'GodotSharp.dll','0Harmony.dll','sts2.dll'){
    if(!(Test-Path -LiteralPath (Join-Path $data $lib))){throw "Missing $lib in $data"}
}
$manifest=Join-Path $PSScriptRoot 'src\WuppyGuard.json'
$v=(Get-Content $manifest -Raw -Encoding UTF8 | ConvertFrom-Json).version
$project=Join-Path $PSScriptRoot 'src\WuppyGuard.csproj'
foreach($lib in 'STS2-RitsuLib.Settings.dll','STS2-RitsuLib.Shared.dll'){
    if(!(Test-Path -LiteralPath (Join-Path $RitsuLibDir "shared/$lib"))){throw "Missing $lib in $RitsuLibDir/shared"}
}
& $Dotnet build $project -c Release "-p:GameData=$data" "-p:RitsuLibDir=$RitsuLibDir" -v:q
if($LASTEXITCODE -ne 0){throw 'Build failed'}
$dest=Join-Path $PSScriptRoot 'dist\WuppyGuard'
New-Item -ItemType Directory -Path $dest -Force|Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'src\bin\Release\net9.0\WuppyGuard.dll'),$manifest -Destination $dest -Force
$zip=Join-Path $PSScriptRoot "dist\WuppyGuard-$v.zip"
$stage=Join-Path $PSScriptRoot 'src\obj\package\WuppyGuard'
New-Item -ItemType Directory -Path $stage -Force|Out-Null
Copy-Item -LiteralPath (Join-Path $dest 'WuppyGuard.dll'),(Join-Path $dest 'WuppyGuard.json') -Destination $stage -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot '使用说明.txt') -Destination $stage -Force
if((Get-ChildItem -Force -LiteralPath $stage).Count -ne 3){throw 'Unexpected files in staging directory'}
Compress-Archive -LiteralPath $stage -DestinationPath $zip -Force
Get-FileHash $zip -Algorithm SHA256 | Format-List Hash,Path
