# PlayLink 0.4.2

## Firmware 0.4.2: watch settings

Volume now reaches 100 in steps of 5; an update preserves the current level rather than raising it automatically. Press BOOT to open Settings, use Volume + or -, then Save. High contrast: ON/OFF applies immediately and automatically saves the current settings together. Press BOOT again to return to the board. Original pictures and speech are unchanged.

Saved watch contrast takes precedence over display.json, including OFF. Before any display choice is saved, the optional SD file still supplies the initial choice. Existing v1/v2 NVS settings migrate without erasing storage. The default volume remains 35. Failed saves report a temporary change.

The 0.4.2 firmware builds and settings/core tests pass. The bundled bootloader, partitions and speech are byte-identical to the 0.4.1 release, allowing an application-only Studio update. Physical 0.4.1-to-0.4.2 installation and watch touch/audio/contrast checks are intentionally left for the user's app-update test; no device was flashed for this release preparation.
