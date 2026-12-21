// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 313911-313988

public struct BitArray32 : IBitArray // TypeDefIndex: 5138
{
	// Fields
	[SerializeField] // RVA: 0xDF53D8 Offset: 0xDF53D8 VA: 0xDF53D8
	private uint data; // 0x0

	// Properties
	public uint capacity { get; }
	public bool allFalse { get; }
	public bool allTrue { get; }
	private string humanizedVersion { get; }
	public string humanizedData { get; }
	public bool Item { get; set; }

	// Methods

	// RVA: 0xF42580 Offset: 0xF42580 VA: 0xF42580 Slot: 4
	public uint get_capacity() { }

	// RVA: 0xF42588 Offset: 0xF42588 VA: 0xF42588 Slot: 5
	public bool get_allFalse() { }

	// RVA: 0xF42598 Offset: 0xF42598 VA: 0xF42598 Slot: 6
	public bool get_allTrue() { }

	// RVA: 0xF425A8 Offset: 0xF425A8 VA: 0xF425A8
	private string get_humanizedVersion() { }

	// RVA: 0xF425B0 Offset: 0xF425B0 VA: 0xF425B0 Slot: 9
	public string get_humanizedData() { }

	// RVA: 0xF425B8 Offset: 0xF425B8 VA: 0xF425B8 Slot: 7
	public bool get_Item(uint index) { }

	// RVA: 0xF425D0 Offset: 0xF425D0 VA: 0xF425D0 Slot: 8
	public void set_Item(uint index, bool value) { }

	// RVA: 0xF425F4 Offset: 0xF425F4 VA: 0xF425F4
	public void .ctor(uint initValue) { }

	// RVA: 0xF425FC Offset: 0xF425FC VA: 0xF425FC
	public void .ctor(IEnumerable<uint> bitIndexTrue) { }

	// RVA: 0xF42604 Offset: 0xF42604 VA: 0xF42604 Slot: 10
	public IBitArray BitAnd(IBitArray other) { }

	// RVA: 0xF4260C Offset: 0xF4260C VA: 0xF4260C Slot: 11
	public IBitArray BitOr(IBitArray other) { }

	// RVA: 0xF42614 Offset: 0xF42614 VA: 0xF42614 Slot: 12
	public IBitArray BitNot() { }

	// RVA: 0x1BE4F88 Offset: 0x1BE4F88 VA: 0x1BE4F88
	public static BitArray32 op_OnesComplement(BitArray32 a) { }

	// RVA: 0x1BE4F18 Offset: 0x1BE4F18 VA: 0x1BE4F18
	public static BitArray32 op_BitwiseOr(BitArray32 a, BitArray32 b) { }

	// RVA: 0x1BE4E70 Offset: 0x1BE4E70 VA: 0x1BE4E70
	public static BitArray32 op_BitwiseAnd(BitArray32 a, BitArray32 b) { }

	// RVA: 0x1BE4F90 Offset: 0x1BE4F90 VA: 0x1BE4F90
	public static bool op_Equality(BitArray32 a, BitArray32 b) { }

	// RVA: 0x1BE4F9C Offset: 0x1BE4F9C VA: 0x1BE4F9C
	public static bool op_Inequality(BitArray32 a, BitArray32 b) { }

	// RVA: 0xF4261C Offset: 0xF4261C VA: 0xF4261C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF42624 Offset: 0xF42624 VA: 0xF42624 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[DefaultMemberAttribute] // RVA: 0xDF45DC Offset: 0xDF45DC VA: 0xDF45DC
[DebuggerDisplayAttribute] // RVA: 0xDF45DC Offset: 0xDF45DC VA: 0xDF45DC
[Serializable]
