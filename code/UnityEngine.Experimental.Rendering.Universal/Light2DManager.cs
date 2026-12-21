// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 345411-345462

internal class Light2DManager : IDisposable // TypeDefIndex: 5864
{
	// Fields
	private const int k_BlendStyleCount = 4;
	private static Light2DManager s_Instance; // 0x0
	private Light2DManager m_PrevInstance; // 0x10
	private List<Light2D>[] m_Lights; // 0x18
	private CullingGroup m_CullingGroup; // 0x20
	private BoundingSphere[] m_BoundingSpheres; // 0x28

	// Properties
	internal static List<Light2D>[] lights { get; }
	internal static CullingGroup cullingGroup { get; set; }
	internal static BoundingSphere[] boundingSpheres { get; set; }

	// Methods

	// RVA: 0x1C26C38 Offset: 0x1C26C38 VA: 0x1C26C38
	internal static List<Light2D>[] get_lights() { }

	// RVA: 0x1C26BC4 Offset: 0x1C26BC4 VA: 0x1C26BC4
	internal static CullingGroup get_cullingGroup() { }

	// RVA: 0x1C28FB4 Offset: 0x1C28FB4 VA: 0x1C28FB4
	internal static void set_cullingGroup(CullingGroup value) { }

	// RVA: 0x1C26CAC Offset: 0x1C26CAC VA: 0x1C26CAC
	internal static BoundingSphere[] get_boundingSpheres() { }

	// RVA: 0x1C26D20 Offset: 0x1C26D20 VA: 0x1C26D20
	internal static void set_boundingSpheres(BoundingSphere[] value) { }

	// RVA: 0x1C2A4BC Offset: 0x1C2A4BC VA: 0x1C2A4BC
	internal static bool GetGlobalColor(int sortingLayerIndex, int blendStyleIndex, out Color color) { }

	// RVA: 0x1C28CF0 Offset: 0x1C28CF0 VA: 0x1C28CF0
	internal static bool ContainsDuplicateGlobalLight(int sortingLayerIndex, int blendStyleIndex) { }

	// RVA: 0x1C2A608 Offset: 0x1C2A608 VA: 0x1C2A608
	internal void .ctor() { }

	// RVA: 0x1C2A744 Offset: 0x1C2A744 VA: 0x1C2A744 Slot: 4
	public void Dispose() { }

	// RVA: 0x1C2A7B4 Offset: 0x1C2A7B4 VA: 0x1C2A7B4
	private static void .cctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
[ExecuteAlways] // RVA: 0xDFEF18 Offset: 0xDFEF18 VA: 0xDFEF18
[DisallowMultipleComponent] // RVA: 0xDFEF18 Offset: 0xDFEF18 VA: 0xDFEF18
[AddComponentMenu] // RVA: 0xDFEF18 Offset: 0xDFEF18 VA: 0xDFEF18
