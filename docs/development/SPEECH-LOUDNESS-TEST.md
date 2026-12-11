# Speech consistency and loudness test — firmware 0.4.10

## Purpose and status

The user requested even volume across tiles and the best clean output available from the existing amplifier/speaker. Playground and classroom audibility are requirements reported by the user. The supplied Nyx/MUSE recommendations prioritize intelligibility, normalization, conservative gain, physical obstruction checks and repeatable listening tests. These are requirements and recommendations, not completed measurements.

Target for the first physical test: the previously identified Waveshare 2.06-inch AMOLED. Confirmation that its supplied speaker is unchanged is pending. The [vendor schematic](https://files.waveshare.com/wiki/ESP32-S3-Touch-AMOLED-2.06/ESP32-S3-Touch-AMOLED-2.06.pdf) identifies an ES8311 codec and NS4150B amplifier. The fitted speaker's impedance, continuous-power rating, acoustic output, amplifier clipping threshold and temperature under load have not been established here. No wattage or sound-pressure claim is made.

## What the candidate does

All spoken WAVs pass through the same optional playback processor, including bundled speech, microSD files and personalized watch recordings. No source recording or saved board is rewritten. Silent navigation tiles remain silent.

- A first-order 100 Hz high-pass removes DC and reduces low-frequency rumble.
- 20 ms windows estimate active-speech RMS, excluding blocks below the louder of 64 PCM counts or one tenth of the loudest window's RMS. This is an energy gate, not speech recognition or standardized LUFS measurement.
- Phrase gain targets approximately -18 dBFS active RMS, with at most 4x gain (+12.04 dB). Quiet noise below the gate is not boosted. Loud recordings can be attenuated.
- A look-ahead limiter uses a backward attack envelope (up to 5 ms) and forward release (up to 100 ms), with a sample-peak ceiling of 23,170 (-3.01 dBFS). This is not a true-peak limiter or a guarantee against analog/speaker distortion.
- The existing 10 ms start/end ramps and silent closing tail remain. Volume zero explicitly mutes. Codec gain is updated only when requested volume changes; increases during playback step up once per 16 ms block.
- Settings has **Sound: Even / Sound: Original** for A/B testing. Changing it stops current speech and saves the selection. Original bypasses conditioning while retaining normal playback ramps. The setting is independent of the existing settings blob; old boards default to Even. Failed NVS writes preserve the previous mode.
- Saved volume, the 0–100 control range, default volume 35, vendor gain curve, amplifier supply and power-management limits are unchanged. No louder default is approved until physical tests establish one.

The process accepts up to 15 seconds per phrase (the existing Studio package limit). Peak temporary PSRAM use is about 2.4 MB; 480 KB remains during playback of a maximum-length phrase. No allocation is made per audio block. Processing failures report an error rather than unexpectedly playing an unprocessed loud fallback. Longer SD recordings can still use Original mode. File processing latency and power effects need physical measurement; the serial log reports preparation milliseconds and limiter statistics.

Read-only `PLCFG ... GET` reports firmware version, volume, `evenSound` and `speechPreset` (`even-v1`) in addition to the existing layout fields. No new remotely triggered playback or gain-write command is added.

## Bench results

The exact C processor was compiled on the host and applied to all 44 private bundled speech WAVs. Original files were retained. Active-window RMS spread decreased from 5.414 dB to approximately 0.098 dB; all processed sample peaks were at or below -3.010 dBFS. At most 1.285% of samples in any bundled phrase received limiter gain reduction. These results measure digital consistency, not perceived loudness, outdoors audibility, distortion, loudspeaker safety or battery life.

Tests cover silence, constant DC, quiet noise, level matching, gain cap, sharp transients, full-scale input, long pauses, maximum supported duration and invalid input bounds. The settings tests cover default/migrated mode, persistence and failed write/commit recovery. Existing core, storage, layout and interaction tests are also run. Firmware compiles for AMOLED and LCD; neither build alone validates sound on hardware.

Private comparison WAVs and CSV measurements are in the outer workspace's `output/audio-test-2026-12-06/bundled-even`. Reproduce using `scripts/audit_speech.py` with a host shared-library build of `speech.c`. Windows-generated audio and private device backups must not be published with the source.

## First listening session

1. Confirm the board model and whether the speaker is original. Install the matching **0.4.10** firmware using Studio's **Update — keep settings and speech** option, which verifies a full backup before writing. The previous tile-fit fix is included. Do not use first-time setup on a personalized watch.
2. Start off-wrist with an adult listener, volume **35**, Sound **Even**. Keep the speaker away from ears. Check that the case, cable, strap or hand does not cover the speaker outlet. Confirm each tile actually plays, including short names, long phrases and recordings.
3. Use the same short set each time: Water, Help, Come here, Play with me, one soft name and one long phrase. Compare Even and Original at the **same volume**. Record articulation and comfort as well as apparent loudness.
4. Increase by five volume points for short trials. Stop at the first fuzziness, buzz, rattle, crackle, unexpected heat, reset or obvious loudness change. Do not keep driving the speaker to find a failure point. Back down at least ten points from the first observed distortion as a provisional margin; this is not a calibrated power/thermal safety limit.
5. At a comfortable clean setting, test arm's length, 1 m and 2 m in a quiet room, with representative background noise and outdoors. Have the listener repeat the phrase without seeing the tile. Keep wording, position and recording-device settings identical. Record from the listener position; phone automatic gain can hide level differences, so recordings alone do not establish SPL.
6. Repeat with the normal case/wrist position, on battery and USB. Note battery level, duration, ambient conditions, speaker temperature observations and dropouts. Stop on abnormal heating or output changes. Do not compensate for a blocked outlet by increasing gain.
7. Save volume, restart, and verify volume, sound mode and board contents. Establish a repeatably clean level below the first distortion point across these conditions before choosing a new default. Loudness, thermal behavior and battery drain remain unverified until these results are recorded.

| Run | Firmware / mode | Volume | Power / battery | Distance / environment | Placement | Correct phrases / total | Buzz or distortion | Heat / dropout / drain | Recording / notes |
|---|---|---|---|---|---|---|---|---|---|
| Pending | 0.4.10 / Even | 35 | | | Off-wrist | | | | |

**Final default:** pending physical evidence. **Clean maximum:** not established. **Deployment:** record the actual device installation and backup verification separately; do not infer installation from a successful build.

## Build record

- Firmware 0.4.10 bundles include the normalized-speech playback candidate and tile-layout fit. Their exact application hashes and sizes are recorded in the pinned manifests in `desktop/PlayLink.Studio/Assets/Firmware` and `desktop/PlayLink.Studio/Assets/Firmware-Amoled`.
- The pinned application binaries fit their 4 MB application partitions. The LCD and AMOLED packages are model-specific and must not be interchanged.
- Local distributable packages are built by `scripts/Bundle-Lcd.py` and `scripts/Bundle-Amoled.py` from the corresponding firmware build outputs.
- Studio: `dist/PlayLink-Studio-Audio-Test`. Its updater was opened and the AMOLED model selected. Studio reported no connected device; no write or backup session was started. Confirm the original speaker and reconnect the watch before physical testing.
