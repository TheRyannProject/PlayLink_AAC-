# First-time setup: 2.06-inch AMOLED

The **2.06-inch AMOLED is the current device focus** and Studio selects its firmware by default. The 1.83-inch LCD bundle remains catalogued only for legacy-device maintenance. Select the exact model printed on the watch in Set up or update PlayLink; USB identification alone cannot identify the display or wiring. The connected 2.06-inch board was identified as ESP32-S3 with 8 MB embedded PSRAM and 32 MB flash.

Connect using a USB data cable, choose 2.06-inch AMOLED, Find devices, then Check device. For a factory device choose Set up a device and confirm replacement. Studio verifies a complete 32 MB backup before writing firmware, starter speech and initial settings. Keep USB connected until startup verification finishes. A full backup can take 5-15 minutes. Device backups remain private local files.

The AMOLED build uses Waveshare's pinned esp32_s3_touch_amoled_2_06 2.0.1 BSP with ESP-IDF 5.5.5 and LVGL 9.2.2. Its 410 x 502 layout scales tiles and labels, while retaining the shared board/speech transfer protocol and app-selected 1/4/6 layouts. It does not apply the LCD board's audio-rail register writes to the AMOLED board. Vendor display, touch, audio and GPIO definitions are used.

Build locally using `firmware/Build.ps1 -Board amoled`. Prepare-Amoled.py stages shared sources in the ignored amoled-project directory, substituting the board dependency and 32 MB flash setting. It keeps the LCD build separate. Bundle-Amoled.py creates the manifest and pins the exact firmware hashes for packaging.

The actual Studio first-time setup test completed a verified 32 MB factory backup and wrote verified firmware/starter speech. The user confirmed pictures, touch and speech all work. A hard-coded startup banner caused a false warning in the first test; firmware now uses its descriptor version, and the installer validates that descriptor. Firmware 0.4.8 startup was verified after the read-back update, with NVS settings preserved. This is initial board support, not battery or wearable qualification.

## Import the current watch board

Home > Import board from PlayLink reads the current board into a new profile. It never replaces a profile or writes to the watch. The watch provides a bounded snapshot, and the app verifies its SHA-256 before importing. Pictures are the watch-sized versions; original high-resolution photos are not recoverable from the watch. Recordings remain attached and play in the preview. Editing a spoken phrase replaces only that tile's recording on the next send. New packages retain spoken text; older ones may only have labels and audio. Speaking folder tiles keep their recording and navigation behavior.

The physical starter-board snapshot imported 93 tiles and 44 recordings and rebuilt without generating replacement speech. UI import, storage and final acceptance results are recorded in the session handoff. Read-back uses firmware 0.4.8 or later on either model.
