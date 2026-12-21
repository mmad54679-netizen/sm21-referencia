// namespace: (global)
// kind: struct
// source: dump.cs lines 310281-310318

public struct CoreUnsafeUtils.FixedBufferStringQueue // TypeDefIndex: 5046
{
	// Fields
	private byte* m_ReadCursor; // 0x0
	private byte* m_WriteCursor; // 0x8
	private readonly byte* m_BufferEnd; // 0x10
	private readonly byte* m_BufferStart; // 0x18
	private readonly int m_BufferLength; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDF56EC Offset: 0xDF56EC VA: 0xDF56EC
	private int <Count>k__BackingField; // 0x24

	// Properties
	public int Count { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF72A0 Offset: 0xDF72A0 VA: 0xDF72A0
	// RVA: 0xF427D4 Offset: 0xF427D4 VA: 0xF427D4
	public int get_Count() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF72B0 Offset: 0xDF72B0 VA: 0xDF72B0
	// RVA: 0xF427DC Offset: 0xF427DC VA: 0xF427DC
	private void set_Count(int value) { }

	// RVA: 0xF427E4 Offset: 0xF427E4 VA: 0xF427E4
	public void .ctor(byte* ptr, int length) { }

	// RVA: 0xF42808 Offset: 0xF42808 VA: 0xF42808
	public bool TryPush(string v) { }

	// RVA: 0xF42810 Offset: 0xF42810 VA: 0xF42810
	public bool TryPop(out string v) { }

	// RVA: 0xF42818 Offset: 0xF42818 VA: 0xF42818
	public void Clear() { }
}

// Namespace: 
