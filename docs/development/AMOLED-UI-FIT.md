# AMOLED tile fit — December 6, 2026

The user supplied a physical 2.06-inch watch photo showing clipped pictures and a header too close to the rounded screen edge. Keep the four-tile arrangement and swipe navigation.

The shared firmware UI now positions scaled images using their rendered bounds and an origin pivot. Image size is limited by both the tile's content width and the space above its label, preserving aspect ratio. Label width follows the actual tile content width. This applies to 1-, 4- and 6-tile layouts on both targets.

On AMOLED, the communication grid uses a 12-unit side margin, starts at Y=30 and spans 240 logical units (the existing 240 by 284 coordinate system). The header starts at physical X=64, Y=16 with a 282-pixel width. This provides additional clearance for rounded corners. LCD grid positions remain unchanged.

Validation: the complete AMOLED firmware compiled and linked, and passed the application partition size check (0x1789c0 bytes in a 0x400000-byte partition). The shared UI also compiled for the LCD target. There was one existing build-environment warning about ESP_IDF_VERSION being unset. Physical appearance, all tile counts and display modes still require watch review.

Local candidate: `firmware/releases/amoled-ui-fit-2026-12-06/` in the outer PlayLink workspace, containing `playlink.bin` and its `ui.c` snapshot. This is an unpublished UI candidate based on version 0.4.8; its embedded version is still 0.4.8. It has not been flashed, bundled into Studio, or pushed to GitHub. Identify it by its saved path and binary hash rather than the version string. The source change is also mirrored in the outer workspace's `firmware/main/ui.c` used for local builds.
