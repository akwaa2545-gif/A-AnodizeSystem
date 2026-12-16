# Required interop assemblies

Place the original application's `AxInterop.DATABUILDERAXLibLB.dll` and
`Interop.DATABUILDERAXLibLB.dll` here, or set the `KeyenceInteropDirectory` MSBuild
property to their existing installation directory. These DLLs are intentionally
not tracked. The original application also needs the KEYENCE COM runtime when
executed; it is not needed for this repository's source inspection.
