# PlayLink Studio — Master Development Prompt

## 1. Project identity

**Application:** PlayLink Studio

**Organization:** The Ryann Project Of Florida Inc.

**Organization type:** 501(c)(3) nonprofit based in Titusville, Florida.

**Tagline:** Built to Empower.

**Project philosophy:** Different needs. Different devices. Shared possibilities.

**GitHub repository:**
https://github.com/TheRyannProject/PlayLink_AAC-

The trailing hyphen in the repository URL is intentional.

**Existing firmware license:** GPL-3.0.

PlayLink is an open-source wearable augmentative and alternative communication (AAC) prototype designed to provide nonspeaking children with a portable, picture-based communication option.

Our long-term goal is to create an accessible ecosystem of communication devices that can be personalized without technical knowledge and ultimately provided to families free of charge through a sustainable nonprofit model.

PlayLink is currently a prototype in development. It is not a finished product, clinically validated communication system or replacement for a professional AAC evaluation.

---

## 2. Primary development objective

Build a standalone Windows desktop application called **PlayLink Studio**.

This application will eventually serve as the central management and customization platform for the entire PlayLink hardware ecosystem.

The application must be designed for parents, caregivers, speech-language pathologists, educators and other individuals who may have little or no technical experience.

A user should eventually be able to:

1. Download and install PlayLink Studio.
2. Connect a compatible PlayLink device using USB-C.
3. Install the appropriate PlayLink firmware if necessary.
4. Create a personalized communication profile.
5. Add photographs of family members and friends.
6. Customize communication categories and spoken phrases.
7. Preview exactly how the communication interface will appear.
8. Preview how phrases will sound.
9. Synchronize the personalized profile to the device.
10. Disconnect the device and use it independently without internet access.
11. Reconnect the device later to make changes.
12. Back up or transfer the communication profile to another supported device.

The family should never need to interact with source code, Arduino IDE, ESP-IDF, Python scripts, command-line utilities or manual firmware configuration during normal use.

The current assignment is to build the desktop application foundation first. Physical-device synchronization and firmware installation will be implemented in later development phases.

---

## 3. Existing project functionality

Before making changes, inspect the existing repository thoroughly.

The project currently includes:

- A working wearable touchscreen communication prototype.
- Existing ESP-IDF firmware.
- Firmware version 0.4.0 targeting the Waveshare ESP32-S3-Touch-LCD-1.83.
- A separate working Windows desktop communication demonstration.
- Personalized illustrated family portraits.
- Editable names and spoken phrases.
- Offline Windows text-to-speech functionality.
- Existing communication navigation and visual assets.
- Back, Home and More navigation functionality.

The existing Windows demonstration is not the same application as PlayLink Studio.

Preserve the demonstration as a standalone working project. Reuse suitable assets, navigation concepts and functionality where practical, but do not destroy or replace the existing implementation.

Do not perform unrelated firmware refactoring.

Document the existing repository structure, dependencies, reusable components and known limitations before proceeding.

---

## 4. Supported hardware architecture

### Current supported hardware

Waveshare ESP32-S3-Touch-LCD-1.83

- ESP32-S3 processor.
- 1.83-inch LCD.
- 240 × 284 display resolution.
- 16 MB flash.
- 8 MB PSRAM.
- Existing PlayLink firmware target.

### Future hardware candidate

Waveshare ESP32-S3-Touch-AMOLED-2.06

- ESP32-S3 processor.
- 2.06-inch AMOLED display.
- 410 × 502 display resolution.
- QSPI display interface.
- Different display and touch hardware.

The 2.06-inch device has not yet been qualified for PlayLink.

Do not assume that the existing 1.83-inch firmware binary is compatible with the AMOLED device.

The shared communication logic, navigation and phrase system should be portable, but the hardware-specific display, touch, audio, power, storage and USB implementations require verification.

Design PlayLink Studio so additional hardware targets can be introduced without rewriting the entire application.

Future devices could include:

