# Preserved original build input

Supply your preserved original `WindowsApp1.exe`, with SHA-256
`F7B7C4515201A4F398D2E806B06C548532192A9CA1E0F0CD96E881C75CD82AD0`.
It is used only as the input to the verified installer patch chain. The original
backup executable is not tracked in Git. Place it privately in this directory
or pass its path through the build script's `-OriginalExecutable` parameter.
It does not contain the new E230 mapping and should not be confused with the
rebuilt installers in `installers/`.

The required vendor interop DLLs and native runtime must be supplied from an
existing Standard installation or installed KEYENCE runtime, as described in
the root README. The build script never runs this executable.
