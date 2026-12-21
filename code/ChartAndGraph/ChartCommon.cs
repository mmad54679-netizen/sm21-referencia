// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 575913-576104

public class ChartCommon // TypeDefIndex: 11634
{
	// Fields
	private static Material mDefaultMaterial; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE49E64 Offset: 0xE49E64 VA: 0xE49E64
	private static IEqualityComparer<int> <DefaultIntComparer>k__BackingField; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE49E74 Offset: 0xE49E74 VA: 0xE49E74
	private static IEqualityComparer<double> <DefaultDoubleComparer>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE49E84 Offset: 0xE49E84 VA: 0xE49E84
	private static IEqualityComparer<DoubleVector3> <DefaultDoubleVector3Comparer>k__BackingField; // 0x18

	// Properties
	internal static Material DefaultMaterial { get; }
	internal static bool IsInEditMode { get; }
	public static IEqualityComparer<int> DefaultIntComparer { get; set; }
	public static IEqualityComparer<double> DefaultDoubleComparer { get; set; }
	public static IEqualityComparer<DoubleVector3> DefaultDoubleVector3Comparer { get; set; }

	// Methods

	// RVA: 0x1D5D4BC Offset: 0x1D5D4BC VA: 0x1D5D4BC
	private static void .cctor() { }

	// RVA: 0x1D5D64C Offset: 0x1D5D64C VA: 0x1D5D64C
	internal static float SmoothLerp(float from, float to, float factor) { }

	// RVA: 0x1D5AB80 Offset: 0x1D5AB80 VA: 0x1D5AB80
	internal static GameObject CreateCanvasChartItem() { }

	// RVA: 0x1D5D664 Offset: 0x1D5D664 VA: 0x1D5D664
	internal static double Max(Nullable<double> x, double y) { }

	// RVA: 0x1D5D714 Offset: 0x1D5D714 VA: 0x1D5D714
	internal static double Min(Nullable<double> x, double y) { }

	// RVA: 0x1D5D7C4 Offset: 0x1D5D7C4 VA: 0x1D5D7C4
	internal static double Clamp(double val) { }

	// RVA: 0x1D5B2C4 Offset: 0x1D5B2C4 VA: 0x1D5B2C4
	internal static GameObject CreateChartItem() { }

	// RVA: 0x1D5D7E4 Offset: 0x1D5D7E4 VA: 0x1D5D7E4
	internal static double normalizeInRangeX(double value, DoubleVector3 min, DoubleVector3 size) { }

	// RVA: 0x1D5D870 Offset: 0x1D5D870 VA: 0x1D5D870
	internal static double normalizeInRangeY(double value, DoubleVector3 min, DoubleVector3 size) { }

	// RVA: 0x1D5D864 Offset: 0x1D5D864 VA: 0x1D5D864
	internal static double normalizeInRange(double value, double min, double size) { }

	// RVA: 0x1D5D8F0 Offset: 0x1D5D8F0 VA: 0x1D5D8F0
	internal static double interpolateInRectX(Rect rect, double x) { }

	// RVA: 0x1D5D948 Offset: 0x1D5D948 VA: 0x1D5D948
	internal static double interpolateInRectY(Rect rect, double y) { }

	// RVA: 0x1D5D9A0 Offset: 0x1D5D9A0 VA: 0x1D5D9A0
	internal static Rect RectFromCenter(float centerX, float sizeX, float top, float bottom) { }

	// RVA: 0x1D5D9EC Offset: 0x1D5D9EC VA: 0x1D5D9EC
	internal static DoubleVector4 interpolateInRect(Rect rect, DoubleVector3 point) { }

	// RVA: 0x1D5ACA0 Offset: 0x1D5ACA0 VA: 0x1D5ACA0
	internal static void HideObject(GameObject obj, bool hideMode) { }

	// RVA: 0x1D5DB5C Offset: 0x1D5DB5C VA: 0x1D5DB5C
	internal static float GetAutoLength(AnyChart parent, ChartOrientation orientation) { }

	// RVA: 0x1D5DC60 Offset: 0x1D5DC60 VA: 0x1D5DC60
	internal static float GetAutoDepth(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo info) { }

	// RVA: 0x1D5DD30 Offset: 0x1D5DD30 VA: 0x1D5DD30
	internal static float GetAutoLength(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo info) { }

	// RVA: 0x1D5DE4C Offset: 0x1D5DE4C VA: 0x1D5DE4C
	internal static Vector2 Perpendicular(Vector2 v) { }

	// RVA: 0x1D5DE84 Offset: 0x1D5DE84 VA: 0x1D5DE84
	internal static bool SegmentIntersection(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2, out Vector2 intersection) { }

	// RVA: 0x1D5E144 Offset: 0x1D5E144 VA: 0x1D5E144
	internal static Vector2 FromPolarRadians(float angleDeg, float radius) { }

	// RVA: 0x1D5E1F0 Offset: 0x1D5E1F0 VA: 0x1D5E1F0
	internal static Vector2 FromPolar(float angleDeg, float radius) { }

	// RVA: 0x1D5E2A8 Offset: 0x1D5E2A8 VA: 0x1D5E2A8
	internal static Rect FixRect(Rect r) { }

	// RVA: 0x1D5E378 Offset: 0x1D5E378 VA: 0x1D5E378
	internal static Material get_DefaultMaterial() { }

	// RVA: 0x1D5E4CC Offset: 0x1D5E4CC VA: 0x1D5E4CC
	internal static bool SafeAssignMaterial(Renderer renderer, Material material, Material defualt) { }

	// RVA: 0x1D5E5E4 Offset: 0x1D5E5E4 VA: 0x1D5E5E4
	internal static void CleanMesh(Mesh newMesh, ref Mesh cleanMesh) { }

