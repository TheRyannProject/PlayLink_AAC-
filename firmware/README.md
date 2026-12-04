# PlayLink firmware 0.4.2

ESP-IDF 5.5.5 firmware for Waveshare ESP32-S3-Touch-LCD-1.83. See [build/install/recovery](../docs/BUILD_AND_FLASH.md), [audio](../docs/AUDIO_AND_PERSONALIZATION.md), [BOM](../docs/BOM.md), [test status](../docs/TEST_STATUS.md) and [architecture](docs/ARCHITECTURE.md).

From an activated ESP-IDF terminal in this folder, run `idf.py set-target esp32s3` then `idf.py build`. Generated pictures and catalog are included. Runtime dependencies are pinned in `dependencies.lock`. Public source contains no demo WAVs: add local audio before building or provide SD recordings for speech.

## Legacy microSD contrast (0.4.1; fallback in 0.4.2)

Studio now exports a board-specific `display.json` for the microSD root. On the 1.83-inch LCD firmware 0.4.1+, boot reads it before the communication UI starts. `highContrast: true` selects white tiles, black labels, black borders and a black background, retaining the original pictures. Pressed controls retain readable text and show an amber border. False restores normal colors. Without a valid file, the normal display is used; malformed files produce a startup notice. Existing NVS settings and profile/phrase files are not rewritten.

In Studio: More options > Device > PlayLink screen (microSD). Choose High contrast on the PlayLink itself, then Save PlayLink screen settings. Save as `display.json` at the card root, safely eject, insert with the watch powered off, and restart. Keep the card inserted for the setting to load on future boots. Restore normal view by exporting false or removing the file and restarting. Firmware 0.4.0 ignores this file. USB transport, image recoloring and larger-label export remain unavailable.

Format: at most 256 UTF-8 bytes without a BOM, exactly `schemaVersion` (integer 1), `boardId` (`waveshare-esp32-s3-touch-lcd-1.83`) and boolean `highContrast`. Other boards, versions, unknown/duplicate fields, wrong types and trailing content are rejected. This firmware candidate compiled and passed host parser tests using Studio's actual on/off exports. It has not been flashed or visually verified on hardware; previous release snapshots are retained.

## Firmware 0.4.2: watch settings

Volume now reaches 100 in steps of 5; an update preserves the current level rather than raising it automatically. Press BOOT to open Settings, use Volume + or -, then Save. High contrast: ON/OFF applies immediately and automatically saves the current settings together. Press BOOT again to return to the board. Original pictures and speech are unchanged.

Saved watch contrast takes precedence over display.json, including OFF. Before any display choice is saved, the optional SD file still supplies the initial choice. Existing v1/v2 NVS settings migrate without erasing storage. The default volume remains 35. Failed saves report a temporary change.

The 0.4.2 firmware builds and settings/core tests pass. The bundled bootloader, partitions and speech are byte-identical to the 0.4.1 release, allowing an application-only Studio update. Physical 0.4.1-to-0.4.2 installation and watch touch/audio/contrast checks are intentionally left for the user's app-update test; no device was flashed for this release preparation.

## Firmware 0.4.3 tile views

Watch Settings now has View: Original / High contrast / White on black / Yellow on black / Grayscale. It applies to rendered pictures, tile backgrounds and labels and saves immediately. Original artwork is unchanged; volume 100 remains supported. Saved v3 contrast migrates to the corresponding v4 preset. The user reported 0.4.2 installation worked; 0.4.3 build and host tests pass, with physical testing pending.
