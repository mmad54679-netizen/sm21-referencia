// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 430267-430306

public class InteractionLookAt // TypeDefIndex: 8004
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2F12C Offset: 0xE2F12C VA: 0xE2F12C
	public LookAtIK ik; // 0x10
	[TooltipAttribute] // RVA: 0xE2F164 Offset: 0xE2F164 VA: 0xE2F164
	public float lerpSpeed; // 0x18
	[TooltipAttribute] // RVA: 0xE2F19C Offset: 0xE2F19C VA: 0xE2F19C
	public float weightSpeed; // 0x1C
	[HideInInspector] // RVA: 0xE2F1D4 Offset: 0xE2F1D4 VA: 0xE2F1D4
	public bool isPaused; // 0x20
	private Transform lookAtTarget; // 0x28
	private float stopLookTime; // 0x30
	private float weight; // 0x34
	private bool firstFBBIKSolve; // 0x38

	// Methods

	// RVA: 0x1F2AF24 Offset: 0x1F2AF24 VA: 0x1F2AF24
	public void Look(Transform target, float time) { }

	// RVA: 0x1F2B09C Offset: 0x1F2B09C VA: 0x1F2B09C
	public void OnFixTransforms() { }

	// RVA: 0x1F2B144 Offset: 0x1F2B144 VA: 0x1F2B144
	public void Update() { }

	// RVA: 0x1F2B388 Offset: 0x1F2B388 VA: 0x1F2B388
	public void SolveSpine() { }

	// RVA: 0x1F2B480 Offset: 0x1F2B480 VA: 0x1F2B480
	public void SolveHead() { }

	// RVA: 0x1F2B54C Offset: 0x1F2B54C VA: 0x1F2B54C
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[HelpURLAttribute] // RVA: 0xE2B600 Offset: 0xE2B600 VA: 0xE2B600
[AddComponentMenu] // RVA: 0xE2B600 Offset: 0xE2B600 VA: 0xE2B600
