@echo off
if exist "%~dp0..\dist\PlayLink-Studio-Voice-Fix-Final\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Voice-Fix-Final\PlayLink.Studio.exe"
  exit /b
)
if exist "%~dp0..\dist\PlayLink-Studio-Voice-Fix\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Voice-Fix\PlayLink.Studio.exe"
  exit /b
)
if exist "%~dp0..\dist\PlayLink-Studio-Board-Voice\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Board-Voice\PlayLink.Studio.exe"
  exit /b
)
if exist "%~dp0..\dist\PlayLink-Studio-Drag-Tiles\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Drag-Tiles\PlayLink.Studio.exe"
  exit /b
)
if exist "%~dp0..\dist\PlayLink-Studio-Tile-Editor\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Tile-Editor\PlayLink.Studio.exe"
  exit /b
)
if exist "%~dp0..\dist\PlayLink-Studio-Simple\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Simple\PlayLink.Studio.exe"
  exit /b
)
if exist "%~dp0..\dist\PlayLink-Studio-Amoled-Ready\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Amoled-Ready\PlayLink.Studio.exe"
  exit /b
)
if exist "%~dp0..\dist\PlayLink-Studio-Personalize\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Personalize\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-Layouts\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Layouts\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-FourViews\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-FourViews\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-Clean\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Clean\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-Portable\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-Portable\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-device-screen\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-device-screen\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-simple\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-simple\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-vision\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-vision\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-400\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-400\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio-update\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio-update\PlayLink.Studio.exe"
) else if exist "%~dp0..\dist\PlayLink-Studio\PlayLink.Studio.exe" (
  start "" "%~dp0..\dist\PlayLink-Studio\PlayLink.Studio.exe"
) else (
  echo PlayLink Studio has not been published. See desktop\STUDIO-README.md for build instructions.
  pause
)
