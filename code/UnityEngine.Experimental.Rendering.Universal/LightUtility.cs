// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 345877-345935

internal static class LightUtility // TypeDefIndex: 5874
{
	// Methods

	// RVA: 0x1C29890 Offset: 0x1C29890 VA: 0x1C29890
	public static bool CheckForChange(int a, ref int b) { }

	// RVA: 0x1C298A8 Offset: 0x1C298A8 VA: 0x1C298A8
	public static bool CheckForChange(float a, ref float b) { }

	// RVA: 0x1C298C0 Offset: 0x1C298C0 VA: 0x1C298C0
	public static bool CheckForChange(bool a, ref bool b) { }

	// RVA: 0x1C29910 Offset: 0x1C29910 VA: 0x1C29910
	public static bool CheckForChange(Vector2 a, ref Vector2 b) { }

	// RVA: 0x1C298D8 Offset: 0x1C298D8 VA: 0x1C298D8
	public static bool CheckForChange(Sprite a, ref Sprite b) { }

	// RVA: 0x1C2A814 Offset: 0x1C2A814 VA: 0x1C2A814
	public static Bounds CalculateBoundingSphere(ref Vector3[] vertices, ref Color[] colors, float falloffDistance) { }

	// RVA: 0x1C282F4 Offset: 0x1C282F4 VA: 0x1C282F4
	public static Bounds GenerateParametricMesh(ref Mesh mesh, float radius, float falloffDistance, float angle, int sides) { }

	// RVA: 0x1C287F4 Offset: 0x1C287F4 VA: 0x1C287F4
	public static Bounds GenerateSpriteMesh(ref Mesh mesh, Sprite sprite, float scale) { }

	// RVA: 0x1C2A960 Offset: 0x1C2A960 VA: 0x1C2A960
	private static void GetFalloffExtrusion(ContourVertex[] contourPoints, int contourPointCount, ref List<Vector2> extrusionDir) { }

	// RVA: 0x1C2AC60 Offset: 0x1C2AC60 VA: 0x1C2AC60
	private static object InterpCustomVertexData(Vec3 position, object[] data, float[] weights) { }

	// RVA: 0x1C293BC Offset: 0x1C293BC VA: 0x1C293BC
	public static void GetFalloffShape(Vector3[] shapePath, ref List<Vector2> extrusionDir) { }

	// RVA: 0x1C27B30 Offset: 0x1C27B30 VA: 0x1C27B30
	public static Bounds GenerateShapeMesh(ref Mesh mesh, Vector3[] shapePath, float falloffDistance) { }

	// RVA: 0x1C2AC90 Offset: 0x1C2AC90 VA: 0x1C2AC90
	public static void AddShadowCasterGroupToList(ShadowCasterGroup2D shadowCaster, List<ShadowCasterGroup2D> list) { }

	// RVA: 0x1C2AD58 Offset: 0x1C2AD58 VA: 0x1C2AD58
	public static void RemoveShadowCasterGroupFromList(ShadowCasterGroup2D shadowCaster, List<ShadowCasterGroup2D> list) { }

	// RVA: 0x1C2ADC0 Offset: 0x1C2ADC0 VA: 0x1C2ADC0
	private static CompositeShadowCaster2D FindTopMostCompositeShadowCaster(ShadowCaster2D shadowCaster) { }

	// RVA: 0x1C2AED0 Offset: 0x1C2AED0 VA: 0x1C2AED0
	public static bool AddToShadowCasterGroup(ShadowCaster2D shadowCaster, ref ShadowCasterGroup2D shadowCasterGroup) { }

	// RVA: 0x1C2B000 Offset: 0x1C2B000 VA: 0x1C2B000
	public static void RemoveFromShadowCasterGroup(ShadowCaster2D shadowCaster, ShadowCasterGroup2D shadowCasterGroup) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFF2B4 Offset: 0xDFF2B4 VA: 0xDFF2B4
[Serializable]
