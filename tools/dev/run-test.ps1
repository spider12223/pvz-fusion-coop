# Launches a dev copy of the game with only the listed mods enabled (plus the base set) and reports one word:
#   MENU    FusionProbe reached the main menu and wrote UserData\fusion-count.txt (the fusion count is printed)
#   PLAYED  with PROBE_PLANTS=1: FusionProbe's gameplay pass finished (UserData\probe-plants.txt)
#   CRASH   a Windows "System Error" box appeared (the process's module list is saved for the crash address)
#   STALL   no log output for 45 s          EXIT   the game process ended on its own
# Mods not wanted are moved to <game>\ModsHeld and back, so one copy serves every test. FusionProbe.dll must be in
# Mods or ModsHeld (build tools/dev/fusionprobe).
#
# usage: run-test.ps1 -ListFile <file: one mod DLL name per line> [-Game C:\Games\PvZF42-C]
# environment switches:
#   PROBE_PLANTS=1        run FusionProbe's gameplay pass (PROBE_PERWAVE, PROBE_ONLY, PROBE_SKIP: see FusionProbe.cs)
#   UNDER_CDB=1           run under the Windows console debugger (cdb, Windows SDK "Debugging Tools"): logs every
#                         first-chance access violation with its stack and the stack of the game ending itself,
#                         to tools/dev/out/cdb-crash.log. No symbol server (nothing is downloaded).
#   KEEP_ON_STALL=1       leave a stalled game running (to attach a debugger)
#   NOFC=1 / NOCOMPAT=1   leave FusionCoop / CommunityCompat out of the base set
#   DOTNET_GCgen0size=0x80000   (any DOTNET_* variable passes through) collect garbage very often: makes
#                               runtime-corruption bugs show up fast
param([Parameter(Mandatory)][string]$ListFile, [string]$Game = 'C:\Games\PvZF42-C')
$mods = "$Game\Mods"; $held = "$Game\ModsHeld"
$out = Join-Path $PSScriptRoot 'out'
New-Item -ItemType Directory -Force $held, $out | Out-Null
$base = @('CustomizeLib.MelonLoader.dll', 'PvZFusionPlus.dll', 'FusionProbe.dll') +
        $(if ($env:NOFC) { @() } else { @('FusionCoop.dll') }) + $(if ($env:NOCOMPAT) { @() } else { @('CommunityCompat.dll') })
$want = @($base) + @(Get-Content $ListFile | Where-Object { $_ -ne '' })
Get-Process PlantsVsZombiesRH -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep 1

# "System Error" boxes outlive the crashed process: close them, or the next run looks crashed too
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
function Close-ErrorBoxes {
    $root = [System.Windows.Automation.AutomationElement]::RootElement
    for ($i = 0; $i -lt 20; $i++) {
        $w = $root.FindAll([System.Windows.Automation.TreeScope]::Children, [System.Windows.Automation.Condition]::TrueCondition) |
            Where-Object { $_.Current.Name -like 'PlantsVsZombiesRH*System Error*' } | Select-Object -First 1
        if (-not $w) { return }
        $ok = $w.FindFirst([System.Windows.Automation.TreeScope]::Descendants, (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, 'OK')))
        $ok.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
        Start-Sleep -Milliseconds 500
    }
}
Close-ErrorBoxes
Get-ChildItem $mods -Filter *.dll | Where-Object { $want -notcontains $_.Name } | Move-Item -Destination $held -Force
Get-ChildItem $held -Filter *.dll | Where-Object { $want -contains $_.Name } | Move-Item -Destination $mods -Force
Remove-Item "$Game\UserData\fusion-count.txt", "$Game\UserData\probe-plants.txt" -ErrorAction SilentlyContinue
$log = "$Game\MelonLoader\Latest.log"
# --melonloader.hideconsole: a visible MelonLoader console freezes the game whenever text in it is selected
$gameArgs = '-screen-width 640 -screen-height 360 -screen-fullscreen 0 --melonloader.hideconsole'
if ($env:UNDER_CDB) {
    $cdbLog = Join-Path $out 'cdb-crash.log'
    Remove-Item $cdbLog -ErrorAction SilentlyContinue
    (Get-Content (Join-Path $PSScriptRoot 'cdb-crash.template.txt') -Raw).Replace('{LOG}', $cdbLog) | Set-Content (Join-Path $out 'cdb-crash.txt')
    $cdb = 'C:\Program Files (x86)\Windows Kits\10\Debuggers\x64\cdb.exe'
    $p = Start-Process -FilePath $cdb -WorkingDirectory $Game -PassThru -WindowStyle Minimized `
        -ArgumentList "-G -y `"`" -cf `"$(Join-Path $out 'cdb-crash.txt')`" `"$Game\PlantsVsZombiesRH.exe`" $gameArgs"
} else {
    $p = Start-Process -FilePath "$Game\PlantsVsZombiesRH.exe" -WorkingDirectory $Game -ArgumentList $gameArgs -PassThru
}
Start-Sleep 5
$last = -1; $same = 0; $result = $null
while (-not $result) {
    Start-Sleep 3
    if ($env:PROBE_PLANTS) { if (Test-Path "$Game\UserData\probe-plants.txt") { $result = 'PLAYED'; break } }
    elseif (Test-Path "$Game\UserData\fusion-count.txt") { $result = 'MENU'; break }
    if ($p.HasExited) { $result = 'EXIT'; break }
    if (Get-Process csrss -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowTitle -like 'PlantsVsZombiesRH*System Error*' }) {
        $result = 'CRASH'
        $p.Refresh()
        $p.Modules | ForEach-Object { '{0:X16} {1:X8} {2}' -f $_.BaseAddress.ToInt64(), $_.ModuleMemorySize, $_.FileName } |
            Set-Content (Join-Path $out 'crash-modules.txt')
        break
    }
    $n = (Get-Content $log -ErrorAction SilentlyContinue).Count
    if ($n -eq $last) { $same += 3 } else { $same = 0; $last = $n }
    if ($same -ge 45) { $result = 'STALL' }
}
$tail = (Get-Content $log -ErrorAction SilentlyContinue | Select-Object -Last 1)
if ($result -eq 'MENU') { Start-Sleep 2; $probe = (Select-String -Path $log -Pattern 'fusion count written' | Select-Object -Last 1).Line }
if ($result -eq 'STALL' -and $env:KEEP_ON_STALL) { "STALL | pid $($p.Id) left running"; "last log line: $tail"; exit }
Get-Process PlantsVsZombiesRH, cdb -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep 1
Close-ErrorBoxes
"$result | mods enabled: $((Get-ChildItem $mods -Filter *.dll).Count) | $probe"
"last log line: $tail"
