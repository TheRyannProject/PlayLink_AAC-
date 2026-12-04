# Firmware 0.4.5 and Studio tile layouts



## December 4, 2026: app-controlled tile layouts

Confirmed user decision: Studio selects the layout for both the app and watch; no layout selector belongs in watch Settings.

Studio offers 1, 4 and 6 tiles per page in Edit board and Try it. Selection saves locally; **Send layout** sends it over USB to firmware 0.4.5 or later. A successful acknowledgement means the watch saved it in NVS and returned Home. The watch keeps the layout after reboot. Volume to 100 and the four vision views remain available.

Canonical four-slot pages and original assets remain unchanged. One/six views flatten occupied slots in page order; four restores existing gaps and positions. This is layout configuration only: edited Studio profiles, photos and speech still do not transfer over USB.

Latest local package: `dist/PlayLink-Studio-Layouts` (self-contained Windows app, firmware 0.4.5, USB helper and seven-page PDF guide). Existing profiles use the same local storage. Close the old app and reopen the desktop shortcut.

Validation: 50 desktop tests, 20 installer/runtime-USB tests, firmware host tests and ESP-IDF build passed; release WPF smoke covers all layouts, large labels, persistence, original profile/image preservation and all 411 library pictures. Firmware 0.4.5 has **not** been flashed or physically tested in this change. Physical USB send, watch touch/swipes, six transformed pictures and reboot persistence remain to test after the user updates through Studio. No Git commit or push was performed for this change.

## USB protocol

The existing USB Serial/JTAG runtime console accepts bounded ASCII lines (95 bytes maximum). `PLCFG <16 hex nonce> GET` reports protocol 1, exact board ID, current tileCount and supported layouts [1,4,6]. `PLCFG <new nonce> LAYOUT <1|4|6>` saves the separate NVS `layout` key, resets navigation to Home and acknowledges only after a successful save and render. Invalid/malformed/oversized commands do not change settings. Layout defaults to 4 when absent or invalid; the existing settings blob is unchanged.

The desktop worker opens with DTR/RTS false, never invokes esptool for configuration, checks identity/capabilities through GET before SET, validates an echoed unique nonce, and uses bounded reads/timeouts. No reply from old firmware means update first. An interrupted SET is reported as unconfirmed; resend safely. Closing the dialog is blocked while its short operation runs. Serial mocks cover all layouts, wrong board, stale replies, save failures, mismatched counts and old firmware timeout.

## Manual acceptance after app update

1. Install 0.4.5 through Studio's update flow, retaining settings and speech.
2. Choose 1 tile and Send layout. Check acknowledgement and a large Home tile. Swipe to remaining choices, enter a folder, and return.
3. Send 6 tiles. Check all six pictures, touch hit areas, paging and each vision mode. Watch Settings must have no layout selector.
4. Restart and confirm 6 persists; send 4 and confirm familiar positions return. Verify volume, brightness, view choice and speech remain intact.
5. Try an unplugged/busy port: no success should be reported. Reconnect and resend.

No physical acceptance above has been claimed or performed during preparation.
