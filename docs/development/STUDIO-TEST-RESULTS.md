# Studio validation â€” December 3, 2026

Local development build: .NET SDK 10.0.404, Windows x64. Studio 0.1.0 published as a framework-dependent Windows application. No commit, push or public release performed.

| Check | Result |
|---|---|
| Debug compile and Release publish | PASS, zero compiler warnings/errors |
| xUnit suite | PASS, 44 tests, zero failures/skips |
| Published WPF launch | PASS |
| End-to-end smoke | PASS: create/edit/move nested vocabulary, image assignment/crop, save/reopen, backup/restore, asset-preserving export/import |
| Screen rendering | PASS: all ten navigation sections, selected tile editor, LCD and experimental AMOLED |
| New generic image generation | PASS: 368 distinct raster hashes, every vector rendered/decoded; sixteen review sheets visually inspected |
| Existing art preservation | PASS: all 32 communication pictures and 11 illustrated portraits exported; source hashes match the existing workspace demo |
| Desktop shortcut | Created and read back; executable target exists |
| Formal JSON schema | PASS: Draft 2020-12 schema checked and all three fictional profile JSON files validated with jsonschema 4.26.0 (developer-only tool) |
| Repository publication checks | PASS: source/publication files, local documentation links, existing firmware catalog/audio mappings and exclusions |
| Existing demo regression | PASS: 32 phrases, navigation, queue/cancellation and persistence checks |
| Existing offline voice checks | PASS outside sandbox: David and Zira synthesized in memory; text escaping/settings checks pass; no audio played or retained |

Behavioral tests include creation, duplication, deletion, stable IDs, save/load, stale revision rejection, previous-copy recovery, export/import, backup restoration, fixed positions, swap reorder, navigation/history, loops, missing folder/image/audio references, unsupported schema, unsafe/duplicate ZIP paths, archive size/entry limits, malformed JSON, asset hashes, required JSON fields, preview dimensions/contrast, 24-megapixel header rejection, crop/original independence, simulation discovery/failure/rollback and real-board rejection. Three fictional profiles exercise nested folders and pagination.

The first run found one previous-copy recovery exception gap; it was fixed and the suite rerun successfully. Sandbox-restricted installed-voice enumeration failed; the same voice check passed with normal Windows access. A gallery measuring at infinite width was caught during screenshot review and fixed to wrap within the workspace. No errors were treated as successful tests.

## What remains unverified or intentionally unavailable

* Human listening, actual keyboard/screen-reader usability, long editing sessions, all Windows scaling factors, and recognition of the new pictures need user testing.
* Preview uses native coordinates but approximate layout/fonts, not verified pixel equivalence or physical-size simulation. Clipping warnings measure WPF label wrapping against the two-line preview area; firmware text metrics remain unverified.
* Prototype image vocabulary is not validated AAC symbolism; several concepts overlap. New pictures use a limited initial skin/hair palette. Add variants after caregiver/communicator review.
* Archive parser is bounded and tested, but no independent security audit/fuzz campaign or exhaustive filesystem power-failure testing has been performed.
* Current simulation is in-memory; real USB framing, chunk retries, staging storage, commit journal and factory reset do not exist in firmware.
* No edited-profile device synchronization, generated speech export, microphone recording, voice model redistribution or cloud functionality. The firmware installer follow-up below supersedes earlier flashing limitations.
* Pitch controls are omitted; only installed Windows voice, rate and preview volume are offered. Audio references can round-trip but are not used for desktop playback.
* Folder-to-phrase conversion requires confirmation, prunes only newly unreachable descendants, and preserves tile ID/position and shared folders. This is covered by dedicated tests.
* Existing firmware source was not changed or rebuilt; prior physical-watch results are not new Studio test results. AMOLED remains unqualified. Battery/runtime/charging/enclosure/retention/audio/clinical suitability require separate physical review.
* CI workflow was added but has not run on GitHub. Package references are pinned; transitive dependency lock files and broader platform testing are future hardening.

