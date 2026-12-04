# Third-party notices

Original PlayLink work uses the repository's GPL v3 license. Dependencies keep their own terms. `firmware/dependencies.lock` identifies exact resolved component versions and hashes. Copies of top-level dependency license notices are in `licenses/third-party/`; downloaded sources contain any additional file-specific notices.

| Dependency | Version | Top-level license |
|---|---|---|
| ESP-IDF | 5.5.5 | Apache-2.0; bundled third-party components have their own notices |
| Waveshare esp32_s3_touch_lcd_1_83 BSP | 2.0.0 | Apache-2.0 |
| LVGL | 9.2.2 | MIT |
| esp_codec_dev | 1.5.10 | Apache-2.0 |
| esp_io_expander | 1.2.1 | Apache-2.0 |
| esp_lcd_panel_io_additions | 1.0.1~1 | Apache-2.0 |
| esp_lcd_touch | 1.2.1 | Apache-2.0 |
| esp_lcd_touch_cst816s | 1.1.2 | Apache-2.0 |
| esp_lvgl_port | 2.9.2 | Apache-2.0 |
| cmake_utilities | 0.5.3 | Apache-2.0 |
| cJSON (from pinned ESP-IDF) | SDK-pinned source | MIT |

Dependencies are fetched by ESP-IDF's component manager, not copied into Git. The release packager includes these notices and a source snapshot of this project; ESP-IDF's exact tag and dependency lock identify external sources. Review dependency changes and preserve their notices before publishing new binaries.

Windows, System.Speech voices, SolidCraft and hardware vendors' software/designs retain their respective terms. Windows voice engines and SolidCraft are not bundled. WAVs and private original-board backups are excluded from the source repository. The locally staged firmware speech partition contains generated prototype speech; no redistribution grant for those Microsoft-generated recordings is asserted. The publication CAD contains the original PlayLink enclosure only, without its previously hidden manufacturer reference body.

The local portable Studio package includes the .NET/WPF runtime, Python 3.12, esptool 4.14.0 (GPL-2.0-or-later), pyserial, intelhex and their runtime dependencies. PyInstaller 6.17.0 builds the helper; its bootloader exception permits distribution with the application. The package's Licenses folder contains collected dependency notices and versions, and PlayLink-Source.zip contains editable project and bundled esptool sources. Preserve those files with the app. Firmware build dependencies remain identified by the lockfile and notices above.

Studio uses the .NET/WPF runtime and System.Speech 10.0.0 (MIT). System.Speech is included in the local published application; Windows voice engines are not bundled. Developer tests use xUnit 2.9.3 and xunit.runner.visualstudio 3.0.2 (Apache-2.0), and Microsoft.NET.Test.Sdk 17.14.1 (MIT). These licenses are compatible with this GPLv3 project; preserve each package's notices when distributing binaries. Bundled original PlayLink pictures use GPL-3.0 and include per-asset notices; no external emoji or commercial symbol library is included. Build tools and test runners are not application runtime dependencies.