- Additional wearable communication watches.
- Pocket-sized communication devices.
- Larger ESP32-based communication tablets.
- Mounted communication devices.
- Custom PlayLink circuit boards.

Do not implement these additional devices now. Establish an extensible architecture that can support them later.

---

## 5. Recommended technology stack

Use the following technology stack unless repository inspection identifies a significant technical conflict:

- C#.
- .NET 10 LTS.
- WPF for the Windows graphical interface.
- MVVM application architecture.
- JSON for structured profile data.
- ZIP-based portable profile archives.
- Local Windows text-to-speech.
- WPF-compatible image processing.
- xUnit for automated testing.
- System.IO.Ports or an appropriate USB transport abstraction for future device communication.
- Existing ESP-IDF firmware architecture.

The proposed desktop application license is GPL-3.0, consistent with the existing firmware project. Flag any licensing conflicts before adding dependencies.

Avoid unnecessary external dependencies.

The application should eventually support a standalone Windows installer, but do not prioritize installer packaging during the initial development phase.

---

## 6. Application design philosophy

PlayLink Studio should look and feel like a polished consumer application rather than an engineering configuration utility.

Design principles:

- Clean, modern interface.
- Simple navigation.
- Large, clearly labeled controls.
- Minimal technical terminology.
- High-contrast, readable text.
- Consistent iconography.
- Helpful explanations.
- Accessible keyboard navigation.
- Clear error messages.
- Confirmation before destructive actions.
- Support for Windows display scaling.
- Responsive layouts for different desktop screen sizes.

Use the existing Ryann Project and PlayLink branding where available.

Do not invent an official logo or replace existing branding without approval.

The application should prioritize simplicity over exposing every possible configuration option.

Advanced engineering and diagnostic functions should eventually be separated from normal family-facing settings.

---

## 7. Main application navigation

Create a persistent navigation sidebar containing:

1. Dashboard
2. Profiles
3. Communication Editor
4. Photos & Symbols
5. Phrases & Voice
6. Watch Preview
7. Device & Sync
8. Backup & Restore
9. Settings
10. Help & Safety

Use a consistent application header containing:

- PlayLink Studio branding.
- Active profile name.
- Selected device model.
- Device connection status.
- Unsaved changes indicator, where appropriate.

The main workspace should update based on the selected navigation section.

### Dashboard

The dashboard should provide a simple overview of the current profile and device.

Include:

- Create a new profile.
- Open an existing profile.
- Continue editing.
- Preview communication layout.
- Connected device status.
- Last successful synchronization, when available.
- Selected hardware model.
- Quick access to backup and restore.
- Getting-started guidance.

Clearly distinguish implemented functionality from planned functionality.

Do not display simulated device connections as real connected hardware.

---

## 8. First-run setup experience

Design a simple setup wizard for new users.

### Step 1 — Welcome

Introduce PlayLink Studio and explain its purpose.

Display the following:

"PlayLink helps you personalize a picture-based communication device for someone you care about."

Explain that PlayLink is currently a prototype.

### Step 2 — Create a profile

Allow the user to enter:

- Profile display name.
- Preferred language.
- Optional profile picture.

Do not require a legal name, date of birth, diagnosis, medical history or account registration.

### Step 3 — Select device

Offer:

- PlayLink 1.83-inch LCD.
- PlayLink 2.06-inch AMOLED — experimental, hardware support pending.
- Configure without a device.

Allow users to change the selected hardware target later without losing their profile.

### Step 4 — Choose a starting layout

Initially provide a basic starter template containing:

- People.
- I need.
- Let's play.
- Talk.

Also allow users to start with an empty editable profile, while preventing invalid or unusable profiles from being synchronized.

### Step 5 — Personalize

Guide users toward adding familiar photographs, names and communication phrases.

### Step 6 — Preview

Show the resulting communication layout.

Device synchronization should remain clearly marked as unavailable until the real hardware integration is implemented and tested.

---

## 9. Profile management

Support multiple independent communication profiles.

Users must be able to:

