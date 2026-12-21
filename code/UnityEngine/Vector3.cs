// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 270530-270737

public struct Vector3 : IEquatable<Vector3> // TypeDefIndex: 3936
{
	// Fields
	public const float kEpsilon = 1E-05;
	public const float kEpsilonNormalSqrt = 1E-15;
	public float x; // 0x0
	public float y; // 0x4
	public float z; // 0x8
	private static readonly Vector3 zeroVector; // 0x0
	private static readonly Vector3 oneVector; // 0xC
	private static readonly Vector3 upVector; // 0x18
	private static readonly Vector3 downVector; // 0x24
	private static readonly Vector3 leftVector; // 0x30
	private static readonly Vector3 rightVector; // 0x3C
	private static readonly Vector3 forwardVector; // 0x48
	private static readonly Vector3 backVector; // 0x54
	private static readonly Vector3 positiveInfinityVector; // 0x60
	private static readonly Vector3 negativeInfinityVector; // 0x6C

	// Properties
	public float Item { get; set; }
	public Vector3 normalized { get; }
	public float magnitude { get; }
	public float sqrMagnitude { get; }
	public static Vector3 zero { get; }
	public static Vector3 one { get; }
	public static Vector3 forward { get; }
	public static Vector3 back { get; }
	public static Vector3 up { get; }
	public static Vector3 down { get; }
	public static Vector3 left { get; }
	public static Vector3 right { get; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB7DA4 Offset: 0xDB7DA4 VA: 0xDB7DA4
	// RVA: 0x2AFE658 Offset: 0x2AFE658 VA: 0x2AFE658
	public static Vector3 Slerp(Vector3 a, Vector3 b, float t) { }

	[FreeFunctionAttribute] // RVA: 0xDB7DE8 Offset: 0xDB7DE8 VA: 0xDB7DE8
	// RVA: 0x2AFE784 Offset: 0x2AFE784 VA: 0x2AFE784
	private static void OrthoNormalize2(ref Vector3 a, ref Vector3 b) { }

	// RVA: 0x2AFE7D4 Offset: 0x2AFE7D4 VA: 0x2AFE7D4
	public static void OrthoNormalize(ref Vector3 normal, ref Vector3 tangent) { }

	[FreeFunctionAttribute] // RVA: 0xDB7E2C Offset: 0xDB7E2C VA: 0xDB7E2C
	// RVA: 0x2AFE868 Offset: 0x2AFE868 VA: 0x2AFE868
	public static Vector3 RotateTowards(Vector3 current, Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta) { }

	// RVA: 0x2AFE9A4 Offset: 0x2AFE9A4 VA: 0x2AFE9A4
	public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { }

	// RVA: 0x2AFEA6C Offset: 0x2AFEA6C VA: 0x2AFEA6C
	public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB7E60 Offset: 0xDB7E60 VA: 0xDB7E60
	// RVA: 0x2AFEBAC Offset: 0x2AFEBAC VA: 0x2AFEBAC
	public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB7E70 Offset: 0xDB7E70 VA: 0xDB7E70
	// RVA: 0x2AFEF38 Offset: 0x2AFEF38 VA: 0x2AFEF38
	public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime) { }

	// RVA: 0x2AFECA4 Offset: 0x2AFECA4 VA: 0x2AFECA4
	public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { }

	// RVA: 0xF60C54 Offset: 0xF60C54 VA: 0xF60C54
	public float get_Item(int index) { }

	// RVA: 0xF60C5C Offset: 0xF60C5C VA: 0xF60C5C
	public void set_Item(int index, float value) { }

	// RVA: 0xF60C64 Offset: 0xF60C64 VA: 0xF60C64
	public void .ctor(float x, float y, float z) { }

	// RVA: 0xF60C70 Offset: 0xF60C70 VA: 0xF60C70
	public void .ctor(float x, float y) { }

	// RVA: 0x2AFF1A0 Offset: 0x2AFF1A0 VA: 0x2AFF1A0
	public static Vector3 Scale(Vector3 a, Vector3 b) { }

