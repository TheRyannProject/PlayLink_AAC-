# In-app device setup

Home > **Set up or update PlayLink** opens the offline installer. The current target is the Waveshare ESP32-S3-Touch-AMOLED-2.06 with 32 MB flash and 8 MB embedded PSRAM. The 1.83-inch LCD bundle is retained as a legacy maintenance option. Studio reads model choices from `Assets/firmware-catalog.json`, opens with its `defaultBoardId`, and selects the matching firmware folder as soon as a model is chosen. The user confirms the printed board model because USB chip detection cannot establish wiring or display type.

**Update my PlayLink** writes only the application partition, retaining settings and bundled speech. It is enabled only when the installed PlayLink descriptor, bootloader, partition table and speech match the bundled layout. **Set up a device** installs the bootloader, partition table, application and starter speech, and resets the settings region. Setup requires an explicit replacement checkbox. Neither flow transfers an edited Studio profile.

The package includes firmware 0.4.4, a self-contained .NET 10 Windows x64 application, and a frozen Python/esptool helper. End users do not install Python, .NET or ESP-IDF. Extract the entire ZIP and run PlayLink.Studio.exe. The included shortcut helper is optional. This is an unsigned prototype package, not a signed public installer.

## Integrity and recovery

The helper verifies the pinned catalog, selected manifest and every binary hash before opening the device, then checks chip, flash capacity, embedded PSRAM, secure boot and encryption state. It refuses unsupported secure devices. Each installation rechecks the inspected device MAC before proceeding.

## Adding a future device

Each app release is offline and contains the firmware bundles listed in `desktop/PlayLink.Studio/Assets/firmware-catalog.json` when it is packaged. Adding a firmware build to the repository does not update app downloads already in users' hands; publish a new Studio package to distribute it.

For a new board, add its pinned manifest and binaries under a dedicated `Assets/Firmware-<model>` folder, add its board ID, folder, display label, chip, flash size and manifest SHA-256 to the catalog, and update `defaultBoardId` when it becomes the main target. Add the device's flashing layout to the installer if its partition offsets differ. Run `scripts/pin_firmware_catalog.py <board-id>` after updating a listed bundle; this refreshes the catalog hash embedded in Studio and the flasher. Package with `-AdditionalFirmwareFolders @{ '<board-id>' = '<build-output-folder>' }`. The packager checks every catalog entry and includes each one. New hardware still needs model-specific build and physical validation.

Every installation creates a unique backup/log folder under Studio's DeviceBackups directory. A complete 16 MB flash backup must pass the device's full-flash MD5 comparison and be durably saved before any write. Partial files never authorize writing. Backup reads can reconnect twice after transient errors, checking device identity again; repeated failure stops before writing. Cancel works during preparation and backup. Once writing begins, the app disables cancellation and closing the setup window.

Update writes only the application at 0x10000. Setup additionally writes bootloader at 0, partitions at 0x8000, reset settings at 0x9000 and speech at 0x410000. No blanket erase or security override is used. Written regions are compared with device MD5 values, followed by reset and serial startup checks. A verified write with missing startup evidence is reported separately from a ready device. Saved backups and logs remain available after failure; automatic restoration is not implemented.

The backend follows [Espressif's esptool commands](https://docs.espressif.com/projects/esptool/en/release-v4/esp32s3/esptool/advanced-commands.html). The helper is packaged using [PyInstaller's folder distribution](https://www.pyinstaller.org/en/stable/operating-mode.html). Python 3.12, esptool 4.14.0 and PyInstaller 6.17.0 were used for this local build; distribution notices and an editable source archive are included.

## Build

Install the .NET 10 SDK and a Python environment containing esptool 4.14.0, pyserial and PyInstaller 6.17.0. From the repository run:

```powershell
./scripts/Package-Studio.ps1 -FirmwareFolder <verified-release-folder> -DotNet <dotnet-executable> -Python <python-executable>
```

The release folder must contain the four binaries matching Assets/Firmware/manifest.json. The packager generates the fifth settings-reset binary and checks it against the manifest. Firmware binaries remain excluded from Git. Publication checks allow only locally staged binaries whose sizes and SHA-256 match that manifest. Changing firmware requires an intentional manifest and pinned-identity update, firmware validation and a new package.

## Validation status

46 desktop unit tests and 15 installer tests pass. Installer tests cover damaged files, incompatible layout, secure/wrong hardware, cancellation, backup failure and hash mismatch, transient reconnect, both write plans, and startup-unconfirmed reporting. A published WPF smoke test passed all profile/image flows and preserved all 411 pictures. The actual packaged setup window detected the connected supported board and enforced both confirmation gates without writing.

On December 3, 2026, the corrected packaged helper completed a real update on the supported board: full 16 MB backup verified, application 0.4.1 reinstalled at 0x10000, written bytes verified, and serial startup confirmed display/touch initialization and bundled speech ESP_OK. The update path preserved the bootloader, partitions, settings and speech by writing only the application region. Human touch and listening checks remain separate.

Earlier tests safely exposed a USB backup read interruption and a duplicate resident-stub upload before flash writing. The latter was fixed by retaining the existing stub with --no-stub and explicitly requesting compression. A regression test runs the actual esptool handoff against a resident-stub test double and rejects a second stub upload. The failed and successful attempts' verified full backups had identical SHA-256 values, confirming no intervening flash changes before the successful write.

The WPF confirmation flow and packaged helper are tested separately; the actual write was invoked through the same bundled helper used by Studio. New-device setup has simulated-flash coverage, not a second blank physical board test. Device high-contrast appearance, child recognition and independent Windows-machine testing remain manual checks.

## 0.4.2 bundle

Firmware 0.4.2 is staged with its new pinned manifest. A regression test confirms a 0.4.1 descriptor with the unchanged layout remains update-compatible. The 0.4.1 hardware success above does not establish 0.4.2 hardware validation; the user will test that update through Studio.

## 0.4.2 bundle

Firmware 0.4.2 is staged with its new pinned manifest. A regression test confirms a 0.4.1 descriptor with the unchanged layout remains update-compatible. The 0.4.1 hardware success above does not establish 0.4.2 hardware validation; the user will test that update through Studio.

The current 0.4.3 bundle adds watch picture views while retaining bootloader, partition and speech bytes from 0.4.2. Installer regression coverage checks 0.4.2-to-0.4.3 compatibility. See [tile views and validation](STUDIO-CLEAN-VIEWS.md).

The current 0.4.4 bundle removes the Grayscale preset and migrates the retired selection to Original. Bootloader, partition and speech bytes remain unchanged. No physical device was flashed for this preparation.
