# PlayLink picture library

400 generic communication pictures plus 11 preserved illustrated portraits are bundled locally. No cloud image service, licensed emoji font, ARASAAC art or external symbol pack is used.

* 32 existing communication drawings exported unchanged from `desktop/Pictures.ps1` to `desktop/PlayLink.Studio/Assets/Symbols/0.png`–`31.png`.
* All 11 current illustrated portraits preserved as `32.png`–`42.png` in the same folder. Their source and original demo are retained. These are illustrations, not personal photographs.
* 368 new vector drawings across feelings, fruit, food, drinks, clothing, animals, play, places, transport, weather, body, daily care, actions and everyday objects.

The two existing `Pictures.ps1` copies (workspace demo and publication checkout) had matching SHA-256 `6EE20E918E97B5B966C40D26BA53E88A77CBF109FAB44679650423BCCA256724` during preservation. New drawings are editable XAML with reproducible C# recipes in `PlayLink.Rendering/GenericSymbols.cs` and `PlayLink.Rendering/AdditionalSymbols.cs`; PNGs are 256×256 with transparent backgrounds. Each asset catalog records source, author, license, attribution and SHA-256. Original project artwork uses GPL-3.0; do not imply trademark or clinical certification.

Use Photos & Symbols to search by label, filter category, and assign a picture to the selected tile. Existing pictures and portraits have their own categories. Importing a symbol copies its bytes and notices into the master profile; later app/library changes do not silently replace established tile pictures.

Review sheets: [1](symbol-previews/generic-sheet-01.png), [2](symbol-previews/generic-sheet-02.png), [3](symbol-previews/generic-sheet-03.png), [4](symbol-previews/generic-sheet-04.png), [5](symbol-previews/generic-sheet-05.png), [6](symbol-previews/generic-sheet-06.png), [7](symbol-previews/generic-sheet-07.png), [8](symbol-previews/generic-sheet-08.png), [9](symbol-previews/generic-sheet-09.png), [10](symbol-previews/generic-sheet-10.png), [11](symbol-previews/generic-sheet-11.png), [12](symbol-previews/generic-sheet-12.png), [13](symbol-previews/generic-sheet-13.png), [14](symbol-previews/generic-sheet-14.png), [15](symbol-previews/generic-sheet-15.png), [16](symbol-previews/generic-sheet-16.png).

These are draft illustrations, not validated AAC symbols. Some concepts overlap (e.g. calm/relaxed, juice/fruit drink); the count is pictures, not 400 distinct meanings. Review recognition, skin/hair representation and motor placement with the communicator. Current illustration style is intentionally preserved alongside the new set. More representation variants, gestures, hurt-location choices and family-requested vocabulary are future additions.

Regenerate existing images with `powershell -File scripts/export_studio_symbols.ps1`. Regenerate new vectors, PNGs, contact sheets and fictional samples with `dotnet run --project desktop/PlayLink.AssetBuilder -- <repository-root>` on Windows. Generation is developer-only; families use the built app.

Expansion adds 200 pictures in 20 categories, including vegetables, meals, kitchen, home, community, people, learning, sports, outdoors, sea life, comfort, actions, colors, shapes and numbers. The first 168 generated PNGs retain their original hashes. Choose a destination tile directly in Pictures; search/category stay selected after assignment.
