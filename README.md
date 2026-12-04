# PlayLink

An offline picture-based communication prototype from **The Ryann Project**.

Our goal is an open-source communication ecosystem that families can adapt without software subscription fees. The current prototype is a touchscreen watch; broader ESP32 tablet-style and physical-keyboard support is a future goal. Hardware and printing still have costs, and a free-device distribution program is not established.

## Start here

- [PlayLink Studio](desktop/STUDIO-README.md): separate Windows profile editor, local photos, offline speech previews, backup/restore and a 400-picture generic library plus 11 preserved portraits. Includes supported-board firmware setup/update with backup. Edited-profile USB synchronization remains unavailable; see the installer validation status.

- [Getting started](docs/GETTING_STARTED.md): try the Windows app or set up the watch.
- [Bill of materials](docs/BOM.md): exact supported board, required parts and unresolved specifications.
- [Build and flash](docs/BUILD_AND_FLASH.md): preserve the original firmware, compile, install and recover.
- [Recordings and personalization](docs/AUDIO_AND_PERSONALIZATION.md).
- [Watch enclosure](hardware/watch-v15/README.md): editable design, STEP and STL.
- [Test status](docs/TEST_STATUS.md): what has and has not been verified.

## Current prototype

Prepared firmware **0.4.5** targets **Waveshare ESP32-S3-Touch-LCD-1.83** only: 240 × 284 display, 16 MB flash and 8 MB PSRAM. Studio selects 1, 4 or 6 tiles per page and sends the layout over USB. Four tiles remains the default. People, I need, Let's play and Talk are the home categories. People includes Family and Friends.

Swipe left for another page and right to go back. Press BOOT normally after startup for Settings; press it again to return. PWR retains its power function. After 20 seconds without activity the screen turns off and the CPU can slow down; one touch wakes to Home without selecting a tile. This is standby, not deep sleep. Speech and held touches keep the device awake.

The Windows PowerShell/WPF demo uses the same pictures and phrase structure, with visible Back/Home/More controls. It is a separate app, not a watch emulator or wireless editor. It speaks through the PC's installed Windows voice. No account or internet connection is used during normal watch operation; the firmware does not record microphone audio or speech history.

**Audio in this repository:** the Windows-generated WAV files used on the test watch are not redistributed here because their redistribution terms have not been established. The source builds without them, but speech requires your own recordings on microSD or locally generated audio added before building. See the audio guide. An empty speech partition does not contain a working demo voice.

## Repository map

| Folder | Contents |
|---|---|
| `firmware/` | ESP-IDF project, board adapter, UI, audio, settings and core C tests |
| `desktop/` | Windows demo and original editable WPF picture drawings |
| `hardware/watch-v15/` | Current watch enclosure design and exports |
| `docs/` | BOM, setup, assembly, audio, test status and contributor guidance |
| `scripts/` | Portable validation, host testing and release packaging |
| `.github/` | Build checks and issue/PR templates |

The family names and portraits are editable example content, not a promise that a symbol suits every communicator. The sample introduction says “My name is Ryann”; change both the text and recording for another person. Do not post a child's personal recordings, health details or identifying information in public issues.

## Project status

The test watch's pictures, speech, battery power-on and 20-second standby/touch wake were reported working. CAD v15 is a fit trial: print fit, battery accommodation, retention and flex after the cutouts need testing. Battery runtime, charging behavior, long-duration reliability and suitability for a particular communicator have not been established. Keep another communication method available during prototype testing.

Earlier XIAO/pocket/breadboard experiments are intentionally outside this supported build; their wiring and dimensions must not be substituted into this watch.

Original PlayLink work is licensed under GNU GPL v3, preserving the repository owner's selected license. See [licensing](docs/LICENSING.md), [third-party notices](THIRD_PARTY_NOTICES.md), [contributing](CONTRIBUTING.md) and the [roadmap](docs/ROADMAP.md).



## December 4, 2026: app-controlled tile layouts

Confirmed user decision: Studio selects the layout for both the app and watch; no layout selector belongs in watch Settings.

Studio offers 1, 4 and 6 tiles per page in Edit board and Try it. Selection saves locally; **Send layout** sends it over USB to firmware 0.4.5 or later. A successful acknowledgement means the watch saved it in NVS and returned Home. The watch keeps the layout after reboot. Volume to 100 and the four vision views remain available.

Canonical four-slot pages and original assets remain unchanged. One/six views flatten occupied slots in page order; four restores existing gaps and positions. This is layout configuration only: edited Studio profiles, photos and speech still do not transfer over USB.

Latest local package: `dist/PlayLink-Studio-Layouts` (self-contained Windows app, firmware 0.4.5, USB helper and seven-page PDF guide). Existing profiles use the same local storage. Close the old app and reopen the desktop shortcut.

Validation: 50 desktop tests, 20 installer/runtime-USB tests, firmware host tests and ESP-IDF build passed; release WPF smoke covers all layouts, large labels, persistence, original profile/image preservation and all 411 library pictures. Firmware 0.4.5 has **not** been flashed or physically tested in this change. Physical USB send, watch touch/swipes, six transformed pictures and reboot persistence remain to test after the user updates through Studio. The source update includes the app and firmware changes. The local Windows package is not a public GitHub release; it contains prototype speech excluded by the public packaging process.
