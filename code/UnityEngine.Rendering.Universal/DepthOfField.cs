// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342647-342686

public sealed class DepthOfField : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5776
{
	// Fields
	[TooltipAttribute] // RVA: 0xDFFB74 Offset: 0xDFFB74 VA: 0xDFFB74
	public DepthOfFieldModeParameter mode; // 0x38
	[TooltipAttribute] // RVA: 0xDFFBAC Offset: 0xDFFBAC VA: 0xDFFBAC
	public MinFloatParameter gaussianStart; // 0x40
	[TooltipAttribute] // RVA: 0xDFFBE4 Offset: 0xDFFBE4 VA: 0xDFFBE4
	public MinFloatParameter gaussianEnd; // 0x48
	[TooltipAttribute] // RVA: 0xDFFC1C Offset: 0xDFFC1C VA: 0xDFFC1C
	public ClampedFloatParameter gaussianMaxRadius; // 0x50
	[TooltipAttribute] // RVA: 0xDFFC54 Offset: 0xDFFC54 VA: 0xDFFC54
	public BoolParameter highQualitySampling; // 0x58
	[TooltipAttribute] // RVA: 0xDFFC8C Offset: 0xDFFC8C VA: 0xDFFC8C
	public MinFloatParameter focusDistance; // 0x60
	[TooltipAttribute] // RVA: 0xDFFCC4 Offset: 0xDFFCC4 VA: 0xDFFCC4
	public ClampedFloatParameter aperture; // 0x68
	[TooltipAttribute] // RVA: 0xDFFCFC Offset: 0xDFFCFC VA: 0xDFFCFC
	public ClampedFloatParameter focalLength; // 0x70
	[TooltipAttribute] // RVA: 0xDFFD34 Offset: 0xDFFD34 VA: 0xDFFD34
	public ClampedIntParameter bladeCount; // 0x78
	[TooltipAttribute] // RVA: 0xDFFD6C Offset: 0xDFFD6C VA: 0xDFFD6C
	public ClampedFloatParameter bladeCurvature; // 0x80
	[TooltipAttribute] // RVA: 0xDFFDA4 Offset: 0xDFFDA4 VA: 0xDFFDA4
	public ClampedFloatParameter bladeRotation; // 0x88

	// Methods

	// RVA: 0x1BB51E8 Offset: 0x1BB51E8 VA: 0x1BB51E8 Slot: 8
	public bool IsActive() { }

	// RVA: 0x1BB526C Offset: 0x1BB526C VA: 0x1BB526C Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x1BB5274 Offset: 0x1BB5274 VA: 0x1BB5274
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[Serializable]
