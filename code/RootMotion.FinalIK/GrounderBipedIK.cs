// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425725-425784

public class GrounderBipedIK : Grounder // TypeDefIndex: 7927
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2D7C0 Offset: 0xE2D7C0 VA: 0xE2D7C0
	public BipedIK ik; // 0x40
	[TooltipAttribute] // RVA: 0xE2D7F8 Offset: 0xE2D7F8 VA: 0xE2D7F8
	public float spineBend; // 0x48
	[TooltipAttribute] // RVA: 0xE2D830 Offset: 0xE2D830 VA: 0xE2D830
	public float spineSpeed; // 0x4C
	private Transform[] feet; // 0x50
	private Quaternion[] footRotations; // 0x58
	private Vector3 animatedPelvisLocalPosition; // 0x60
	private Vector3 solvedPelvisLocalPosition; // 0x6C
	private Vector3 spineOffset; // 0x78
	private float lastWeight; // 0x84

	// Methods

	[ContextMenu] // RVA: 0xE34FC0 Offset: 0xE34FC0 VA: 0xE34FC0
	// RVA: 0x234D708 Offset: 0x234D708 VA: 0x234D708 Slot: 5
	protected override void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE34FF8 Offset: 0xE34FF8 VA: 0xE34FF8
	// RVA: 0x234D754 Offset: 0x234D754 VA: 0x234D754 Slot: 6
	protected override void OpenScriptReference() { }

	// RVA: 0x234D7A0 Offset: 0x234D7A0 VA: 0x234D7A0 Slot: 4
	public override void ResetPosition() { }

	// RVA: 0x234D8A4 Offset: 0x234D8A4 VA: 0x234D8A4
	private bool IsReadyToInitiate() { }

	// RVA: 0x234D954 Offset: 0x234D954 VA: 0x234D954
	private void Update() { }

	// RVA: 0x234DA08 Offset: 0x234DA08 VA: 0x234DA08
	private void Initiate() { }

	// RVA: 0x234DF1C Offset: 0x234DF1C VA: 0x234DF1C
	private void OnDisable() { }

	// RVA: 0x234DF70 Offset: 0x234DF70 VA: 0x234DF70
	private void OnSolverUpdate() { }

	// RVA: 0x234E724 Offset: 0x234E724 VA: 0x234E724
	private void SetLegIK(IKSolverLimb limb, int index) { }

	// RVA: 0x234E884 Offset: 0x234E884 VA: 0x234E884
	private void OnPostSolverUpdate() { }

	// RVA: 0x234EA14 Offset: 0x234EA14 VA: 0x234EA14
	private void OnDestroy() { }

	// RVA: 0x234EB84 Offset: 0x234EB84 VA: 0x234EB84
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[HelpURLAttribute] // RVA: 0xE2B100 Offset: 0xE2B100 VA: 0xE2B100
[AddComponentMenu] // RVA: 0xE2B100 Offset: 0xE2B100 VA: 0xE2B100
