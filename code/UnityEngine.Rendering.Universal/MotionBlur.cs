// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342826-342851

public sealed class MotionBlur : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5785
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0007C Offset: 0xE0007C VA: 0xE0007C
	public MotionBlurModeParameter mode; // 0x38
	[TooltipAttribute] // RVA: 0xE000B4 Offset: 0xE000B4 VA: 0xE000B4
	public MotionBlurQualityParameter quality; // 0x40
	[TooltipAttribute] // RVA: 0xE000EC Offset: 0xE000EC VA: 0xE000EC
	public ClampedFloatParameter intensity; // 0x48
	[TooltipAttribute] // RVA: 0xE00124 Offset: 0xE00124 VA: 0xE00124
	public ClampedFloatParameter clamp; // 0x50

	// Methods

	// RVA: 0x22932CC Offset: 0x22932CC VA: 0x22932CC Slot: 8
	public bool IsActive() { }

	// RVA: 0x2293350 Offset: 0x2293350 VA: 0x2293350 Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x2293358 Offset: 0x2293358 VA: 0x2293358
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[Serializable]