	// RVA: 0x2AFF1B0 Offset: 0x2AFF1B0 VA: 0x2AFF1B0
	public static Vector3 Cross(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0xF60C7C Offset: 0xF60C7C VA: 0xF60C7C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF60C84 Offset: 0xF60C84 VA: 0xF60C84 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF60C8C Offset: 0xF60C8C VA: 0xF60C8C Slot: 4
	public bool Equals(Vector3 other) { }

	// RVA: 0x2AFF304 Offset: 0x2AFF304 VA: 0x2AFF304
	public static Vector3 Normalize(Vector3 value) { }

	// RVA: 0xF60CBC Offset: 0xF60CBC VA: 0xF60CBC
	public void Normalize() { }

	// RVA: 0xF60CC4 Offset: 0xF60CC4 VA: 0xF60CC4
	public Vector3 get_normalized() { }

	// RVA: 0x2AFF67C Offset: 0x2AFF67C VA: 0x2AFF67C
	public static float Dot(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x2AFF694 Offset: 0x2AFF694 VA: 0x2AFF694
	public static Vector3 Project(Vector3 vector, Vector3 onNormal) { }

	// RVA: 0x2AFF7CC Offset: 0x2AFF7CC VA: 0x2AFF7CC
	public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal) { }

	// RVA: 0x2AFF904 Offset: 0x2AFF904 VA: 0x2AFF904
	public static float Angle(Vector3 from, Vector3 to) { }

	// RVA: 0x2AFFAA8 Offset: 0x2AFFAA8 VA: 0x2AFFAA8
	public static float SignedAngle(Vector3 from, Vector3 to, Vector3 axis) { }

	// RVA: 0x2AFFBEC Offset: 0x2AFFBEC VA: 0x2AFFBEC
	public static float Distance(Vector3 a, Vector3 b) { }

	// RVA: 0x2AFFCC0 Offset: 0x2AFFCC0 VA: 0x2AFFCC0
	public static Vector3 ClampMagnitude(Vector3 vector, float maxLength) { }

	// RVA: 0x2AFF3DC Offset: 0x2AFF3DC VA: 0x2AFF3DC
	public static float Magnitude(Vector3 vector) { }

	// RVA: 0xF60CCC Offset: 0xF60CCC VA: 0xF60CCC
	public float get_magnitude() { }

	// RVA: 0x2AFFE4C Offset: 0x2AFFE4C VA: 0x2AFFE4C
	public static float SqrMagnitude(Vector3 vector) { }

	// RVA: 0xF60CD4 Offset: 0xF60CD4 VA: 0xF60CD4
	public float get_sqrMagnitude() { }

	// RVA: 0x2AFFE64 Offset: 0x2AFFE64 VA: 0x2AFFE64
	public static Vector3 Min(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x2AFFF34 Offset: 0x2AFFF34 VA: 0x2AFFF34
	public static Vector3 Max(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x2AFF49C Offset: 0x2AFF49C VA: 0x2AFF49C
	public static Vector3 get_zero() { }

	// RVA: 0x2B00004 Offset: 0x2B00004 VA: 0x2B00004
	public static Vector3 get_one() { }

	// RVA: 0x2AFA684 Offset: 0x2AFA684 VA: 0x2AFA684
	public static Vector3 get_forward() { }

	// RVA: 0x2B00070 Offset: 0x2B00070 VA: 0x2B00070
	public static Vector3 get_back() { }

	// RVA: 0x2AFA530 Offset: 0x2AFA530 VA: 0x2AFA530
	public static Vector3 get_up() { }

	// RVA: 0x2B000DC Offset: 0x2B000DC VA: 0x2B000DC
	public static Vector3 get_down() { }

	// RVA: 0x2B00148 Offset: 0x2B00148 VA: 0x2B00148
	public static Vector3 get_left() { }

	// RVA: 0x2AFA3DC Offset: 0x2AFA3DC VA: 0x2AFA3DC
	public static Vector3 get_right() { }

	// RVA: 0x2AFAEAC Offset: 0x2AFAEAC VA: 0x2AFAEAC
	public static Vector3 op_Addition(Vector3 a, Vector3 b) { }

	// RVA: 0x2B001B4 Offset: 0x2B001B4 VA: 0x2B001B4
	public static Vector3 op_Subtraction(Vector3 a, Vector3 b) { }

	// RVA: 0x2B001C4 Offset: 0x2B001C4 VA: 0x2B001C4
	public static Vector3 op_UnaryNegation(Vector3 a) { }

	// RVA: 0x2B001D4 Offset: 0x2B001D4 VA: 0x2B001D4
	public static Vector3 op_Multiply(Vector3 a, float d) { }

	// RVA: 0x2B001E4 Offset: 0x2B001E4 VA: 0x2B001E4
	public static Vector3 op_Multiply(float d, Vector3 a) { }

	// RVA: 0x2AFF48C Offset: 0x2AFF48C VA: 0x2AFF48C
	public static Vector3 op_Division(Vector3 a, float d) { }

	// RVA: 0x2B001F8 Offset: 0x2B001F8 VA: 0x2B001F8
	public static bool op_Equality(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0x2B0022C Offset: 0x2B0022C VA: 0x2B0022C
	public static bool op_Inequality(Vector3 lhs, Vector3 rhs) { }

	// RVA: 0xF60CF4 Offset: 0xF60CF4 VA: 0xF60CF4 Slot: 3
	public override string ToString() { }

	// RVA: 0x2B0044C Offset: 0x2B0044C VA: 0x2B0044C
	private static void .cctor() { }

	// RVA: 0x2AFE71C Offset: 0x2AFE71C VA: 0x2AFE71C
	private static void Slerp_Injected(ref Vector3 a, ref Vector3 b, float t, out Vector3 ret) { }

	// RVA: 0x2AFE934 Offset: 0x2AFE934 VA: 0x2AFE934
	private static void RotateTowards_Injected(ref Vector3 current, ref Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta, out Vector3 ret) { }
}

// Namespace: UnityEngine
[DefaultMemberAttribute] // RVA: 0xDAEBE0 Offset: 0xDAEBE0 VA: 0xDAEBE0
[NativeTypeAttribute] // RVA: 0xDAEBE0 Offset: 0xDAEBE0 VA: 0xDAEBE0
[NativeHeaderAttribute] // RVA: 0xDAEBE0 Offset: 0xDAEBE0 VA: 0xDAEBE0
[UsedByNativeCodeAttribute] // RVA: 0xDAEBE0 Offset: 0xDAEBE0 VA: 0xDAEBE0