- Create a profile.
- Rename a profile.
- Duplicate a profile.
- Edit a profile.
- Delete a profile with confirmation.
- Export a profile.
- Import a profile.
- Restore a backup.
- Change the target hardware preview.
- View profile revision information.

Profiles must be independent of the physical watch.

A family should be able to move from one supported PlayLink device to another without recreating their communication vocabulary, images or phrases.

Store profiles locally under an appropriate Windows application-data directory.

Do not default to cloud-synchronized folders.

Implement reliable saving and recovery behavior so an interrupted application session does not corrupt the user's profile.

---

## 10. Communication Editor

This is the primary feature of PlayLink Studio.

Build a visual editor that allows users to configure the entire communication hierarchy.

The default home screen contains four large picture tiles:

- People.
- I need.
- Let's play.
- Talk.

Each tile can represent either:

- A folder containing additional communication choices.
- A phrase that plays spoken audio.

### Example communication hierarchy

Home
- People
  - Family
    - Mom
      - Love
      - Help
      - Come here
      - Play with me
    - Dad
      - Love
      - Help
      - Come here
      - Play with me
  - Friends
- I need
  - Water
  - Food
  - Bathroom
  - Help
- Let's play
  - Play with me
  - Outside
  - Toys
  - More
- Talk
  - Yes
  - No
  - Stop
  - Hello

This is an example starter configuration, not a mandatory vocabulary structure.

Families and therapists must be able to personalize it.

### Editor workspace

Use a three-panel workspace:

**Left panel — Communication hierarchy**

Display folders, pages and communication tiles in an expandable tree.

Allow users to navigate directly to any folder.

**Center panel — Watch preview**

Display the selected communication screen as it would appear on the selected device.

Support selecting tiles directly from the preview.

**Right panel — Tile properties**

Display the settings for the currently selected tile.

Allow editing:

- Tile label.
- Tile type.
- Photograph or symbol.
- Background color.
- Text color, subject to readability.
- Spoken phrase.
- Target folder.
- Tile position.
- Associated audio asset.
- Accessibility warnings.

### Tile operations

Support:

- Add tile.
- Edit tile.
- Duplicate tile.
- Delete tile.
- Move tile.
- Reorder tile.
- Create folder.
- Rename folder.
- Add additional pages.
- Change image.
- Change spoken phrase.

Maintain a maximum of four communication choices visible at one time.

Additional vocabulary should be accessible through folders or pagination.

Preserve existing tile positions whenever possible.

Do not automatically rearrange a child's established communication layout when new vocabulary is added. Consistent placement may be important for learning and motor planning.

Prevent broken navigation, missing folder references and navigation loops.

---

## 11. Photos & Symbols

Build a dedicated local image-management system.

Users should be able to:

- Import photographs from their computer.
- Import PNG and JPEG images.
- Select existing profile images.
- Crop photographs.
- Zoom and reposition images.
- Preview image placement inside a communication tile.
- Replace an image without rebuilding the tile.
- Assign the same image to multiple tiles.
- Remove unused images.
- View original and device-optimized image versions.

Preserve the original usable image in the master profile.

Generate separate optimized images for each hardware target.

Do not permanently reduce the master photograph to the resolution of the smallest supported device.

Strip unnecessary image metadata from device copies.

Do not upload photographs to external services.

### Symbol library

Support a starter library of original or appropriately licensed communication symbols.

Potential starter concepts:

- Yes.
- No.
- Help.
- Stop.
- Drink.
- Food.
- Bathroom.
- Love.
- Play.
- Come here.
- Hurts.
- Home.

Do not assume that third-party symbol libraries are available for unrestricted redistribution.

ARASAAC has noncommercial licensing considerations that may conflict with future institutional funding or paid kits.

Maintain source, author, license and attribution metadata for every bundled asset.

Use fictional sample photographs or appropriately licensed placeholders for development and automated testing.

Never commit children's personal photographs to the public repository.

---

## 12. Phrases & Voice

The first version of PlayLink Studio should use installed offline Windows text-to-speech voices.

Do not implement cloud-based voice generation.

Do not implement microphone recording during this development phase.

