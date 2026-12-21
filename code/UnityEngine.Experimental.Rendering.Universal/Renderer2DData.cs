// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346419-346521

public class Renderer2DData : ScriptableRendererData // TypeDefIndex: 5883
{
	// Fields
	[SerializeField] // RVA: 0xE00E60 Offset: 0xE00E60 VA: 0xE00E60
	private TransparencySortMode m_TransparencySortMode; // 0x30
	[SerializeField] // RVA: 0xE00E70 Offset: 0xE00E70 VA: 0xE00E70
	private Vector3 m_TransparencySortAxis; // 0x34
	[SerializeField] // RVA: 0xE00E80 Offset: 0xE00E80 VA: 0xE00E80
	private float m_HDREmulationScale; // 0x40
	[SerializeField] // RVA: 0xE00E90 Offset: 0xE00E90 VA: 0xE00E90
	[FormerlySerializedAsAttribute] // RVA: 0xE00E90 Offset: 0xE00E90 VA: 0xE00E90
	private Light2DBlendStyle[] m_LightBlendStyles; // 0x48
	[SerializeField] // RVA: 0xE00EDC Offset: 0xE00EDC VA: 0xE00EDC
	private bool m_UseDepthStencilBuffer; // 0x50
	[SerializeField] // RVA: 0xE00EEC Offset: 0xE00EEC VA: 0xE00EEC
	[ReloadAttribute] // RVA: 0xE00EEC Offset: 0xE00EEC VA: 0xE00EEC
	private Shader m_ShapeLightShader; // 0x58
	[SerializeField] // RVA: 0xE00F3C Offset: 0xE00F3C VA: 0xE00F3C
	[ReloadAttribute] // RVA: 0xE00F3C Offset: 0xE00F3C VA: 0xE00F3C
	private Shader m_ShapeLightVolumeShader; // 0x60
	[SerializeField] // RVA: 0xE00F8C Offset: 0xE00F8C VA: 0xE00F8C
	[ReloadAttribute] // RVA: 0xE00F8C Offset: 0xE00F8C VA: 0xE00F8C
	private Shader m_PointLightShader; // 0x68
	[SerializeField] // RVA: 0xE00FDC Offset: 0xE00FDC VA: 0xE00FDC
	[ReloadAttribute] // RVA: 0xE00FDC Offset: 0xE00FDC VA: 0xE00FDC
	private Shader m_PointLightVolumeShader; // 0x70
	[SerializeField] // RVA: 0xE0102C Offset: 0xE0102C VA: 0xE0102C
	[ReloadAttribute] // RVA: 0xE0102C Offset: 0xE0102C VA: 0xE0102C
	private Shader m_BlitShader; // 0x78
	[SerializeField] // RVA: 0xE0107C Offset: 0xE0107C VA: 0xE0107C
	[ReloadAttribute] // RVA: 0xE0107C Offset: 0xE0107C VA: 0xE0107C
	private Shader m_ShadowGroupShader; // 0x80
	[SerializeField] // RVA: 0xE010CC Offset: 0xE010CC VA: 0xE010CC
	[ReloadAttribute] // RVA: 0xE010CC Offset: 0xE010CC VA: 0xE010CC
	private Shader m_RemoveSelfShadowShader; // 0x88
	[SerializeField] // RVA: 0xE0111C Offset: 0xE0111C VA: 0xE0111C
	[ReloadAttribute] // RVA: 0xE0111C Offset: 0xE0111C VA: 0xE0111C
	private PostProcessData m_PostProcessData; // 0x90

	// Properties
	public float hdrEmulationScale { get; }
	public Light2DBlendStyle[] lightBlendStyles { get; }
	internal bool useDepthStencilBuffer { get; }
	internal Shader shapeLightShader { get; }
	internal Shader shapeLightVolumeShader { get; }
	internal Shader pointLightShader { get; }
	internal Shader pointLightVolumeShader { get; }
	internal Shader blitShader { get; }
	internal Shader shadowGroupShader { get; }
	internal Shader removeSelfShadowShader { get; }
	internal PostProcessData postProcessData { get; }
	internal TransparencySortMode transparencySortMode { get; }
	internal Vector3 transparencySortAxis { get; }

	// Methods

	// RVA: 0x1C30BE8 Offset: 0x1C30BE8 VA: 0x1C30BE8
	public float get_hdrEmulationScale() { }

	// RVA: 0x1C30BF0 Offset: 0x1C30BF0 VA: 0x1C30BF0
	public Light2DBlendStyle[] get_lightBlendStyles() { }

	// RVA: 0x1C30BF8 Offset: 0x1C30BF8 VA: 0x1C30BF8
	internal bool get_useDepthStencilBuffer() { }

	// RVA: 0x1C30C00 Offset: 0x1C30C00 VA: 0x1C30C00
	internal Shader get_shapeLightShader() { }

	// RVA: 0x1C30C08 Offset: 0x1C30C08 VA: 0x1C30C08
	internal Shader get_shapeLightVolumeShader() { }

	// RVA: 0x1C30C10 Offset: 0x1C30C10 VA: 0x1C30C10
	internal Shader get_pointLightShader() { }

	// RVA: 0x1C30C18 Offset: 0x1C30C18 VA: 0x1C30C18
	internal Shader get_pointLightVolumeShader() { }

	// RVA: 0x1C30C20 Offset: 0x1C30C20 VA: 0x1C30C20
	internal Shader get_blitShader() { }

	// RVA: 0x1C30C28 Offset: 0x1C30C28 VA: 0x1C30C28
	internal Shader get_shadowGroupShader() { }

	// RVA: 0x1C30C30 Offset: 0x1C30C30 VA: 0x1C30C30
	internal Shader get_removeSelfShadowShader() { }

	// RVA: 0x1C30C38 Offset: 0x1C30C38 VA: 0x1C30C38
	internal PostProcessData get_postProcessData() { }

	// RVA: 0x1C30C40 Offset: 0x1C30C40 VA: 0x1C30C40
	internal TransparencySortMode get_transparencySortMode() { }

	// RVA: 0x1C30C48 Offset: 0x1C30C48 VA: 0x1C30C48
	internal Vector3 get_transparencySortAxis() { }

	// RVA: 0x1C30C54 Offset: 0x1C30C54 VA: 0x1C30C54 Slot: 4
	protected override ScriptableRenderer Create() { }

	// RVA: 0x1C30CB4 Offset: 0x1C30CB4 VA: 0x1C30CB4
	public void .ctor() { }
}

// Namespace: 