	// RVA: 0x1D5DB30 Offset: 0x1D5DB30 VA: 0x1D5DB30
	internal static bool get_IsInEditMode() { }

	// RVA: 0x1D5E6C8 Offset: 0x1D5E6C8 VA: 0x1D5E6C8
	public static void SafeDestroy(Object obj) { }

	// RVA: 0x1D5E7AC Offset: 0x1D5E7AC VA: 0x1D5E7AC
	internal static UIVertex CreateVertex(Vector3 pos, Vector2 uv) { }

	// RVA: 0x1D5912C Offset: 0x1D5912C VA: 0x1D5912C
	internal static UIVertex CreateVertex(Vector3 pos, Vector2 uv, float z) { }

	// RVA: 0x1D5E854 Offset: 0x1D5E854 VA: 0x1D5E854
	internal static float GetTiling(MaterialTiling tiling) { }

	// RVA: 0x1D5E86C Offset: 0x1D5E86C VA: 0x1D5E86C
	internal static void FixBillboardText(ItemLabelsBase labels, BillboardText text) { }

	// RVA: -1 Offset: -1
	internal static T EnsureComponent<T>(GameObject obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193DB10 Offset: 0x193DB10 VA: 0x193DB10
	|-ChartCommon.EnsureComponent<CharItemEffectController>
	|-ChartCommon.EnsureComponent<ChartItem>
	|-ChartCommon.EnsureComponent<ChartMaterialController>
	|-ChartCommon.EnsureComponent<PieCanvasGenerator>
	|-ChartCommon.EnsureComponent<WorldSpacePieGenerator>
	|-ChartCommon.EnsureComponent<object>
	|-ChartCommon.EnsureComponent<CanvasRenderer>
	|-ChartCommon.EnsureComponent<MeshCollider>
	|-ChartCommon.EnsureComponent<MeshFilter>
	|-ChartCommon.EnsureComponent<MeshRenderer>
	*/

	// RVA: 0x1D5EAE8 Offset: 0x1D5EAE8 VA: 0x1D5EAE8
	private static float DotProduct(Vector2 a, Vector2 b, Vector2 c) { }

	// RVA: 0x1D5EBC0 Offset: 0x1D5EBC0 VA: 0x1D5EBC0
	private static float CrossProduct(Vector2 a, Vector2 b, Vector2 c) { }

	// RVA: 0x1D5EC90 Offset: 0x1D5EC90 VA: 0x1D5EC90
	internal static float SegmentPointSqrDistance(Vector2 a, Vector2 b, Vector2 point) { }

	// RVA: 0x1D5EE80 Offset: 0x1D5EE80 VA: 0x1D5EE80
	internal static BillboardText UpdateBillboardText(BillboardText billboardText, Transform parentTransform, string text, float x, float y, float z, float angle, Transform relativeFrom, bool hideHirarechy) { }

	// RVA: 0x1D5C030 Offset: 0x1D5C030 VA: 0x1D5C030
	internal static BillboardText CreateBillboardText(BillboardText item, MonoBehaviour prefab, Transform parentTransform, string text, float x, float y, float z, float angle, Transform relativeFrom, bool hideHirarechy, int fontSize, float sharpness) { }

	// RVA: 0x1D5F180 Offset: 0x1D5F180 VA: 0x1D5F180
	internal static void DoTextSign(MonoBehaviour Text, double sign) { }

	// RVA: 0x1D5F184 Offset: 0x1D5F184 VA: 0x1D5F184
	internal static string GetText(GameObject obj) { }

	// RVA: 0x1D5F0B4 Offset: 0x1D5F0B4 VA: 0x1D5F0B4
	internal static void UpdateTextParams(GameObject obj, string text) { }

	// RVA: 0x1D5F240 Offset: 0x1D5F240 VA: 0x1D5F240
	internal static void MakeMaskable(GameObject obj, bool masksable) { }

	// RVA: 0x1D5E9A0 Offset: 0x1D5E9A0 VA: 0x1D5E9A0
	internal static bool SetTextParams(GameObject obj, string text, int fontSize, float sharpness) { }

	[CompilerGeneratedAttribute] // RVA: 0xE651E0 Offset: 0xE651E0 VA: 0xE651E0
	// RVA: 0x1D5F300 Offset: 0x1D5F300 VA: 0x1D5F300
	public static IEqualityComparer<int> get_DefaultIntComparer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE651F0 Offset: 0xE651F0 VA: 0xE651F0
	// RVA: 0x1D5F368 Offset: 0x1D5F368 VA: 0x1D5F368
	private static void set_DefaultIntComparer(IEqualityComparer<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65200 Offset: 0xE65200 VA: 0xE65200
	// RVA: 0x1D5F3D4 Offset: 0x1D5F3D4 VA: 0x1D5F3D4
	public static IEqualityComparer<double> get_DefaultDoubleComparer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65210 Offset: 0xE65210 VA: 0xE65210
	// RVA: 0x1D5F43C Offset: 0x1D5F43C VA: 0x1D5F43C
	private static void set_DefaultDoubleComparer(IEqualityComparer<double> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65220 Offset: 0xE65220 VA: 0xE65220
	// RVA: 0x1D5F4A8 Offset: 0x1D5F4A8 VA: 0x1D5F4A8
	public static IEqualityComparer<DoubleVector3> get_DefaultDoubleVector3Comparer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65230 Offset: 0xE65230 VA: 0xE65230
	// RVA: 0x1D5F510 Offset: 0x1D5F510 VA: 0x1D5F510
	private static void set_DefaultDoubleVector3Comparer(IEqualityComparer<DoubleVector3> value) { }

	// RVA: 0x1D5F57C Offset: 0x1D5F57C VA: 0x1D5F57C
	public void .ctor() { }
}

// Namespace: 
