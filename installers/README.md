# QR monitor and PLC transfers

For the HMI configured as a two-word Keep Time Float at E230, use the
[Keep Time Library-free installer](KeepTime/A-Anodize-KeepTime-LibraryFree-Setup.exe)
on Host Link port 8501. See the [Keep Time instructions](KeepTime/README.md).
The files in the parent directory use the older eleven-word text mapping.

## Text edition

Start with **A-Anodize-QR-Simulator.exe** to test without a physical PLC. Leave
it outside the installed application folder. Select a simulated PLC response
and press **Run scan**. Press **View QR** to inspect the full payload and
recorded transfers. **Open scanner** accepts input from a keyboard-style scanner.

| Windows file | Purpose |
| --- | --- |
| A-Anodize-LibraryFree-Setup.exe | Host Link installation using 192.168.251.1 on port 8501 with a single E230–E240 readback |
| A-Anodize-Setup.exe | Standard KEYENCE driver on port 8500 with call and error logging only |
| A-Anodize-QR-Simulator.exe | Standalone local simulation with no machine connection |

Install into the new folder and use its launcher. Prior installations and old
shortcuts stay unchanged. The Library-free default folder is
`%LOCALAPPDATA%\A-AnodizeSystem-LibraryFree-QR-View2`. The Standard folder is
`%LOCALAPPDATA%\A-AnodizeSystem-Portable-QR-View2`. Confirm any custom configuration
in the new installation before use. Use the Offline launcher for disconnected
startup. Use the simulator to test the scanner with no PLC.

## Reading the result

The dashboard previews only the QR text. Choose **View QR** for the complete
scan, field mapping and result. The header shows the field count and overall
status. The viewer opens at the first field with **All addresses** selected.
Click a field or choose a **PLC address** to inspect its commands, replies and
readback when available. These controls never send PLC commands.

Library-free shows the sent command (**TX**) and the received reply (**RX**).
**OK** acknowledges the write. **No readback** means the stored value was
not checked. Standard shows the driver calls and their results.

- **MATCH** means both words matched for Keep Time or all eleven matched for Text. It cannot confirm the PLC program used the value.
- **Readback mismatch** means at least one returned word differed. Select the address for the read value.
- **PLC write failed** means the driver reported an error. Inspect the TX and RX lines.
- **Readback failed after writes** means the value could not be verified. Writes are never automatically retried.
- **Scan blocked** means M9006 did not permit the scan. A nonempty incorrect field count still triggers the legacy E1–E200 clear.
- **Scan complete** indicates the scanner finished. Only the configured readback range was checked. Skipped numeric fields produce a warning.

Use **View QR** then **Open logs**. Full QR codes are stored locally in plain
text. Keep them private. Live logs are under `%LOCALAPPDATA%\A-AnodizeSystem\QR-Logs`
and simulator logs use `QR-Simulation`. The date in the file name is local.

The SHA-256 file covers all three executables. Both installers were tested in
fresh destinations. No physical PLC was used.
