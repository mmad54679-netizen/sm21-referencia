// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 313763-313836

public struct BitArray8 : IBitArray // TypeDefIndex: 5136
{
	// Fields
	[SerializeField] // RVA: 0xDF53B8 Offset: 0xDF53B8 VA: 0xDF53B8
	private byte data; // 0x0

	// Properties
	public uint capacity { get; }
	public bool allFalse { get; }
	public bool allTrue { get; }
	public string humanizedData { get; }
	public bool Item { get; set; }

	// Methods

	// RVA: 0xF42710 Offset: 0xF42710 VA: 0xF42710 Slot: 4
	public uint get_capacity() { }

	// RVA: 0xF42718 Offset: 0xF42718 VA: 0xF42718 Slot: 5
	public bool get_allFalse() { }

	// RVA: 0xF42728 Offset: 0xF42728 VA: 0xF42728 Slot: 6
	public bool get_allTrue() { }

	// RVA: 0xF42738 Offset: 0xF42738 VA: 0xF42738 Slot: 9
	public string get_humanizedData() { }

	// RVA: 0xF42740 Offset: 0xF42740 VA: 0xF42740 Slot: 7
	public bool get_Item(uint index) { }

	// RVA: 0xF42758 Offset: 0xF42758 VA: 0xF42758 Slot: 8
	public void set_Item(uint index, bool value) { }

	// RVA: 0xF4277C Offset: 0xF4277C VA: 0xF4277C
	public void .ctor(byte initValue) { }

	// RVA: 0xF42784 Offset: 0xF42784 VA: 0xF42784
	public void .ctor(IEnumerable<uint> bitIndexTrue) { }

	// RVA: 0x1BE5808 Offset: 0x1BE5808 VA: 0x1BE5808
	public static BitArray8 op_OnesComplement(BitArray8 a) { }

	// RVA: 0x1BE5814 Offset: 0x1BE5814 VA: 0x1BE5814
	public static BitArray8 op_BitwiseOr(BitArray8 a, BitArray8 b) { }

	// RVA: 0x1BE5820 Offset: 0x1BE5820 VA: 0x1BE5820
	public static BitArray8 op_BitwiseAnd(BitArray8 a, BitArray8 b) { }

	// RVA: 0xF4278C Offset: 0xF4278C VA: 0xF4278C Slot: 10
	public IBitArray BitAnd(IBitArray other) { }

	// RVA: 0xF42794 Offset: 0xF42794 VA: 0xF42794 Slot: 11
	public IBitArray BitOr(IBitArray other) { }

	// RVA: 0xF4279C Offset: 0xF4279C VA: 0xF4279C Slot: 12
	public IBitArray BitNot() { }

	// RVA: 0x1BE59D4 Offset: 0x1BE59D4 VA: 0x1BE59D4
	public static bool op_Equality(BitArray8 a, BitArray8 b) { }

	// RVA: 0x1BE59E4 Offset: 0x1BE59E4 VA: 0x1BE59E4
	public static bool op_Inequality(BitArray8 a, BitArray8 b) { }

	// RVA: 0xF427A4 Offset: 0xF427A4 VA: 0xF427A4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF427AC Offset: 0xF427AC VA: 0xF427AC Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[DefaultMemberAttribute] // RVA: 0xDF451C Offset: 0xDF451C VA: 0xDF451C
[DebuggerDisplayAttribute] // RVA: 0xDF451C Offset: 0xDF451C VA: 0xDF451C
[Serializable]