Users should be able to:

- View all spoken phrases in the profile.
- Edit phrase text.
- Select an available offline Windows voice.
- Preview a phrase.
- Adjust speaking rate where supported.
- Adjust pitch where supported.
- Adjust preview volume.
- Identify missing or invalid audio assets.
- Regenerate speech when a phrase changes.

Do not expose controls that the selected voice engine does not actually support.

The text displayed on a communication tile should be independent of the spoken phrase.

Example:

Tile label: Water

Spoken phrase: "Can I please have some water?"

### Future device audio generation

The proposed architecture is for Windows to generate compatible speech audio files during device package preparation.

The watch will then play those audio files independently.

Evaluate mono, 16-bit PCM WAV at 16 kHz as an initial candidate format, but inspect the existing firmware audio implementation before establishing the final format.

Maintain an abstraction around speech generation so alternative offline engines can be added later.

Future functionality may include:

- Family-recorded voices.
- Personalized recordings.
- Alternative offline TTS engines.
- Appropriately licensed voice models.
- Per-phrase voice selection.

Do not implement those features now.

Verify applicable voice licensing before distributing generated audio or third-party voice assets.

Do not assume that the ability to generate audio using Windows establishes unrestricted redistribution rights.

---

## 13. Watch Preview

The watch preview is a critical part of the application.

Support two initial preview targets:

### 1.83-inch LCD

Native resolution: 240 × 284.

### 2.06-inch AMOLED

Native resolution: 410 × 502.

The AMOLED preview is an experimental design target until verified against physical hardware.

Users must be able to switch between these previews without modifying the underlying profile.

Provide:

- Native-resolution rendering.
- Enlarged preview mode.
- Interactive communication navigation.
- Back navigation.
- Home navigation.
- More-page navigation.
- Folder selection.
- Phrase playback through Windows TTS.
- Tile selection for editing.
- Text clipping warnings.
- Missing image warnings.
- Contrast warnings where practical.

Provide two interaction modes:

**Edit Mode**

Selecting a tile opens its properties.

**Communication Mode**

Selecting a tile behaves like the communication device, including opening folders and speaking phrases.

The preview should eventually use the same layout dimensions, font assets, image processing and rendering rules as the firmware.

Do not claim pixel-faithful rendering until the desktop preview has been compared against actual firmware screenshots.

The preview should not imply that monitor dimensions accurately reproduce the physical size of the watch.

---

## 14. Portable PlayLink profile format

Create a documented, versioned profile format using the file extension:

.playlink

Use a ZIP-based archive containing JSON and associated assets.

Proposed archive structure:

    MyProfile.playlink
    ├── manifest.json
    ├── profile.json
    ├── README.txt
    ├── assets/
    │   ├── images/
    │   └── audio/
    └── licenses/
        └── asset-notices.json

The profile format must be independent of the hardware platform.

### Required data

- Schema version.
- Profile ID.
- Profile revision.
- Profile display name.
- Preferred language.
- Home folder ID.
- Folder definitions.
- Tile definitions.
- Stable tile IDs.
- Stable asset IDs.
- Tile ordering.
- Page definitions.
- Image references.
- Spoken phrase text.
- Voice preferences.
- Optional audio references.
- Asset source and licensing metadata.
- SHA-256 asset hashes.
- Application version.
- Minimum compatible firmware version, when established.

Create a formal JSON schema and supporting documentation.

Use stable IDs so renaming a tile does not break its references.

### Validation

Reject:

- Missing references.
- Duplicate IDs.
- Unsupported schema versions.
- Malformed JSON.
- Invalid navigation.
- Unsafe ZIP archive paths.
- Oversized or maliciously structured archives.
- Unsupported asset types.
- Invalid image references.
- Excessive resource consumption.
- Profiles that cannot provide valid navigation.

Ensure export and import operations preserve the complete communication structure.

Do not include unnecessary personal or medical information in the profile format.

---

## 15. Master profiles versus device packages

Maintain a clear separation between the editable master profile and the compiled device package.

### Master profile

Contains:

