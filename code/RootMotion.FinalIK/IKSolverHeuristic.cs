// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428663-428740

public class IKSolverHeuristic : IKSolver // TypeDefIndex: 7982
{
	// Fields
	public Transform target; // 0x58
	public float tolerance; // 0x60
	public int maxIterations; // 0x64
	public bool useRotationLimits; // 0x68
	public bool XY; // 0x69
	public IKSolver.Bone[] bones; // 0x70
	protected Vector3 lastLocalDirection; // 0x78
	protected float chainLength; // 0x84

	// Properties
	protected virtual int minBones { get; }
	protected virtual bool boneLengthCanBeZero { get; }
	protected virtual bool allowCommonParent { get; }
	protected virtual Vector3 localDirection { get; }
	protected float positionOffset { get; }

	// Methods

	// RVA: 0x26E3BC4 Offset: 0x26E3BC4 VA: 0x26E3BC4
	public bool SetChain(Transform[] hierarchy, Transform root) { }

	// RVA: 0x26E3D50 Offset: 0x26E3D50 VA: 0x26E3D50
	public void AddBone(Transform bone) { }

	// RVA: 0x26E3E8C Offset: 0x26E3E8C VA: 0x26E3E8C Slot: 9
	public override void StoreDefaultLocalState() { }

	// RVA: 0x26E3EF4 Offset: 0x26E3EF4 VA: 0x26E3EF4 Slot: 8
	public override void FixTransforms() { }

	// RVA: 0x26E3F70 Offset: 0x26E3F70 VA: 0x26E3F70 Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x26E42F4 Offset: 0x26E42F4 VA: 0x26E42F4 Slot: 6
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x26E42FC Offset: 0x26E42FC VA: 0x26E42FC Slot: 7
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x26E43F0 Offset: 0x26E43F0 VA: 0x26E43F0 Slot: 12
	protected virtual int get_minBones() { }

	// RVA: 0x26E43F8 Offset: 0x26E43F8 VA: 0x26E43F8 Slot: 13
	protected virtual bool get_boneLengthCanBeZero() { }

	// RVA: 0x26E4400 Offset: 0x26E4400 VA: 0x26E4400 Slot: 14
	protected virtual bool get_allowCommonParent() { }

	// RVA: 0x26E4408 Offset: 0x26E4408 VA: 0x26E4408 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x26E440C Offset: 0x26E440C VA: 0x26E440C Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x26DA954 Offset: 0x26DA954 VA: 0x26DA954
	protected void InitiateBones() { }

	// RVA: 0x26E4410 Offset: 0x26E4410 VA: 0x26E4410 Slot: 15
	protected virtual Vector3 get_localDirection() { }

	// RVA: 0x26DB554 Offset: 0x26DB554 VA: 0x26DB554
	protected float get_positionOffset() { }

	// RVA: 0x26DB1BC Offset: 0x26DB1BC VA: 0x26DB1BC
	protected Vector3 GetSingularityOffset() { }

	// RVA: 0x26E4544 Offset: 0x26E4544 VA: 0x26E4544
	private bool SingularityDetected() { }

	// RVA: 0x26D9944 Offset: 0x26D9944 VA: 0x26D9944
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
