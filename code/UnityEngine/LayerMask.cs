// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 273289-273323

public struct LayerMask // TypeDefIndex: 3987
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDB31C0 Offset: 0xDB31C0 VA: 0xDB31C0
	private int m_Mask; // 0x0

	// Properties
	public int value { get; }

	// Methods

	// RVA: 0x231962C Offset: 0x231962C VA: 0x231962C
	public static int op_Implicit(LayerMask mask) { }

	// RVA: 0x2319630 Offset: 0x2319630 VA: 0x2319630
	public static LayerMask op_Implicit(int intVal) { }

	// RVA: 0xF56610 Offset: 0xF56610 VA: 0xF56610
	public int get_value() { }

	[StaticAccessorAttribute] // RVA: 0xDB9008 Offset: 0xDB9008 VA: 0xDB9008
	[NativeMethodAttribute] // RVA: 0xDB9008 Offset: 0xDB9008 VA: 0xDB9008
	// RVA: 0x2319640 Offset: 0x2319640 VA: 0x2319640
	public static string LayerToName(int layer) { }

	[StaticAccessorAttribute] // RVA: 0xDB906C Offset: 0xDB906C VA: 0xDB906C
	[NativeMethodAttribute] // RVA: 0xDB906C Offset: 0xDB906C VA: 0xDB906C
	// RVA: 0x2319680 Offset: 0x2319680 VA: 0x2319680
	public static int NameToLayer(string layerName) { }

	// RVA: 0x23196C0 Offset: 0x23196C0 VA: 0x23196C0
	public static int GetMask(string[] layerNames) { }
}

// Namespace: UnityEngine
