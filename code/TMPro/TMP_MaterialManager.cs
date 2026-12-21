// namespace: TMPro
// kind: class
// source: dump.cs lines 393134-393206

public static class TMP_MaterialManager // TypeDefIndex: 7110
{
	// Fields
	private static List<TMP_MaterialManager.MaskingMaterial> m_materialList; // 0x0
	private static Dictionary<long, TMP_MaterialManager.FallbackMaterial> m_fallbackMaterials; // 0x8
	private static Dictionary<int, long> m_fallbackMaterialLookup; // 0x10
	private static List<TMP_MaterialManager.FallbackMaterial> m_fallbackCleanupList; // 0x18
	private static bool isFallbackListDirty; // 0x20

	// Methods

	// RVA: 0x150CFE8 Offset: 0x150CFE8 VA: 0x150CFE8
	private static void .cctor() { }

	// RVA: 0x150D19C Offset: 0x150D19C VA: 0x150D19C
	private static void OnPreRender(Camera cam) { }

	// RVA: 0x150D43C Offset: 0x150D43C VA: 0x150D43C
	private static void OnPreRenderCanvas() { }

	// RVA: 0x150D4CC Offset: 0x150D4CC VA: 0x150D4CC
	public static Material GetStencilMaterial(Material baseMaterial, int stencilID) { }

	// RVA: 0x150D86C Offset: 0x150D86C VA: 0x150D86C
	public static void ReleaseStencilMaterial(Material stencilMaterial) { }

	// RVA: 0x150DAD0 Offset: 0x150DAD0 VA: 0x150DAD0
	public static Material GetBaseMaterial(Material stencilMaterial) { }

	// RVA: 0x150DC28 Offset: 0x150DC28 VA: 0x150DC28
	public static Material SetStencil(Material material, int stencilID) { }

	// RVA: 0x150DD14 Offset: 0x150DD14 VA: 0x150DD14
	public static void AddMaskingMaterial(Material baseMaterial, Material stencilMaterial, int stencilID) { }

	// RVA: 0x150DF3C Offset: 0x150DF3C VA: 0x150DF3C
	public static void RemoveStencilMaterial(Material stencilMaterial) { }

	// RVA: 0x150E084 Offset: 0x150E084 VA: 0x150E084
	public static void ReleaseBaseMaterial(Material baseMaterial) { }

	// RVA: 0x150E708 Offset: 0x150E708 VA: 0x150E708
	public static void ClearMaterials() { }

	// RVA: 0x150E8B0 Offset: 0x150E8B0 VA: 0x150E8B0
	public static int GetStencilID(GameObject obj) { }

	// RVA: 0x150ED14 Offset: 0x150ED14 VA: 0x150ED14
	public static Material GetMaterialForRendering(MaskableGraphic graphic, Material baseMaterial) { }

	// RVA: 0x150EB98 Offset: 0x150EB98 VA: 0x150EB98
	private static Transform FindRootSortOverrideCanvas(Transform start) { }

	// RVA: 0x150EEE4 Offset: 0x150EEE4 VA: 0x150EEE4
	public static Material GetFallbackMaterial(Material sourceMaterial, Material targetMaterial) { }

	// RVA: 0x150F2AC Offset: 0x150F2AC VA: 0x150F2AC
	public static void AddFallbackMaterialReference(Material targetMaterial) { }

	// RVA: 0x150F3EC Offset: 0x150F3EC VA: 0x150F3EC
	public static void RemoveFallbackMaterialReference(Material targetMaterial) { }

	// RVA: 0x150D22C Offset: 0x150D22C VA: 0x150D22C
	public static void CleanupFallbackMaterials() { }

	// RVA: 0x150F570 Offset: 0x150F570 VA: 0x150F570
	public static void ReleaseFallbackMaterial(Material fallackMaterial) { }

	// RVA: 0x150F71C Offset: 0x150F71C VA: 0x150F71C
	public static void CopyMaterialPresetProperties(Material source, Material destination) { }
}

// Namespace: 
