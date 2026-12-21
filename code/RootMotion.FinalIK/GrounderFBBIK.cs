// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425785-425848

public class GrounderFBBIK : Grounder // TypeDefIndex: 7928
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2D868 Offset: 0xE2D868 VA: 0xE2D868
	public FullBodyBipedIK ik; // 0x40
	[TooltipAttribute] // RVA: 0xE2D8A0 Offset: 0xE2D8A0 VA: 0xE2D8A0
	public float spineBend; // 0x48
	[TooltipAttribute] // RVA: 0xE2D8D8 Offset: 0xE2D8D8 VA: 0xE2D8D8
	public float spineSpeed; // 0x4C
	public GrounderFBBIK.SpineEffector[] spine; // 0x50
	private Transform[] feet; // 0x58
	private Vector3 spineOffset; // 0x60
	private bool firstSolve; // 0x6C

	// Methods

	[ContextMenu] // RVA: 0xE35030 Offset: 0xE35030 VA: 0xE35030
	// RVA: 0x234EC04 Offset: 0x234EC04 VA: 0x234EC04
	private void OpenTutorial() { }

	[ContextMenu] // RVA: 0xE35068 Offset: 0xE35068 VA: 0xE35068
	// RVA: 0x234EC50 Offset: 0x234EC50 VA: 0x234EC50 Slot: 5
	protected override void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE350A0 Offset: 0xE350A0 VA: 0xE350A0
	// RVA: 0x234EC9C Offset: 0x234EC9C VA: 0x234EC9C Slot: 6
	protected override void OpenScriptReference() { }

	// RVA: 0x234ECE8 Offset: 0x234ECE8 VA: 0x234ECE8 Slot: 4
	public override void ResetPosition() { }

	// RVA: 0x234ED68 Offset: 0x234ED68 VA: 0x234ED68
	private bool IsReadyToInitiate() { }

	// RVA: 0x234EE00 Offset: 0x234EE00 VA: 0x234EE00
	private void Update() { }

	// RVA: 0x234F0BC Offset: 0x234F0BC VA: 0x234F0BC
	private void FixedUpdate() { }

	// RVA: 0x234F0C8 Offset: 0x234F0C8 VA: 0x234F0C8
	private void LateUpdate() { }

	// RVA: 0x234EEBC Offset: 0x234EEBC VA: 0x234EEBC
	private void Initiate() { }

	// RVA: 0x234F0D4 Offset: 0x234F0D4 VA: 0x234F0D4
	private void OnSolverUpdate() { }

	// RVA: 0x234F574 Offset: 0x234F574 VA: 0x234F574
	private void SetLegIK(IKEffector effector, Grounding.Leg leg) { }

	// RVA: 0x234F734 Offset: 0x234F734 VA: 0x234F734
	private void OnDrawGizmosSelected() { }

	// RVA: 0x234F86C Offset: 0x234F86C VA: 0x234F86C
	private void OnDestroy() { }

	// RVA: 0x234F96C Offset: 0x234F96C VA: 0x234F96C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
