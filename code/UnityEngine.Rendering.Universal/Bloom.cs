// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342462-342496

public sealed class Bloom : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5769
{
	// Fields
	[TooltipAttribute] // RVA: 0xDFF5FC Offset: 0xDFF5FC VA: 0xDFF5FC
	public MinFloatParameter threshold; // 0x38
	[TooltipAttribute] // RVA: 0xDFF634 Offset: 0xDFF634 VA: 0xDFF634
	public MinFloatParameter intensity; // 0x40
	[TooltipAttribute] // RVA: 0xDFF66C Offset: 0xDFF66C VA: 0xDFF66C
	public ClampedFloatParameter scatter; // 0x48
	[TooltipAttribute] // RVA: 0xDFF6A4 Offset: 0xDFF6A4 VA: 0xDFF6A4
	public MinFloatParameter clamp; // 0x50
	[TooltipAttribute] // RVA: 0xDFF6DC Offset: 0xDFF6DC VA: 0xDFF6DC
	public ColorParameter tint; // 0x58
	[TooltipAttribute] // RVA: 0xDFF714 Offset: 0xDFF714 VA: 0xDFF714
	public BoolParameter highQualityFiltering; // 0x60
	[TooltipAttribute] // RVA: 0xDFF74C Offset: 0xDFF74C VA: 0xDFF74C
	public TextureParameter dirtTexture; // 0x68
	[TooltipAttribute] // RVA: 0xDFF784 Offset: 0xDFF784 VA: 0xDFF784
	public MinFloatParameter dirtIntensity; // 0x70

	// Methods

	// RVA: 0x1BB38BC Offset: 0x1BB38BC VA: 0x1BB38BC Slot: 8
	public bool IsActive() { }

	// RVA: 0x1BB38EC Offset: 0x1BB38EC VA: 0x1BB38EC Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x1BB38F4 Offset: 0x1BB38F4 VA: 0x1BB38F4
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[VolumeComponentMenu] // RVA: 0xDFE4D8 Offset: 0xDFE4D8 VA: 0xDFE4D8
[Serializable]
