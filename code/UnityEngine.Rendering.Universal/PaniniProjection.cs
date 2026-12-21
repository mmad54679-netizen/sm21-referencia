// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342873-342895

public sealed class PaniniProjection : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5788
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0015C Offset: 0xE0015C VA: 0xE0015C
	public ClampedFloatParameter distance; // 0x38
	[TooltipAttribute] // RVA: 0xE00194 Offset: 0xE00194 VA: 0xE00194
	public ClampedFloatParameter cropToFit; // 0x40

	// Methods

	// RVA: 0x2293520 Offset: 0x2293520 VA: 0x2293520 Slot: 8
	public bool IsActive() { }

	// RVA: 0x2293550 Offset: 0x2293550 VA: 0x2293550 Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x2293558 Offset: 0x2293558 VA: 0x2293558
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[VolumeComponentMenu] // RVA: 0xDFE740 Offset: 0xDFE740 VA: 0xDFE740
[Serializable]