- Original usable photographs.
- Editable phrases.
- Complete communication hierarchy.
- Voice preferences.
- Asset metadata.
- Hardware-independent configuration.

### Device package

Will eventually contain:

- Board-specific optimized images.
- Compatible speech audio files.
- Navigation data.
- Board-specific layout configuration.
- Profile revision.
- Compatibility information.
- Integrity checksums.

Create an extensible device package compiler interface.

Do not require the master profile to contain separate manually maintained copies of its communication structure for each hardware target.

The same profile must eventually be deployable to multiple supported PlayLink devices.

---

## 16. Device & Sync architecture

USB-C synchronization is the selected initial communication method.

Wi-Fi and Bluetooth synchronization are outside the scope of the first release.

During this development phase, create the user interface and underlying transport abstractions, but do not implement or claim successful physical-device synchronization until the firmware protocol has been developed and tested.

### Future device discovery

The application should eventually identify:

- Device model.
- Hardware board ID.
- Firmware version.
- Protocol version.
- Supported profile schema versions.
- Available storage.
- Active profile ID.
- Active profile revision.
- Supported audio formats.
- Display capabilities.

Do not identify a board solely because its processor is an ESP32-S3.

### Proposed synchronization process

1. Detect the connected device.
2. Establish a verified PlayLink handshake.
3. Read device capabilities.
4. Validate the selected profile.
5. Generate the appropriate device package.
6. Compare the package against the active device profile.
7. Show the user what will change.
8. Transfer the package into inactive staging storage.
9. Verify package integrity.
10. Activate the verified package.
11. Confirm the active profile revision.
12. Prompt the user to test picture selection and speech output.

### Proposed transport commands

- HELLO
- DEVICE_INFO
- PROFILE_INFO
- BEGIN_SYNC
- WRITE_CHUNK
- VERIFY
- COMMIT
- STATUS
- ABORT
- ROLLBACK
- FACTORY_RESET

These commands are architectural proposals, not an existing firmware protocol.

Design the transport abstraction around versioning, acknowledgments, timeouts, transfer identifiers, checksums and recoverable failures.

### Rollback

The watch should eventually retain:

- One active validated profile.
- One previous validated profile or inactive staging slot.

An interrupted synchronization must not destroy the existing working communication profile.

The firmware will require a power-loss-safe commit mechanism and validated recovery behavior.

Do not assume that a filesystem rename alone guarantees atomic recovery.

Create a simulated device implementation for desktop development and automated tests.

Clearly label all simulated devices and synchronization operations as simulations.

---

## 17. Future firmware installation manager

PlayLink Studio should eventually include a guided firmware installation and update utility.

A family should be able to connect a supported factory device and install PlayLink without development tools.

The future installer must:

- Identify the correct hardware target.
- Select the correct firmware package.
- Validate firmware integrity.
- Warn before erasing existing data.
- Preserve or back up profiles where supported.
- Guide the user through recovery or bootloader mode when necessary.
- Verify installation success.
- Provide understandable recovery instructions.

Firmware installation must remain separate from ordinary profile synchronization.

Changing a photograph or spoken phrase should not require reflashing the firmware.

Do not implement real firmware flashing during this assignment.

Do not flash the connected physical watch.

Do not assume compatibility between the LCD and AMOLED firmware binaries.

---

## 18. Backup & Restore

Implement local backup and restore functionality.

Users should be able to:

- Export a complete profile.
- Import a profile from another computer.
- Create a manual backup.
- Restore an earlier profile revision.
- Duplicate a profile before major changes.
- View backup creation dates.
- Locate the folder containing local profiles.
- Delete unwanted backups with confirmation.

Clearly explain that exported profiles may contain personal photographs and speech assets.

Do not upload backups automatically.

Encrypted profile exports may be evaluated in a future phase.

Do not claim secure encryption or forensic-grade deletion unless actually implemented and verified.

---

## 19. Privacy requirements

PlayLink Studio must be local-first.

Default requirements:

