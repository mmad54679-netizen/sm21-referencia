// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 313837-313910

public struct BitArray16 : IBitArray // TypeDefIndex: 5137
{
	// Fields
	[SerializeField] // RVA: 0xDF53C8 Offset: 0xDF53C8 VA: 0xDF53C8
	private ushort data; // 0x0

	// Properties
	public uint capacity { get; }
	public bool allFalse { get; }
	public bool allTrue { get; }
	public string humanizedData { get; }
	public bool Item { get; set; }

	// Methods

	// RVA: 0xF423D8 Offset: 0xF423D8 VA: 0xF423D8 Slot: 4
	public uint get_capacity() { }

	// RVA: 0xF423E0 Offset: 0xF423E0 VA: 0xF423E0 Slot: 5
	public bool get_allFalse() { }

	// RVA: 0xF423F0 Offset: 0xF423F0 VA: 0xF423F0 Slot: 6
	public bool get_allTrue() { }

	// RVA: 0xF42400 Offset: 0xF42400 VA: 0xF42400 Slot: 9
	public string get_humanizedData() { }

	// RVA: 0xF42408 Offset: 0xF42408 VA: 0xF42408 Slot: 7
	public bool get_Item(uint index) { }

	// RVA: 0xF42420 Offset: 0xF42420 VA: 0xF42420 Slot: 8
	public void set_Item(uint index, bool value) { }

	// RVA: 0xF42444 Offset: 0xF42444 VA: 0xF42444
	public void .ctor(ushort initValue) { }

	// RVA: 0xF4244C Offset: 0xF4244C VA: 0xF4244C
	public void .ctor(IEnumerable<uint> bitIndexTrue) { }

	// RVA: 0x1BE3D68 Offset: 0x1BE3D68 VA: 0x1BE3D68
	public static BitArray16 op_OnesComplement(BitArray16 a) { }

	// RVA: 0x1BE3D74 Offset: 0x1BE3D74 VA: 0x1BE3D74
	public static BitArray16 op_BitwiseOr(BitArray16 a, BitArray16 b) { }

	// RVA: 0x1BE3D80 Offset: 0x1BE3D80 VA: 0x1BE3D80
	public static BitArray16 op_BitwiseAnd(BitArray16 a, BitArray16 b) { }

	// RVA: 0xF42454 Offset: 0xF42454 VA: 0xF42454 Slot: 10
	public IBitArray BitAnd(IBitArray other) { }

	// RVA: 0xF4245C Offset: 0xF4245C VA: 0xF4245C Slot: 11
	public IBitArray BitOr(IBitArray other) { }

	// RVA: 0xF42464 Offset: 0xF42464 VA: 0xF42464 Slot: 12
	public IBitArray BitNot() { }

	// RVA: 0x1BE3F34 Offset: 0x1BE3F34 VA: 0x1BE3F34
	public static bool op_Equality(BitArray16 a, BitArray16 b) { }

	// RVA: 0x1BE3F44 Offset: 0x1BE3F44 VA: 0x1BE3F44
	public static bool op_Inequality(BitArray16 a, BitArray16 b) { }

	// RVA: 0xF4246C Offset: 0xF4246C VA: 0xF4246C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF42474 Offset: 0xF42474 VA: 0xF42474 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[DefaultMemberAttribute] // RVA: 0xDF457C Offset: 0xDF457C VA: 0xDF457C
[DebuggerDisplayAttribute] // RVA: 0xDF457C Offset: 0xDF457C VA: 0xDF457C
[Serializable]
