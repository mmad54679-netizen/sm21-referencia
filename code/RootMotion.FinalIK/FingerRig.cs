// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425591-425652

public class FingerRig : SolverManager // TypeDefIndex: 7924
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2D6C0 Offset: 0xE2D6C0 VA: 0xE2D6C0
	[RangeAttribute] // RVA: 0xE2D6C0 Offset: 0xE2D6C0 VA: 0xE2D6C0
	public float weight; // 0x34
	public Finger[] fingers; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE2D714 Offset: 0xE2D714 VA: 0xE2D714
	private bool <initiated>k__BackingField; // 0x40

	// Properties
	public bool initiated { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE34F48 Offset: 0xE34F48 VA: 0xE34F48
	// RVA: 0x234B584 Offset: 0x234B584 VA: 0x234B584
	public bool get_initiated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34F58 Offset: 0xE34F58 VA: 0xE34F58
	// RVA: 0x234B58C Offset: 0x234B58C VA: 0x234B58C
	private void set_initiated(bool value) { }

	// RVA: 0x234B598 Offset: 0x234B598 VA: 0x234B598
	public bool IsValid(ref string errorMessage) { }

	[ContextMenu] // RVA: 0xE34F68 Offset: 0xE34F68 VA: 0xE34F68
	// RVA: 0x234B620 Offset: 0x234B620 VA: 0x234B620
	public void AutoDetect() { }

	// RVA: 0x234B944 Offset: 0x234B944 VA: 0x234B944
	public void AddFinger(Transform bone1, Transform bone2, Transform bone3, Transform tip, Transform target) { }

	// RVA: 0x234BAB4 Offset: 0x234BAB4 VA: 0x234BAB4
	public void RemoveFinger(int index) { }

	// RVA: 0x234B83C Offset: 0x234B83C VA: 0x234B83C
	private void AddChildrenRecursive(Transform parent, ref Transform[] array) { }

	// RVA: 0x234BC1C Offset: 0x234BC1C VA: 0x234BC1C Slot: 4
	protected override void InitiateSolver() { }

	// RVA: 0x234BCDC Offset: 0x234BCDC VA: 0x234BCDC
	public void UpdateFingerSolvers() { }

	// RVA: 0x234BD54 Offset: 0x234BD54 VA: 0x234BD54
	public void FixFingerTransforms() { }

	// RVA: 0x234BDC8 Offset: 0x234BDC8 VA: 0x234BDC8
	public void StoreDefaultLocalState() { }

	// RVA: 0x234BE30 Offset: 0x234BE30 VA: 0x234BE30 Slot: 5
	protected override void UpdateSolver() { }

	// RVA: 0x234BE34 Offset: 0x234BE34 VA: 0x234BE34 Slot: 6
	protected override void FixTransforms() { }

	// RVA: 0x234BE48 Offset: 0x234BE48 VA: 0x234BE48
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
