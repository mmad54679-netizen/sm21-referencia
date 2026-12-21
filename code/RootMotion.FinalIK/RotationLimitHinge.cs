// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431487-431528

public class RotationLimitHinge : RotationLimit // TypeDefIndex: 8032
{
	// Fields
	public bool useLimits; // 0x37
	public float min; // 0x38
	public float max; // 0x3C
	[HideInInspector] // RVA: 0xE2F928 Offset: 0xE2F928 VA: 0xE2F928
	public float zeroAxisDisplayOffset; // 0x40
	private Quaternion lastRotation; // 0x44
	private float lastAngle; // 0x54

	// Methods

	[ContextMenu] // RVA: 0xE366B4 Offset: 0xE366B4 VA: 0xE366B4
	// RVA: 0x1F37E3C Offset: 0x1F37E3C VA: 0x1F37E3C
	private void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE366EC Offset: 0xE366EC VA: 0xE366EC
	// RVA: 0x1F37E88 Offset: 0x1F37E88 VA: 0x1F37E88
	private void OpenScriptReference() { }

	[ContextMenu] // RVA: 0xE36724 Offset: 0xE36724 VA: 0xE36724
	// RVA: 0x1F37ED4 Offset: 0x1F37ED4 VA: 0x1F37ED4
	private void SupportGroup() { }

	[ContextMenu] // RVA: 0xE3675C Offset: 0xE3675C VA: 0xE3675C
	// RVA: 0x1F37F20 Offset: 0x1F37F20 VA: 0x1F37F20
	private void ASThread() { }

	// RVA: 0x1F37F6C Offset: 0x1F37F6C VA: 0x1F37F6C Slot: 4
	protected override Quaternion LimitRotation(Quaternion rotation) { }

	// RVA: 0x1F37F94 Offset: 0x1F37F94 VA: 0x1F37F94
	private Quaternion LimitHinge(Quaternion rotation) { }

	// RVA: 0x1F38294 Offset: 0x1F38294 VA: 0x1F38294
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[HelpURLAttribute] // RVA: 0xE2B8A4 Offset: 0xE2B8A4 VA: 0xE2B8A4
[AddComponentMenu] // RVA: 0xE2B8A4 Offset: 0xE2B8A4 VA: 0xE2B8A4