Build and launch commands are in [the Studio README](../../desktop/STUDIO-README.md). Test artifacts and rendered smoke screenshots are retained in the parent workspace's `.local/studio-test-results` and `.local/studio-final-smoke`; these are not public repository content.

## Milestone outcomes and next work

1. Audit/foundation: seven runtime/test modules plus developer asset builder; ten-section shell and six-step setup. Build/launch verified.
2. Profiles: versioned schema, local saving/recovery, validation, archives, independent copies and samples. Behavioral tests pass.
3. Editor: hierarchy, folder/phrase creation, stable slot edits/deletion, explicit swap/move and pagination. Automated navigation checks pass; full assistive-technology review pending.
4. Images/voice: original-preserving import/crop, searchable 411-image collection (400 generic + 11 portraits), asset notices, offline speech controls. Raster tests and Windows engine checks pass; subjective meaning/listening pending.
5. Previews: two resolutions, Edit/Communication modes, Back/Home/More, missing-picture/contrast/label warnings. Rendered both targets; firmware fidelity pending.
6. Backup/privacy: explicit backups/restore/export/import/deletion, privacy/help notices, no runtime network service. Round-trip tests pass; exhaustive interruption testing pending.
7. Hardware preparation: capability/transport/compiler contracts and explicitly labeled staging/failure/rollback simulation. No real hardware integration attempted.

Next: family/editor usability feedback, representation and vocabulary review, keyboard/scaling audit, hardened archive fuzzing and storage interruption tests, then explicitly authorized firmware protocol development and device qualification. Public distribution requires installer/runtime packaging and notice review. Firmware integration must not replace the current working watch without separate authorization.

## Follow-up local update

Computer-use inspection confirmed the real dashboard and setup wizard expose labeled controls. The user began entering setup details, so automated interaction stopped without changing that input. Full manual workflow/keyboard verification is not claimed. The updated build was published separately to `dist/PlayLink-Studio-400`, passed the isolated end-to-end smoke again, and the desktop shortcut was updated for the next launch. The existing running application was left open. Additional tests cover folder type conversion/shared vocabulary and measured text clipping. Isolated update screenshots are in the parent workspace `.local/studio-update-smoke`.

## Expanded library and simpler interface

The latest build bundles 400 generic pictures and 11 preserved portraits. All 368 generated vectors render/decode with distinct hashes. Published smoke verifies 411 catalog entries, search/category filtering and retained filters after assignment. Four primary destinations replace ten always-visible navigation choices; secondary screens remain under More options. Blue/orange/white app chrome follows the user request. Isolated screenshots: `.local/studio-400-simple-smoke/screens` in the parent workspace.

## Reference UI and vision update

Published separately to `dist/PlayLink-Studio-vision`; shortcut retains the front-facing PlayLink icon. Release build passed with no warnings/errors. All 44 unit tests pass. New tests cover stronger-color and monochrome pixels, alpha preservation, unmodified originals, dimensions and crop independence. Published smoke exercises the actual preference controls, persistence/reset, unchanged profile JSON and every original asset hash, all navigation sections and a 960-pixel-wide editor. Screenshots in the parent workspace `.local/studio-vision-smoke-2/screens` were reviewed at normal and high contrast.

An initial smoke assertion compared whole archives, whose generated manifest timestamps necessarily differ. The check was corrected to compare profile JSON and per-asset hashes directly; the final run passes. No original photo or library asset was rewritten by this update. Per-child recognition and Windows scaling/keyboard/screen-reader review remain manual work.

## Simpler editor and PDF guide follow-up

Release publish passed and the full published smoke passed for the two-panel editor, all screens, 411 images, preferences and asset preservation. Screenshots use only fictional practice profiles. The new PDF was checked for four pages, key instruction text, and visual layout on every page using Poppler rendering. It is bundled with the app and linked from Home/Help. The existing 44-test image/profile suite passed before these presentation-only changes; no image transformation or storage implementation changed in this follow-up. Latest build: `dist/PlayLink-Studio-simple`.

## Device display export (0.4.1 firmware candidate)

