# PlayLink Studio 0.1.0

## Two watch models

Studio device setup now offers **1.83-inch LCD** (16 MB flash) and **2.06-inch AMOLED** (32 MB flash). Choose the exact printed model before checking the USB device. Both models have separate pinned firmware 0.4.8 bundles. Home > Import board from PlayLink reads the connected watch into a new editable profile, keeping its pictures and recordings. First-time setup saves and verifies a complete device backup before installing PlayLink and starter speech. See [AMOLED setup](../docs/development/AMOLED-SETUP.md). Earlier milestone notes below may describe the LCD-only package.


Local-first Windows profile editor for The Ryann Project Of Florida Inc. **Built to Empower.** Studio is separate from the existing PlayLink Demo and includes an offline firmware installer for the supported 1.83-inch LCD board. Edited-profile USB synchronization remains unavailable.

## Launch

On the development computer, double-click **PlayLink Studio** on the Windows desktop, or run `desktop/Start-Studio.cmd`. The latest local shortcut targets `dist/PlayLink-Studio-Personalize/PlayLink.Studio.exe`; the original build is retained in `dist/PlayLink-Studio` because it was open during the update. The launcher and shortcut installer prefer the update folder when present. Close an older open window normally and launch again to load the updated build. Both use the same local profiles. Keep the whole published folder together, including Assets and dependency DLLs. The portable package includes .NET and the firmware helper; users do not install Python, .NET or ESP-IDF. Extract the whole folder before launching.

Create a profile, select a tile in **Edit board**, edit its label/phrase, then choose a photo or one of **400 generic pictures plus 11 preserved portraits** in **Pictures**. Search or filter the library by category. Use the crop sliders for photos. **Try it** opens speaking mode; **Edit board** selects tiles for editing. Preview options expose both display targets. Save with the header button or Ctrl+S. **More options > Backups** exports/imports complete .playlink files.

Profiles save under `%LOCALAPPDATA%\The Ryann Project\PlayLink Studio`, independently of the executable location. No account, microphone, telemetry, cloud storage, communication history or runtime internet connection is used. Exports are unencrypted and may contain personal images.

## Build and test (developers)

Install the Microsoft .NET 10 SDK on Windows. The repository uses no GUI framework beyond WPF; packages are System.Speech 10.0.0, xUnit 2.9.3, its VS runner 3.0.2 and Microsoft.NET.Test.Sdk 17.14.1. Restore needs internet; after restore use `--no-restore` for offline builds/tests.

```powershell
dotnet restore desktop/PlayLink.Studio/PlayLink.Studio.csproj --configfile desktop/NuGet.Config
dotnet restore desktop/PlayLink.Tests/PlayLink.Tests.csproj --configfile desktop/NuGet.Config
dotnet build desktop/PlayLink.Studio/PlayLink.Studio.csproj --no-restore -m:1
dotnet test desktop/PlayLink.Tests/PlayLink.Tests.csproj --no-restore -m:1
dotnet publish desktop/PlayLink.Studio/PlayLink.Studio.csproj -c Release --no-restore --self-contained false -o dist/PlayLink-Studio -m:1
powershell -File desktop/Install-Studio-Shortcut.ps1
```

An SDK was provisioned locally at the parent workspace's `.local/studio-tools/dotnet` during development. It is not included in the repository or required for normal use. In restricted environments set `DOTNET_CLI_HOME` and `NUGET_PACKAGES` to writable local folders and pass the explicit NuGet config.

Optional noninteractive WPF smoke run (use an isolated writable test root):

```powershell
dist/PlayLink-Studio/PlayLink.Studio.exe --smoke --data-root C:\Temp\PlayLink-Smoke --smoke-output C:\Temp\PlayLink-Smoke\screens
```

This creates only fictional profiles, exercises edits/assets/backup/import and renders screenshots. It never flashes hardware or plays speech. `--data-root` is a developer testing switch; ordinary users should keep the default local storage.

## Further documentation

* [Repository audit and implementation plan](../docs/development/STUDIO-AUDIT-AND-PLAN.md)
* [Architecture](../docs/desktop-architecture/README.md)
* [Profile format and JSON schema](../docs/profile-format/README.md)
* [Picture library and review sheets](../docs/development/STUDIO-PICTURE-LIBRARY.md)
* [Test results and limitations](../docs/development/STUDIO-TEST-RESULTS.md)
* [Proposed USB protocol](../docs/device-protocol/README.md)
* [Fictional profiles](samples/)

GPL-3.0, matching the repository. Existing working demo files and firmware are preserved. Bundled pictures carry source/license metadata. The local firmware bundle includes generated prototype starter speech; Windows voice engines are not bundled. PlayLink remains an experimental prototype, not a clinically validated AAC system or evidence of wearable safety.

## Simplified appearance

