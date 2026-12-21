// namespace: Mono.Globalization.Unicode
// kind: class
// source: dump.cs lines 1204-1267

internal class SortKeyBuffer // TypeDefIndex: 43
{
	// Fields
	private byte[] l1b; // 0x10
	private byte[] l2b; // 0x18
	private byte[] l3b; // 0x20
	private byte[] l4sb; // 0x28
	private byte[] l4tb; // 0x30
	private byte[] l4kb; // 0x38
	private byte[] l4wb; // 0x40
	private byte[] l5b; // 0x48
	private string source; // 0x50
	private int l1; // 0x58
	private int l2; // 0x5C
	private int l3; // 0x60
	private int l4s; // 0x64
	private int l4t; // 0x68
	private int l4k; // 0x6C
	private int l4w; // 0x70
	private int l5; // 0x74
	private int lcid; // 0x78
	private CompareOptions options; // 0x7C
	private bool processLevel2; // 0x80
	private bool frenchSort; // 0x81
	private bool frenchSorted; // 0x82

	// Methods

	// RVA: 0x20F11E4 Offset: 0x20F11E4 VA: 0x20F11E4
	public void .ctor(int lcid) { }

	// RVA: 0x20F6094 Offset: 0x20F6094 VA: 0x20F6094
	public void Reset() { }

	// RVA: 0x20F11EC Offset: 0x20F11EC VA: 0x20F11EC
	internal void Initialize(CompareOptions options, int lcid, string s, bool frenchSort) { }

	// RVA: 0x20F1CB8 Offset: 0x20F1CB8 VA: 0x20F1CB8
	internal void AppendCJKExtension(byte lv1msb, byte lv1lsb) { }

	// RVA: 0x20F1E10 Offset: 0x20F1E10 VA: 0x20F1E10
	internal void AppendKana(byte category, byte lv1, byte lv2, byte lv3, bool isSmallKana, byte markType, bool isKatakana, bool isHalfWidth) { }

	// RVA: 0x20F1B68 Offset: 0x20F1B68 VA: 0x20F1B68
	internal void AppendNormal(byte category, byte lv1, byte lv2, byte lv3) { }

	// RVA: 0x20F617C Offset: 0x20F617C VA: 0x20F617C
	private void AppendLevel5(byte category, byte lv1) { }

	// RVA: 0x20F60A4 Offset: 0x20F60A4 VA: 0x20F60A4
	private void AppendBufferPrimitive(byte value, ref byte[] buf, ref int bidx) { }

	// RVA: 0x20F1740 Offset: 0x20F1740 VA: 0x20F1740
	public SortKey GetResultAndReset() { }

	// RVA: 0x20F6700 Offset: 0x20F6700 VA: 0x20F6700
	private int GetOptimizedLength(byte[] data, int len, byte defaultValue) { }

	// RVA: 0x20F6220 Offset: 0x20F6220 VA: 0x20F6220
	public SortKey GetResult() { }
}

// Namespace: Mono.Security
[DefaultMemberAttribute] // RVA: 0xD8D0B4 Offset: 0xD8D0B4 VA: 0xD8D0B4
