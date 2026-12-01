# Contributing

Start with the getting-started and test-status guides. Open a focused issue for a bug or proposed change, stating the board model and firmware/case version. Avoid personal recordings, credentials and identifying child information.

Keep the watch, desktop demo and future board ports distinct. Preserve offline operation and child-facing simplicity. Explain any change to phrase behavior, navigation or saved settings. Do not silently substitute a new board's wiring or expand compatibility claims without tests.

Before a pull request, run `python scripts/check_repo.py`, core C tests and the relevant desktop tests. Firmware changes need an ESP-IDF 5.5.5 build. For hardware changes include editable source, dimensions, a preview, STL/STEP and measured versus untested status. A physical test is separate from a successful compile or valid CAD solid.

Do not commit `.local`, WAV recordings, full-flash backups, build caches, toolchains or serial logs containing private identifiers. Public release assets are generated separately by the package script. Read `docs/LICENSING.md` before contributing or redistributing.
