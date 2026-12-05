# Builds a release: FusionCoop.dll, the English stand-in, the installer and PLAY-TOGETHER.txt, plus manifest.json,
# the list the installer reads (every piece with its download URL and SHA-256).
# With -CommunityMods (a folder of the ported community plant mod DLLs and MengxiLib.MelonLoader.dll) it adds
# community-pack.zip: those mods, CommunityCompat, their English text and MelonLoader's runtime config with tiered
# compilation off (with this many Harmony patches the runtime otherwise crashes at random).
# Usage: .\make-release.ps1 -Version 0.2.0 [-CommunityMods <folder>] [-Repo spider12223/pvz-fusion-coop] [-Out artifacts]
param(
    [Parameter(Mandatory)] [string]$Version,
    [string]$CommunityMods,
    [string]$Repo = 'spider12223/pvz-fusion-coop',
    [string]$Out = (Join-Path (Split-Path -Parent $PSScriptRoot) 'artifacts')
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $Out "release-$Version"
if (Test-Path $dir) { Remove-Item $dir -Recurse -Force }
New-Item -ItemType Directory -Force $dir | Out-Null

dotnet build (Join-Path $root 'src/FusionCoop/FusionCoop.csproj') -c Release -clp:ErrorsOnly
if ($LASTEXITCODE -ne 0) { throw 'FusionCoop build failed' }
dotnet build (Join-Path $root 'src/LanguageShim/LanguageShim.csproj') -c Release -clp:ErrorsOnly
if ($LASTEXITCODE -ne 0) { throw 'language stand-in build failed' }
dotnet build (Join-Path $root 'installer/Installer.csproj') -c Release -clp:ErrorsOnly
if ($LASTEXITCODE -ne 0) { throw 'installer build failed' }

Copy-Item (Join-Path $root 'src/FusionCoop/bin/Release/net6.0/FusionCoop.dll') $dir
Copy-Item (Join-Path $root 'src/LanguageShim/bin/Release/net6.0/PvZ_Fusion_Translator.dll') $dir
Copy-Item (Join-Path $root 'installer/bin/Release/net48/PvZ-Fusion-Coop-Installer.exe') $dir
Copy-Item (Join-Path $root 'packaging/PLAY-TOGETHER.txt') $dir

if ($CommunityMods) {
    dotnet build (Join-Path $root 'src/CommunityCompat/CommunityCompat.csproj') -c Release -clp:ErrorsOnly
    if ($LASTEXITCODE -ne 0) { throw 'CommunityCompat build failed' }
    $stage = Join-Path $Out "community-stage"
    if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
    $modsOut = New-Item -ItemType Directory -Force (Join-Path $stage 'Mods')
    Get-ChildItem $CommunityMods -Filter *.dll | Where-Object Name -ne 'CommunityCompat.dll' | Copy-Item -Destination $modsOut
    Copy-Item (Join-Path $root 'src/CommunityCompat/bin/Release/net6.0/CommunityCompat.dll') $modsOut
    New-Item -ItemType Directory -Force (Join-Path $stage 'UserData'), (Join-Path $stage 'MelonLoader/net6') | Out-Null
    Copy-Item (Join-Path $root 'packaging/community/community-english.json') (Join-Path $stage 'UserData')
    Copy-Item (Join-Path $root 'packaging/community/MelonLoader.runtimeconfig.json') (Join-Path $stage 'MelonLoader/net6')
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($stage, (Join-Path $dir 'community-pack.zip'), [IO.Compression.CompressionLevel]::Optimal, $false)
    Remove-Item $stage -Recurse -Force
}

function Get-Sha($p) { (Get-FileHash $p -Algorithm SHA256).Hash.ToLower() }
function Get-Own($file, $id, $name, $dest) {
    $p = Join-Path $dir $file
    [ordered]@{ id = $id; name = $name; version = $Version; type = 'file'; dest = $dest; take = '';
                url = "https://github.com/$Repo/releases/download/v$Version/$file"; sha256 = (Get-Sha $p); size = (Get-Item $p).Length }
}
# upstream pieces, pinned: what each was checked against (GitHub's own SHA-256 for the release asset)
$upstream = Get-Content (Join-Path $PSScriptRoot 'upstream.json') -Raw | ConvertFrom-Json
$components = @($upstream.components) + @(
    (Get-Own 'PvZ_Fusion_Translator.dll' 'english' 'English for PvZ Fusion+' 'UserLibs/PvZ_Fusion_Translator.dll'),
    (Get-Own 'FusionCoop.dll' 'fusioncoop' 'FusionCoop (co-op mod)' 'Mods/FusionCoop.dll'),
    (Get-Own 'PLAY-TOGETHER.txt' 'guide' 'How to play together' 'PLAY-TOGETHER.txt'))
if ($CommunityMods) {
    $pack = Get-Own 'community-pack.zip' 'community' "Community plants ($((Get-ChildItem $CommunityMods -Filter *.dll | Where-Object Name -notin 'CommunityCompat.dll', 'MengxiLib.MelonLoader.dll').Count) mods)" ''
    $pack.type = 'zip'
    $components += $pack # last: it overwrites MelonLoader's runtime config, so it goes after the loader
}
$installerVersion = (Get-Item (Join-Path $dir 'PvZ-Fusion-Coop-Installer.exe')).VersionInfo.FileVersion
$manifest = [ordered]@{ title = 'PvZ Fusion Co-op'; release = $Version; installerVersion = $installerVersion; repo = $Repo; components = $components }
$manifest | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $dir 'manifest.json') -Encoding UTF8
Get-ChildItem $dir | ForEach-Object { "{0,-32} {1,10:N0} bytes" -f $_.Name, $_.Length }
