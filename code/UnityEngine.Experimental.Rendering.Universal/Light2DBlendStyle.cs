// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: struct
// source: dump.cs lines 345776-345805

public struct Light2DBlendStyle // TypeDefIndex: 5869
{
	// Fields
	[ObsoleteAttribute] // RVA: 0xE00D34 Offset: 0xE00D34 VA: 0xE00D34
	public bool enabled; // 0x0
	public string name; // 0x8
	[SerializeField] // RVA: 0xE00D6C Offset: 0xE00D6C VA: 0xE00D6C
	internal Light2DBlendStyle.TextureChannel maskTextureChannel; // 0x10
	[SerializeField] // RVA: 0xE00D7C Offset: 0xE00D7C VA: 0xE00D7C
	[RangeAttribute] // RVA: 0xE00D7C Offset: 0xE00D7C VA: 0xE00D7C
	internal float renderTextureScale; // 0x14
	[SerializeField] // RVA: 0xE00DC0 Offset: 0xE00DC0 VA: 0xE00DC0
	internal Light2DBlendStyle.BlendMode blendMode; // 0x18
	[SerializeField] // RVA: 0xE00DD0 Offset: 0xE00DD0 VA: 0xE00DD0
	internal Light2DBlendStyle.BlendFactors customBlendFactors; // 0x1C

	// Properties
	internal Vector2 blendFactors { get; }
	internal Light2DBlendStyle.MaskChannelFilter maskTextureChannelFilter { get; }

	// Methods

	// RVA: 0xF42B4C Offset: 0xF42B4C VA: 0xF42B4C
	internal Vector2 get_blendFactors() { }

	// RVA: 0xF42B54 Offset: 0xF42B54 VA: 0xF42B54
	internal Light2DBlendStyle.MaskChannelFilter get_maskTextureChannelFilter() { }
}

// Namespace: 
