// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 344714-344765

public class AdditionalLightsShadowCasterPass : ScriptableRenderPass // TypeDefIndex: 5845
{
	// Fields
	public static int m_AdditionalShadowsBufferId; // 0x0
	public static int m_AdditionalShadowsIndicesId; // 0x4
	private bool m_UseStructuredBuffer; // 0x64
	private const int k_ShadowmapBufferBits = 16;
	private RenderTargetHandle m_AdditionalLightsShadowmap; // 0x68
	private RenderTexture m_AdditionalLightsShadowmapTexture; // 0x70
	private int m_ShadowmapWidth; // 0x78
	private int m_ShadowmapHeight; // 0x7C
	private ShadowSliceData[] m_AdditionalLightSlices; // 0x80
	private Matrix4x4[] m_AdditionalLightsWorldToShadow; // 0x88
	private Vector4[] m_AdditionalLightsShadowParams; // 0x90
	private ShaderInput.ShadowData[] m_AdditionalLightsShadowData; // 0x98
	private List<int> m_AdditionalShadowCastingLightIndices; // 0xA0
	private List<int> m_AdditionalShadowCastingLightIndicesMap; // 0xA8
	private bool m_SupportsBoxFilterForShadows; // 0xB0
	private const string m_ProfilerTag = "Render Additional Shadows";
	private ProfilingSampler m_ProfilingSampler; // 0xB8

	// Methods

	// RVA: 0x1BB5FC0 Offset: 0x1BB5FC0 VA: 0x1BB5FC0
	public void .ctor(RenderPassEvent evt) { }

	// RVA: 0x1BB7DF8 Offset: 0x1BB7DF8 VA: 0x1BB7DF8
	public bool Setup(ref RenderingData renderingData) { }

	// RVA: 0x1BB988C Offset: 0x1BB988C VA: 0x1BB988C Slot: 4
	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	// RVA: 0x1BB9974 Offset: 0x1BB9974 VA: 0x1BB9974 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BB9EC8 Offset: 0x1BB9EC8 VA: 0x1BB9EC8 Slot: 5
	public override void FrameCleanup(CommandBuffer cmd) { }

	// RVA: 0x1BB96B0 Offset: 0x1BB96B0 VA: 0x1BB96B0
	private void Clear() { }

	// RVA: 0x1BB99A8 Offset: 0x1BB99A8 VA: 0x1BB99A8
	private void RenderAdditionalShadowmapAtlas(ref ScriptableRenderContext context, ref CullingResults cullResults, ref LightData lightData, ref ShadowData shadowData) { }

	// RVA: 0x1BB9F98 Offset: 0x1BB9F98 VA: 0x1BB9F98
	private void SetupAdditionalLightsShadowReceiverConstants(CommandBuffer cmd, ref ShadowData shadowData, bool softShadows) { }

	// RVA: 0x1BB9720 Offset: 0x1BB9720 VA: 0x1BB9720
	private bool IsValidShadowCastingLight(ref LightData lightData, int i) { }
}

// Namespace: 
