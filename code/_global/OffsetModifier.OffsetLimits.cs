// namespace: (global)
// kind: class
// source: dump.cs lines 432559-432601

public class OffsetModifier.OffsetLimits // TypeDefIndex: 8062
{
	// Fields
	[TooltipAttribute] // RVA: 0xE331C4 Offset: 0xE331C4 VA: 0xE331C4
	public FullBodyBipedEffector effector; // 0x10
	[TooltipAttribute] // RVA: 0xE331FC Offset: 0xE331FC VA: 0xE331FC
	public float spring; // 0x14
	[TooltipAttribute] // RVA: 0xE33234 Offset: 0xE33234 VA: 0xE33234
	public bool x; // 0x18
	[TooltipAttribute] // RVA: 0xE3326C Offset: 0xE3326C VA: 0xE3326C
	public bool y; // 0x19
	[TooltipAttribute] // RVA: 0xE332A4 Offset: 0xE332A4 VA: 0xE332A4
	public bool z; // 0x1A
	[TooltipAttribute] // RVA: 0xE332DC Offset: 0xE332DC VA: 0xE332DC
	public float minX; // 0x1C
	[TooltipAttribute] // RVA: 0xE33314 Offset: 0xE33314 VA: 0xE33314
	public float maxX; // 0x20
	[TooltipAttribute] // RVA: 0xE3334C Offset: 0xE3334C VA: 0xE3334C
	public float minY; // 0x24
	[TooltipAttribute] // RVA: 0xE33384 Offset: 0xE33384 VA: 0xE33384
	public float maxY; // 0x28
	[TooltipAttribute] // RVA: 0xE333BC Offset: 0xE333BC VA: 0xE333BC
	public float minZ; // 0x2C
	[TooltipAttribute] // RVA: 0xE333F4 Offset: 0xE333F4 VA: 0xE333F4
	public float maxZ; // 0x30

	// Methods

	// RVA: 0x1F32AE4 Offset: 0x1F32AE4 VA: 0x1F32AE4
	public void Apply(IKEffector e, Quaternion rootRotation) { }

	// RVA: 0x1F32FFC Offset: 0x1F32FFC VA: 0x1F32FFC
	private float SpringAxis(float value, float min, float max) { }

	// RVA: 0x1F3302C Offset: 0x1F3302C VA: 0x1F3302C
	private float Spring(float value, float limit, bool negative) { }

	// RVA: 0x1F33104 Offset: 0x1F33104 VA: 0x1F33104
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2BB14 Offset: 0xE2BB14 VA: 0xE2BB14
