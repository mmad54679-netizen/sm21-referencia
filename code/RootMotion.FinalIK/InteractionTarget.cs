// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 430848-430918

public class InteractionTarget : MonoBehaviour // TypeDefIndex: 8015
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2F588 Offset: 0xE2F588 VA: 0xE2F588
	public FullBodyBipedEffector effectorType; // 0x18
	[TooltipAttribute] // RVA: 0xE2F5C0 Offset: 0xE2F5C0 VA: 0xE2F5C0
	public InteractionTarget.Multiplier[] multipliers; // 0x20
	[TooltipAttribute] // RVA: 0xE2F5F8 Offset: 0xE2F5F8 VA: 0xE2F5F8
	public float interactionSpeedMlp; // 0x28
	[TooltipAttribute] // RVA: 0xE2F630 Offset: 0xE2F630 VA: 0xE2F630
	public Transform pivot; // 0x30
	[TooltipAttribute] // RVA: 0xE2F668 Offset: 0xE2F668 VA: 0xE2F668
	public Vector3 twistAxis; // 0x38
	[TooltipAttribute] // RVA: 0xE2F6A0 Offset: 0xE2F6A0 VA: 0xE2F6A0
	public float twistWeight; // 0x44
	[TooltipAttribute] // RVA: 0xE2F6D8 Offset: 0xE2F6D8 VA: 0xE2F6D8
	public float swingWeight; // 0x48
	[TooltipAttribute] // RVA: 0xE2F710 Offset: 0xE2F710 VA: 0xE2F710
	public bool rotateOnce; // 0x4C
	private Quaternion defaultLocalRotation; // 0x50
	private Transform lastPivot; // 0x60

	// Methods

	[ContextMenu] // RVA: 0xE362D0 Offset: 0xE362D0 VA: 0xE362D0
	// RVA: 0x1F30280 Offset: 0x1F30280 VA: 0x1F30280
	private void OpenTutorial1() { }

	[ContextMenu] // RVA: 0xE36308 Offset: 0xE36308 VA: 0xE36308
	// RVA: 0x1F302CC Offset: 0x1F302CC VA: 0x1F302CC
	private void OpenTutorial2() { }

	[ContextMenu] // RVA: 0xE36340 Offset: 0xE36340 VA: 0xE36340
	// RVA: 0x1F30318 Offset: 0x1F30318 VA: 0x1F30318
	private void OpenTutorial3() { }

	[ContextMenu] // RVA: 0xE36378 Offset: 0xE36378 VA: 0xE36378
	// RVA: 0x1F30364 Offset: 0x1F30364 VA: 0x1F30364
	private void OpenTutorial4() { }

	[ContextMenu] // RVA: 0xE363B0 Offset: 0xE363B0 VA: 0xE363B0
	// RVA: 0x1F303B0 Offset: 0x1F303B0 VA: 0x1F303B0
	private void SupportGroup() { }

	[ContextMenu] // RVA: 0xE363E8 Offset: 0xE363E8 VA: 0xE363E8
	// RVA: 0x1F303FC Offset: 0x1F303FC VA: 0x1F303FC
	private void ASThread() { }

	// RVA: 0x1F2BBE8 Offset: 0x1F2BBE8 VA: 0x1F2BBE8
	public float GetValue(InteractionObject.WeightCurve.Type curveType) { }

	// RVA: 0x1F2AC24 Offset: 0x1F2AC24 VA: 0x1F2AC24
	public void ResetRotation() { }

	// RVA: 0x1F29024 Offset: 0x1F29024 VA: 0x1F29024
	public void RotateTo(Vector3 position) { }

	[ContextMenu] // RVA: 0xE36420 Offset: 0xE36420 VA: 0xE36420
	// RVA: 0x1F30448 Offset: 0x1F30448 VA: 0x1F30448
	private void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE36458 Offset: 0xE36458 VA: 0xE36458
	// RVA: 0x1F30494 Offset: 0x1F30494 VA: 0x1F30494
	private void OpenScriptReference() { }

	// RVA: 0x1F304E0 Offset: 0x1F304E0 VA: 0x1F304E0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
