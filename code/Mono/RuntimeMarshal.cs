// namespace: Mono
// kind: class
// source: dump.cs lines 297-320

internal static class RuntimeMarshal // TypeDefIndex: 10
{
	// Methods

	// RVA: 0x20FC2B8 Offset: 0x20FC2B8 VA: 0x20FC2B8
	internal static string PtrToUtf8String(IntPtr ptr) { }

	// RVA: 0x20FC388 Offset: 0x20FC388 VA: 0x20FC388
	internal static SafeStringMarshal MarshalString(string str) { }

	// RVA: 0x20FC420 Offset: 0x20FC420 VA: 0x20FC420
	private static int DecodeBlobSize(IntPtr in_ptr, out IntPtr out_ptr) { }

	// RVA: 0x20FC4A4 Offset: 0x20FC4A4 VA: 0x20FC4A4
	internal static byte[] DecodeBlobArray(IntPtr ptr) { }

	// RVA: 0x20FC560 Offset: 0x20FC560 VA: 0x20FC560
	internal static int AsciHexDigitValue(int c) { }

	// RVA: 0x20FC58C Offset: 0x20FC58C VA: 0x20FC58C
	internal static void FreeAssemblyName(ref MonoAssemblyName name, bool freeStruct) { }
}

// Namespace: Mono
