// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 426065-426118

public class GrounderVRIK : Grounder // TypeDefIndex: 7933
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2DD6C Offset: 0xE2DD6C VA: 0xE2DD6C
	public VRIK ik; // 0x40
	private Transform[] feet; // 0x48

	// Methods

	[ContextMenu] // RVA: 0xE351B8 Offset: 0xE351B8 VA: 0xE351B8
	// RVA: 0x235359C Offset: 0x235359C VA: 0x235359C
	private void OpenTutorial() { }

	[ContextMenu] // RVA: 0xE351F0 Offset: 0xE351F0 VA: 0xE351F0
	// RVA: 0x23535A0 Offset: 0x23535A0 VA: 0x23535A0 Slot: 5
	protected override void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE35228 Offset: 0xE35228 VA: 0xE35228
	// RVA: 0x23535A4 Offset: 0x23535A4 VA: 0x23535A4 Slot: 6
	protected override void OpenScriptReference() { }

	// RVA: 0x23535A8 Offset: 0x23535A8 VA: 0x23535A8 Slot: 4
	public override void ResetPosition() { }

	// RVA: 0x23535C0 Offset: 0x23535C0 VA: 0x23535C0
	private bool IsReadyToInitiate() { }

	// RVA: 0x2353658 Offset: 0x2353658 VA: 0x2353658
	private void Update() { }

	// RVA: 0x235370C Offset: 0x235370C VA: 0x235370C
	private void Initiate() { }

	// RVA: 0x235390C Offset: 0x235390C VA: 0x235390C
	private void OnSolverUpdate() { }

	// RVA: 0x2353BA0 Offset: 0x2353BA0 VA: 0x2353BA0
	private void SetLegIK(IKSolverVR.PositionOffset positionOffset, Transform bone, Grounding.Leg leg) { }

	// RVA: 0x2353CA8 Offset: 0x2353CA8 VA: 0x2353CA8
	private void OnPostSolverUpdate() { }

	// RVA: 0x2353EA8 Offset: 0x2353EA8 VA: 0x2353EA8
	private void OnDrawGizmosSelected() { }

	// RVA: 0x2353FE0 Offset: 0x2353FE0 VA: 0x2353FE0
	private void OnDestroy() { }

	// RVA: 0x2354140 Offset: 0x2354140 VA: 0x2354140
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
