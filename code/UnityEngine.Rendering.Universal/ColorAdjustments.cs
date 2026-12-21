// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342555-342583

public sealed class ColorAdjustments : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5772
{
	// Fields
	[TooltipAttribute] // RVA: 0xDFF9EC Offset: 0xDFF9EC VA: 0xDFF9EC
	public FloatParameter postExposure; // 0x38
	[TooltipAttribute] // RVA: 0xDFFA24 Offset: 0xDFFA24 VA: 0xDFFA24
	public ClampedFloatParameter contrast; // 0x40
	[TooltipAttribute] // RVA: 0xDFFA5C Offset: 0xDFFA5C VA: 0xDFFA5C
	public ColorParameter colorFilter; // 0x48
	[TooltipAttribute] // RVA: 0xDFFA94 Offset: 0xDFFA94 VA: 0xDFFA94
	public ClampedFloatParameter hueShift; // 0x50
	[TooltipAttribute] // RVA: 0xDFFACC Offset: 0xDFFACC VA: 0xDFFACC
	public ClampedFloatParameter saturation; // 0x58

	// Methods

	// RVA: 0x1BB4560 Offset: 0x1BB4560 VA: 0x1BB4560 Slot: 8
	public bool IsActive() { }

	// RVA: 0x1BB4638 Offset: 0x1BB4638 VA: 0x1BB4638 Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x1BB4640 Offset: 0x1BB4640 VA: 0x1BB4640
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[VolumeComponentMenu] // RVA: 0xDFE580 Offset: 0xDFE580 VA: 0xDFE580
[Serializable]
