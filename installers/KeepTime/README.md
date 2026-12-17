# A-Anodize Keep Time

For a numerical HMI display using a two-word Float at E230, use **A-Anodize-KeepTime-LibraryFree-Setup.exe** with the existing Host Link connection at `192.168.251.1:8501`. Its default directory is `%LOCALAPPDATA%\A-AnodizeSystem-LibraryFree-KeepTime`. Existing shortcuts still open the previous version. Check the new installation's settings separately.

The Standard installer uses the original KEYENCE driver on port 8500 and has no readback. The older text edition writes E230 through E240 and is incompatible with this mapping.

## Local test

1. Open **A-Anodize-KeepTime-QR-Simulator.exe** away from the installation directory. It uses only a local simulated PLC.
2. Paste the complete QR code or use the sample. Choose **Run scan**.
3. In **View QR**, select **E230-E231**. For field 28 equal to `10` or `10.00`, expect **MATCH | Read 10**.

The scanner accepts 42 or 43 comma-separated fields. It sends the numeric value of field 28 without scaling. Type a decimal point for fractions. An explicit zero is valid. A blank, text such as `xx`, a negative time or an interrupted scan requires a rescan. The existing wrong-count behavior still clears E1 through E200 for a nonempty barcode with an unsupported field count.

The Library-free driver writes both words in one command before releasing M9003. It then reads the two words once. A value of 10 produces E230 = 0 and E231 = 16672. Check both words as one Float. **MATCH** verifies the stored words at readback time only. A physical PLC, its program and the HMI were not tested. Confirm the expected units and mapping before use on the machine.
