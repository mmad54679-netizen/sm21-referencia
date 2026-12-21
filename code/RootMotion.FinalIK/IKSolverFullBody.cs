// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428378-428453

public class IKSolverFullBody : IKSolver // TypeDefIndex: 7978
{
	// Fields
	[RangeAttribute] // RVA: 0xE2EC78 Offset: 0xE2EC78 VA: 0xE2EC78
	public int iterations; // 0x58
	public FBIKChain[] chain; // 0x60
	public IKEffector[] effectors; // 0x68
	public IKMappingSpine spineMapping; // 0x70
	public IKMappingBone[] boneMappings; // 0x78
	public IKMappingLimb[] limbMappings; // 0x80
	public bool FABRIKPass; // 0x88
	public IKSolver.UpdateDelegate OnPreRead; // 0x90
	public IKSolver.UpdateDelegate OnPreSolve; // 0x98
	public IKSolver.IterationDelegate OnPreIteration; // 0xA0
	public IKSolver.IterationDelegate OnPostIteration; // 0xA8
	public IKSolver.UpdateDelegate OnPreBend; // 0xB0
	public IKSolver.UpdateDelegate OnPostSolve; // 0xB8
	public IKSolver.UpdateDelegate OnStoreDefaultLocalState; // 0xC0
	public IKSolver.UpdateDelegate OnFixTransforms; // 0xC8

	// Methods

	// RVA: 0x26DF9D4 Offset: 0x26DF9D4 VA: 0x26DF9D4
	public IKEffector GetEffector(Transform t) { }

	// RVA: 0x26DFAC8 Offset: 0x26DFAC8 VA: 0x26DFAC8
	public FBIKChain GetChain(Transform transform) { }

	// RVA: 0x26DFB24 Offset: 0x26DFB24 VA: 0x26DFB24
	public int GetChainIndex(Transform transform) { }

	// RVA: 0x26D076C Offset: 0x26D076C VA: 0x26D076C
	public IKSolver.Node GetNode(int chainIndex, int nodeIndex) { }

	// RVA: 0x26CF7FC Offset: 0x26CF7FC VA: 0x26CF7FC
	public void GetChainAndNodeIndexes(Transform transform, out int chainIndex, out int nodeIndex) { }

	// RVA: 0x26DFC58 Offset: 0x26DFC58 VA: 0x26DFC58 Slot: 6
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x26DFDE0 Offset: 0x26DFDE0 VA: 0x26DFDE0 Slot: 7
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x26DFF54 Offset: 0x26DFF54 VA: 0x26DFF54 Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x26E0154 Offset: 0x26E0154 VA: 0x26E0154 Slot: 9
	public override void StoreDefaultLocalState() { }

	// RVA: 0x26E0224 Offset: 0x26E0224 VA: 0x26E0224 Slot: 8
	public override void FixTransforms() { }

	// RVA: 0x26E0300 Offset: 0x26E0300 VA: 0x26E0300 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x26E0470 Offset: 0x26E0470 VA: 0x26E0470 Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x26E0628 Offset: 0x26E0628 VA: 0x26E0628 Slot: 12
	protected virtual void ReadPose() { }

	// RVA: 0x26E0864 Offset: 0x26E0864 VA: 0x26E0864 Slot: 13
	protected virtual void Solve() { }

	// RVA: 0x26E0B24 Offset: 0x26E0B24 VA: 0x26E0B24 Slot: 14
	protected virtual void ApplyBendConstraints() { }

	// RVA: 0x26E0B68 Offset: 0x26E0B68 VA: 0x26E0B68 Slot: 15
	protected virtual void WritePose() { }

	// RVA: 0x26E0C4C Offset: 0x26E0C4C VA: 0x26E0C4C
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
