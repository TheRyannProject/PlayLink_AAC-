# PlayLink Studio architecture

Studio 0.1.0 is a separate C#/.NET 10 WPF desktop app. The original PowerShell demo and firmware remain independent.

| Module | Responsibility |
|---|---|
| PlayLink.Core | Stable-ID master models, validation, four-slot pages, edits, navigation |
| PlayLink.Profiles | Bounded ZIP/JSON codec, SHA-256, local storage, revision/recovery/backup |
| PlayLink.Rendering | Device preview dimensions, contrast, bounded image decode/crop, original generic vector recipes |
| PlayLink.Audio | Installed offline System.Speech preview behind ISpeechPreview |
| PlayLink.Devices | Capabilities and transport/compiler contracts; in-memory simulation only |
| PlayLink.Studio | WPF shell, setup wizard, StudioViewModel state and change notifications; view event adapters call model/services |
| PlayLink.Tests | xUnit behavioral and archive safety tests |
| PlayLink.AssetBuilder | Developer-only reproducible image and fictional sample generator |

Local profiles use `%LOCALAPPDATA%\The Ryann Project\PlayLink Studio`, not the repository or OneDrive. Archive writes flush a temporary sibling then replace the destination, retaining `.previous`; recovery warns the user. This is a recovery aid, not a proven power-loss guarantee. Saves acquire an exclusive per-profile lock and reject stale revisions. UI asks before leaving unsaved edits and before deletion or restore.

Master images/vocabulary stay independent of devices. LCD 240×284 and experimental AMOLED 410×502 share four-choice layout calculations, but this is not firmware-faithful rendering. Desktop navigation controls sit outside the device canvas. The package compiler accepts simulated hardware only. No port enumeration or flashing library is present.

Runtime networking, telemetry, communication history and microphone recording are absent. Developer NuGet restore requires network once; normal use does not. Speech preview replaces current speech, uses text rather than user-supplied SSML and retains no audio. Pitch is not exposed. Generated audio redistribution remains unresolved.

See the [audit and plan](../development/STUDIO-AUDIT-AND-PLAN.md), [profile specification](../profile-format/README.md), [proposed protocol](../device-protocol/README.md) and [test/limitation report](../development/STUDIO-TEST-RESULTS.md).
