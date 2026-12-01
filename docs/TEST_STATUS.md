# Test status

Snapshot: December 1, 2026. Firmware 0.4.0; case v15.

| Area | Evidence | Remaining work |
|---|---|---|
| Board | Exact ESP32-S3-Touch-LCD-1.83 model confirmed; 16 MB flash, 8 MB PSRAM identified | Physical PCB revision and dimensions |
| Original backup | Test board's full original flash read and verified before installing PlayLink | Every builder must back up their own board privately |
| Firmware | Local ESP-IDF 5.5.5 build and application flash verified | Public clean-checkout validation is recorded in the preparation report |
| Display and pictures | Original portraits and four-tile UI reported working | Broader readability/accessibility review |
| Speech | Playback reported working with locally generated demo audio | Public recordings are not included; test your own files, queue and extended use |
| Standby | User confirmed 20 seconds idle → screen off → one tap returns Home without speech | Repeated/held/swiped wake, all screens, battery consumption |
| Battery | Supplied 3.7 V kit battery and PWR power-on reported working | Capacity, runtime, charging, gauge accuracy, temperature and shutdown |
| Host tests | WAV parsing/fades, touch cancellation/debounce, navigation/config parsing, malformed input and idle timing tested | Does not simulate display, touch IC or actual audio output |
| Case | v15 is one closed CAD body; export and dimensions checked | Print fit, retention, comfort, bending and cutout effects |

The working test-watch package includes local recordings. A public build without WAVs is not an audible out-of-box demo. Do not mistake a successful compile for a verified wearable build.

## Bench acceptance checklist

- [ ] Correct board and speaker; original full-flash backup verified.
- [ ] Four upright pictures; taps select the intended tile.
- [ ] Speech matches every selected tile; no clipping or missing files.
- [ ] Rapid speech queue, Stop and Repeat work as documented.
- [ ] Left/right swipes navigate without speaking the tile underneath.
- [ ] BOOT opens/closes settings; saved preferences survive power cycling.
- [ ] Sleep works from content and Settings; first wake contact never speaks or navigates.
- [ ] Playback and held touch delay standby; normal behavior resumes afterward.
- [ ] USB and kit-battery operation tested; charge behavior and runtime recorded.
- [ ] Case fits without battery pressure, pinched wires or forced display insertion.
- [ ] Printed keeper bridge, strap nubs and cutout rims checked before wearing.

Record firmware version, board revision, printer/material/profile and observations. Do not include personal recordings, device credentials or identifying child information in public logs.
