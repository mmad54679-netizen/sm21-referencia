// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342929-342951

public sealed class SplitToning : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5790
{
	// Fields
	[TooltipAttribute] // RVA: 0xE00354 Offset: 0xE00354 VA: 0xE00354
	public ColorParameter shadows; // 0x38
	[TooltipAttribute] // RVA: 0xE0038C Offset: 0xE0038C VA: 0xE0038C
	public ColorParameter highlights; // 0x40
	[TooltipAttribute] // RVA: 0xE003C4 Offset: 0xE003C4 VA: 0xE003C4
	public ClampedFloatParameter balance; // 0x48

	// Methods

	// RVA: 0x229C728 Offset: 0x229C728 VA: 0x229C728 Slot: 8
	public bool IsActive() { }

	// RVA: 0x229C7BC Offset: 0x229C7BC VA: 0x229C7BC Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x229C7C4 Offset: 0x229C7C4 VA: 0x229C7C4
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
