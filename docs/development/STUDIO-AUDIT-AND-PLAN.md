# Studio repository audit and implementation plan

Audit: December 3, 2026. Working tree was clean before Studio development.

## Existing implementation

* `desktop/PlayLink.ps1`, `MainWindow.xaml`: standalone Windows PowerShell 5.1 WPF demo; retain its launcher and data untouched.
* `desktop/Navigation.ps1`: hard-coded hierarchy, four-choice pages, Back/Home/More, separate labels and phrases. Reuse these interaction concepts, not its private saved profile.
* `desktop/Pictures.ps1`: original editable WPF drawings; reusable under the repository GPLv3. Personal examples and portrait customizations should not become Studio test data.
* `desktop/Voice.ps1`: System.Speech, bounded speech queue, escaped SSML, local voice preferences. Studio uses its own offline speech service and does not copy saved voice settings.
* `tests/Check-Desktop.ps1`, `Check-Voice.ps1`: existing regression checks.
* `firmware/`: ESP-IDF 5.5.5 / firmware 0.4.0, Waveshare LCD 1.83 board only. `main/audio.c` and `components/playlink_core/wav.c` explicitly require PCM mono 16-bit 16 kHz WAV. No profile upload protocol exists. Watch navigation uses swipes rather than the desktop demo's buttons.
* `hardware/`, `scripts/`, `.github/workflows/check.yml`: CAD, existing packaging and CI. Preserve these independent workflows.
* `LICENSE`, `THIRD_PARTY_NOTICES.md`: GPLv3 project; generated Windows speech redistribution rights unresolved. No speech recordings will be bundled.

No existing C# solution or SDK was present. A workspace-local Microsoft .NET 10 SDK is being provisioned. Runtime/build dependencies: .NET/WPF and System.Speech (MIT); tests use xUnit (Apache-2.0), VS test adapter and Microsoft test SDK (MIT). No third-party symbol collections, voice models, cloud SDKs or serial-port dependencies are needed.

## Architecture and order

1. Create independent .NET 10 WPF Studio shell and MVVM state, persistent sidebar and truthful prototype/device status.
2. Core models: stable IDs, explicit pages with four fixed slots, folder DAG validation. Profiles: bounded ZIP/JSON parsing, hashes, atomic local save with previous copy, portable archives and backup restore. Store under LocalApplicationData, never the repository.
3. Communication editing and shared navigation; changing a label never changes an ID. Explicit moves only; adding content fills a new page instead of shifting established slots.
4. Local image originals, normalized crop coordinates, derived metadata-free PNGs; installed Windows speech preview. No generated voice redistribution.
5. Native-coordinate previews at both resolutions, selectable edit/communication modes, desktop navigation controls outside the device frame. Preview is approximate, not firmware pixel fidelity.
6. Local backup/restore, privacy, deletion confirmation, recovery and validation messaging.
7. Capability/transport/compiler contracts and test-only simulated sync with staging/verify/commit/rollback. No real USB access or flashing.

Validate each layer with automated tests, then launch and inspect WPF. Add fictional samples and build/launch instructions. Preserve existing firmware/demo checks. Installer, actual firmware integration, physical safety qualification and public release remain later work.

## Risks and decisions

Empty profiles are valid editable drafts, but cannot synchronize. Device selection is a preview preference outside the master vocabulary. Explicit fixed page slots preserve motor positions after deletion. Original imported images remain private locally and may contain metadata; derived device-preview images are re-encoded. ZIP files are untrusted: use an allowlist, reject paths/duplicates, cap entries and actual bytes, validate before saving. A previous file aids recovery but is not a claim of power-loss-proof storage. Shared folder references are allowed; cycles and unreachable folders are rejected. Experimental AMOLED is preview-only. No official logo is invented.