- No account registration.
- No required internet connection for normal operation.
- No cloud profile storage.
- No analytics.
- No telemetry.
- No microphone recording.
- No automatic image uploads.
- No collection of communication history.
- No automatic sharing of personal information.
- No network-dependent speech generation.
- No personal information in technical diagnostic logs.

Provide a Privacy & Safety page explaining:

- Where profiles are stored.
- Where images are stored.
- Where generated audio is stored.
- How exports work.
- Whether microphone recording is available.
- How to delete local profiles.
- How to prepare a device for reassignment.

Clearly distinguish deleting a profile from the computer and wiping personalized data from a physical device.

Do not claim that a physical device has been wiped until the appropriate firmware functionality has been implemented and verified.

---

## 20. Safety and prototype status

Display a clear prototype notice within the application.

Suggested wording:

"PlayLink is an experimental communication prototype currently under development. It is not a replacement for professional AAC evaluation or an established communication system. Prototype devices should only be used within their approved testing conditions."

Do not make unsupported claims regarding:

- Battery runtime.
- Charging safety.
- Waterproofing.
- Speaker volume.
- Hardware compatibility.
- Child-wearable safety.
- Clinical effectiveness.
- Product certification.
- Availability.
- Release dates.

The 2.06-inch AMOLED hardware remains unqualified.

Battery runtime, charging behavior, enclosure safety, strap retention, audio output and long-duration reliability require physical testing.

Do not present the desktop application as evidence that a physical device is safe or ready for independent family use.

---

## 21. Proposed application architecture

Organize the application into clearly separated modules.

Suggested structure:

    desktop/
      PlayLink.Studio/
      PlayLink.Core/
      PlayLink.Profiles/
      PlayLink.Rendering/
      PlayLink.Audio/
      PlayLink.Devices/
      PlayLink.Tests/

    docs/
      profile-format/
      desktop-architecture/
      device-protocol/
      safety/
      development/

Responsibilities:

**PlayLink.Studio**

WPF views, view models, navigation and user interactions.

**PlayLink.Core**

Shared communication models, application interfaces and common logic.

**PlayLink.Profiles**

Profile persistence, JSON serialization, schema validation, imports, exports and backups.

**PlayLink.Rendering**

Board-specific preview definitions, layout calculations and image optimization.

**PlayLink.Audio**

Offline speech preview and future device audio generation.

**PlayLink.Devices**

Hardware capability definitions, transport abstractions and simulated device implementations.

**PlayLink.Tests**

Automated unit and integration tests.

This structure is a recommendation. Adapt it to the existing repository where appropriate.

Avoid unnecessary architectural complexity, but maintain separation between UI, profile logic and hardware-specific functionality.

---

## 22. Development sequence

### Milestone 1 — Repository audit and foundation

- Inspect the existing repository.
- Identify reusable components.
- Preserve the existing working firmware and desktop demo.
- Establish the new application project.
- Document the proposed architecture.
- Create the initial application shell.
- Implement navigation.

### Milestone 2 — Profile system

- Define the versioned profile schema.
- Implement profile creation and management.
- Implement local persistence.
- Implement import and export.
- Implement profile validation.
- Create automated tests.

### Milestone 3 — Communication Editor

- Implement the communication hierarchy.
- Implement folders and phrase tiles.
- Implement editing and reordering.
- Implement four-choice pagination.
- Implement tile property editing.
- Preserve established tile positions.

### Milestone 4 — Images and speech

- Implement image import.
- Implement cropping and repositioning.
- Implement image asset management.
- Implement editable spoken phrases.
- Implement offline Windows TTS preview.
- Implement asset metadata.

### Milestone 5 — Interactive device previews

- Implement the 240 × 284 LCD preview.
- Implement the experimental 410 × 502 AMOLED preview.
- Implement Edit Mode.
- Implement Communication Mode.
- Implement Back, Home and More navigation.
- Implement phrase playback.
- Implement clipping and missing-asset warnings.

### Milestone 6 — Backup and privacy

- Implement profile backup and restore.
- Implement local storage management.
- Implement Privacy & Safety settings.
- Implement prototype notices.
- Verify that normal application use requires no internet connection.

