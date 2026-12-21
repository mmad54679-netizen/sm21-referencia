// namespace: UnityEngine.Profiling.Memory.Experimental
// kind: class
// source: dump.cs lines 275844-275879

public sealed class MemoryProfiler // TypeDefIndex: 4053
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDB358C Offset: 0xDB358C VA: 0xDB358C
	[DebuggerBrowsableAttribute] // RVA: 0xDB358C Offset: 0xDB358C VA: 0xDB358C
	private static Action<string, bool> m_SnapshotFinished; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDB35C8 Offset: 0xDB35C8 VA: 0xDB35C8
	[DebuggerBrowsableAttribute] // RVA: 0xDB35C8 Offset: 0xDB35C8 VA: 0xDB35C8
	private static Action<string, bool, DebugScreenCapture> m_SaveScreenshotToDisk; // 0x8
	[DebuggerBrowsableAttribute] // RVA: 0xDB3604 Offset: 0xDB3604 VA: 0xDB3604
	[CompilerGeneratedAttribute] // RVA: 0xDB3604 Offset: 0xDB3604 VA: 0xDB3604
	private static Action<MetaData> createMetaData; // 0x10

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA638 Offset: 0xDBA638 VA: 0xDBA638
	// RVA: 0x24E0F34 Offset: 0x24E0F34 VA: 0x24E0F34
	private static byte[] PrepareMetadata() { }

	// RVA: 0x24E10EC Offset: 0x24E10EC VA: 0x24E10EC
	internal static int WriteIntToByteArray(byte[] array, int offset, int value) { }

	// RVA: 0x24E118C Offset: 0x24E118C VA: 0x24E118C
	internal static int WriteStringToByteArray(byte[] array, int offset, string value) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA648 Offset: 0xDBA648 VA: 0xDBA648
	// RVA: 0x24E1234 Offset: 0x24E1234 VA: 0x24E1234
	private static void FinalizeSnapshot(string path, bool result) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA658 Offset: 0xDBA658 VA: 0xDBA658
	// RVA: 0x24E12C0 Offset: 0x24E12C0 VA: 0x24E12C0
	private static void SaveScreenshotToDisk(string path, bool result, IntPtr pixelsPtr, int pixelsCount, TextureFormat format, int width, int height) { }
}

// Namespace: UnityEngine.Events
[Serializable]