Four main destinations: Home, Edit board, Pictures, Try it. Profiles, Voice, Backups, Settings, Device and Help are under More options. Folder organization, advanced tile settings and crop/attribution controls expand when needed. App colors follow the requested blue, orange and white direction (blue #164B8C, orange #F59A38, white #FFFFFF); exact official brand swatches were not supplied. Existing profile tile colors and picture artwork are preserved.

## Tile display presets

Use Display in the header for a live board preview and four presets: Original, High contrast, White on black and Yellow on black. Presets affect tile pictures, backgrounds and labels. Larger bold labels and Reset display to original are alongside them. The library and original assets remain unchanged. More tools holds folder and preview controls; advanced display/watch controls are collapsed. Preferences save on this computer and do not transfer over USB. Firmware 0.4.4 has a separate on-watch View button with the same four choices. See [behavior and validation](../docs/development/STUDIO-CLEAN-VIEWS.md).

## Simpler editor and family guide

The current editor has two visible panels: Your board and Edit this tile. Add a tile is directly below the board. Organize folders and pages contains the tree and folder tools. Preview settings contains the device selector and Vision display options. Tile colors and the less common editing actions remain under More tile options. Save profile in the header is the single main save button.

Home and Help have a **How to use PlayLink (PDF)** button. The bundled six-page guide is `PlayLink.Studio/Assets/Guide/PlayLink-Studio-Quick-Guide.pdf`; the matching deliverable is in the parent workspace `output/pdf`. It covers setup, editing, pictures, trying speech, display options, save/backup/export and troubleshooting. Generate screenshots with the smoke workflow, then run `scripts/build_studio_guide.py` with bundled Python/reportlab/Pillow/pypdf. PDF pages were rendered with Poppler and visually checked before delivery.

## High contrast on the PlayLink itself

Firmware 0.4.2 adds **High contrast: ON/OFF** directly to watch Settings (press BOOT). It applies and saves immediately, and the saved watch choice takes precedence over the optional microSD display.json fallback. Volume can reach 100; use Save to persist volume changes. Studio's own image filters and larger labels remain local previews. See [0.4.2 details and test status](../docs/development/FIRMWARE-0.4.2.md).

## Firmware setup and portable packaging

Choose **Home > Set up or update PlayLink**. Update preserves settings and speech; new-device setup installs the bundled starter firmware after confirmation. Both require a verified full device backup before writing. Only Waveshare ESP32-S3-Touch-LCD-1.83 is supported. See [installer behavior, packaging and validation](../docs/development/STUDIO-FIRMWARE-INSTALLER.md). The packaged updater passed a full backup, same-version 0.4.1 reinstall, write verification and serial startup check on the supported board. Fresh setup has simulated-flash coverage; a blank-board physical test remains pending.

The current portable package contains firmware 0.4.2, ready for the user to test the update from 0.4.1. That new release has not been flashed during preparation.

## Simpler interface and tile views

Studio now has a cleaner editor and a Display button with Original, High contrast, White on black and Yellow on black presets. Presets change rendered tile pictures, backgrounds and labels while preserving originals. Firmware 0.4.4 provides the same four choices through the watch View button. The user reported the 0.4.2 update worked; 0.4.4 is prepared for their next app update.

Grayscale was removed at the user's request on December 4, 2026. A saved retired Grayscale preference migrates to Original while preserving volume, brightness and other settings. Watch settings are now version 5; version 4 remains readable for migration.


## December 4, 2026: app-controlled tile layouts

Confirmed user decision: Studio selects the layout for both the app and watch; no layout selector belongs in watch Settings.

Studio offers 1, 4 and 6 tiles per page in Edit board and Try it. Selection saves locally; **Send layout** sends it over USB to firmware 0.4.5 or later. A successful acknowledgement means the watch saved it in NVS and returned Home. The watch keeps the layout after reboot. Volume to 100 and the four vision views remain available.

Canonical four-slot pages and original assets remain unchanged. One/six views flatten occupied slots in page order; four restores existing gaps and positions. This is layout configuration only: edited Studio profiles, photos and speech still do not transfer over USB.

Latest local package: `dist/PlayLink-Studio-Layouts` (self-contained Windows app, firmware 0.4.5, USB helper and seven-page PDF guide). Existing profiles use the same local storage. Close the old app and reopen the desktop shortcut.

Validation: 50 desktop tests, 20 installer/runtime-USB tests, firmware host tests and ESP-IDF build passed; release WPF smoke covers all layouts, large labels, persistence, original profile/image preservation and all 411 library pictures. Firmware 0.4.5 has **not** been flashed or physically tested in this change. Physical USB send, watch touch/swipes, six transformed pictures and reboot persistence remain to test after the user updates through Studio. No Git commit or push was performed for this change.


## Personalizing the watch (firmware 0.4.6)

Studio now generates mono 16-bit 16 kHz WAV recordings with an installed Windows voice and sends the complete board, cropped pictures and speech over runtime USB. Save your profile, choose Voice/rate, then Edit board > Send board to PlayLink > Make speech and prepare board > Send board. The watch must first run firmware 0.4.6 or later. No SD card or firmware reinstall is needed for subsequent board edits.

The transfer stages an inactive internal-flash slot, checks the full SHA-256 and package structure, then saves the active-slot record through NVS. Failed or cancelled uploads retain the working board. A lost final reply is checked against the active hash. Layout is sent afterward; watch vision and volume settings remain independent. New board selection returns Home. WAV cache and prepared packages remain local under GeneratedAudio and DeviceBoards; neither is encrypted or uploaded. Deleting a profile does not remove those separate folders or wipe the watch.

Current watch limits: 128 tiles; 16 canonical four-slot pages per folder; labels up to 23 basic English characters; each spoken phrase up to 15 seconds; complete package up to 0x3f0000 bytes. Preparation reports unsupported/oversized boards before transfer. Original images and profile archives remain unchanged.

Validation: firmware build, 53 desktop tests, 24 Python helper tests, real Windows-voice WAV generation and firmware parsing, WPF smoke, and actual storage code with injected flash/NVS/hash failures. Physical USB transfer, picture/speech output and power-cycle persistence on a watch remain pending. No watch was flashed during this work.
