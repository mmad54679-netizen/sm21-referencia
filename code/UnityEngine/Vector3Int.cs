// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 271298-271367

public struct Vector3Int : IEquatable<Vector3Int> // TypeDefIndex: 3941
{
	// Fields
	private int m_X; // 0x0
	private int m_Y; // 0x4
	private int m_Z; // 0x8
	private static readonly Vector3Int s_Zero; // 0x0
	private static readonly Vector3Int s_One; // 0xC
	private static readonly Vector3Int s_Up; // 0x18
	private static readonly Vector3Int s_Down; // 0x24
	private static readonly Vector3Int s_Left; // 0x30
	private static readonly Vector3Int s_Right; // 0x3C

	// Properties
	public int x { get; }
	public int y { get; }
	public int z { get; }
	public int Item { get; }
	public int sqrMagnitude { get; }

	// Methods

	// RVA: 0xF60CFC Offset: 0xF60CFC VA: 0xF60CFC
	public int get_x() { }

	// RVA: 0xF60D04 Offset: 0xF60D04 VA: 0xF60D04
	public int get_y() { }

	// RVA: 0xF60D0C Offset: 0xF60D0C VA: 0xF60D0C
	public int get_z() { }

	// RVA: 0xF60D14 Offset: 0xF60D14 VA: 0xF60D14
	public void .ctor(int x, int y, int z) { }

	// RVA: 0xF60D20 Offset: 0xF60D20 VA: 0xF60D20
	public int get_Item(int index) { }

	// RVA: 0xF60D28 Offset: 0xF60D28 VA: 0xF60D28
	public int get_sqrMagnitude() { }

	// RVA: 0x2B006A8 Offset: 0x2B006A8 VA: 0x2B006A8
	public static Vector3Int op_Addition(Vector3Int a, Vector3Int b) { }

	// RVA: 0x2B006C4 Offset: 0x2B006C4 VA: 0x2B006C4
	public static Vector3Int op_Subtraction(Vector3Int a, Vector3Int b) { }

	// RVA: 0x2B006E0 Offset: 0x2B006E0 VA: 0x2B006E0
	public static bool op_Equality(Vector3Int lhs, Vector3Int rhs) { }

	// RVA: 0xF60D40 Offset: 0xF60D40 VA: 0xF60D40 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF60D48 Offset: 0xF60D48 VA: 0xF60D48 Slot: 4
	public bool Equals(Vector3Int other) { }

	// RVA: 0xF60D54 Offset: 0xF60D54 VA: 0xF60D54 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF60D5C Offset: 0xF60D5C VA: 0xF60D5C Slot: 3
	public override string ToString() { }

	// RVA: 0x2B00A24 Offset: 0x2B00A24 VA: 0x2B00A24
	private static void .cctor() { }
}

// Namespace: UnityEngine
[DefaultMemberAttribute] // RVA: 0xDAEE30 Offset: 0xDAEE30 VA: 0xDAEE30
[NativeClassAttribute] // RVA: 0xDAEE30 Offset: 0xDAEE30 VA: 0xDAEE30
[NativeHeaderAttribute] // RVA: 0xDAEE30 Offset: 0xDAEE30 VA: 0xDAEE30
[RequiredByNativeCodeAttribute] // RVA: 0xDAEE30 Offset: 0xDAEE30 VA: 0xDAEE30
