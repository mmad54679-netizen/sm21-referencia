// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 280217-280311

public abstract class RenderPipelineAsset : ScriptableObject // TypeDefIndex: 4283
{
	// Properties
	public virtual string[] renderingLayerMaskNames { get; }
	public virtual Material defaultMaterial { get; }
	public virtual Shader autodeskInteractiveShader { get; }
	public virtual Shader autodeskInteractiveTransparentShader { get; }
	public virtual Shader autodeskInteractiveMaskedShader { get; }
	public virtual Shader terrainDetailLitShader { get; }
	public virtual Shader terrainDetailGrassShader { get; }
	public virtual Shader terrainDetailGrassBillboardShader { get; }
	public virtual Material defaultParticleMaterial { get; }
	public virtual Material defaultLineMaterial { get; }
	public virtual Material defaultTerrainMaterial { get; }
	public virtual Material defaultUIMaterial { get; }
	public virtual Material defaultUIOverdrawMaterial { get; }
	public virtual Material defaultUIETC1SupportedMaterial { get; }
	public virtual Material default2DMaterial { get; }
	public virtual Shader defaultShader { get; }
	public virtual Shader defaultSpeedTree7Shader { get; }
	public virtual Shader defaultSpeedTree8Shader { get; }

	// Methods

	// RVA: 0x22FB208 Offset: 0x22FB208 VA: 0x22FB208
	internal RenderPipeline InternalCreatePipeline() { }

	// RVA: 0x22FB4F8 Offset: 0x22FB4F8 VA: 0x22FB4F8 Slot: 4
	public virtual string[] get_renderingLayerMaskNames() { }

	// RVA: 0x22FB500 Offset: 0x22FB500 VA: 0x22FB500 Slot: 5
	public virtual Material get_defaultMaterial() { }

	// RVA: 0x22FB508 Offset: 0x22FB508 VA: 0x22FB508 Slot: 6
	public virtual Shader get_autodeskInteractiveShader() { }

	// RVA: 0x22FB510 Offset: 0x22FB510 VA: 0x22FB510 Slot: 7
	public virtual Shader get_autodeskInteractiveTransparentShader() { }

	// RVA: 0x22FB518 Offset: 0x22FB518 VA: 0x22FB518 Slot: 8
	public virtual Shader get_autodeskInteractiveMaskedShader() { }

	// RVA: 0x22FB520 Offset: 0x22FB520 VA: 0x22FB520 Slot: 9
	public virtual Shader get_terrainDetailLitShader() { }

	// RVA: 0x22FB528 Offset: 0x22FB528 VA: 0x22FB528 Slot: 10
	public virtual Shader get_terrainDetailGrassShader() { }

	// RVA: 0x22FB530 Offset: 0x22FB530 VA: 0x22FB530 Slot: 11
	public virtual Shader get_terrainDetailGrassBillboardShader() { }

	// RVA: 0x22FB538 Offset: 0x22FB538 VA: 0x22FB538 Slot: 12
	public virtual Material get_defaultParticleMaterial() { }

	// RVA: 0x22FB540 Offset: 0x22FB540 VA: 0x22FB540 Slot: 13
	public virtual Material get_defaultLineMaterial() { }

	// RVA: 0x22FB548 Offset: 0x22FB548 VA: 0x22FB548 Slot: 14
	public virtual Material get_defaultTerrainMaterial() { }

	// RVA: 0x22FB550 Offset: 0x22FB550 VA: 0x22FB550 Slot: 15
	public virtual Material get_defaultUIMaterial() { }

	// RVA: 0x22FB558 Offset: 0x22FB558 VA: 0x22FB558 Slot: 16
	public virtual Material get_defaultUIOverdrawMaterial() { }

	// RVA: 0x22FB560 Offset: 0x22FB560 VA: 0x22FB560 Slot: 17
	public virtual Material get_defaultUIETC1SupportedMaterial() { }

	// RVA: 0x22FB568 Offset: 0x22FB568 VA: 0x22FB568 Slot: 18
	public virtual Material get_default2DMaterial() { }

	// RVA: 0x22FB570 Offset: 0x22FB570 VA: 0x22FB570 Slot: 19
	public virtual Shader get_defaultShader() { }

	// RVA: 0x22FB578 Offset: 0x22FB578 VA: 0x22FB578 Slot: 20
	public virtual Shader get_defaultSpeedTree7Shader() { }

	// RVA: 0x22FB580 Offset: 0x22FB580 VA: 0x22FB580 Slot: 21
	public virtual Shader get_defaultSpeedTree8Shader() { }

	// RVA: -1 Offset: -1 Slot: 22
	protected abstract RenderPipeline CreatePipeline();

	// RVA: 0x22FB588 Offset: 0x22FB588 VA: 0x22FB588 Slot: 23
	protected virtual void OnValidate() { }

	// RVA: 0x22FBADC Offset: 0x22FBADC VA: 0x22FBADC Slot: 24
	protected virtual void OnDisable() { }

	// RVA: 0x22FBB38 Offset: 0x22FBB38 VA: 0x22FBB38
	protected void .ctor() { }
}

// Namespace: UnityEngine.Rendering
