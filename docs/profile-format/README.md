# PlayLink portable profile v1

`.playlink` is a ZIP with UTF-8 `manifest.json`, `profile.json`, `README.txt`, `licenses/asset-notices.json` and only the referenced `assets/images/<id>.png|jpg` or `assets/audio/<id>.wav` entries. It is not encrypted. Original images can contain personal information and EXIF metadata. Do not commit private profiles.

The formal [JSON schema](profile-v1.schema.json) defines the master profile. All properties are required; optional references use explicit null. Runtime validation uses strict System.Text.Json models and semantic checks rather than downloading or executing a schema. Unknown fields, duplicate JSON properties and unsupported schema versions are rejected. Migration is not implemented; a newer schema requires an application upgrade.

The manifest contains `schemaVersion`, `profileId`, `revision`, `applicationVersion` and `createdUtc` (ISO 8601 timestamp). Its ID/revision must match the profile. `asset-notices.json` repeats the profile asset metadata exactly. Minimum firmware version remains null until a real package/protocol is qualified.

IDs are lowercase 32-digit UUID strings without hyphens. IDs of folders, pages, tiles and assets are unique within a profile. A copied/imported profile gets a new profile ID; internal IDs remain stable and local to the new profile. Renaming never changes IDs. Revisions advance only after successful local writes. Restore uses the old content in a new revision and backs up the displaced state.

Each folder contains explicit pages of exactly four nullable tile-ID slots: top-left, top-right, bottom-left, bottom-right. Empty slots persist. Append follows the last occupied slot of the last page; it never compacts earlier slots. Explicit moves swap two slots. Each tile occurs once. Folder references may be shared, but cycles, missing references, unreachable folders and nesting beyond 64 levels are invalid. Empty drafts can be saved, but empty folders or phrases block simulated synchronization.

Images retain original bytes and SHA-256. A tile's square crop uses `size` (0.2–1 of the shorter image dimension); `x` and `y` range from 0 to 1 across the remaining horizontal/vertical travel. Re-encoded preview PNGs omit original metadata. Preview choice is not a property of the communication vocabulary. Audio references are preserved and hash-checked; preview uses current Windows text-to-speech, and editing a phrase clears its stale audio reference.

Limits: 128 MiB compressed and total uncompressed archive, 20 MiB per asset, 2 MiB per JSON, 520 entries, 512 assets, 256 folders, 2,048 tiles and 2,048 total pages. Large entries with compression ratio over 200 are rejected. Absolute, traversal, backslash, colon, empty-component and duplicate/case-colliding paths are rejected. No entry is extracted to a path supplied by the archive. Raster headers are bounded to 24 megapixels before WIC decoding. SHA-256 detects changed content; it does not establish trust or ownership.

Three fictional [sample profiles](../../desktop/samples/) exercise basic, family and expanded vocabulary. They contain no personal photographs or recordings. Source/author/license/attribution travel with every bundled picture copied into a profile.
