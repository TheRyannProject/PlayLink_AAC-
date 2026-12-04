
## 0.4.1 installation - December 3, 2026

The connected 1.83-inch LCD PlayLink received the app-only 0.4.1 update after a full verified flash backup. esptool verified the written application digest. Serial startup confirms version 0.4.1, display/touch initialization, SD mount ESP_OK, bundled speech ESP_OK, and standby after 20 seconds. No panic or critical startup error appeared. A generic I2C pull-up warning and SD long-filename warning remain in the log; neither prevented initialization. Default phrases loaded; no display.json setting was loaded. Visual screen checks, audible output, touch/navigation and high-contrast on/off checks are not established by this serial capture.


## December 4, 2026: successful 0.4.6 hardware retry

The full 16 MB device backup completed and was verified before an application-only update from 0.4.3 to 0.4.6. Written firmware hashes and serial startup passed. The actual Studio preparation/send dialog generated Windows speech and transferred a temporary Water tile with its picture and WAV. An independent runtime query confirmed the exact package hash; a hardware restart retained that hash and the four-tile layout.

At the user's request, the original choices/settings were then restored from the verified backup's NVS region only. Readback verified the restored bytes and confirmed that firmware 0.4.6 remained intact. A final runtime query confirmed version 0.4.6, four tiles and no active personalized test board. The original legacy vocabulary is selected again. Visual recognition and audible playback of the temporary tile have not been confirmed by the user. Fresh blank-device setup and complete power-loss testing remain unverified.
