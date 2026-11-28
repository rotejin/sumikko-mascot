@echo off
setlocal
rem Builds bin\SumikkoCompanion.exe on the first run and again after the source changes.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1" -IfOutdated
rem 2: the app is running an older build (build.ps1 has said so); 1: the build failed.
if errorlevel 2 (
  echo.
  echo The app is still running the previous version. Quit it from its menu, then run Start.cmd again.
  pause
  exit /b 2
)
if errorlevel 1 (
  echo.
  echo Build failed. Please check the messages above.
  pause
  exit /b 1
)
start "" "%~dp0bin\SumikkoCompanion.exe" %*
