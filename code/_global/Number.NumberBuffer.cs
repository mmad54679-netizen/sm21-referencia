// namespace: (global)
// kind: struct
// source: dump.cs lines 50243-50267

internal struct Number.NumberBuffer // TypeDefIndex: 279
{
	// Fields
	public static readonly int NumberBufferBytes; // 0x0
	private byte* baseAddress; // 0x0
	public char* digits; // 0x8
	public int precision; // 0x10
	public int scale; // 0x14
	public bool sign; // 0x18

	// Methods

	// RVA: 0xF4A9A8 Offset: 0xF4A9A8 VA: 0xF4A9A8
	public void .ctor(byte* stackBuffer) { }

	// RVA: 0xF4A9BC Offset: 0xF4A9BC VA: 0xF4A9BC
	public byte* PackForNative() { }

	// RVA: 0x1FDEA48 Offset: 0x1FDEA48 VA: 0x1FDEA48
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DFD4 Offset: 0xD8DFD4 VA: 0xD8DFD4
[Serializable]
