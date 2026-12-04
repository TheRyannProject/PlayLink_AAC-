# Simpler Studio and watch tile views (0.4.4)

The everyday editor shows the board, label, spoken phrase and picture choice. Repeated explanations and preview dimensions are removed from the main screen. More tools contains folder and preview tools. Display in the header opens four named presets with a live board preview; explanatory and watch/storage controls are collapsed. Selection uses a check mark and thicker borders, not color alone.

Original preserves the tile palette and pictures. High contrast uses white tiles, black text and stronger-color pictures. White on black uses bright inverted grayscale pictures. Yellow on black uses the same luminance mapping in yellow. The dark views lift nonzero picture luminance so colored fills remain visible on black. Originals, alpha, labels, attribution and stored profile bytes remain unchanged. Desktop and watch display preferences are chosen separately; USB profile/display synchronization is not implemented.

The watch View button cycles those four presets and saves immediately. Volume 100 remains supported. NVS v1/v2 settings and v3 contrast preferences migrate to v4; a saved Original choice takes precedence over the SD fallback. Four reusable 16 KB buffers in PSRAM hold derived visible images; LVGL caches are invalidated before reusing descriptors. Allocation failure reports an unavailable picture view and retains original artwork.

These are adjustable rendering options, not a universal correction for color-vision differences. Labels and picture shapes remain present. The design follows the principle of not relying on [color alone](https://www.w3.org/WAI/WCAG22/Understanding/use-of-color); no complete accessibility or clinical conformance is claimed.

Validation: 47 desktop tests; 15 installer tests; published WPF smoke across all four views with original asset hashes preserved; firmware pixel tests, v1/v2/v3 migration and all-mode persistence tests, existing core tests and 44 WAV checks; ESP-IDF 0.4.4 build. The user reported the preceding 0.4.2 app update worked. The new 0.4.4 firmware has not been flashed in this preparation; physical picture recognition, saved-view restart, touch/audio and memory stability still need checking. No family photos were changed.

Grayscale was removed at the user's request on December 4, 2026. A saved retired Grayscale preference migrates to Original while preserving volume, brightness and other settings. Watch settings are now version 5; version 4 remains readable for migration.
