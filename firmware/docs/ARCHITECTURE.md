# Architecture

## Hardware-independent core

`components/playlink_core` uses standard C11 plus cJSON, with no LVGL or ESP-IDF peripheral calls:

- `phrases.c`: bounded configuration validation, internal defaults, stable page/slot lookup and category filtering.
- `wav.c`: bounded RIFF chunk parsing and PCM fade envelope.
- `interaction.c`: touch movement, release activation, configurable delay and repeat suppression.

The same catalog can drive physical keys or a larger display by replacing the input/UI adapter. This is a separation boundary, not a claim that other devices already work.

## ESP32 adapters

`main/main.c` initializes settings, the BSP, splash, SD/configuration, audio worker and UI. Failure to mount SD retains the compiled catalog. Invalid configuration never partially replaces it. No network services are initialized.

`board.c` owns BSP display, SD and the narrow verified PMIC access. `settings.c` validates a versioned NVS blob and commits all preferences as one record; NVS errors retain defaults and never trigger a destructive erase.

`audio.c` has one FreeRTOS worker, a four-entry FIFO of copied requests, and one current utterance. It owns file access and codec playback. Atomic generation counters invalidate queued requests on Stop. A short critical section protects the status string; atomic variables protect volume and busy state. The LVGL thread never performs SD reads or waits for an audio queue slot.

`ui.c` owns the screen and all LVGL calls. A 100 ms timer updates status and idle standby. A separate low-priority task polls battery telemetry every ten seconds and uses the BSP display lock to update labels. Navigation retains up to 32 prior locations, discarding the oldest if necessary.

## Configuration contract

`phrases.json`: object with `version: 2` and `phrases` array of 1-128 entries. Each needs `id`, `label`, `color`, `category`, `page`, `position`, `enabled`. `file` is required for spoken entries; `icon` and `target` are optional. `silent: true` is allowed only for a navigation entry with a target. `category` is the source screen ID (for example `home`, `people`, `family`, `needs`, `person_0`), and `target` is the destination screen ID. Every enabled target must contain an enabled entry, and a home screen must exist.

IDs must be unique. Enabled entries cannot share a page/position **within the same screen**. Pages are 0-15; positions 0-3, left to right then top to bottom. Empty positions stay empty. Text limits excluding terminators: ID 31 bytes, label 23, filename 63, icon 19, category/target 19. Labels use printable ASCII with built-in Montserrat fonts. Colors are `#RRGGBB`; choose light backgrounds for dark text. Filenames are plain basenames using letters, digits, underscore, hyphen and dots, end in `.wav`, and cannot contain `..` or path separators. Input is capped at 64 KiB. Malformed files are left untouched and the compiled default is used. Version-1 files from the short-lived nine-tile prototype are rejected rather than silently reinterpreted.

`Export-DesktopAssets.ps1` exports the actual desktop navigation, 32 phrase pictures, 11 portraits and voice manifest. `Build-Assets.py` creates the LVGL ARGB8888 image descriptors and `default_phrases.inc` from those exports. The same sample JSON can be edited on SD without a firmware rebuild. Original PNGs and `main/pictures.c` are retained; these are the established desktop illustrations, not validated AAC pictograms.

The desktop-match defaults include 93 entries over 19 screens and 44 unique spoken filenames. Home and Family/Friends folders are silent; named people and Feelings speak then open their target; leaves speak once. The selected person's name is not automatically prefixed to subsequent phrases.

The `speech` SPIFFS partition at 0x410000 is 4 MiB and contains locally supplied WAVs when added before building; the public release uses an empty speech image. Playback tries `/sdcard/audio/filename`, then the SD root for legacy recordings, then `/recordings/filename`. An existing invalid SD file reports an error instead of silently substituting a different recording. SPIFFS never auto-formats.

## Touch and power behavior

Speech fires once on release, after the optional 0-600 ms UI-configured activation delay. Holding does not repeat. Movement up to 12 pixels is allowed; greater travel or leaving the target cancels. A two-pixel target edge guard rejects ambiguous boundary presses. Accepted activations are separated by at least 350 ms. Navigation does not require the speech activation delay. A physical accessibility trial is required: four 114 x 102 pixel speech targets and a centered 104 x 38 pixel Home control may still be too dense for the intended child.

Idle standby defaults to 20 seconds and can be disabled in Settings. Speech, queued audio and held touches keep it awake and restart the countdown. Standby turns the backlight completely off and releases the 240 MHz CPU lock so ESP-IDF can run at 80 MHz. Touch scanning remains active; this is not deep sleep. A full-screen wake target catches taps anywhere. The first touch is consumed until release and the next UI timer returns to Home, clearing page/history and Repeat. Physical BOOT wakes and opens Settings from Home. Old version-1 NVS settings migrate to the new 20-second timeout while retaining volume, brightness and activation delay; version-2 saves preserve sleep on/off. Actual battery savings must be measured.

## Simplified child navigation (0.3.0)

The user explicitly replaced the on-screen Back/More/Repeat/Stop/Sound strip with one Home button. The four pictures keep their previous content and hierarchy. Left swipe moves to the next page without wrapping; right swipe restores the previous history entry (previous page or parent screen). Home clears history. Horizontal LVGL gestures cancel the underlying tile press, wait for finger release and schedule navigation after input dispatch, preventing accidental speech and deletion during the gesture callback. Vertical drags cancel a tile if they exceed the movement tolerance but do not navigate. Swiping is disabled in settings.

The physical BOOT button is active-low GPIO0, as used by the official Waveshare 04_Immersive_block example. A 20 ms LVGL timer polls it through a 40 ms debounce state machine: one event per press, no held-button repetition, and an initially held button must be released before use. Settings is an overlay; toggling it preserves the current screen, page and Back history. PWR/PMIC button behavior is unchanged. Settings does not auto-save; its Save button commits preferences. Repeat/Stop remain available there.

## Swipe-only revision (0.3.2)
The user removed Home, superseding the 0.3.0 control strip. Four 114 x 126 pixel tiles occupy y=24..280 with a four-pixel row gap; artwork is 88 pixels. No bottom buttons remain. Existing left-next/right-back history behavior returns to home with repeated right swipes; an empty history returns home. BOOT settings and volume cap 90 are unchanged.



