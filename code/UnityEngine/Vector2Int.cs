// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 271222-271297

public struct Vector2Int : IEquatable<Vector2Int> // TypeDefIndex: 3940
{
	// Fields
	private int m_X; // 0x0
	private int m_Y; // 0x4
	private static readonly Vector2Int s_Zero; // 0x0
	private static readonly Vector2Int s_One; // 0x8
	private static readonly Vector2Int s_Up; // 0x10
	private static readonly Vector2Int s_Down; // 0x18
	private static readonly Vector2Int s_Left; // 0x20
	private static readonly Vector2Int s_Right; // 0x28

	// Properties
	public int x { get; set; }
	public int y { get; set; }
	public int Item { get; }
	public static Vector2Int zero { get; }
	public static Vector2Int one { get; }

	// Methods

	// RVA: 0xF60C04 Offset: 0xF60C04 VA: 0xF60C04
	public int get_x() { }

	// RVA: 0xF60C0C Offset: 0xF60C0C VA: 0xF60C0C
	public void set_x(int value) { }

	// RVA: 0xF60C14 Offset: 0xF60C14 VA: 0xF60C14
	public int get_y() { }

	// RVA: 0xF60C1C Offset: 0xF60C1C VA: 0xF60C1C
	public void set_y(int value) { }

	// RVA: 0xF60C24 Offset: 0xF60C24 VA: 0xF60C24
	public void .ctor(int x, int y) { }

	// RVA: 0xF60C2C Offset: 0xF60C2C VA: 0xF60C2C
	public int get_Item(int index) { }

	// RVA: 0x2AFE12C Offset: 0x2AFE12C VA: 0x2AFE12C
	public static Vector2Int Max(Vector2Int lhs, Vector2Int rhs) { }

	// RVA: 0x2AFE1D8 Offset: 0x2AFE1D8 VA: 0x2AFE1D8
	public static Vector2 op_Implicit(Vector2Int v) { }

	// RVA: 0x2AFE1E8 Offset: 0x2AFE1E8 VA: 0x2AFE1E8
	public static bool op_Equality(Vector2Int lhs, Vector2Int rhs) { }

	// RVA: 0x2AFE208 Offset: 0x2AFE208 VA: 0x2AFE208
	public static bool op_Inequality(Vector2Int lhs, Vector2Int rhs) { }

	// RVA: 0xF60C34 Offset: 0xF60C34 VA: 0xF60C34 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF60C3C Offset: 0xF60C3C VA: 0xF60C3C Slot: 4
	public bool Equals(Vector2Int other) { }

	// RVA: 0xF60C44 Offset: 0xF60C44 VA: 0xF60C44 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF60C4C Offset: 0xF60C4C VA: 0xF60C4C Slot: 3
	public override string ToString() { }

	// RVA: 0x2AFE4F8 Offset: 0x2AFE4F8 VA: 0x2AFE4F8
	public static Vector2Int get_zero() { }

	// RVA: 0x2AFE560 Offset: 0x2AFE560 VA: 0x2AFE560
	public static Vector2Int get_one() { }

	// RVA: 0x2AFE5C8 Offset: 0x2AFE5C8 VA: 0x2AFE5C8
	private static void .cctor() { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAEDE4 Offset: 0xDAEDE4 VA: 0xDAEDE4
[DefaultMemberAttribute] // RVA: 0xDAEDE4 Offset: 0xDAEDE4 VA: 0xDAEDE4
