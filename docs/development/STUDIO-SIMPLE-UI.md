# Studio simplification — December 6, 2026

## User direction

The user requested a much simpler, cleaner desktop app for families with little PC experience, describing the intended direction as “Apple simple.” This is a confirmed usability requirement. The specific navigation and visual treatment below are this implementation's choices, pending family feedback.

## Implemented

- Four top-level destinations: Home, Edit board, Try it, Send to watch. The sidebar is removed.
- Settings contains saved boards, voice, accessibility, watch setup/update, watch import, backups and help. Pictures open from the selected tile.
- One-screen board creation replaces the six-step wizard. Name is the main input; language, preview model and a blank starting board remain optional.
- The editor concentrates on the picture, its label and spoken words. Save and Listen are explicit. Layout and folder-management controls are collapsed under Board options.
- Send to watch prepares speech and pictures as part of one explicit send action. Preparation errors or cancellation prevent transfer. The replacement notice remains visible; firmware setup is a separate action.
- Light surfaces, rounded buttons, quieter colors and visible keyboard focus. Existing high-contrast modes remain available.
- The package explicitly copies and hash-verifies NuGet's Windows System.Speech runtime. An incremental publish had left the platform-neutral stub; the first smoke test caught it. The corrected package generates real Windows-voice WAVs successfully.

## Validation and location

Published app: `dist/PlayLink-Studio-Simple/PlayLink.Studio.exe`.

All 56 existing desktop tests passed. The full WPF smoke check passed using isolated fictional data, including save/reopen, backups, import/export, picture search, 411 library entries, 1/4/6 layouts, accessibility preferences, generated speech and watch-package generation. Screenshots were reviewed at normal size and 960 by 700. Smaller windows use vertical scrolling. Physical USB transfer through the revised combined send action, keyboard traversal and additional display scaling still require manual review.

Test output in the outer workspace: `.local/studio-simple-redesign-final/screens/result.txt`. The bundled PDF still shows the earlier interface; `START-HERE.txt` describes the simplified flow.

## Watch update remains pending

The AMOLED tile-fit firmware is bundled, but has not been installed. The attempted updater click was not executed because automatic approval review reported an account usage limit. The watch's pre-update query identified the 2.06-inch AMOLED on COM5, four tiles, and active board hash `6120333b470266930610e9e8aa0d76769ab500432c80fbcd6c692e9326d8e5f8`. No firmware write occurred in this chat. The new desktop design does not establish physical-watch validation.
