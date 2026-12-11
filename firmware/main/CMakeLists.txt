idf_component_register(SRCS "main.c" "ui.c" "audio.c" "board.c" "settings.c" "usb_config.c" "profile_storage.c" "board_export.c" "pictures.c"
    INCLUDE_DIRS "."
    REQUIRES playlink_core waveshare__esp32_s3_touch_lcd_1_83 lvgl__lvgl
    espressif__esp_codec_dev nvs_flash esp_timer esp_driver_i2c spiffs esp_pm esp_app_format mbedtls esp_partition json)
spiffs_create_partition_image(speech "../assets/demo_audio" FLASH_IN_PROJECT)
