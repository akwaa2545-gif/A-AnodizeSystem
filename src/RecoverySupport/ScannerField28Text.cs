// The eleven-word text buffer reserves one byte for the terminating NUL.
internal static class ScannerField28Text
{
    internal static bool IsValid(string value)
    {
        if (value == null || value.Length > 21) return false;
        for (int index = 0; index < value.Length; index++)
            if (value[index] < 32 || value[index] > 126) return false;
        return true;
    }
}
