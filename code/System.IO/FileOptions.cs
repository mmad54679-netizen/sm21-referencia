// namespace: System.IO
// kind: enum
// source: dump.cs lines 68452-68468

public enum FileOptions // TypeDefIndex: 664
{
	// Fields
	public int value__; // 0x0
	public const FileOptions None = 0;
	public const FileOptions Encrypted = 16384;
	public const FileOptions DeleteOnClose = 67108864;
	public const FileOptions SequentialScan = 134217728;
	public const FileOptions RandomAccess = 268435456;
	public const FileOptions Asynchronous = 1073741824;
	public const FileOptions WriteThrough = -2147483648;
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD90038 Offset: 0xD90038 VA: 0xD90038
[FlagsAttribute] // RVA: 0xD90038 Offset: 0xD90038 VA: 0xD90038
[Serializable]
