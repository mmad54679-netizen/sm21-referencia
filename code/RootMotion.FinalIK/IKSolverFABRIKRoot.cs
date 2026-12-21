// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428329-428377

public class IKSolverFABRIKRoot : IKSolver // TypeDefIndex: 7977
{
	// Fields
	public int iterations; // 0x58
	[RangeAttribute] // RVA: 0xE2EC60 Offset: 0xE2EC60 VA: 0xE2EC60
	public float rootPin; // 0x5C
	public FABRIKChain[] chains; // 0x60
	private bool zeroWeightApplied; // 0x68
	private bool[] isRoot; // 0x70
	private Vector3 rootDefaultPosition; // 0x78

	// Methods

	// RVA: 0x26DE5BC Offset: 0x26DE5BC VA: 0x26DE5BC Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x26DEE88 Offset: 0x26DEE88 VA: 0x26DEE88 Slot: 9
	public override void StoreDefaultLocalState() { }

	// RVA: 0x26DEF20 Offset: 0x26DEF20 VA: 0x26DEF20 Slot: 8
	public override void FixTransforms() { }

	// RVA: 0x26DEFC0 Offset: 0x26DEFC0 VA: 0x26DEFC0 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x26DF0C0 Offset: 0x26DF0C0 VA: 0x26DF0C0
	private bool IsRoot(int index) { }

	// RVA: 0x26DF15C Offset: 0x26DF15C VA: 0x26DF15C Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x26DF6C4 Offset: 0x26DF6C4 VA: 0x26DF6C4 Slot: 6
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x26DF8C4 Offset: 0x26DF8C4 VA: 0x26DF8C4 Slot: 7
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x26DF774 Offset: 0x26DF774 VA: 0x26DF774
	private void AddPointsToArray(ref IKSolver.Point[] array, FABRIKChain chain) { }

	// RVA: 0x26DF390 Offset: 0x26DF390 VA: 0x26DF390
	private Vector3 GetCentroid() { }

	// RVA: 0x26DF95C Offset: 0x26DF95C VA: 0x26DF95C
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
