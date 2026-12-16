# Historical installer and maintenance source

These files were recovered from local development history. They predate the
43-field scanner allowance and the later field-28-to-E230 change.

- `Installer/`: standard installer and extraction/path-validation tests.
- `Portable/`: library-free installer, managed PLC driver, launchers and tests.
- `BundleTest/`: original-driver bundle launchers, registration-free COM
  manifest, probes and tests.
- `Maintenance/`: earlier startup/settings/icon patches and package scripts.

The standard installer source SHA-256 is
`9F4CD615EAD9820422ABD545C67731986E92016A5A1337EDDFD0BD419696F156`.
The library-free installer source SHA-256 is
`3FAC2B471E431E2F1421FD5D1C4DD800F581BD850D03C37526C0B12EDC6C7F3D`.

These tools are not included in the application project's compilation. Historical
scripts still reference the former `G:` workspace and verified staged inputs.
Use the root `Build-Field28Installer.ps1` for the current field-28 installer build;
it invokes these preserved helpers and the current `BuildTools` scanner patch.
Vendor DLLs must be supplied locally. Existing hash guards deliberately refuse
mismatched patch inputs.
