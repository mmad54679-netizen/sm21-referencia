// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 270738-270906

public struct Quaternion : IEquatable<Quaternion> // TypeDefIndex: 3937
{
	// Fields
	public float x; // 0x0
	public float y; // 0x4
	public float z; // 0x8
	public float w; // 0xC
	private static readonly Quaternion identityQuaternion; // 0x0
	public const float kEpsilon = 1E-06;

	// Properties
	public static Quaternion identity { get; }
	public Vector3 eulerAngles { get; }
	public Quaternion normalized { get; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB7E80 Offset: 0xDB7E80 VA: 0xDB7E80
	// RVA: 0x24E1800 Offset: 0x24E1800 VA: 0x24E1800
	public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection) { }

	[FreeFunctionAttribute] // RVA: 0xDB7EC4 Offset: 0xDB7EC4 VA: 0xDB7EC4
	// RVA: 0x24E1908 Offset: 0x24E1908 VA: 0x24E1908
	public static Quaternion Inverse(Quaternion rotation) { }

	[FreeFunctionAttribute] // RVA: 0xDB7EF8 Offset: 0xDB7EF8 VA: 0xDB7EF8
	// RVA: 0x24E19FC Offset: 0x24E19FC VA: 0x24E19FC
	public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { }

	[FreeFunctionAttribute] // RVA: 0xDB7F3C Offset: 0xDB7F3C VA: 0xDB7F3C
	// RVA: 0x24E1B24 Offset: 0x24E1B24 VA: 0x24E1B24
	public static Quaternion SlerpUnclamped(Quaternion a, Quaternion b, float t) { }

	[FreeFunctionAttribute] // RVA: 0xDB7F80 Offset: 0xDB7F80 VA: 0xDB7F80
	// RVA: 0x24E1C4C Offset: 0x24E1C4C VA: 0x24E1C4C
	public static Quaternion Lerp(Quaternion a, Quaternion b, float t) { }

	[FreeFunctionAttribute] // RVA: 0xDB7FC4 Offset: 0xDB7FC4 VA: 0xDB7FC4
	// RVA: 0x24E1D74 Offset: 0x24E1D74 VA: 0x24E1D74
	private static Quaternion Internal_FromEulerRad(Vector3 euler) { }

	[FreeFunctionAttribute] // RVA: 0xDB8008 Offset: 0xDB8008 VA: 0xDB8008
	// RVA: 0x24E1E68 Offset: 0x24E1E68 VA: 0x24E1E68
	private static Vector3 Internal_ToEulerRad(Quaternion rotation) { }

	[FreeFunctionAttribute] // RVA: 0xDB804C Offset: 0xDB804C VA: 0xDB804C
	// RVA: 0x24E1F60 Offset: 0x24E1F60 VA: 0x24E1F60
	private static void Internal_ToAxisAngleRad(Quaternion q, out Vector3 axis, out float angle) { }

	[FreeFunctionAttribute] // RVA: 0xDB8090 Offset: 0xDB8090 VA: 0xDB8090
	// RVA: 0x24E2064 Offset: 0x24E2064 VA: 0x24E2064
	public static Quaternion AngleAxis(float angle, Vector3 axis) { }

	[FreeFunctionAttribute] // RVA: 0xDB80D4 Offset: 0xDB80D4 VA: 0xDB80D4
	// RVA: 0x24E2178 Offset: 0x24E2178 VA: 0x24E2178
	public static Quaternion LookRotation(Vector3 forward, Vector3 upwards) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB8118 Offset: 0xDB8118 VA: 0xDB8118
	// RVA: 0x24E2280 Offset: 0x24E2280 VA: 0x24E2280
	public static Quaternion LookRotation(Vector3 forward) { }

	// RVA: 0xF5BA84 Offset: 0xF5BA84 VA: 0xF5BA84
	public void .ctor(float x, float y, float z, float w) { }

	// RVA: 0xF5BA90 Offset: 0xF5BA90 VA: 0xF5BA90
	public void Set(float newX, float newY, float newZ, float newW) { }

	// RVA: 0x24E2364 Offset: 0x24E2364 VA: 0x24E2364
	public static Quaternion get_identity() { }

	// RVA: 0x24E23D0 Offset: 0x24E23D0 VA: 0x24E23D0
	public static Quaternion op_Multiply(Quaternion lhs, Quaternion rhs) { }

	// RVA: 0x24E2444 Offset: 0x24E2444 VA: 0x24E2444
	public static Vector3 op_Multiply(Quaternion rotation, Vector3 point) { }

	// RVA: 0x24E24E8 Offset: 0x24E24E8 VA: 0x24E24E8
	private static bool IsEqualUsingDot(float dot) { }

	// RVA: 0x24E24FC Offset: 0x24E24FC VA: 0x24E24FC
	public static bool op_Equality(Quaternion lhs, Quaternion rhs) { }

