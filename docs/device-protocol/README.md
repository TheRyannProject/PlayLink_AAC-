# Proposed USB profile protocol — not implemented in firmware

These are design proposals, not commands accepted by firmware 0.4.0. Studio never opens the watch or flashes it.

Discovery must verify an explicit PlayLink board ID, protocol version, firmware version, schema range, display capabilities, free storage, active profile ID/revision and audio formats. ESP32-S3 silicon identification alone is insufficient. LCD and AMOLED binaries are not interchangeable.

Each request should carry protocol version, command, transfer UUID, monotonically increasing sequence number, payload length and SHA-256. Acknowledgments echo transfer/sequence, status and recoverable error codes. Transport calls take cancellation and an explicit timeout. Repeated acknowledged chunks must be idempotent; retries cannot activate twice.

1. HELLO / DEVICE_INFO / PROFILE_INFO: verify identity and capabilities.
2. BEGIN_SYNC: specify package target, profile/revision, total bytes and complete hash; reserve inactive storage.
3. WRITE_CHUNK: bounded sequence/offset, chunk hash and acknowledgment; resume only the matching transfer.
4. VERIFY: validate whole package hash, schema, assets, navigation and available audio.
5. COMMIT: power-loss-safe activation using a tested journal or dual-slot state record; report active revision afterward.
6. STATUS / ABORT: inspect/cancel staging without affecting active vocabulary.
7. ROLLBACK: reactivate a retained validated revision.
8. FACTORY_RESET: separate explicitly confirmed data-wipe operation, with firmware verification before reporting success.

Desktop preparation should show the proposed change before transfer and request physical picture/speech checks afterward. Compiler optimizes per-board images and, after voice licensing review, generates compatible speech. Existing LCD playback accepts mono 16-bit PCM WAV at 16 kHz; codec output expands to stereo. That does not prove AMOLED support or establish a portable device package ABI.

Current simulation validates a master archive, stages/validates in memory, commits only after checks, preserves active data on injected failure and swaps previous/active on rollback. It is not USB transport, power-loss testing, flash/storage emulation or a firmware compatibility result. Timeouts, acknowledgments and transfer IDs exist in interfaces; wire encoding and chunk retry state machines are future work.
