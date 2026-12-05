# Start-up profile: launches a dev copy like the desktop shortcut, waits for LoadProfiler's UserData\load-profile.txt
# (written once the main menu is up) and prints it with the wall time from launch, then closes the game.
# Needs LoadProfiler.dll in the copy's Mods folder (build tools/dev/loadprofiler). Any DOTNET_* variables in the
# caller's environment apply (e.g. DOTNET_TieredCompilation=1 to compare).
# usage: measure-load.ps1 [-Game C:\Games\PvZF42-C]
param([string]$Game = 'C:\Games\PvZF42-C')
$profile = "$Game\UserData\load-profile.txt"
Get-Process PlantsVsZombiesRH -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep 1
Remove-Item $profile -ErrorAction SilentlyContinue
$sw = [Diagnostics.Stopwatch]::StartNew()
$p = Start-Process -FilePath "$Game\PlantsVsZombiesRH.exe" -WorkingDirectory $Game -PassThru `
    -ArgumentList '-screen-width 960 -screen-height 540 -screen-fullscreen 0 --melonloader.hideconsole'
while (-not (Test-Path $profile) -and -not $p.HasExited -and $sw.Elapsed.TotalSeconds -lt 400) { Start-Sleep -Milliseconds 500 }
Start-Sleep 1
"wall time launch -> main menu: {0:N1} s{1}" -f $sw.Elapsed.TotalSeconds,
    $(if ($p.HasExited) { ' (GAME EXITED)' } elseif (-not (Test-Path $profile)) { ' (TIMED OUT)' })
if (Test-Path $profile) { Get-Content $profile }
"regenerated interop assemblies: $(Select-String -Path "$Game\MelonLoader\Latest.log" -Pattern 'Assembly Generation Needed|Downloading Cpp2IL' -Quiet)"
Get-Process PlantsVsZombiesRH -ErrorAction SilentlyContinue | Stop-Process -Force
