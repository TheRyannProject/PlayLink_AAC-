"""Stage the shared firmware with the pinned 2.06-inch BSP; never modify the LCD build."""
from pathlib import Path
import shutil
root=Path(__file__).resolve().parent
stage=root/'amoled-project'
stage.mkdir(exist_ok=True)
for name in ('main','components','assets'):
    shutil.copytree(root/name,stage/name,dirs_exist_ok=True,copy_function=shutil.copy)
for name in ('CMakeLists.txt','partitions.csv','sdkconfig.defaults'):
    shutil.copy(root/name,stage/name)
p=stage/'main/idf_component.yml'
p.write_text(p.read_text().replace('esp32_s3_touch_lcd_1_83: "==2.0.0"','esp32_s3_touch_amoled_2_06: "==2.0.1"'))
p=stage/'main/CMakeLists.txt'
s=p.read_text().replace('waveshare__esp32_s3_touch_lcd_1_83','waveshare__esp32_s3_touch_amoled_2_06')
s=s.replace('spiffs_create_partition_image(speech "../assets/demo_audio" FLASH_IN_PROJECT)','target_compile_definitions(${COMPONENT_LIB} PUBLIC PL_AMOLED=1)\nspiffs_create_partition_image(speech "../assets/demo_audio" FLASH_IN_PROJECT)')
p.write_text(s)
p=stage/'sdkconfig.defaults'
p.write_text(p.read_text().replace('CONFIG_ESPTOOLPY_FLASHSIZE_16MB=y','CONFIG_ESPTOOLPY_FLASHSIZE_32MB=y'))
if (root/'amoled.dependencies.lock').exists():
    shutil.copy(root/'amoled.dependencies.lock',stage/'dependencies.lock')
print(stage)
