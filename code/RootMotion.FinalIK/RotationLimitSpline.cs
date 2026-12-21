// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431659-431699

public class RotationLimitSpline : RotationLimit // TypeDefIndex: 8036
{
	// Fields
	[RangeAttribute] // RVA: 0xE2FA14 Offset: 0xE2FA14 VA: 0xE2FA14
	public float twistLimit; // 0x38
	[SerializeField] // RVA: 0xE2FA30 Offset: 0xE2FA30 VA: 0xE2FA30
	[HideInInspector] // RVA: 0xE2FA30 Offset: 0xE2FA30 VA: 0xE2FA30
	public AnimationCurve spline; // 0x40

	// Methods

	[ContextMenu] // RVA: 0xE36874 Offset: 0xE36874 VA: 0xE36874
	// RVA: 0x1F3A328 Offset: 0x1F3A328 VA: 0x1F3A328
	private void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE368AC Offset: 0xE368AC VA: 0xE368AC
	// RVA: 0x1F3A374 Offset: 0x1F3A374 VA: 0x1F3A374
	private void OpenScriptReference() { }

	[ContextMenu] // RVA: 0xE368E4 Offset: 0xE368E4 VA: 0xE368E4
	// RVA: 0x1F3A3C0 Offset: 0x1F3A3C0 VA: 0x1F3A3C0
	private void SupportGroup() { }

	[ContextMenu] // RVA: 0xE3691C Offset: 0xE3691C VA: 0xE3691C
	// RVA: 0x1F3A40C Offset: 0x1F3A40C VA: 0x1F3A40C
	private void ASThread() { }

	// RVA: 0x1F3A458 Offset: 0x1F3A458 VA: 0x1F3A458
	public void SetSpline(Keyframe[] keyframes) { }

	// RVA: 0x1F3A474 Offset: 0x1F3A474 VA: 0x1F3A474 Slot: 4
	protected override Quaternion LimitRotation(Quaternion rotation) { }

	// RVA: 0x1F3A52C Offset: 0x1F3A52C VA: 0x1F3A52C
	public Quaternion LimitSwing(Quaternion rotation) { }

	// RVA: 0x1F3A858 Offset: 0x1F3A858 VA: 0x1F3A858
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
