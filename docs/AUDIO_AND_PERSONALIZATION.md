# Audio and personalization

## Public source versus the test watch

The test watch used 44 WAVs generated locally with a Windows voice. They are excluded from this repository and its public no-audio release because redistribution rights have not been established. Their absence is deliberate, not a download failure. Firmware and pictures work without them; spoken output needs recordings.

The Windows demo uses installed speech synthesis at runtime and does not need these WAVs. Your locally generated audio stays ignored by Git. Before sharing generated or recorded audio publicly, verify that you have permission to distribute it.

## Option A: personal recordings on microSD

Use a FAT-formatted card. Export each recording as RIFF/WAVE **PCM, 16 kHz, mono, signed 16-bit little-endian**. MP3, floating-point WAV and stereo recordings are not accepted.

```text
SD root/
  phrases.json
  audio/
    yes.wav
    no.wav
    hello.wav
    person_0.wav
    ...
```

Copy `firmware/assets/sample_config/phrases.json` to the root. All 44 expected filenames and sample spoken texts are in `firmware/assets/demo-speech-manifest.json`. That manifest contains text, not audio. Legacy filename `my_name_is_ryann.wav` can contain your chosen introduction; either keep that filename or update its catalog mapping.

Audacity can export the supported format. With FFmpeg installed:

```sh
ffmpeg -i input.wav -ac 1 -ar 16000 -c:a pcm_s16le yes.wav
```

Listen to every recording and match it to its tile. Safely eject the card, power down the board before inserting it, and restart. Firmware never formats the card. Missing or invalid recordings produce visible errors. Search order is SD `audio/`, SD root, then the bundled speech partition; an invalid existing SD file produces an error rather than silently switching voices.

## Option B: locally bundled speech

Place supported WAVs in `firmware/assets/demo_audio/` before compiling. The full flash installs those files into the speech partition; SD is then optional for audio. Those recordings are for your own build and are ignored by Git. The public packaging script refuses a speech-bearing build.

On Windows, the included exporter can generate speech using an installed Windows voice:

```powershell
powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File firmware/Export-DesktopAssets.ps1 -GenerateSpeech
```

It uses `.local/voice-settings.json` if saved by the desktop app, otherwise tries Microsoft David Desktop. Choose and save an available voice in the app first if that voice is absent. The exporter also refreshes the catalog and PNGs from the desktop defaults or version-6 local phrase settings. Run it from a personal working copy, not as an unreviewed public-release step.

To regenerate the compiled catalog and picture arrays after export:

```sh
python -m pip install Pillow
python firmware/Build-Assets.py
```

Then rebuild and flash. Merely changing a label does not change a WAV's spoken words.

## Catalog rules

Version 2 JSON has a `phrases` array. Each item has `id`, `label`, `file`, `icon`, `color`, `category`, zero-based `page`, `position` 0–3, `enabled`, `target` and `silent`. The sample is the starting template. IDs must be unique; enabled positions within a page/category cannot collide. Target categories must exist. Supported files are simple `.wav` basenames without path separators or `..`.

The firmware accepts up to 128 entries and 16 pages per category. Labels are short ASCII text in this prototype; international text/fonts need additional work. A person tile speaks its name and opens follow-up choices; “Love” then says “I love you,” without automatically repeating the name. Home and Family/Friends folders open silently.

The original artwork is editable in `desktop/Pictures.ps1`. PNGs and generated C arrays are included so normal compilation does not require WPF or Pillow. Portraits are generic illustrations. Select symbols and wording with the communicator and their support team; the project has not validated that every picture is understood by every child.


## Personalizing the watch (firmware 0.4.6)

Studio now generates mono 16-bit 16 kHz WAV recordings with an installed Windows voice and sends the complete board, cropped pictures and speech over runtime USB. Save your profile, choose Voice/rate, then Edit board > Send board to PlayLink > Make speech and prepare board > Send board. The watch must first run firmware 0.4.6 or later. No SD card or firmware reinstall is needed for subsequent board edits.

The transfer stages an inactive internal-flash slot, checks the full SHA-256 and package structure, then saves the active-slot record through NVS. Failed or cancelled uploads retain the working board. A lost final reply is checked against the active hash. Layout is sent afterward; watch vision and volume settings remain independent. New board selection returns Home. WAV cache and prepared packages remain local under GeneratedAudio and DeviceBoards; neither is encrypted or uploaded. Deleting a profile does not remove those separate folders or wipe the watch.

Current watch limits: 128 tiles; 16 canonical four-slot pages per folder; labels up to 23 basic English characters; each spoken phrase up to 15 seconds; complete package up to 0x3f0000 bytes. Preparation reports unsupported/oversized boards before transfer. Original images and profile archives remain unchanged.

Validation: firmware build, 53 desktop tests, 24 Python helper tests, real Windows-voice WAV generation and firmware parsing, WPF smoke, and actual storage code with injected flash/NVS/hash failures. Physical USB transfer through the Studio dialog, matching device package hash and restart persistence passed on December 4, 2026 with firmware 0.4.6. Original choices/settings were restored after the temporary test. Human picture/speaker confirmation and a complete power-loss test remain pending.
