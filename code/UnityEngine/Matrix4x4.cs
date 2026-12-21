// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 270355-270529

public struct Matrix4x4 : IEquatable<Matrix4x4> // TypeDefIndex: 3935
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDB2CAC Offset: 0xDB2CAC VA: 0xDB2CAC
	public float m00; // 0x0
	[NativeNameAttribute] // RVA: 0xDB2CE4 Offset: 0xDB2CE4 VA: 0xDB2CE4
	public float m10; // 0x4
	[NativeNameAttribute] // RVA: 0xDB2D1C Offset: 0xDB2D1C VA: 0xDB2D1C
	public float m20; // 0x8
	[NativeNameAttribute] // RVA: 0xDB2D54 Offset: 0xDB2D54 VA: 0xDB2D54
	public float m30; // 0xC
	[NativeNameAttribute] // RVA: 0xDB2D8C Offset: 0xDB2D8C VA: 0xDB2D8C
	public float m01; // 0x10
	[NativeNameAttribute] // RVA: 0xDB2DC4 Offset: 0xDB2DC4 VA: 0xDB2DC4
	public float m11; // 0x14
	[NativeNameAttribute] // RVA: 0xDB2DFC Offset: 0xDB2DFC VA: 0xDB2DFC
	public float m21; // 0x18
	[NativeNameAttribute] // RVA: 0xDB2E34 Offset: 0xDB2E34 VA: 0xDB2E34
	public float m31; // 0x1C
	[NativeNameAttribute] // RVA: 0xDB2E6C Offset: 0xDB2E6C VA: 0xDB2E6C
	public float m02; // 0x20
	[NativeNameAttribute] // RVA: 0xDB2EA4 Offset: 0xDB2EA4 VA: 0xDB2EA4
	public float m12; // 0x24
	[NativeNameAttribute] // RVA: 0xDB2EDC Offset: 0xDB2EDC VA: 0xDB2EDC
	public float m22; // 0x28
	[NativeNameAttribute] // RVA: 0xDB2F14 Offset: 0xDB2F14 VA: 0xDB2F14
	public float m32; // 0x2C
	[NativeNameAttribute] // RVA: 0xDB2F4C Offset: 0xDB2F4C VA: 0xDB2F4C
	public float m03; // 0x30
	[NativeNameAttribute] // RVA: 0xDB2F84 Offset: 0xDB2F84 VA: 0xDB2F84
	public float m13; // 0x34
	[NativeNameAttribute] // RVA: 0xDB2FBC Offset: 0xDB2FBC VA: 0xDB2FBC
	public float m23; // 0x38
	[NativeNameAttribute] // RVA: 0xDB2FF4 Offset: 0xDB2FF4 VA: 0xDB2FF4
	public float m33; // 0x3C
	private static readonly Matrix4x4 zeroMatrix; // 0x0
	private static readonly Matrix4x4 identityMatrix; // 0x40

	// Properties
	public Quaternion rotation { get; }
	public Vector3 lossyScale { get; }
	public Matrix4x4 inverse { get; }
	public Matrix4x4 transpose { get; }
	public int Item { set; }
	public float Item { get; set; }
	public static Matrix4x4 zero { get; }
	public static Matrix4x4 identity { get; }

	// Methods

	[ThreadSafeAttribute] // RVA: 0xDB7C74 Offset: 0xDB7C74 VA: 0xDB7C74
	// RVA: 0xF5B2B4 Offset: 0xF5B2B4 VA: 0xF5B2B4
	private Quaternion GetRotation() { }

	[ThreadSafeAttribute] // RVA: 0xDB7C84 Offset: 0xDB7C84 VA: 0xDB7C84
	// RVA: 0xF5B2BC Offset: 0xF5B2BC VA: 0xF5B2BC
	private Vector3 GetLossyScale() { }

	// RVA: 0xF5B2C4 Offset: 0xF5B2C4 VA: 0xF5B2C4
	public Quaternion get_rotation() { }

	// RVA: 0xF5B2CC Offset: 0xF5B2CC VA: 0xF5B2CC
	public Vector3 get_lossyScale() { }

	[FreeFunctionAttribute] // RVA: 0xDB7C94 Offset: 0xDB7C94 VA: 0xDB7C94
	// RVA: 0x24D3ADC Offset: 0x24D3ADC VA: 0x24D3ADC
	public static Matrix4x4 TRS(Vector3 pos, Quaternion q, Vector3 s) { }

	[FreeFunctionAttribute] // RVA: 0xDB7CD8 Offset: 0xDB7CD8 VA: 0xDB7CD8
	// RVA: 0x24D3C1C Offset: 0x24D3C1C VA: 0x24D3C1C
	public static Matrix4x4 Inverse(Matrix4x4 m) { }

	// RVA: 0xF5B2D4 Offset: 0xF5B2D4 VA: 0xF5B2D4
	public Matrix4x4 get_inverse() { }

	[FreeFunctionAttribute] // RVA: 0xDB7D1C Offset: 0xDB7D1C VA: 0xDB7D1C
	// RVA: 0x24D3DE4 Offset: 0x24D3DE4 VA: 0x24D3DE4
	public static Matrix4x4 Transpose(Matrix4x4 m) { }

	// RVA: 0xF5B2DC Offset: 0xF5B2DC VA: 0xF5B2DC
	public Matrix4x4 get_transpose() { }

	[FreeFunctionAttribute] // RVA: 0xDB7D60 Offset: 0xDB7D60 VA: 0xDB7D60
	// RVA: 0x24D3FAC Offset: 0x24D3FAC VA: 0x24D3FAC
	public static Matrix4x4 Perspective(float fov, float aspect, float zNear, float zFar) { }

	// RVA: 0xF5B2E4 Offset: 0xF5B2E4 VA: 0xF5B2E4
	public void .ctor(Vector4 column0, Vector4 column1, Vector4 column2, Vector4 column3) { }

	// RVA: 0xF5B2F4 Offset: 0xF5B2F4 VA: 0xF5B2F4
	public void set_Item(int row, int column, float value) { }

	// RVA: 0xF5B300 Offset: 0xF5B300 VA: 0xF5B300
	public float get_Item(int index) { }

	// RVA: 0xF5B308 Offset: 0xF5B308 VA: 0xF5B308
	public void set_Item(int index, float value) { }

	// RVA: 0xF5B310 Offset: 0xF5B310 VA: 0xF5B310 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5B318 Offset: 0xF5B318 VA: 0xF5B318 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF5B320 Offset: 0xF5B320 VA: 0xF5B320 Slot: 4
	public bool Equals(Matrix4x4 other) { }

	// RVA: 0x24D46B4 Offset: 0x24D46B4 VA: 0x24D46B4
	public static Matrix4x4 op_Multiply(Matrix4x4 lhs, Matrix4x4 rhs) { }

	// RVA: 0x24D4760 Offset: 0x24D4760 VA: 0x24D4760
	public static bool op_Equality(Matrix4x4 lhs, Matrix4x4 rhs) { }

	// RVA: 0xF5B358 Offset: 0xF5B358 VA: 0xF5B358
	public Vector4 GetColumn(int index) { }

	// RVA: 0xF5B360 Offset: 0xF5B360 VA: 0xF5B360
	public void SetColumn(int index, Vector4 column) { }

	// RVA: 0xF5B368 Offset: 0xF5B368 VA: 0xF5B368
	public Vector3 MultiplyPoint(Vector3 point) { }

	// RVA: 0xF5B370 Offset: 0xF5B370 VA: 0xF5B370
	public Vector3 MultiplyPoint3x4(Vector3 point) { }

	// RVA: 0xF5B378 Offset: 0xF5B378 VA: 0xF5B378
	public Vector3 MultiplyVector(Vector3 vector) { }

	// RVA: 0x24D4B7C Offset: 0x24D4B7C VA: 0x24D4B7C
	public static Matrix4x4 Scale(Vector3 vector) { }

	// RVA: 0x24D4BA8 Offset: 0x24D4BA8 VA: 0x24D4BA8
	public static Matrix4x4 Translate(Vector3 vector) { }

	// RVA: 0x24D4BDC Offset: 0x24D4BDC VA: 0x24D4BDC
	public static Matrix4x4 Rotate(Quaternion q) { }

	// RVA: 0x24D4C74 Offset: 0x24D4C74 VA: 0x24D4C74
	public static Matrix4x4 get_zero() { }

	// RVA: 0x24D4CEC Offset: 0x24D4CEC VA: 0x24D4CEC
	public static Matrix4x4 get_identity() { }

	// RVA: 0xF5B380 Offset: 0xF5B380 VA: 0xF5B380 Slot: 3
	public override string ToString() { }

	// RVA: 0x24D5208 Offset: 0x24D5208 VA: 0x24D5208
	private static void .cctor() { }

	// RVA: 0x24D3990 Offset: 0x24D3990 VA: 0x24D3990
	private static void GetRotation_Injected(ref Matrix4x4 _unity_self, out Quaternion ret) { }

	// RVA: 0x24D3A84 Offset: 0x24D3A84 VA: 0x24D3A84
	private static void GetLossyScale_Injected(ref Matrix4x4 _unity_self, out Vector3 ret) { }

	// RVA: 0x24D3BB4 Offset: 0x24D3BB4 VA: 0x24D3BB4
	private static void TRS_Injected(ref Vector3 pos, ref Quaternion q, ref Vector3 s, out Matrix4x4 ret) { }

	// RVA: 0x24D3CD8 Offset: 0x24D3CD8 VA: 0x24D3CD8
	private static void Inverse_Injected(ref Matrix4x4 m, out Matrix4x4 ret) { }

	// RVA: 0x24D3EA0 Offset: 0x24D3EA0 VA: 0x24D3EA0
	private static void Transpose_Injected(ref Matrix4x4 m, out Matrix4x4 ret) { }

	// RVA: 0x24D4088 Offset: 0x24D4088 VA: 0x24D4088
	private static void Perspective_Injected(float fov, float aspect, float zNear, float zFar, out Matrix4x4 ret) { }
}

// Namespace: UnityEngine
[RequiredByNativeCodeAttribute] // RVA: 0xDAEAF0 Offset: 0xDAEAF0 VA: 0xDAEAF0
[NativeHeaderAttribute] // RVA: 0xDAEAF0 Offset: 0xDAEAF0 VA: 0xDAEAF0
[NativeHeaderAttribute] // RVA: 0xDAEAF0 Offset: 0xDAEAF0 VA: 0xDAEAF0
[NativeClassAttribute] // RVA: 0xDAEAF0 Offset: 0xDAEAF0 VA: 0xDAEAF0
[NativeTypeAttribute] // RVA: 0xDAEAF0 Offset: 0xDAEAF0 VA: 0xDAEAF0
[DefaultMemberAttribute] // RVA: 0xDAEAF0 Offset: 0xDAEAF0 VA: 0xDAEAF0
