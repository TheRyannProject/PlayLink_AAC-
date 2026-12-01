# PlayLink firmware 0.4.0

ESP-IDF 5.5.5 firmware for Waveshare ESP32-S3-Touch-LCD-1.83. See [build/install/recovery](../docs/BUILD_AND_FLASH.md), [audio](../docs/AUDIO_AND_PERSONALIZATION.md), [BOM](../docs/BOM.md), [test status](../docs/TEST_STATUS.md) and [architecture](docs/ARCHITECTURE.md).

From an activated ESP-IDF terminal in this folder, run `idf.py set-target esp32s3` then `idf.py build`. Generated pictures and catalog are included. Runtime dependencies are pinned in `dependencies.lock`. Public source contains no demo WAVs: add local audio before building or provide SD recordings for speech.
