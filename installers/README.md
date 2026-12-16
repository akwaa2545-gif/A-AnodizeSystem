# Rebuilt field-28 installers

Both packages include field 28 text at E230-E240 and accept 42/43 barcode fields.

| File | Communication |
| --- | --- |
| `A-Anodize-Setup.exe` | Original KEYENCE driver, original PLC `192.168.251.1:8500` |
| `A-Anodize-LibraryFree-Setup.exe` | Managed Host Link driver, original PLC `192.168.251.1:8501` |

Use the Standard installer for the original machine communication setup. Each
installer requires a new/empty destination; existing installations and settings
are not overwritten. Select Offline for disconnected use.

Compare the download's SHA-256 against `SHA256SUMS.txt`. These exact packages
passed fresh installation, offline and settings checks. Scanner behavior was
checked with a loopback PLC simulator; live machine operation was not tested.
