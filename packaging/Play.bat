@echo off
rem Starts PvZ Fusion with the co-op mod. The MelonLoader console stays hidden: clicking into it can freeze the game.
cd /d "%~dp0Game Files"
start "" "PlantsVsZombiesRH.exe" --melonloader.hideconsole
