# Getting started

Choose the Windows app to explore the interface without hardware, or the watch path to build a device. The watch is a prototype, so begin on the bench before fitting it to a wrist.

## Try the app on Windows

1. Download/extract the repository or clone it with Git.
2. Open `desktop/Start-PlayLink.cmd`. It launches Windows PowerShell 5.1 with WPF; use the classic Windows PowerShell runtime, not PowerShell 7 alone.
3. Click People, I need, Let's play or Talk. Content selections speak through the PC's default audio output. Back, Home and More navigate silently.
4. In Sound, choose an available installed voice, preview it and save the selection. Available voices depend on the PC.
5. Edit example names and phrases for your communicator. Preferences are stored locally in `.local/`, excluded from Git.

The app's saved edits do not automatically sync to a watch. See [personalization](AUDIO_AND_PERSONALIZATION.md).

## Set up the watch

1. Check the [BOM](BOM.md). Confirm the board label is **ESP32-S3-Touch-LCD-1.83**.
2. Connect the matched speaker and start with USB power. Keep the battery disconnected during initial handling if it is not already safely installed. Never force or reverse a connector.
3. Follow [Build and flash](BUILD_AND_FLASH.md) to preserve the original flash before replacing the factory program.
4. Prepare speech using [Audio and personalization](AUDIO_AND_PERSONALIZATION.md). The public source has no redistributed demo WAVs. Without recordings, tiles show their pictures but speech reports a missing file.
5. Flash the full build on a new board. An application-only update is for an existing compatible PlayLink installation.
6. On startup, confirm four large tiles and upright text. Select a phrase with a matching recording and listen at a low comfortable volume.
7. Swipe left to advance within a category and right to go back. Repeated right swipes return Home. The last page does not wrap.
8. Click BOOT after startup to open Settings; click again to return. Save persists volume, brightness, activation delay and sleep preference. BOOT held during power-on/reset is still the download-mode control.
9. Open People and leave the device alone for 20 seconds. The screen should turn off. Tap once: Home should appear without speaking. Release, then tap a tile normally. This is screen-off standby, not power-off.
10. After bench checks, disconnect USB and install the board-matched battery, observing the board's polarity markings. PWR power-on was tested with the supplied kit battery. Verify your own unit before enclosure assembly.

## Fit the case

Read the [case guide](../hardware/watch-v15/README.md). Test board and connector clearances without forcing the screen into the opening. The battery must not be compressed, pinched or supported by sharp edges. Check the strap on an adult/fixture first; confirm comfortable fit, retention, access to controls and easy removal. The current openings change the frame's stiffness and require print testing.

Keep another communication method available while testing. The project does not establish clinical suitability or a certified wearable product.

## If something does not work

| Symptom | First check |
|---|---|
| No serial port | Data-capable cable, direct computer USB port and board power |
| Flash cannot connect | Close other serial programs; confirm port; use the manufacturer's BOOT/reset sequence if needed |
| Pictures work, no speech | Speaker connection, volume, exact WAV filename and supported format; see audio guide |
| “Missing” recording | Correct SD `audio/` path or locally bundled file; reboot after changing SD |
| Wrong phrases | Correct version-2 `phrases.json` in SD root; file names and recordings must agree |
| Screen is black after inactivity | Touch once to wake; then release and make the intended selection |
| Settings will not open | Click BOOT normally after startup; PWR is a different button |
| Unexpected restart | Capture firmware version and sanitized serial error; remove personal data before sharing |

See [test status](TEST_STATUS.md) for pending tests and [build/recovery instructions](BUILD_AND_FLASH.md) to restore the original program.
