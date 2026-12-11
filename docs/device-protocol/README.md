# Runtime USB board transfer (firmware 0.4.6)

The existing PLCFG layout protocol remains supported. Board transfer uses ASCII lines of at most 1199 bytes:

- `PLX <16-hex nonce> HELLO`: board ID, protocol 1, capacity, received offset, active profile and SHA-256.
- `PLX <nonce> BEGIN <length> <sha256>`: erase/reserve the inactive slot.
- `PLX <nonce> DATA <offset> <hex bytes>`: 1-512 bytes, sequential offsets; matching duplicate chunks acknowledge without writing again.
- `PLX <nonce> COMMIT`: verify SHA-256 and package, stop audio under the display lock, atomically save the NVS active-slot record, switch board, return Home.
- `PLX <nonce> ABORT`: discard staging state without touching the active slot.

JSON replies echo the nonce and include exact board ID, protocol, ok, capacity, received offset and active hash. No bootloader, firmware erase or partition-table write is performed by board transfer. The worker checks HELLO before mutation, uses bounded timeouts and retries data only; after an uncertain COMMIT it queries the active hash. Re-sending an already-active hash skips upload. A subsequent PLCFG LAYOUT sets the app-selected tile count independently and reports if it was not confirmed. Watch vision and volume preferences are preserved.

## Package and storage

PLBOARD1 packages have a 64-byte little-endian header: magic[8], total length, JSON length, file count, layout, view (reserved), profile revision and 32 ASCII profile-ID bytes. The version-2 firmware catalog follows, padded to four-byte alignment. Each file table entry is name[32] with NUL terminator, length uint32 and offset uint32. Payloads follow sequentially, four-byte aligned. Up to 256 files: canonical 44-byte-header PCM mono 16-bit 16 kHz WAV (15 seconds maximum) or 64x64 straight BGRA pictures. The receiver validates offsets, lengths, duplicates, catalog and referenced assets before activation. The full transfer hash covers metadata, table, padding and every payload.

On the supported 16 MB device, dynamically registered internal-flash data slots occupy 0x810000..0xc00000 and 0xc00000..0xff0000 (0x3f0000 bytes each). Registration rejects overlap with existing partitions. The existing partition table and bundled speech partition are unchanged. Only the inactive slot is erased or written; an NVS blob identifies the validated active slot, length and SHA-256. At startup it is verified and loaded ahead of the legacy SD/default catalog. Corrupt active storage falls back to the legacy catalog. There is no user rollback or secure-wipe tool yet. Old slot contents persist until overwritten by another transfer.

## Validation limits

Host tests exercise the real parser and storage implementation using flash/NVS/hash doubles, including incomplete upload, repeated chunk, bad hash, failed flash writes, failed NVS commit and persisted reload. Real Windows-generated WAVs and a Studio board are parsed by the firmware C code. These are not physical USB, power-loss, battery or hardware-audio tests. Physical acceptance is pending.

## Read-only board import (0.4.8)

PLX EXPORT creates a RAM snapshot of the active personalized package or current starter/SD catalog, watch pictures and available recordings. The response supplies size and SHA-256. PLX READ offset returns up to 512 bytes as hex, with the exact offset; PLX CLOSE releases the snapshot. No flash or NVS writes occur. Snapshot storage expires after 30 seconds without reads; mutating PLX commands are rejected while it is open. The host checks bounds, per-chunk offset and length, the full digest, then the catalog/assets before saving a new profile. Cancellation releases the snapshot. The supported board identities are waveshare-esp32-s3-touch-lcd-1.83 and waveshare-esp32-s3-touch-amoled-2.06. Original full-resolution photos are not stored in the watch package.

New catalog entries may include spoken text for later editing. Firmware treats it as optional metadata; old packages still work. Imported recordings are retained through resend until their phrase is edited. Identical images/recordings are deduplicated in the outgoing package.
