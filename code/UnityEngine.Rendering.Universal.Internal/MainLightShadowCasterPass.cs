// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 345045-345089

public class MainLightShadowCasterPass : ScriptableRenderPass // TypeDefIndex: 5854
{
	// Fields
	private const int k_MaxCascades = 4;
	private const int k_ShadowmapBufferBits = 16;
	private int m_ShadowmapWidth; // 0x64
	private int m_ShadowmapHeight; // 0x68
	private int m_ShadowCasterCascadesCount; // 0x6C
	private bool m_SupportsBoxFilterForShadows; // 0x70
	private RenderTargetHandle m_MainLightShadowmap; // 0x74
	private RenderTexture m_MainLightShadowmapTexture; // 0x78
	private Matrix4x4[] m_MainLightShadowMatrices; // 0x80
	private ShadowSliceData[] m_CascadeSlices; // 0x88
	private Vector4[] m_CascadeSplitDistances; // 0x90
	private const string m_ProfilerTag = "Render Main Shadowmap";
	private ProfilingSampler m_ProfilingSampler; // 0x98

	// Methods

	// RVA: 0x1BB5D28 Offset: 0x1BB5D28 VA: 0x1BB5D28
	public void .ctor(RenderPassEvent evt) { }

	// RVA: 0x1BB7B40 Offset: 0x1BB7B40 VA: 0x1BB7B40
	public bool Setup(ref RenderingData renderingData) { }

	// RVA: 0x1BBDEA4 Offset: 0x1BBDEA4 VA: 0x1BBDEA4 Slot: 4
	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	// RVA: 0x1BBDF8C Offset: 0x1BBDF8C VA: 0x1BBDF8C Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BBE480 Offset: 0x1BBE480 VA: 0x1BBE480 Slot: 5
	public override void FrameCleanup(CommandBuffer cmd) { }

	// RVA: 0x1BBDD08 Offset: 0x1BBDD08 VA: 0x1BBDD08
	private void Clear() { }

	// RVA: 0x1BBDFB8 Offset: 0x1BBDFB8 VA: 0x1BBDFB8
	private void RenderMainLightCascadeShadowmap(ref ScriptableRenderContext context, ref CullingResults cullResults, ref LightData lightData, ref ShadowData shadowData) { }

	// RVA: 0x1BBE550 Offset: 0x1BBE550 VA: 0x1BBE550
	private void SetupMainLightShadowReceiverConstants(CommandBuffer cmd, VisibleLight shadowLight, bool softShadows) { }
}

// Namespace: 
