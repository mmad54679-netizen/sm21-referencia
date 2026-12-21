// namespace: Obi
// kind: class
// source: dump.cs lines 413162-413368

public static class ObiUtils // TypeDefIndex: 7652
{
	// Fields
	public static readonly Color32[] colorAlphabet; // 0x0

	// Methods

	// RVA: 0x2325614 Offset: 0x2325614 VA: 0x2325614
	public static void DrawArrowGizmo(float bodyLenght, float bodyWidth, float headLenght, float headWidth) { }

	// RVA: 0x23258E8 Offset: 0x23258E8 VA: 0x23258E8
	public static void DebugDrawCross(Vector3 pos, float size, Color color) { }

	// RVA: -1 Offset: -1
	public static void Swap<T>(ref T lhs, ref T rhs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188E404 Offset: 0x188E404 VA: 0x188E404
	|-ObiUtils.Swap<IBounded>
	|-ObiUtils.Swap<object>
	|
	|-RVA: 0x188E018 Offset: 0x188E018 VA: 0x188E018
	|-ObiUtils.Swap<int>
	*/

	[ExtensionAttribute] // RVA: 0xE28C74 Offset: 0xE28C74 VA: 0xE28C74
	// RVA: -1 Offset: -1
	public static void Swap<T>(T[] source, int index1, int index2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188DC40 Offset: 0x188DC40 VA: 0x188DC40
	|-ObiUtils.Swap<bool>
	|
	|-RVA: 0x188E02C Offset: 0x188E02C VA: 0x188E02C
	|-ObiUtils.Swap<int>
	|
	|-RVA: 0x188E418 Offset: 0x188E418 VA: 0x188E418
	|-ObiUtils.Swap<object>
	|
	|-RVA: 0x188E488 Offset: 0x188E488 VA: 0x188E488
	|-ObiUtils.Swap<float>
	|
	|-RVA: 0x188E4F8 Offset: 0x188E4F8 VA: 0x188E4F8
	|-ObiUtils.Swap<Color>
	|
	|-RVA: 0x188E924 Offset: 0x188E924 VA: 0x188E924
	|-ObiUtils.Swap<Quaternion>
	|
	|-RVA: 0x188ED34 Offset: 0x188ED34 VA: 0x188ED34
	|-ObiUtils.Swap<Vector3>
	|
	|-RVA: 0x188EDCC Offset: 0x188EDCC VA: 0x188EDCC
	|-ObiUtils.Swap<Vector4>
	*/

	[ExtensionAttribute] // RVA: 0xE28C84 Offset: 0xE28C84 VA: 0xE28C84
	// RVA: -1 Offset: -1
	public static void Swap<T>(IList<T> list, int index1, int index2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188D87C Offset: 0x188D87C VA: 0x188D87C
	|-ObiUtils.Swap<HalfEdgeMesh.Vertex>
	|
	|-RVA: 0x188E09C Offset: 0x188E09C VA: 0x188E09C
	|-ObiUtils.Swap<ObiColliderHandle>
	|-ObiUtils.Swap<ObiCollisionMaterialHandle>
	|-ObiUtils.Swap<ObiRigidbodyHandle>
	|-ObiUtils.Swap<object>
	|
	|-RVA: 0x188DCB0 Offset: 0x188DCB0 VA: 0x188DCB0
	|-ObiUtils.Swap<int>
	|
	|-RVA: 0x188E568 Offset: 0x188E568 VA: 0x188E568
	|-ObiUtils.Swap<Quaternion>
	|
	|-RVA: 0x188E994 Offset: 0x188E994 VA: 0x188E994
	|-ObiUtils.Swap<Vector3>
	*/

	[ExtensionAttribute] // RVA: 0xE28C94 Offset: 0xE28C94 VA: 0xE28C94
	// RVA: -1 Offset: -1
	public static void ShiftLeft<T>(T[] source, int index, int count, int positions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188D6B8 Offset: 0x188D6B8 VA: 0x188D6B8
	|-ObiUtils.ShiftLeft<object>
	*/

	[ExtensionAttribute] // RVA: 0xE28CA4 Offset: 0xE28CA4 VA: 0xE28CA4
	// RVA: -1 Offset: -1
	public static void ShiftRight<T>(T[] source, int index, int count, int positions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188D7A4 Offset: 0x188D7A4 VA: 0x188D7A4
	|-ObiUtils.ShiftRight<object>
	*/

	[ExtensionAttribute] // RVA: 0xE28CB4 Offset: 0xE28CB4 VA: 0xE28CB4
	// RVA: 0x2325BDC Offset: 0x2325BDC VA: 0x2325BDC
	public static bool AreValid(Bounds bounds) { }

	[ExtensionAttribute] // RVA: 0xE28CC4 Offset: 0xE28CC4 VA: 0xE28CC4
	// RVA: 0x2325CA0 Offset: 0x2325CA0 VA: 0x2325CA0
	public static Bounds Transform(Bounds b, Matrix4x4 m) { }

	// RVA: 0x2326294 Offset: 0x2326294 VA: 0x2326294
	public static void Add(Vector3 a, Vector3 b, ref Vector3 result) { }

	[ExtensionAttribute] // RVA: 0xE28CD4 Offset: 0xE28CD4 VA: 0xE28CD4
	// RVA: 0x23262AC Offset: 0x23262AC VA: 0x23262AC
	public static float Remap(float value, float from1, float to1, float from2, float to2) { }

	// RVA: 0x23262C8 Offset: 0x23262C8 VA: 0x23262C8
	public static float Mod(float a, float b) { }

	[ExtensionAttribute] // RVA: 0xE28CE4 Offset: 0xE28CE4 VA: 0xE28CE4
	// RVA: 0x2326344 Offset: 0x2326344 VA: 0x2326344
	public static Matrix4x4 Add(Matrix4x4 a, Matrix4x4 other) { }

	[ExtensionAttribute] // RVA: 0xE28CF4 Offset: 0xE28CF4 VA: 0xE28CF4
	// RVA: 0x23263D0 Offset: 0x23263D0 VA: 0x23263D0
	public static Matrix4x4 ScalarMultiply(Matrix4x4 a, float s) { }

	// RVA: 0x2326448 Offset: 0x2326448 VA: 0x2326448
	public static Vector3 ProjectPointLine(Vector3 point, Vector3 lineStart, Vector3 lineEnd, out float mu, bool clampToSegment = True) { }

	// RVA: 0x23233F8 Offset: 0x23233F8 VA: 0x23233F8
	public static bool LinePlaneIntersection(Vector3 planePoint, Vector3 planeNormal, Vector3 linePoint, Vector3 lineDirection, out Vector3 point) { }

	// RVA: 0x2326638 Offset: 0x2326638 VA: 0x2326638
	public static float InvMassToMass(float invMass) { }

	// RVA: 0x2326644 Offset: 0x2326644 VA: 0x2326644
	public static float MassToInvMass(float mass) { }

	[ExtensionAttribute] // RVA: 0xE28D04 Offset: 0xE28D04 VA: 0xE28D04
	// RVA: 0x23266C8 Offset: 0x23266C8 VA: 0x23266C8
	public static int PureSign(float val) { }

	// RVA: 0x23266DC Offset: 0x23266DC VA: 0x23266DC
	public static Vector3 NearestPointOnTri(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p) { }

	// RVA: 0x2326B9C Offset: 0x2326B9C VA: 0x2326B9C
	public static float TriangleArea(Vector3 p1, Vector3 p2, Vector3 p3) { }

	// RVA: 0x2326D0C Offset: 0x2326D0C VA: 0x2326D0C
	public static float EllipsoidVolume(Vector3 principalRadii) { }

	// RVA: 0x2326D24 Offset: 0x2326D24 VA: 0x2326D24
	public static Quaternion RestDarboux(Quaternion q1, Quaternion q2) { }

	// RVA: 0x2326F60 Offset: 0x2326F60 VA: 0x2326F60
	public static float RestBendingConstraint(Vector3 positionA, Vector3 positionB, Vector3 positionC) { }

	[IteratorStateMachineAttribute] // RVA: 0xE28D14 Offset: 0xE28D14 VA: 0xE28D14
	// RVA: 0x2327088 Offset: 0x2327088 VA: 0x2327088
	public static IEnumerable BilateralInterleaved(int count) { }

	// RVA: 0x2327140 Offset: 0x2327140 VA: 0x2327140
	public static void BarycentricCoordinates(Vector3 A, Vector3 B, Vector3 C, Vector3 P, ref Vector3 bary) { }

	// RVA: 0x2323274 Offset: 0x2323274 VA: 0x2323274
	public static Vector3 BarycentricInterpolation(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 coords) { }

	// RVA: 0x23273D4 Offset: 0x23273D4 VA: 0x23273D4
	public static float BarycentricInterpolation(float p1, float p2, float p3, Vector3 coords) { }

	// RVA: 0x2327464 Offset: 0x2327464 VA: 0x2327464
	public static float BarycentricExtrapolationScale(Vector3 coords) { }

	// RVA: 0x232752C Offset: 0x232752C VA: 0x232752C
	public static Vector3[] CalculateAngleWeightedNormals(Vector3[] vertices, int[] triangles) { }

	// RVA: 0x231EDFC Offset: 0x231EDFC VA: 0x231EDFC
	public static int MakePhase(int group, Oni.ParticleFlags flags) { }

	// RVA: 0x2327D1C Offset: 0x2327D1C VA: 0x2327D1C
	public static int GetGroupFromPhase(int phase) { }

	// RVA: 0x2327D24 Offset: 0x2327D24 VA: 0x2327D24
	public static int GetFlagsFromPhase(int phase) { }

	// RVA: 0x2327D2C Offset: 0x2327D2C VA: 0x2327D2C
	public static void EigenSolve(Matrix4x4 D, out Vector3 S, out Matrix4x4 V) { }

	[ExtensionAttribute] // RVA: 0xE28D78 Offset: 0xE28D78 VA: 0xE28D78
	// RVA: 0x2328E6C Offset: 0x2328E6C VA: 0x2328E6C
	private static Vector3 unitOrthogonal(Vector3 input) { }

	// RVA: 0x2328758 Offset: 0x2328758 VA: 0x2328758
	private static Vector3 EigenVector(Matrix4x4 D, float S) { }

	// RVA: 0x232839C Offset: 0x232839C VA: 0x232839C
	private static Vector3 EigenValues(Matrix4x4 D) { }

	// RVA: 0x2329094 Offset: 0x2329094 VA: 0x2329094
	public static Vector3 GetPointCloudCentroid(List<Vector3> points) { }

	// RVA: 0x23291F0 Offset: 0x23291F0 VA: 0x23291F0
	public static void GetPointCloudAnisotropy(List<Vector3> points, float max_anisotropy, float radius, ref Vector3 hint_normal, ref Vector3 centroid, ref Quaternion orientation, ref Vector3 principal_radii) { }

	// RVA: 0x2329890 Offset: 0x2329890 VA: 0x2329890
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE266BC Offset: 0xE266BC VA: 0xE266BC