### Milestone 7 — Future hardware integration preparation

- Define device capability models.
- Define USB transport interfaces.
- Define package compiler interfaces.
- Create a clearly labeled simulated device.
- Implement simulated synchronization and rollback workflows.
- Document the proposed firmware protocol.

Do not proceed to real hardware integration without explicit authorization.

---

## 23. Automated testing requirements

Create tests covering:

- Profile creation.
- Profile duplication.
- Profile deletion.
- Saving and loading.
- Export and import round trips.
- Stable IDs.
- Missing references.
- Duplicate IDs.
- Folder navigation.
- Invalid navigation loops.
- Tile ordering.
- Four-choice pagination.
- Image references.
- Missing assets.
- Unsupported schema versions.
- Unsafe archive paths.
- Oversized archives.
- Profile revision handling.
- Backup restoration.
- Board-specific preview calculations.
- Simulated device discovery.
- Simulated synchronization failure.
- Simulated rollback.

Test the application with at least three fictional profiles:

1. Basic communication.
2. Personalized family communication.
3. Expanded vocabulary with nested folders and multiple pages.

Do not use actual children's personal information in repository test data.

---

## 24. Initial acceptance criteria

The first desktop development phase is considered complete when:

- The application builds successfully.
- The application launches on Windows.
- A user can create and save a profile.
- A user can reopen the saved profile.
- A user can edit communication categories and phrases.
- A user can create nested folders.
- A user can add and crop local photographs.
- A user can rearrange communication tiles.
- A user can preview spoken phrases offline.
- A user can interact with both watch preview resolutions.
- A user can export and reimport a complete profile.
- A user can create and restore a backup.
- Invalid profiles are detected and explained.
- Existing firmware and desktop demonstrations remain intact.
- No cloud service or account is required.
- Simulated hardware features are clearly identified.
- Automated test results and known limitations are documented.

Physical-device synchronization, actual firmware installation, hardware qualification and public distribution are not acceptance criteria for this phase.

---

## 25. Required deliverables

Produce:

1. Repository audit.
2. Implementation plan.
3. Working PlayLink Studio Windows application.
4. Versioned PlayLink profile specification.
5. JSON schema.
6. Fictional sample profiles.
7. Automated tests.
8. Test results.
9. Build instructions.
10. Application launch instructions.
11. Architecture documentation.
12. Proposed future USB synchronization protocol.
13. Known limitations.
14. Outstanding hardware verification requirements.
15. Updated development roadmap.

Create or update appropriate README documentation so another developer can understand and build the application.

---

## 26. Development working rules

Work incrementally.

Before implementing significant changes:

- Inspect the current source code.
- Identify existing working functionality.
- Explain major architectural decisions.
- Identify compatibility risks.
- Establish an implementation plan.

During development:

- Preserve existing functionality.
- Avoid unrelated refactoring.
- Use meaningful names.
- Keep modules maintainable.
- Add tests alongside functionality.
- Build and test after meaningful changes.
- Do not silently suppress errors.
- Do not substitute simulated functionality for real hardware results.
- Do not commit personal photographs or recordings.
- Do not introduce unnecessary network dependencies.

After each milestone, report:

- What was implemented.
- Which files were created or modified.
- What was successfully tested.
- What remains untested.
- Any blockers.
- Any assumptions.
- Recommended next actions.

If a missing detail does not materially affect development, make a reasonable recommendation and document it.

Ask for clarification only when the decision would materially change the architecture, privacy model, hardware compatibility or project scope.

## Begin development

Start by inspecting the existing PlayLink repository and creating the implementation plan.

Then establish the PlayLink Studio application foundation and begin implementing the profile management system.

Continue through the desktop development milestones incrementally, validating each milestone before advancing.

Do not stop at a conceptual mockup. The objective is a functioning Windows desktop application with real local profile management, communication editing, image customization, speech preview and interactive watch previews.

Do not flash physical hardware or modify the existing working firmware during this phase.