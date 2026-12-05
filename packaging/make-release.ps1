# Builds a release: FusionCoop.dll, the English stand-in, the installer and PLAY-TOGETHER.txt, plus manifest.json,
# the list the installer reads (every piece with its download URL and SHA-256).
# With -CommunityMods (a folder of the ported community plant mod DLLs and MengxiLib.MelonLoader.dll) it adds
# community-pack.zip: those mods, their English text and MelonLoader's runtime config with tiered compilation off (with
# this many Harmony patches the runtime otherwise crashes at random). -CommunityPackRelease x.y.z instead reuses the pack
# that release shipped (same file and URL, so players who have it don't download it again). Either way CommunityCompat.dll
# ships as its own small component, installed after the pack.
# With -InteropFrom (a game folder where MelonLoader has already generated its interop assemblies) it adds
# interop-assemblies.zip: those assemblies and the generator's tools and config, so a player's first start skips the
# download and generation step (about a minute).
# Usage: .\make-release.ps1 -Version 0.2.0 [-CommunityMods <folder> | -CommunityPackRelease <x.y.z>] [-InteropFrom <game folder>]
#        [-Repo spider12223/pvz-fusion-coop] [-Out artifacts]
param(
    [Parameter(Mandatory)] [string]$Version,
    [string]$CommunityMods,
    [string]$CommunityPackRelease,
    [string]$InteropFrom,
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

if ($InteropFrom) {
    $stage = Join-Path $Out "interop-stage"
    if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
    $gen = 'MelonLoader/Dependencies/Il2CppAssemblyGenerator'
    foreach ($part in @('MelonLoader/Il2CppAssemblies', "$gen/Cpp2IL", "$gen/UnityDependencies")) {
        $from = Join-Path $InteropFrom $part
        if (-not (Test-Path $from)) { throw "$from is missing: start the game once from $InteropFrom first" }
        New-Item -ItemType Directory -Force (Split-Path (Join-Path $stage $part)) | Out-Null
        Copy-Item $from (Join-Path $stage $part) -Recurse
    }
    Copy-Item (Join-Path $InteropFrom "$gen/Config.cfg") (Join-Path $stage "$gen/Config.cfg")
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($stage, (Join-Path $dir 'interop-assemblies.zip'), [IO.Compression.CompressionLevel]::Optimal, $false)
    Remove-Item $stage -Recurse -Force
}

$community = $CommunityMods -or $CommunityPackRelease
if ($community) {
    dotnet build (Join-Path $root 'src/CommunityCompat/CommunityCompat.csproj') -c Release -clp:ErrorsOnly
    if ($LASTEXITCODE -ne 0) { throw 'CommunityCompat build failed' }
    Copy-Item (Join-Path $root 'src/CommunityCompat/bin/Release/net6.0/CommunityCompat.dll') $dir
}
if ($CommunityMods) {
    $stage = Join-Path $Out "community-stage"
    if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
    $modsOut = New-Item -ItemType Directory -Force (Join-Path $stage 'Mods')
    Get-ChildItem $CommunityMods -Filter *.dll | Where-Object Name -ne 'CommunityCompat.dll' | Copy-Item -Destination $modsOut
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
$components = @($upstream.components)
if ($InteropFrom) { # right after MelonLoader, which these files belong to
    $interop = Get-Own 'interop-assemblies.zip' 'interop' 'Game interop assemblies (faster first start)' ''
    $interop.type = 'zip'
    $at = [array]::IndexOf(@($components | ForEach-Object { $_.id }), 'melonloader') + 1
    $components = @($components[0..($at - 1)]) + @($interop) + @($components[$at..($components.Count - 1)])
}
$components = $components + @(
    (Get-Own 'PvZ_Fusion_Translator.dll' 'english' 'English for PvZ Fusion+' 'UserLibs/PvZ_Fusion_Translator.dll'),
    (Get-Own 'FusionCoop.dll' 'fusioncoop' 'FusionCoop (co-op mod)' 'Mods/FusionCoop.dll'),
    (Get-Own 'PLAY-TOGETHER.txt' 'guide' 'How to play together' 'PLAY-TOGETHER.txt'))
if ($community) {
    if ($CommunityMods) { $pack = Get-Own 'community-pack.zip' 'community' '' '' }
    else {
        # the pack an earlier release shipped, unchanged: its own URL, size and checksum
        $zip = Join-Path $Out "release-$CommunityPackRelease/community-pack.zip"
        if (-not (Test-Path $zip)) { throw "$zip is missing: build or download that release's community-pack.zip first" }
        $pack = [ordered]@{ id = 'community'; name = ''; version = $CommunityPackRelease; type = 'zip'; dest = ''; take = '';
                            url = "https://github.com/$Repo/releases/download/v$CommunityPackRelease/community-pack.zip";
                            sha256 = (Get-Sha $zip); size = (Get-Item $zip).Length }
    }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $z = [IO.Compression.ZipFile]::OpenRead($(if ($CommunityMods) { Join-Path $dir 'community-pack.zip' } else { $zip }))
    $count = @($z.Entries | Where-Object { $_.FullName -match '^Mods/.+\.dll$' -and $_.Name -notin 'CommunityCompat.dll', 'MengxiLib.MelonLoader.dll' }).Count
    $z.Dispose()
    $pack.name = "Community plants ($count mods)"
    $pack.type = 'zip'
    $components += $pack # after the loader: it overwrites MelonLoader's runtime config
    $components += (Get-Own 'CommunityCompat.dll' 'compat' 'CommunityCompat (English, faster starts)' 'Mods/CommunityCompat.dll') # after the pack
}
$installerVersion = (Get-Item (Join-Path $dir 'PvZ-Fusion-Coop-Installer.exe')).VersionInfo.FileVersion
$manifest = [ordered]@{ title = 'PvZ Fusion Co-op'; release = $Version; installerVersion = $installerVersion; repo = $Repo; components = $components }
$manifest | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $dir 'manifest.json') -Encoding UTF8
Get-ChildItem $dir | ForEach-Object { "{0,-32} {1,10:N0} bytes" -f $_.Name, $_.Length }