46 desktop tests pass; the published WPF smoke verifies that the device choice persists separately from app preview contrast and does not dirty the profile. The actual exported on/off JSON files both pass the firmware C parser. Firmware host tests pass strict schema/board/type/size/duplicate/unknown-field rejection and unchanged outputs on failure, alongside all existing core tests and 44 generated WAV checks. ESP-IDF 5.5.5 builds the 0.4.1 candidate successfully (app size 0x1703c0 in a 0x400000 partition). No device was flashed. Real SD insertion/boot, visual contrast, touch/navigation, sleep and audio regressions still require hardware testing. The build environment's obsolete Python runtime location was repaired locally; publication dependencies were not changed.

## In-app firmware installer follow-up

46 desktop tests, 14 Python installer tests, and published WPF profile/image smoke checks pass. The real packaged setup UI passed connected-device inspection and confirmation-gate checks. The initial installer hardware transfer stopped before writing on a USB backup read error. Reconnect handling was added and unit-tested; the physical retest is deferred at the user's request until their daughter returns with the device. No new firmware was written by this installer test. The prior manual 0.4.1 installation and boot verification remain valid. New-board setup has simulated-flash coverage, not physical blank-board validation. See [installer details](STUDIO-FIRMWARE-INSTALLER.md). The family guide is now six pages and includes both install actions.

## Successful packaged updater hardware retest

December 3, 2026: full 16 MB backup verified, application-only 0.4.1 reinstall completed, written-region digest passed, and serial startup confirmed PlayLink 0.4.1, display/touch initialization and bundled speech ESP_OK. The packaged helper reported ready and exited 0. A duplicate-stub handoff bug was fixed with --no-stub plus explicit compression; the added regression test exercises actual esptool argument processing against a resident-stub test double. All 14 helper tests pass. No C# changes were needed; the preceding 46 desktop tests and portable WPF smoke remain applicable. This supersedes the pending-reconnection status above. Fresh-device setup remains simulated-flash tested, not tested on a blank physical board. Human screen/touch/audio use remains to be checked.

## Firmware 0.4.2 preparation

ESP-IDF build passes (application 0x1705d0 bytes). Settings host tests run the real settings.c against an NVS test double: v1/v2 migration, volume 100, contrast ON/OFF persistence, rejected invalid data, commit/write failures and unavailable NVS. Core tests and all 44 WAV checks pass. Fifteen installer tests pass, including 0.4.1-to-0.4.2 update compatibility. No device was flashed during preparation.

## Simpler interface and tile views

Studio now has a cleaner editor and a Display button with Original, High contrast, White on black, Yellow on black and Grayscale presets. Presets change rendered tile pictures, backgrounds and labels while preserving originals. Firmware 0.4.3 provides the same five choices through the watch View button. The user reported the 0.4.2 update worked; 0.4.3 is prepared for their next app update.

## Grayscale removal (0.4.4)

Removed the standalone Grayscale preset from app and watch. Published WPF smoke passed the four remaining presets, original-image preservation and retired preference migration. Firmware build (0x1709c0 bytes), core picture tests, 44 WAV checks and real settings.c tests passed, including v4 Grayscale to v5 Original migration with volume 100, brightness and sleep preserved. No physical device was flashed.


## December 4, 2026: successful 0.4.6 hardware retry

The full 16 MB device backup completed and was verified before an application-only update from 0.4.3 to 0.4.6. Written firmware hashes and serial startup passed. The actual Studio preparation/send dialog generated Windows speech and transferred a temporary Water tile with its picture and WAV. An independent runtime query confirmed the exact package hash; a hardware restart retained that hash and the four-tile layout.

At the user's request, the original choices/settings were then restored from the verified backup's NVS region only. Readback verified the restored bytes and confirmed that firmware 0.4.6 remained intact. A final runtime query confirmed version 0.4.6, four tiles and no active personalized test board. The original legacy vocabulary is selected again. Visual recognition and audible playback of the temporary tile have not been confirmed by the user. Fresh blank-device setup and complete power-loss testing remain unverified.
