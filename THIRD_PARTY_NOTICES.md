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

Windows, System.Speech voices, SolidCraft and hardware vendors' software/designs retain their respective terms. Those tools are not bundled. No redistribution grant for Microsoft-generated voice recordings is asserted; WAVs and the private original-board backup are excluded. The publication CAD contains the original PlayLink enclosure only, without its previously hidden manufacturer reference body.
