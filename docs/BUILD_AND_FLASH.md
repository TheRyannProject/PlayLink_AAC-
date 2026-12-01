# Build, install and recover

Target: Waveshare ESP32-S3-Touch-LCD-1.83 with 16 MB flash and 8 MB PSRAM. These images and pin assignments are not generic ESP32 firmware.

## Toolchain

Install **ESP-IDF v5.5.5** using [Espressif's instructions](https://docs.espressif.com/projects/esp-idf/en/v5.5.5/esp32s3/get-started/index.html), then open its activated terminal. The IDF Python environment supplies esptool. Commands below use **esptool 4.x** underscore-style subcommands; the tested installation used 4.14.0.

Alternatively clone the tagged SDK, then run its platform install/export scripts:

```sh
git clone --branch v5.5.5 --depth 1 --recursive https://github.com/espressif/esp-idf.git
```

Use a short checkout path on Windows (for example `C:\PlayLink`) to avoid compiler path-length limits. Keep `firmware/dependencies.lock`: it pins transitive component versions/hashes. The component manager downloads dependencies during the first build. No locally installed `tools/` directory is required by this repository.

## Back up your own board first

Find the current port (`COM4` is only an example; Linux often uses `/dev/ttyACM0`). Close serial monitors. In a private folder outside the repository, run:

```sh
python -m esptool --chip esp32s3 --port COM4 flash_id
python -m esptool --chip esp32s3 --port COM4 read_flash 0x0 0x1000000 original-board.bin
python -m esptool --chip esp32s3 --port COM4 verify_flash 0x0 original-board.bin
```

Confirm 16 MB flash before using that length. Keep the full backup and its SHA-256 privately; it may contain settings or credentials. Do not use another family's flash backup. Do not erase flash as a routine troubleshooting step.

## Prepare recordings and build

See [the audio guide](AUDIO_AND_PERSONALIZATION.md). You can put recordings on SD, or put locally prepared WAVs into `firmware/assets/demo_audio/` before building. That folder's WAVs are ignored by Git.

```sh
cd firmware
idf.py set-target esp32s3
idf.py build
```

The included `sdkconfig.defaults` enables PSRAM, the 16 MB partition layout, fonts and CPU power management. `sdkconfig` is generated locally and excluded from source control. The application is `build/playlink.bin`; the build also makes a bootloader, partition table and 4 MB SPIFFS speech image. Building with no WAVs produces an empty speech image, not a voice package.

## Install

For a new board or full installation, from `firmware/`:

```sh
idf.py -p COM4 flash
idf.py -p COM4 monitor
```

Exit the monitor with Ctrl+]. Full installation writes the bundled speech partition, so it replaces any previously bundled voice. It does not change recordings on SD. For an application-only update on an existing compatible PlayLink 0.3.x/0.4.x installation:

```sh
idf.py -p COM4 app-flash
```

Application-only updates preserve the speech partition and NVS settings. Version 0.4.0 migrates the old dim preference to 20-second standby. If you save version-2 settings and later downgrade to 0.3.x, the older firmware uses its defaults.

For extracted release binaries, run in the binary directory:

```sh
python -m esptool --chip esp32s3 --port COM4 --baud 460800 write_flash --flash_mode dio --flash_freq 80m --flash_size 16MB 0x0 bootloader.bin 0x8000 partition-table.bin 0x10000 playlink.bin 0x410000 speech.bin
```

The release's `RELEASE.txt` states whether speech is included. Check `SHA256SUMS.txt` before flashing. The public release assembled from this checkout has no speech recordings unless a maintainer has deliberately added cleared audio and documented it.

## Restore the original firmware

Using the verified backup belonging to that board:

```sh
python -m esptool --chip esp32s3 --port COM4 write_flash 0x0 original-board.bin
```

This replaces PlayLink and restores the original settings as well. Keep the cable connected until writing and verification complete.

## Development checks

From the repository root, using Python and a C11 host compiler:

```sh
python scripts/check_repo.py
python scripts/test_core.py --idf-path /path/to/esp-idf
```

On Windows, the test helper can use `python -m pip install ziglang==0.13.0` and `--zig` in place of a system C compiler. For desktop tests, use Windows PowerShell:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/Check-Desktop.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/Check-Voice.ps1
```

Build a redistributable no-audio ZIP with `python scripts/package_release.py`. It requires a successful firmware build and refuses to package WAVs. GitHub Actions builds/tests on pushes and PRs, but does not automatically flash hardware or publish releases.