	// RVA: 0x24E25E4 Offset: 0x24E25E4 VA: 0x24E25E4
	public static bool op_Inequality(Quaternion lhs, Quaternion rhs) { }

	// RVA: 0x24E25C4 Offset: 0x24E25C4 VA: 0x24E25C4
	public static float Dot(Quaternion a, Quaternion b) { }

	// RVA: 0xF5BA9C Offset: 0xF5BA9C VA: 0xF5BA9C
	public void SetLookRotation(Vector3 view, Vector3 up) { }

	// RVA: 0x24E2760 Offset: 0x24E2760 VA: 0x24E2760
	public static float Angle(Quaternion a, Quaternion b) { }

	// RVA: 0x24E286C Offset: 0x24E286C VA: 0x24E286C
	private static Vector3 Internal_MakePositive(Vector3 euler) { }

	// RVA: 0xF5BAA4 Offset: 0xF5BAA4 VA: 0xF5BAA4
	public Vector3 get_eulerAngles() { }

	// RVA: 0x24E29DC Offset: 0x24E29DC VA: 0x24E29DC
	public static Quaternion Euler(float x, float y, float z) { }

	// RVA: 0x24E2AD0 Offset: 0x24E2AD0 VA: 0x24E2AD0
	public static Quaternion Euler(Vector3 euler) { }

	// RVA: 0xF5BAAC Offset: 0xF5BAAC VA: 0xF5BAAC
	public void ToAngleAxis(out float angle, out Vector3 axis) { }

	// RVA: 0x24E2C54 Offset: 0x24E2C54 VA: 0x24E2C54
	public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta) { }

	// RVA: 0x24E2DBC Offset: 0x24E2DBC VA: 0x24E2DBC
	public static Quaternion Normalize(Quaternion q) { }

	// RVA: 0xF5BAB4 Offset: 0xF5BAB4 VA: 0xF5BAB4
	public Quaternion get_normalized() { }

	// RVA: 0xF5BABC Offset: 0xF5BABC VA: 0xF5BABC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5BAC4 Offset: 0xF5BAC4 VA: 0xF5BAC4 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF5BACC Offset: 0xF5BACC VA: 0xF5BACC Slot: 4
	public bool Equals(Quaternion other) { }

	// RVA: 0xF5BAD4 Offset: 0xF5BAD4 VA: 0xF5BAD4 Slot: 3
	public override string ToString() { }

	// RVA: 0x24E328C Offset: 0x24E328C VA: 0x24E328C
	private static void .cctor() { }

	// RVA: 0x24E18B0 Offset: 0x24E18B0 VA: 0x24E18B0
	private static void FromToRotation_Injected(ref Vector3 fromDirection, ref Vector3 toDirection, out Quaternion ret) { }

	// RVA: 0x24E19AC Offset: 0x24E19AC VA: 0x24E19AC
	private static void Inverse_Injected(ref Quaternion rotation, out Quaternion ret) { }

	// RVA: 0x24E1ABC Offset: 0x24E1ABC VA: 0x24E1ABC
	private static void Slerp_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret) { }

	// RVA: 0x24E1BE4 Offset: 0x24E1BE4 VA: 0x24E1BE4
	private static void SlerpUnclamped_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret) { }

	// RVA: 0x24E1D0C Offset: 0x24E1D0C VA: 0x24E1D0C
	private static void Lerp_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret) { }

	// RVA: 0x24E1E18 Offset: 0x24E1E18 VA: 0x24E1E18
	private static void Internal_FromEulerRad_Injected(ref Vector3 euler, out Quaternion ret) { }

	// RVA: 0x24E1F10 Offset: 0x24E1F10 VA: 0x24E1F10
	private static void Internal_ToEulerRad_Injected(ref Quaternion rotation, out Vector3 ret) { }

	// RVA: 0x24E200C Offset: 0x24E200C VA: 0x24E200C
	private static void Internal_ToAxisAngleRad_Injected(ref Quaternion q, out Vector3 axis, out float angle) { }

	// RVA: 0x24E2118 Offset: 0x24E2118 VA: 0x24E2118
	private static void AngleAxis_Injected(float angle, ref Vector3 axis, out Quaternion ret) { }

	// RVA: 0x24E2228 Offset: 0x24E2228 VA: 0x24E2228
	private static void LookRotation_Injected(ref Vector3 forward, ref Vector3 upwards, out Quaternion ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAEC74 Offset: 0xDAEC74 VA: 0xDAEC74
[NativeHeaderAttribute] // RVA: 0xDAEC74 Offset: 0xDAEC74 VA: 0xDAEC74
[NativeHeaderAttribute] // RVA: 0xDAEC74 Offset: 0xDAEC74 VA: 0xDAEC74
[NativeHeaderAttribute] // RVA: 0xDAEC74 Offset: 0xDAEC74 VA: 0xDAEC74
