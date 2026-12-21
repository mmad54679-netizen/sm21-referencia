// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 269412-269477

public struct Hash128 : IComparable, IComparable<Hash128>, IEquatable<Hash128> // TypeDefIndex: 3916
{
	// Fields
	private uint m_u32_0; // 0x0
	private uint m_u32_1; // 0x4
	private uint m_u32_2; // 0x8
	private uint m_u32_3; // 0xC

	// Properties
	internal ulong u64_0 { get; }
	internal ulong u64_1 { get; }

	// Methods

	// RVA: 0xF56524 Offset: 0xF56524 VA: 0xF56524
	public void .ctor(ulong u64_0, ulong u64_1) { }

	// RVA: 0xF56544 Offset: 0xF56544 VA: 0xF56544
	internal ulong get_u64_0() { }

	// RVA: 0xF5654C Offset: 0xF5654C VA: 0xF5654C
	internal ulong get_u64_1() { }

	// RVA: 0xF56554 Offset: 0xF56554 VA: 0xF56554 Slot: 5
	public int CompareTo(Hash128 rhs) { }

	// RVA: 0xF5655C Offset: 0xF5655C VA: 0xF5655C Slot: 3
	public override string ToString() { }

	[FreeFunctionAttribute] // RVA: 0xDB7934 Offset: 0xDB7934 VA: 0xDB7934
	// RVA: 0x2319068 Offset: 0x2319068 VA: 0x2319068
	public static Hash128 Parse(string hashString) { }

	[FreeFunctionAttribute] // RVA: 0xDB7978 Offset: 0xDB7978 VA: 0xDB7978
	// RVA: 0x231901C Offset: 0x231901C VA: 0x231901C
	internal static string Internal_Hash128ToString(Hash128 hash128) { }

	// RVA: 0xF56568 Offset: 0xF56568 VA: 0xF56568 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF56570 Offset: 0xF56570 VA: 0xF56570 Slot: 6
	public bool Equals(Hash128 obj) { }

	// RVA: 0xF565B4 Offset: 0xF565B4 VA: 0xF565B4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF565BC Offset: 0xF565BC VA: 0xF565BC Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0x2319204 Offset: 0x2319204 VA: 0x2319204
	public static bool op_Equality(Hash128 hash1, Hash128 hash2) { }

	// RVA: 0x2318F78 Offset: 0x2318F78 VA: 0x2318F78
	public static bool op_LessThan(Hash128 x, Hash128 y) { }

	// RVA: 0x2318FAC Offset: 0x2318FAC VA: 0x2318FAC
	public static bool op_GreaterThan(Hash128 x, Hash128 y) { }

	// RVA: 0x23190C0 Offset: 0x23190C0 VA: 0x23190C0
	private static void Parse_Injected(string hashString, out Hash128 ret) { }

	// RVA: 0x2319110 Offset: 0x2319110 VA: 0x2319110
	private static string Internal_Hash128ToString_Injected(ref Hash128 hash128) { }
}

// Namespace: UnityEngine
