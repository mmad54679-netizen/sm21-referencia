// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 271073-271221

public struct Vector2 : IEquatable<Vector2> // TypeDefIndex: 3939
{
	// Fields
	public float x; // 0x0
	public float y; // 0x4
	private static readonly Vector2 zeroVector; // 0x0
	private static readonly Vector2 oneVector; // 0x8
	private static readonly Vector2 upVector; // 0x10
	private static readonly Vector2 downVector; // 0x18
	private static readonly Vector2 leftVector; // 0x20
	private static readonly Vector2 rightVector; // 0x28
	private static readonly Vector2 positiveInfinityVector; // 0x30
	private static readonly Vector2 negativeInfinityVector; // 0x38
	public const float kEpsilon = 1E-05;
	public const float kEpsilonNormalSqrt = 1E-15;

	// Properties
	public float Item { get; set; }
	public Vector2 normalized { get; }
	public float magnitude { get; }
	public float sqrMagnitude { get; }
	public static Vector2 zero { get; }
	public static Vector2 one { get; }
	public static Vector2 up { get; }
	public static Vector2 down { get; }
	public static Vector2 left { get; }
	public static Vector2 right { get; }
	public static Vector2 negativeInfinity { get; }

	// Methods

	// RVA: 0xF60B24 Offset: 0xF60B24 VA: 0xF60B24
	public float get_Item(int index) { }

	// RVA: 0xF60B2C Offset: 0xF60B2C VA: 0xF60B2C
	public void set_Item(int index, float value) { }

	// RVA: 0xF60B34 Offset: 0xF60B34 VA: 0xF60B34
	public void .ctor(float x, float y) { }

	// RVA: 0xF60B3C Offset: 0xF60B3C VA: 0xF60B3C
	public void Set(float newX, float newY) { }

	// RVA: 0x2AFD580 Offset: 0x2AFD580 VA: 0x2AFD580
	public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { }

	// RVA: 0x2AFD62C Offset: 0x2AFD62C VA: 0x2AFD62C
	public static Vector2 Scale(Vector2 a, Vector2 b) { }

	// RVA: 0xF60B44 Offset: 0xF60B44 VA: 0xF60B44
	public void Normalize() { }

	// RVA: 0xF60B4C Offset: 0xF60B4C VA: 0xF60B4C
	public Vector2 get_normalized() { }

	// RVA: 0xF60B78 Offset: 0xF60B78 VA: 0xF60B78 Slot: 3
	public override string ToString() { }

	// RVA: 0xF60B80 Offset: 0xF60B80 VA: 0xF60B80 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF60BBC Offset: 0xF60BBC VA: 0xF60BBC Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF60BC4 Offset: 0xF60BC4 VA: 0xF60BC4 Slot: 4
	public bool Equals(Vector2 other) { }

	// RVA: 0x2AFDA4C Offset: 0x2AFDA4C VA: 0x2AFDA4C
	public static float Dot(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0xF60BE8 Offset: 0xF60BE8 VA: 0xF60BE8
	public float get_magnitude() { }

	// RVA: 0xF60BF0 Offset: 0xF60BF0 VA: 0xF60BF0
	public float get_sqrMagnitude() { }

	// RVA: 0x2AFDA70 Offset: 0x2AFDA70 VA: 0x2AFDA70
	public static float Distance(Vector2 a, Vector2 b) { }

	// RVA: 0x2AFDB24 Offset: 0x2AFDB24 VA: 0x2AFDB24
	public static float SqrMagnitude(Vector2 a) { }

	// RVA: 0x2AFDB34 Offset: 0x2AFDB34 VA: 0x2AFDB34
	public static Vector2 Min(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0x2AFDBDC Offset: 0x2AFDBDC VA: 0x2AFDBDC
	public static Vector2 op_Addition(Vector2 a, Vector2 b) { }

	// RVA: 0x2AFDBE8 Offset: 0x2AFDBE8 VA: 0x2AFDBE8
	public static Vector2 op_Subtraction(Vector2 a, Vector2 b) { }

	// RVA: 0x2AFDBF4 Offset: 0x2AFDBF4 VA: 0x2AFDBF4
	public static Vector2 op_Multiply(Vector2 a, Vector2 b) { }

	// RVA: 0x2AFDC00 Offset: 0x2AFDC00 VA: 0x2AFDC00
	public static Vector2 op_Division(Vector2 a, Vector2 b) { }

	// RVA: 0x2AFDC0C Offset: 0x2AFDC0C VA: 0x2AFDC0C
	public static Vector2 op_UnaryNegation(Vector2 a) { }

	// RVA: 0x2AFDC18 Offset: 0x2AFDC18 VA: 0x2AFDC18
	public static Vector2 op_Multiply(Vector2 a, float d) { }

	// RVA: 0x2AFDC24 Offset: 0x2AFDC24 VA: 0x2AFDC24
	public static Vector2 op_Multiply(float d, Vector2 a) { }

	// RVA: 0x2AFD794 Offset: 0x2AFD794 VA: 0x2AFD794
	public static Vector2 op_Division(Vector2 a, float d) { }

	// RVA: 0x2AFDC34 Offset: 0x2AFDC34 VA: 0x2AFDC34
	public static bool op_Equality(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0x2AFDC5C Offset: 0x2AFDC5C VA: 0x2AFDC5C
	public static bool op_Inequality(Vector2 lhs, Vector2 rhs) { }

	// RVA: 0x2AFDCFC Offset: 0x2AFDCFC VA: 0x2AFDCFC
	public static Vector2 op_Implicit(Vector3 v) { }

	// RVA: 0x2AFDD00 Offset: 0x2AFDD00 VA: 0x2AFDD00
	public static Vector3 op_Implicit(Vector2 v) { }

	// RVA: 0x2AFD7A0 Offset: 0x2AFD7A0 VA: 0x2AFD7A0
	public static Vector2 get_zero() { }

	// RVA: 0x2AFDD08 Offset: 0x2AFDD08 VA: 0x2AFDD08
	public static Vector2 get_one() { }

	// RVA: 0x2AFDD70 Offset: 0x2AFDD70 VA: 0x2AFDD70
	public static Vector2 get_up() { }

	// RVA: 0x2AFDDD8 Offset: 0x2AFDDD8 VA: 0x2AFDDD8
	public static Vector2 get_down() { }

	// RVA: 0x2AFDE40 Offset: 0x2AFDE40 VA: 0x2AFDE40
	public static Vector2 get_left() { }

	// RVA: 0x2AFDEA8 Offset: 0x2AFDEA8 VA: 0x2AFDEA8
	public static Vector2 get_right() { }

	// RVA: 0x2AFDF10 Offset: 0x2AFDF10 VA: 0x2AFDF10
	public static Vector2 get_negativeInfinity() { }

	// RVA: 0x2AFDF78 Offset: 0x2AFDF78 VA: 0x2AFDF78
	private static void .cctor() { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAED98 Offset: 0xDAED98 VA: 0xDAED98
[DefaultMemberAttribute] // RVA: 0xDAED98 Offset: 0xDAED98 VA: 0xDAED98
