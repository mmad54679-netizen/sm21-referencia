// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 279947-280020

public struct DrawingSettings : IEquatable<DrawingSettings> // TypeDefIndex: 4274
{
	// Fields
	public static readonly int maxShaderPasses; // 0x0
	private SortingSettings m_SortingSettings; // 0x0
	[FixedBufferAttribute] // RVA: 0xDB4004 Offset: 0xDB4004 VA: 0xDB4004
	internal DrawingSettings.<shaderPassNames>e__FixedBuffer shaderPassNames; // 0xE0
	private PerObjectData m_PerObjectData; // 0x120
	private DrawRendererFlags m_Flags; // 0x124
	private int m_OverrideMaterialInstanceId; // 0x128
	private int m_OverrideMaterialPassIndex; // 0x12C
	private int m_MainLightIndex; // 0x130
	private int m_UseSrpBatcher; // 0x134

	// Properties
	public SortingSettings sortingSettings { get; set; }
	public PerObjectData perObjectData { set; }
	public bool enableDynamicBatching { set; }
	public bool enableInstancing { set; }
	public Material overrideMaterial { set; }
	public int overrideMaterialPassIndex { set; }
	public int mainLightIndex { set; }

	// Methods

	// RVA: 0xF54368 Offset: 0xF54368 VA: 0xF54368
	public void .ctor(ShaderTagId shaderPassName, SortingSettings sortingSettings) { }

	// RVA: 0xF543BC Offset: 0xF543BC VA: 0xF543BC
	public SortingSettings get_sortingSettings() { }

	// RVA: 0xF543CC Offset: 0xF543CC VA: 0xF543CC
	public void set_sortingSettings(SortingSettings value) { }

	// RVA: 0xF543E8 Offset: 0xF543E8 VA: 0xF543E8
	public void set_perObjectData(PerObjectData value) { }

	// RVA: 0xF543F0 Offset: 0xF543F0 VA: 0xF543F0
	public void set_enableDynamicBatching(bool value) { }

	// RVA: 0xF5440C Offset: 0xF5440C VA: 0xF5440C
	public void set_enableInstancing(bool value) { }

	// RVA: 0xF54428 Offset: 0xF54428 VA: 0xF54428
	public void set_overrideMaterial(Material value) { }

	// RVA: 0xF54460 Offset: 0xF54460 VA: 0xF54460
	public void set_overrideMaterialPassIndex(int value) { }

	// RVA: 0xF54468 Offset: 0xF54468 VA: 0xF54468
	public void set_mainLightIndex(int value) { }

	// RVA: 0xF54470 Offset: 0xF54470 VA: 0xF54470
	public ShaderTagId GetShaderPassName(int index) { }

	// RVA: 0xF5448C Offset: 0xF5448C VA: 0xF5448C
	public void SetShaderPassName(int index, ShaderTagId shaderPassName) { }

	// RVA: 0xF54498 Offset: 0xF54498 VA: 0xF54498 Slot: 4
	public bool Equals(DrawingSettings other) { }

	// RVA: 0xF544D8 Offset: 0xF544D8 VA: 0xF544D8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF544E0 Offset: 0xF544E0 VA: 0xF544E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22FA184 Offset: 0x22FA184 VA: 0x22FA184
	private static void .cctor() { }
}

// Namespace: 
[UnsafeValueTypeAttribute] // RVA: 0xDB1470 Offset: 0xDB1470 VA: 0xDB1470
[CompilerGeneratedAttribute] // RVA: 0xDB1470 Offset: 0xDB1470 VA: 0xDB1470
