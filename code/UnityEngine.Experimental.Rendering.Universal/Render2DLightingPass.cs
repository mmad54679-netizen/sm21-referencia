// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 345963-345989

internal class Render2DLightingPass : ScriptableRenderPass // TypeDefIndex: 5876
{
	// Fields
	private static SortingLayer[] s_SortingLayers; // 0x0
	private Renderer2DData m_Renderer2DData; // 0x68
	private static readonly ShaderTagId k_CombinedRenderingPassNameOld; // 0x8
	private static readonly ShaderTagId k_CombinedRenderingPassName; // 0xC
	private static readonly ShaderTagId k_NormalsRenderingPassName; // 0x10
	private static readonly ShaderTagId k_LegacyPassName; // 0x14
	private static readonly List<ShaderTagId> k_ShaderTags; // 0x18

	// Methods

	// RVA: 0x1C2CDE8 Offset: 0x1C2CDE8 VA: 0x1C2CDE8
	public void .ctor(Renderer2DData rendererData) { }

	// RVA: 0x1C2CEA8 Offset: 0x1C2CEA8 VA: 0x1C2CEA8
	public void GetTransparencySortingMode(Camera camera, ref SortingSettings sortingSettings) { }

	// RVA: 0x1C2CF74 Offset: 0x1C2CF74 VA: 0x1C2CF74 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1C2F168 Offset: 0x1C2F168 VA: 0x1C2F168
	private static void .cctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
