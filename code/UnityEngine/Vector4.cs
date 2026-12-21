// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 271368-271484

public struct Vector4 : IEquatable<Vector4> // TypeDefIndex: 3942
{
	// Fields
	public const float kEpsilon = 1E-05;
	public float x; // 0x0
	public float y; // 0x4
	public float z; // 0x8
	public float w; // 0xC
	private static readonly Vector4 zeroVector; // 0x0
	private static readonly Vector4 oneVector; // 0x10
	private static readonly Vector4 positiveInfinityVector; // 0x20
	private static readonly Vector4 negativeInfinityVector; // 0x30

	// Properties
	public float Item { get; set; }
	public Vector4 normalized { get; }
	public float magnitude { get; }
	public float sqrMagnitude { get; }
	public static Vector4 zero { get; }

	// Methods

	// RVA: 0xF60D64 Offset: 0xF60D64 VA: 0xF60D64
	public float get_Item(int index) { }

	// RVA: 0xF60D6C Offset: 0xF60D6C VA: 0xF60D6C
	public void set_Item(int index, float value) { }

	// RVA: 0xF60D74 Offset: 0xF60D74 VA: 0xF60D74
	public void .ctor(float x, float y, float z, float w) { }

	// RVA: 0xF60D80 Offset: 0xF60D80 VA: 0xF60D80
	public void .ctor(float x, float y) { }

	// RVA: 0x2B00C70 Offset: 0x2B00C70 VA: 0x2B00C70
	public static Vector4 Lerp(Vector4 a, Vector4 b, float t) { }

	// RVA: 0xF60D8C Offset: 0xF60D8C VA: 0xF60D8C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF60D94 Offset: 0xF60D94 VA: 0xF60D94 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF60D9C Offset: 0xF60D9C VA: 0xF60D9C Slot: 4
	public bool Equals(Vector4 other) { }

	// RVA: 0x2B00EAC Offset: 0x2B00EAC VA: 0x2B00EAC
	public static Vector4 Normalize(Vector4 a) { }

	// RVA: 0xF60DD8 Offset: 0xF60DD8 VA: 0xF60DD8
	public Vector4 get_normalized() { }

	// RVA: 0x2B01110 Offset: 0x2B01110 VA: 0x2B01110
	public static float Dot(Vector4 a, Vector4 b) { }

	// RVA: 0x2B00F98 Offset: 0x2B00F98 VA: 0x2B00F98
	public static float Magnitude(Vector4 a) { }

	// RVA: 0xF60DE0 Offset: 0xF60DE0 VA: 0xF60DE0
	public float get_magnitude() { }

	// RVA: 0xF60DE8 Offset: 0xF60DE8 VA: 0xF60DE8
	public float get_sqrMagnitude() { }

	// RVA: 0x2B0129C Offset: 0x2B0129C VA: 0x2B0129C
	public static Vector4 Min(Vector4 lhs, Vector4 rhs) { }

	// RVA: 0x2B01394 Offset: 0x2B01394 VA: 0x2B01394
	public static Vector4 Max(Vector4 lhs, Vector4 rhs) { }

	// RVA: 0x2AF481C Offset: 0x2AF481C VA: 0x2AF481C
	public static Vector4 get_zero() { }

	// RVA: 0x2B0148C Offset: 0x2B0148C VA: 0x2B0148C
	public static Vector4 op_Addition(Vector4 a, Vector4 b) { }

	// RVA: 0x2B014A0 Offset: 0x2B014A0 VA: 0x2B014A0
	public static Vector4 op_Subtraction(Vector4 a, Vector4 b) { }

	// RVA: 0x2B014B4 Offset: 0x2B014B4 VA: 0x2B014B4
	public static Vector4 op_UnaryNegation(Vector4 a) { }

	// RVA: 0x2B014C8 Offset: 0x2B014C8 VA: 0x2B014C8
	public static Vector4 op_Multiply(Vector4 a, float d) { }

	// RVA: 0x2B014DC Offset: 0x2B014DC VA: 0x2B014DC
	public static Vector4 op_Multiply(float d, Vector4 a) { }

	// RVA: 0x2B01074 Offset: 0x2B01074 VA: 0x2B01074
	public static Vector4 op_Division(Vector4 a, float d) { }

	// RVA: 0x2B014F4 Offset: 0x2B014F4 VA: 0x2B014F4
	public static bool op_Equality(Vector4 lhs, Vector4 rhs) { }

	// RVA: 0x2B01534 Offset: 0x2B01534 VA: 0x2B01534
	public static bool op_Inequality(Vector4 lhs, Vector4 rhs) { }

	// RVA: 0x2B0160C Offset: 0x2B0160C VA: 0x2B0160C
	public static Vector4 op_Implicit(Vector3 v) { }

	// RVA: 0x2B01614 Offset: 0x2B01614 VA: 0x2B01614
	public static Vector3 op_Implicit(Vector4 v) { }

	// RVA: 0x2B01618 Offset: 0x2B01618 VA: 0x2B01618
	public static Vector4 op_Implicit(Vector2 v) { }

	// RVA: 0x2B01624 Offset: 0x2B01624 VA: 0x2B01624
	public static Vector2 op_Implicit(Vector4 v) { }

	// RVA: 0xF60DF0 Offset: 0xF60DF0 VA: 0xF60DF0 Slot: 3
	public override string ToString() { }

	// RVA: 0x2B017CC Offset: 0x2B017CC VA: 0x2B017CC
	private static void .cctor() { }
}

// Namespace: UnityEngine
