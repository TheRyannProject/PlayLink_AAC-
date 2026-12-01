# Bill of materials — touchscreen watch

Prepared December 1, 2026 for firmware 0.4.0 and case v15. This is the supported Waveshare watch, not the older XIAO pocket project. Prices, stock and shipping vary; this BOM does not claim a verified finished-device price.

| Item | Qty | Required for | Specification / purchasing guidance | Verification |
|---|---:|---|---|---|
| Waveshare ESP32-S3-Touch-LCD-1.83 | 1 | All watch builds | Exact model; 1.83-inch 240 × 284 touch display, 16 MB flash, 8 MB PSRAM. [Product/options](https://www.waveshare.com/ESP32-S3-Touch-LCD-1.83.htm) | Model confirmed on the test unit; physical PCB revision unknown |
| Matching speaker assembly | 1 | Audible output | Use the speaker supplied/matched for this board; manufacturer describes an MX1.25 speaker header. Verify what your selected package includes. Do not substitute the older pocket speaker specification. | Test unit speech works; exact speaker impedance, power rating and dimensions not recorded |
| Board-supplied 3.7 V lithium battery | 1 | Battery operation | Select the board's battery-included kit. Manufacturer lists a 1.2 mm two-pin battery header. Connector polarity must match the board. | Kit battery and battery power-on confirmed; capacity, protection details and actual dimensions not recorded |
| USB data cable with USB-C device end | 1 | Flashing / USB power | Must carry data, not charging only; host end fits the computer | USB flashing tested |
| USB power source | 1 | USB use / charging | Standard regulated 5 V USB supply or computer USB port; board manages battery charging | Battery charging and runtime still need testing |
| FAT-formatted microSD card | 0–1 | Custom audio/config | Needed if recordings are supplied on SD; optional when locally bundled speech is available | SD mounting tested; no particular capacity/brand validated |
| microSD reader | 0–1 | Preparing SD | Reader matching the computer | Not needed for a no-SD build |
| TPU printed enclosure with integral straps | 1 | Wearable fit trial | [v15 STL/STEP/source](../hardware/watch-v15/README.md). One piece includes two nubs and keeper. Do not scale to fit the wrist; adjust strap geometry. | Prior TPU prints tested; v15 fit/strength unverified |
| TPU filament | As sliced | Printing | Grade/hardness, mass and print profile remain to be selected and recorded | No validated filament SKU or mass |

## Tools, not additional device parts

A computer with USB, an ESP-IDF build environment (or a prepared release), a microSD reader if using SD, and a printer/service capable of TPU. Calipers help verify the board, battery and speaker fit. No separate MCU, display, I2S amplifier, DFPlayer, keypad, perfboard or soldered interconnect harness is required by this integrated-board watch design.

## Before purchasing or printing

The manufacturer offers battery-included and battery-excluded variants. Its product page recommends a 6 × 25 × 25 mm battery envelope for its own case; that does not establish the actual kit cell size or fit in PlayLink's case. Check package contents, battery dimensions/polarity and speaker inclusion with the seller. Preserve the supplied battery insulation and avoid trapping wires when fitting the printed shell.

Complete these measurements before treating this as a repeatable production BOM: board revision/outline, actual battery capacity and dimensions, speaker rating/dimensions, USB/button/speaker clearance, TPU grade and print mass. Record results in a hardware issue without private identifiers.

## Source references

- [Waveshare product and package options](https://www.waveshare.com/ESP32-S3-Touch-LCD-1.83.htm)
- [Manufacturer documentation](https://docs.waveshare.com/ESP32-S3-Touch-LCD-1.83)
- [Official examples and schematic](https://github.com/waveshareteam/ESP32-S3-Touch-LCD-1.83)

The board/audio/battery specifications above come from manufacturer documentation and test-unit observations. No unsupported connector pin order or charging-current recommendation is inferred from connector shape alone.
