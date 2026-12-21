// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346758-346809

public class RenderObjectsPass : ScriptableRenderPass // TypeDefIndex: 5891
{
	// Fields
	private RenderQueueType renderQueueType; // 0x64
	private FilteringSettings m_FilteringSettings; // 0x68
	private RenderObjects.CustomCameraSettings m_CameraSettings; // 0x80
	private string m_ProfilerTag; // 0x88
	private ProfilingSampler m_ProfilingSampler; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE0120C Offset: 0xE0120C VA: 0xE0120C
	private Material <overrideMaterial>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE0121C Offset: 0xE0121C VA: 0xE0121C
	private int <overrideMaterialPassIndex>k__BackingField; // 0xA0
	private List<ShaderTagId> m_ShaderTagIdList; // 0xA8
	private RenderStateBlock m_RenderStateBlock; // 0xB0

	// Properties
	public Material overrideMaterial { get; set; }
	public int overrideMaterialPassIndex { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE01E60 Offset: 0xE01E60 VA: 0xE01E60
	// RVA: 0x1C2FA54 Offset: 0x1C2FA54 VA: 0x1C2FA54
	public Material get_overrideMaterial() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E70 Offset: 0xE01E70 VA: 0xE01E70
	// RVA: 0x1C2FA5C Offset: 0x1C2FA5C VA: 0x1C2FA5C
	public void set_overrideMaterial(Material value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E80 Offset: 0xE01E80 VA: 0xE01E80
	// RVA: 0x1C2FA64 Offset: 0x1C2FA64 VA: 0x1C2FA64
	public int get_overrideMaterialPassIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E90 Offset: 0xE01E90 VA: 0xE01E90
	// RVA: 0x1C2FA6C Offset: 0x1C2FA6C VA: 0x1C2FA6C
	public void set_overrideMaterialPassIndex(int value) { }

	// RVA: 0x1C2F728 Offset: 0x1C2F728 VA: 0x1C2F728
	public void SetDetphState(bool writeEnabled, CompareFunction function = 2) { }

	// RVA: 0x1C2F798 Offset: 0x1C2F798 VA: 0x1C2F798
	public void SetStencilState(int reference, CompareFunction compareFunction, StencilOp passOp, StencilOp failOp, StencilOp zFailOp) { }

	// RVA: 0x1C2F450 Offset: 0x1C2F450 VA: 0x1C2F450
	public void .ctor(string profilerTag, RenderPassEvent renderPassEvent, string[] shaderTags, RenderQueueType renderQueueType, int layerMask, RenderObjects.CustomCameraSettings cameraSettings) { }

	// RVA: 0x1C2FA74 Offset: 0x1C2FA74 VA: 0x1C2FA74 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
[MovedFromAttribute] // RVA: 0xDFF158 Offset: 0xDFF158 VA: 0xDFF158
