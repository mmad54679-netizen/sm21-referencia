// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342497-342533

public sealed class ChannelMixer : VolumeComponent, IPostProcessComponent // TypeDefIndex: 5770
{
	// Fields
	[TooltipAttribute] // RVA: 0xDFF7BC Offset: 0xDFF7BC VA: 0xDFF7BC
	public ClampedFloatParameter redOutRedIn; // 0x38
	[TooltipAttribute] // RVA: 0xDFF7F4 Offset: 0xDFF7F4 VA: 0xDFF7F4
	public ClampedFloatParameter redOutGreenIn; // 0x40
	[TooltipAttribute] // RVA: 0xDFF82C Offset: 0xDFF82C VA: 0xDFF82C
	public ClampedFloatParameter redOutBlueIn; // 0x48
	[TooltipAttribute] // RVA: 0xDFF864 Offset: 0xDFF864 VA: 0xDFF864
	public ClampedFloatParameter greenOutRedIn; // 0x50
	[TooltipAttribute] // RVA: 0xDFF89C Offset: 0xDFF89C VA: 0xDFF89C
	public ClampedFloatParameter greenOutGreenIn; // 0x58
	[TooltipAttribute] // RVA: 0xDFF8D4 Offset: 0xDFF8D4 VA: 0xDFF8D4
	public ClampedFloatParameter greenOutBlueIn; // 0x60
	[TooltipAttribute] // RVA: 0xDFF90C Offset: 0xDFF90C VA: 0xDFF90C
	public ClampedFloatParameter blueOutRedIn; // 0x68
	[TooltipAttribute] // RVA: 0xDFF944 Offset: 0xDFF944 VA: 0xDFF944
	public ClampedFloatParameter blueOutGreenIn; // 0x70
	[TooltipAttribute] // RVA: 0xDFF97C Offset: 0xDFF97C VA: 0xDFF97C
	public ClampedFloatParameter blueOutBlueIn; // 0x78

	// Methods

	// RVA: 0x1BB418C Offset: 0x1BB418C VA: 0x1BB418C Slot: 8
	public bool IsActive() { }

	// RVA: 0x1BB42C0 Offset: 0x1BB42C0 VA: 0x1BB42C0 Slot: 9
	public bool IsTileCompatible() { }

	// RVA: 0x1BB42C8 Offset: 0x1BB42C8 VA: 0x1BB42C8
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[VolumeComponentMenu] // RVA: 0xDFE510 Offset: 0xDFE510 VA: 0xDFE510
[Serializable]
