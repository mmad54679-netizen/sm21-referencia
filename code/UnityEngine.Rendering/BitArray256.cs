// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 314139-314215

public struct BitArray256 : IBitArray // TypeDefIndex: 5141
{
	// Fields
	[SerializeField] // RVA: 0xDF5418 Offset: 0xDF5418 VA: 0xDF5418
	private ulong data1; // 0x0
	[SerializeField] // RVA: 0xDF5428 Offset: 0xDF5428 VA: 0xDF5428
	private ulong data2; // 0x8
	[SerializeField] // RVA: 0xDF5438 Offset: 0xDF5438 VA: 0xDF5438
	private ulong data3; // 0x10
	[SerializeField] // RVA: 0xDF5448 Offset: 0xDF5448 VA: 0xDF5448
	private ulong data4; // 0x18

	// Properties
	public uint capacity { get; }
	public bool allFalse { get; }
	public bool allTrue { get; }
	public string humanizedData { get; }
	public bool Item { get; set; }

	// Methods

	// RVA: 0xF4249C Offset: 0xF4249C VA: 0xF4249C Slot: 4
	public uint get_capacity() { }

	// RVA: 0xF424A4 Offset: 0xF424A4 VA: 0xF424A4 Slot: 5
	public bool get_allFalse() { }

	// RVA: 0xF424D4 Offset: 0xF424D4 VA: 0xF424D4 Slot: 6
	public bool get_allTrue() { }

	// RVA: 0xF42510 Offset: 0xF42510 VA: 0xF42510 Slot: 9
	public string get_humanizedData() { }

	// RVA: 0xF42518 Offset: 0xF42518 VA: 0xF42518 Slot: 7
	public bool get_Item(uint index) { }

	// RVA: 0xF42520 Offset: 0xF42520 VA: 0xF42520 Slot: 8
	public void set_Item(uint index, bool value) { }

	// RVA: 0xF42544 Offset: 0xF42544 VA: 0xF42544
	public void .ctor(ulong initValue1, ulong initValue2, ulong initValue3, ulong initValue4) { }

	// RVA: 0xF42550 Offset: 0xF42550 VA: 0xF42550
	public void .ctor(IEnumerable<uint> bitIndexTrue) { }

	// RVA: 0x1BE45E4 Offset: 0x1BE45E4 VA: 0x1BE45E4
	public static BitArray256 op_OnesComplement(BitArray256 a) { }

	// RVA: 0x1BE45F8 Offset: 0x1BE45F8 VA: 0x1BE45F8
	public static BitArray256 op_BitwiseOr(BitArray256 a, BitArray256 b) { }

	// RVA: 0x1BE4610 Offset: 0x1BE4610 VA: 0x1BE4610
	public static BitArray256 op_BitwiseAnd(BitArray256 a, BitArray256 b) { }

	// RVA: 0xF42558 Offset: 0xF42558 VA: 0xF42558 Slot: 10
	public IBitArray BitAnd(IBitArray other) { }

	// RVA: 0xF42560 Offset: 0xF42560 VA: 0xF42560 Slot: 11
	public IBitArray BitOr(IBitArray other) { }

	// RVA: 0xF42568 Offset: 0xF42568 VA: 0xF42568 Slot: 12
	public IBitArray BitNot() { }

	// RVA: 0x1BE4824 Offset: 0x1BE4824 VA: 0x1BE4824
	public static bool op_Equality(BitArray256 a, BitArray256 b) { }

	// RVA: 0x1BE4870 Offset: 0x1BE4870 VA: 0x1BE4870
	public static bool op_Inequality(BitArray256 a, BitArray256 b) { }

	// RVA: 0xF42570 Offset: 0xF42570 VA: 0xF42570 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF42578 Offset: 0xF42578 VA: 0xF42578 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
