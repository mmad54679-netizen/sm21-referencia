// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280689-280729

public struct ShaderTagId : IEquatable<ShaderTagId> // TypeDefIndex: 4290
{
	// Fields
	public static readonly ShaderTagId none; // 0x0
	private int m_Id; // 0x0

	// Properties
	internal int id { get; set; }

	// Methods

	// RVA: 0xF550FC Offset: 0xF550FC VA: 0xF550FC
	public void .ctor(string name) { }

	// RVA: 0xF55150 Offset: 0xF55150 VA: 0xF55150
	internal int get_id() { }

	// RVA: 0xF55158 Offset: 0xF55158 VA: 0xF55158
	internal void set_id(int value) { }

	// RVA: 0xF55160 Offset: 0xF55160 VA: 0xF55160 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF55168 Offset: 0xF55168 VA: 0xF55168 Slot: 4
	public bool Equals(ShaderTagId other) { }

	// RVA: 0xF55178 Offset: 0xF55178 VA: 0xF55178 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22FEEA8 Offset: 0x22FEEA8 VA: 0x22FEEA8
	public static bool op_Equality(ShaderTagId tag1, ShaderTagId tag2) { }

	// RVA: 0x22FEEB4 Offset: 0x22FEEB4 VA: 0x22FEEB4
	public static bool op_Inequality(ShaderTagId tag1, ShaderTagId tag2) { }

	// RVA: 0x22FEF28 Offset: 0x22FEF28 VA: 0x22FEF28
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering
[UsedByNativeCodeAttribute] // RVA: 0xDB15B8 Offset: 0xDB15B8 VA: 0xDB15B8
