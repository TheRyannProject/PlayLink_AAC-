# Repository preparation checks

December 1, 2026: prepared against the existing GitHub main branch, preserving its initial commit and GPL v3 license.

- Repository validation: local documentation links, 93 catalog entries, 44 speech mappings, picture files, large-file and private-data exclusions passed.
- Core C tests: compiled using the portable helper and pinned ESP-IDF cJSON; idle, touch, button, WAV and catalog tests passed.
- Windows desktop tests: phrase/navigation/queue/settings checks passed; no actual audio played.
- Clean source-layout firmware build: ESP-IDF 5.5.5, configuration generated from defaults, pinned cached component sources; successful 1,507,184-byte application. Full toolchain build completed. This public build was not flashed to the test watch.
- Publication CAD: hidden vendor reference removed; enclosure volume and bounds unchanged, one closed solid.
- Public audio policy: no WAVs or private speech partition included; package script creates a genuinely empty speech image.

The test watch remains on its previously verified 0.4.0 installation with local demo recordings. Hardware evidence and pending checks are in TEST_STATUS.md. Remote GitHub Actions runs are separate from these local checks.
