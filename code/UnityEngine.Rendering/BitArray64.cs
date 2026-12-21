// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 313989-314062

public struct BitArray64 : IBitArray // TypeDefIndex: 5139
{
	// Fields
	[SerializeField] // RVA: 0xDF53E8 Offset: 0xDF53E8 VA: 0xDF53E8
	private ulong data; // 0x0

	// Properties
	public uint capacity { get; }
	public bool allFalse { get; }
	public bool allTrue { get; }
	public string humanizedData { get; }
	public bool Item { get; set; }

	// Methods

	// RVA: 0xF4264C Offset: 0xF4264C VA: 0xF4264C Slot: 4
	public uint get_capacity() { }

	// RVA: 0xF42654 Offset: 0xF42654 VA: 0xF42654 Slot: 5
	public bool get_allFalse() { }

	// RVA: 0xF42664 Offset: 0xF42664 VA: 0xF42664 Slot: 6
	public bool get_allTrue() { }

	// RVA: 0xF42674 Offset: 0xF42674 VA: 0xF42674 Slot: 9
	public string get_humanizedData() { }

	// RVA: 0xF4267C Offset: 0xF4267C VA: 0xF4267C Slot: 7
	public bool get_Item(uint index) { }

	// RVA: 0xF42694 Offset: 0xF42694 VA: 0xF42694 Slot: 8
	public void set_Item(uint index, bool value) { }

	// RVA: 0xF426B8 Offset: 0xF426B8 VA: 0xF426B8
	public void .ctor(ulong initValue) { }

	// RVA: 0xF426C0 Offset: 0xF426C0 VA: 0xF426C0
	public void .ctor(IEnumerable<uint> bitIndexTrue) { }

	// RVA: 0x1BE5338 Offset: 0x1BE5338 VA: 0x1BE5338
	public static BitArray64 op_OnesComplement(BitArray64 a) { }

	// RVA: 0x1BE5340 Offset: 0x1BE5340 VA: 0x1BE5340
	public static BitArray64 op_BitwiseOr(BitArray64 a, BitArray64 b) { }

	// RVA: 0x1BE5348 Offset: 0x1BE5348 VA: 0x1BE5348
	public static BitArray64 op_BitwiseAnd(BitArray64 a, BitArray64 b) { }

	// RVA: 0xF426C8 Offset: 0xF426C8 VA: 0xF426C8 Slot: 10
	public IBitArray BitAnd(IBitArray other) { }

	// RVA: 0xF426D0 Offset: 0xF426D0 VA: 0xF426D0 Slot: 11
	public IBitArray BitOr(IBitArray other) { }

	// RVA: 0xF426D8 Offset: 0xF426D8 VA: 0xF426D8 Slot: 12
	public IBitArray BitNot() { }

	// RVA: 0x1BE54F8 Offset: 0x1BE54F8 VA: 0x1BE54F8
	public static bool op_Equality(BitArray64 a, BitArray64 b) { }

	// RVA: 0x1BE5504 Offset: 0x1BE5504 VA: 0x1BE5504
	public static bool op_Inequality(BitArray64 a, BitArray64 b) { }

	// RVA: 0xF426E0 Offset: 0xF426E0 VA: 0xF426E0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF426E8 Offset: 0xF426E8 VA: 0xF426E8 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[DefaultMemberAttribute] // RVA: 0xDF463C Offset: 0xDF463C VA: 0xDF463C
[DebuggerDisplayAttribute] // RVA: 0xDF463C Offset: 0xDF463C VA: 0xDF463C
[Serializable]
