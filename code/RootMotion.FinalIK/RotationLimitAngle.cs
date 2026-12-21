// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431448-431486

public class RotationLimitAngle : RotationLimit // TypeDefIndex: 8031
{
	// Fields
	[RangeAttribute] // RVA: 0xE2F8F0 Offset: 0xE2F8F0 VA: 0xE2F8F0
	public float limit; // 0x38
	[RangeAttribute] // RVA: 0xE2F90C Offset: 0xE2F90C VA: 0xE2F90C
	public float twistLimit; // 0x3C

	// Methods

	[ContextMenu] // RVA: 0xE365D4 Offset: 0xE365D4 VA: 0xE365D4
	// RVA: 0x1F379FC Offset: 0x1F379FC VA: 0x1F379FC
	private void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE3660C Offset: 0xE3660C VA: 0xE3660C
	// RVA: 0x1F37A48 Offset: 0x1F37A48 VA: 0x1F37A48
	private void OpenScriptReference() { }

	[ContextMenu] // RVA: 0xE36644 Offset: 0xE36644 VA: 0xE36644
	// RVA: 0x1F37A94 Offset: 0x1F37A94 VA: 0x1F37A94
	private void SupportGroup() { }

	[ContextMenu] // RVA: 0xE3667C Offset: 0xE3667C VA: 0xE3667C
	// RVA: 0x1F37AE0 Offset: 0x1F37AE0 VA: 0x1F37AE0
	private void ASThread() { }

	// RVA: 0x1F37B2C Offset: 0x1F37B2C VA: 0x1F37B2C Slot: 4
	protected override Quaternion LimitRotation(Quaternion rotation) { }

	// RVA: 0x1F37BE4 Offset: 0x1F37BE4 VA: 0x1F37BE4
	private Quaternion LimitSwing(Quaternion rotation) { }

	// RVA: 0x1F37E2C Offset: 0x1F37E2C VA: 0x1F37E2C
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[HelpURLAttribute] // RVA: 0xE2B844 Offset: 0xE2B844 VA: 0xE2B844
[AddComponentMenu] // RVA: 0xE2B844 Offset: 0xE2B844 VA: 0xE2B844
