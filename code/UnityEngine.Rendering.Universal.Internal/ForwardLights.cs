// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 344656-344699

public class ForwardLights // TypeDefIndex: 5843
{
	// Fields
	private int m_AdditionalLightsBufferId; // 0x10
	private int m_AdditionalLightsIndicesId; // 0x14
	private const string k_SetupLightConstants = "Setup Light Constants";
	private MixedLightingSetup m_MixedLightingSetup; // 0x18
	private Vector4 k_DefaultLightPosition; // 0x1C
	private Vector4 k_DefaultLightColor; // 0x2C
	private Vector4 k_DefaultLightAttenuation; // 0x3C
	private Vector4 k_DefaultLightSpotDirection; // 0x4C
	private Vector4 k_DefaultLightsProbeChannel; // 0x5C
	private Vector4[] m_AdditionalLightPositions; // 0x70
	private Vector4[] m_AdditionalLightColors; // 0x78
	private Vector4[] m_AdditionalLightAttenuations; // 0x80
	private Vector4[] m_AdditionalLightSpotDirections; // 0x88
	private Vector4[] m_AdditionalLightOcclusionProbeChannels; // 0x90
	private bool m_UseStructuredBuffer; // 0x98

	// Methods

	// RVA: 0x1BB6B58 Offset: 0x1BB6B58 VA: 0x1BB6B58
	public void .ctor() { }

	// RVA: 0x1BB8F88 Offset: 0x1BB8F88 VA: 0x1BB8F88
	public void Setup(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BBCFF8 Offset: 0x1BBCFF8 VA: 0x1BBCFF8
	private void InitializeLightConstants(NativeArray<VisibleLight> lights, int lightIndex, out Vector4 lightPos, out Vector4 lightColor, out Vector4 lightAttenuation, out Vector4 lightSpotDir, out Vector4 lightOcclusionProbeChannel) { }

	// RVA: 0x1BBCFB4 Offset: 0x1BBCFB4 VA: 0x1BBCFB4
	private void SetupShaderLightConstants(CommandBuffer cmd, ref RenderingData renderingData) { }

	// RVA: 0x1BBD5A8 Offset: 0x1BBD5A8 VA: 0x1BBD5A8
	private void SetupMainLightConstants(CommandBuffer cmd, ref LightData lightData) { }

	// RVA: 0x1BBD68C Offset: 0x1BBD68C VA: 0x1BBD68C
	private void SetupAdditionalLightConstants(CommandBuffer cmd, ref RenderingData renderingData) { }

	// RVA: 0x1BBDB1C Offset: 0x1BBDB1C VA: 0x1BBDB1C
	private int SetupPerObjectLightIndices(CullingResults cullResults, ref LightData lightData) { }
}

// Namespace: 
