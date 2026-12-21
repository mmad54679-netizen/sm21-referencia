// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342753-342781

public sealed class LensDistortion : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5781
{
	// Fields
	[TooltipAttribute] // RVA: 0xDFFEBC Offset: 0xDFFEBC VA: 0xDFFEBC
	public ClampedFloatParameter intensity; // 0x38
	[TooltipAttribute] // RVA: 0xDFFEF4 Offset: 0xDFFEF4 VA: 0xDFFEF4
	public ClampedFloatParameter xMultiplier; // 0x40
	[TooltipAttribute] // RVA: 0xDFFF2C Offset: 0xDFFF2C VA: 0xDFFF2C
	public ClampedFloatParameter yMultiplier; // 0x48
	[TooltipAttribute] // RVA: 0xDFFF64 Offset: 0xDFFF64 VA: 0xDFFF64
	public Vector2Parameter center; // 0x50
	[TooltipAttribute] // RVA: 0xDFFF9C Offset: 0xDFFF9C VA: 0xDFFF9C
	public ClampedFloatParameter scale; // 0x58

	// Methods

	// RVA: 0x2292E8C Offset: 0x2292E8C VA: 0x2292E8C Slot: 8
	public bool IsActive() { }

	// RVA: 0x2292F6C Offset: 0x2292F6C VA: 0x2292F6C Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x2292F74 Offset: 0x2292F74 VA: 0x2292F74
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[VolumeComponentMenu] // RVA: 0xDFE698 Offset: 0xDFE698 VA: 0xDFE698
[Serializable]
