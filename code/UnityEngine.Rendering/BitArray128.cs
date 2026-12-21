// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 314063-314138

public struct BitArray128 : IBitArray // TypeDefIndex: 5140
{
	// Fields
	[SerializeField] // RVA: 0xDF53F8 Offset: 0xDF53F8 VA: 0xDF53F8
	private ulong data1; // 0x0
	[SerializeField] // RVA: 0xDF5408 Offset: 0xDF5408 VA: 0xDF5408
	private ulong data2; // 0x8

	// Properties
	public uint capacity { get; }
	public bool allFalse { get; }
	public bool allTrue { get; }
	public string humanizedData { get; }
	public bool Item { get; set; }

	// Methods

	// RVA: 0xF422A4 Offset: 0xF422A4 VA: 0xF422A4 Slot: 4
	public uint get_capacity() { }

	// RVA: 0xF422AC Offset: 0xF422AC VA: 0xF422AC Slot: 5
	public bool get_allFalse() { }

	// RVA: 0xF422CC Offset: 0xF422CC VA: 0xF422CC Slot: 6
	public bool get_allTrue() { }

	// RVA: 0xF422F0 Offset: 0xF422F0 VA: 0xF422F0 Slot: 9
	public string get_humanizedData() { }

	// RVA: 0xF422F8 Offset: 0xF422F8 VA: 0xF422F8 Slot: 7
	public bool get_Item(uint index) { }

	// RVA: 0xF42320 Offset: 0xF42320 VA: 0xF42320 Slot: 8
	public void set_Item(uint index, bool value) { }

	// RVA: 0xF42358 Offset: 0xF42358 VA: 0xF42358
	public void .ctor(ulong initValue1, ulong initValue2) { }

	// RVA: 0xF42360 Offset: 0xF42360 VA: 0xF42360
	public void .ctor(IEnumerable<uint> bitIndexTrue) { }

	// RVA: 0x1BE3750 Offset: 0x1BE3750 VA: 0x1BE3750
	public static BitArray128 op_OnesComplement(BitArray128 a) { }

	// RVA: 0x1BE375C Offset: 0x1BE375C VA: 0x1BE375C
	public static BitArray128 op_BitwiseOr(BitArray128 a, BitArray128 b) { }

	// RVA: 0x1BE3768 Offset: 0x1BE3768 VA: 0x1BE3768
	public static BitArray128 op_BitwiseAnd(BitArray128 a, BitArray128 b) { }

	// RVA: 0xF42368 Offset: 0xF42368 VA: 0xF42368 Slot: 10
	public IBitArray BitAnd(IBitArray other) { }

	// RVA: 0xF42370 Offset: 0xF42370 VA: 0xF42370 Slot: 11
	public IBitArray BitOr(IBitArray other) { }

	// RVA: 0xF42378 Offset: 0xF42378 VA: 0xF42378 Slot: 12
	public IBitArray BitNot() { }

	// RVA: 0x1BE3934 Offset: 0x1BE3934 VA: 0x1BE3934
	public static bool op_Equality(BitArray128 a, BitArray128 b) { }

	// RVA: 0x1BE394C Offset: 0x1BE394C VA: 0x1BE394C
	public static bool op_Inequality(BitArray128 a, BitArray128 b) { }

	// RVA: 0xF42380 Offset: 0xF42380 VA: 0xF42380 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF42388 Offset: 0xF42388 VA: 0xF42388 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[DefaultMemberAttribute] // RVA: 0xDF469C Offset: 0xDF469C VA: 0xDF469C
[DebuggerDisplayAttribute] // RVA: 0xDF469C Offset: 0xDF469C VA: 0xDF469C
[Serializable]
