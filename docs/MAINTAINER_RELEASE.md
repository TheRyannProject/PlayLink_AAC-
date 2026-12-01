# Maintainer release procedure

1. Use a clean checkout and confirm no private data or recordings are staged (`git diff --cached --stat`, `python scripts/check_repo.py`).
2. Run core tests, Windows app tests and an ESP-IDF 5.5.5 firmware build. Update test status with actual results, never assumed hardware success.
3. Commit reviewed source. Run `python scripts/package_release.py` in an activated IDF environment. It emits `dist/PlayLink-0.4.0-no-audio.zip`, ignored by Git, with binary checksums, notices and a source archive tied to HEAD.
4. Check the ZIP contents and hashes. It intentionally uses an empty speech partition; never describe it as a bundled-voice demo.
5. Push source to the configured remote without force. Publish a GitHub Release only when the release notes accurately identify supported hardware, no-audio status and validation limits. This workflow does not automatically publish releases.
6. Attach the ZIP and, if useful, current case STL/STEP to the release. Retain the matching editable hardware source and license notices.

Before adding a public voice pack, establish distribution rights, attribution/license requirements and whether personal information is present. Do not upload full original-board backups or a copy of the entire development PC folder.

The initial repository license is GPL v3 and is preserved. Dependencies retain their own licenses. Keep source, license and dependency notices available with distributed firmware.
