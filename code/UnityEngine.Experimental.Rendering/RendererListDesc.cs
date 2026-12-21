// namespace: UnityEngine.Experimental.Rendering
// kind: struct
// source: dump.cs lines 309089-309160

public struct RendererListDesc // TypeDefIndex: 5016
{
	// Fields
	public SortingCriteria sortingCriteria; // 0x0
	public PerObjectData rendererConfiguration; // 0x4
	public RenderQueueRange renderQueueRange; // 0x8
	public Nullable<RenderStateBlock> stateBlock; // 0x10
	public Material overrideMaterial; // 0x80
	public bool excludeObjectMotionVectors; // 0x88
	public int layerMask; // 0x8C
	public int overrideMaterialPassIndex; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xDF51CC Offset: 0xDF51CC VA: 0xDF51CC
	private CullingResults <cullingResult>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xDF51DC Offset: 0xDF51DC VA: 0xDF51DC
	private Camera <camera>k__BackingField; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xDF51EC Offset: 0xDF51EC VA: 0xDF51EC
	private ShaderTagId <passName>k__BackingField; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xDF51FC Offset: 0xDF51FC VA: 0xDF51FC
	private ShaderTagId[] <passNames>k__BackingField; // 0xB8

	// Properties
	internal CullingResults cullingResult { get; set; }
	internal Camera camera { get; set; }
	internal ShaderTagId passName { get; set; }
	internal ShaderTagId[] passNames { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF58AC Offset: 0xDF58AC VA: 0xDF58AC
	// RVA: 0xF421EC Offset: 0xF421EC VA: 0xF421EC
	internal CullingResults get_cullingResult() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF58BC Offset: 0xDF58BC VA: 0xDF58BC
	// RVA: 0xF421F8 Offset: 0xF421F8 VA: 0xF421F8
	private void set_cullingResult(CullingResults value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF58CC Offset: 0xDF58CC VA: 0xDF58CC
	// RVA: 0xF42200 Offset: 0xF42200 VA: 0xF42200
	internal Camera get_camera() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF58DC Offset: 0xDF58DC VA: 0xDF58DC
	// RVA: 0xF42208 Offset: 0xF42208 VA: 0xF42208
	internal void set_camera(Camera value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF58EC Offset: 0xDF58EC VA: 0xDF58EC
	// RVA: 0xF42210 Offset: 0xF42210 VA: 0xF42210
	internal ShaderTagId get_passName() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF58FC Offset: 0xDF58FC VA: 0xDF58FC
	// RVA: 0xF42218 Offset: 0xF42218 VA: 0xF42218
	private void set_passName(ShaderTagId value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF590C Offset: 0xDF590C VA: 0xDF590C
	// RVA: 0xF42220 Offset: 0xF42220 VA: 0xF42220
	internal ShaderTagId[] get_passNames() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF591C Offset: 0xDF591C VA: 0xDF591C
	// RVA: 0xF42228 Offset: 0xF42228 VA: 0xF42228
	private void set_passNames(ShaderTagId[] value) { }

	// RVA: 0xF42230 Offset: 0xF42230 VA: 0xF42230
	public void .ctor(ShaderTagId passName, CullingResults cullingResult, Camera camera) { }

	// RVA: 0xF42294 Offset: 0xF42294 VA: 0xF42294
	public void .ctor(ShaderTagId[] passNames, CullingResults cullingResult, Camera camera) { }

	// RVA: 0xF4229C Offset: 0xF4229C VA: 0xF4229C
	public bool IsValid() { }
}

// Namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
[FlagsAttribute] // RVA: 0xDF41F4 Offset: 0xDF41F4 VA: 0xDF41F4
