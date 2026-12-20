@echo off
setlocal
set "FLYING_EGGS_FILE=%~dp0Flying Eggs.scr"
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$info = New-Object System.Diagnostics.ProcessStartInfo; $info.FileName = $env:FLYING_EGGS_FILE; $info.UseShellExecute = $false; $info.Arguments = '/install'; $proc = [System.Diagnostics.Process]::Start($info); $proc.WaitForExit(); exit $proc.ExitCode"
exit /b %errorlevel%
