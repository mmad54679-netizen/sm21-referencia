// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342995-343023

public sealed class Vignette : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5794
{
	// Fields
	[TooltipAttribute] // RVA: 0xE00434 Offset: 0xE00434 VA: 0xE00434
	public ColorParameter color; // 0x38
	[TooltipAttribute] // RVA: 0xE0046C Offset: 0xE0046C VA: 0xE0046C
	public Vector2Parameter center; // 0x40
	[TooltipAttribute] // RVA: 0xE004A4 Offset: 0xE004A4 VA: 0xE004A4
	public ClampedFloatParameter intensity; // 0x48
	[TooltipAttribute] // RVA: 0xE004DC Offset: 0xE004DC VA: 0xE004DC
	public ClampedFloatParameter smoothness; // 0x50
	[TooltipAttribute] // RVA: 0xE00514 Offset: 0xE00514 VA: 0xE00514
	public BoolParameter rounded; // 0x58

	// Methods

	// RVA: 0x22A2688 Offset: 0x22A2688 VA: 0x22A2688 Slot: 8
	public bool IsActive() { }

	// RVA: 0x22A26B8 Offset: 0x22A26B8 VA: 0x22A26B8 Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x22A26C0 Offset: 0x22A26C0 VA: 0x22A26C0
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[VolumeComponentMenu] // RVA: 0xDFE820 Offset: 0xDFE820 VA: 0xDFE820
[Serializable]
