# Firmware 0.4.6: personal boards and speech


## Personalizing the watch (firmware 0.4.6)

Studio now generates mono 16-bit 16 kHz WAV recordings with an installed Windows voice and sends the complete board, cropped pictures and speech over runtime USB. Save your profile, choose Voice/rate, then Edit board > Send board to PlayLink > Make speech and prepare board > Send board. The watch must first run firmware 0.4.6 or later. No SD card or firmware reinstall is needed for subsequent board edits.

The transfer stages an inactive internal-flash slot, checks the full SHA-256 and package structure, then saves the active-slot record through NVS. Failed or cancelled uploads retain the working board. A lost final reply is checked against the active hash. Layout is sent afterward; watch vision and volume settings remain independent. New board selection returns Home. WAV cache and prepared packages remain local under GeneratedAudio and DeviceBoards; neither is encrypted or uploaded. Deleting a profile does not remove those separate folders or wipe the watch.

Current watch limits: 128 tiles; 16 canonical four-slot pages per folder; labels up to 23 basic English characters; each spoken phrase up to 15 seconds; complete package up to 0x3f0000 bytes. Preparation reports unsupported/oversized boards before transfer. Original images and profile archives remain unchanged.

Validation: firmware build, 53 desktop tests, 24 Python helper tests, real Windows-voice WAV generation and firmware parsing, WPF smoke, and actual storage code with injected flash/NVS/hash failures. A verified full backup, application-only update to 0.4.6, actual Studio USB board transfer, matching device package hash and restart persistence passed on December 4, 2026. Original choices/settings were restored after the temporary test. The user subsequently reported that it looks good. Audible playback and complete power-loss testing are not separately confirmed.
