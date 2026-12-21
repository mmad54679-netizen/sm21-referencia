// namespace: UnityEngine.Experimental.Rendering
// kind: struct
// source: dump.cs lines 309056-309088

public struct RendererList // TypeDefIndex: 5015
{
	// Fields
	private static readonly ShaderTagId s_EmptyName; // 0x0
	public static readonly RendererList nullRendererList; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xDF51BC Offset: 0xDF51BC VA: 0xDF51BC
	private bool <isValid>k__BackingField; // 0x0
	public CullingResults cullingResult; // 0x8
	public DrawingSettings drawSettings; // 0x18
	public FilteringSettings filteringSettings; // 0x150
	public Nullable<RenderStateBlock> stateBlock; // 0x168

	// Properties
	public bool isValid { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF588C Offset: 0xDF588C VA: 0xDF588C
	// RVA: 0xF4219C Offset: 0xF4219C VA: 0xF4219C
	public bool get_isValid() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF589C Offset: 0xDF589C VA: 0xDF589C
	// RVA: 0xF421A4 Offset: 0xF421A4 VA: 0xF421A4
	private void set_isValid(bool value) { }

	// RVA: 0x1BE2390 Offset: 0x1BE2390 VA: 0x1BE2390
	public static RendererList Create(in RendererListDesc desc) { }

	// RVA: 0x1BE3110 Offset: 0x1BE3110 VA: 0x1BE3110
	private static void .cctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering
