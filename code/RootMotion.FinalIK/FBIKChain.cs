// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427228-427324

public class FBIKChain // TypeDefIndex: 7956
{
	// Fields
	[RangeAttribute] // RVA: 0xE2E9E4 Offset: 0xE2E9E4 VA: 0xE2E9E4
	public float pin; // 0x10
	[RangeAttribute] // RVA: 0xE2E9FC Offset: 0xE2E9FC VA: 0xE2E9FC
	public float pull; // 0x14
	[RangeAttribute] // RVA: 0xE2EA14 Offset: 0xE2EA14 VA: 0xE2EA14
	public float push; // 0x18
	[RangeAttribute] // RVA: 0xE2EA2C Offset: 0xE2EA2C VA: 0xE2EA2C
	public float pushParent; // 0x1C
	[RangeAttribute] // RVA: 0xE2EA44 Offset: 0xE2EA44 VA: 0xE2EA44
	public float reach; // 0x20
	public FBIKChain.Smoothing reachSmoothing; // 0x24
	public FBIKChain.Smoothing pushSmoothing; // 0x28
	public IKSolver.Node[] nodes; // 0x30
	public int[] children; // 0x38
	public FBIKChain.ChildConstraint[] childConstraints; // 0x40
	public IKConstraintBend bendConstraint; // 0x48
	private float rootLength; // 0x50
	private bool initiated; // 0x54
	private float length; // 0x58
	private float distance; // 0x5C
	private IKSolver.Point p; // 0x60
	private float reachForce; // 0x68
	private float pullParentSum; // 0x6C
	private float[] crossFades; // 0x70
	private float sqrMag1; // 0x78
	private float sqrMag2; // 0x7C
	private float sqrMagDif; // 0x80
	private const float maxLimbLength = 0.99999;

	// Methods

	// RVA: 0x2347BE4 Offset: 0x2347BE4 VA: 0x2347BE4
	public void .ctor() { }

	// RVA: 0x2347CB0 Offset: 0x2347CB0 VA: 0x2347CB0
	public void .ctor(float pin, float pull, Transform[] nodeTransforms) { }

	// RVA: 0x2347DBC Offset: 0x2347DBC VA: 0x2347DBC
	public void SetNodes(Transform[] boneTransforms) { }

	// RVA: 0x2347EE0 Offset: 0x2347EE0 VA: 0x2347EE0
	public int GetNodeIndex(Transform boneTransform) { }

	// RVA: 0x2347FBC Offset: 0x2347FBC VA: 0x2347FBC
	public bool IsValid(ref string message) { }

	// RVA: 0x23480C0 Offset: 0x23480C0 VA: 0x23480C0
	public void Initiate(IKSolverFullBody solver) { }

	// RVA: 0x23487E0 Offset: 0x23487E0 VA: 0x23487E0
	public void ReadPose(IKSolverFullBody solver, bool fullBody) { }

	// RVA: 0x2348250 Offset: 0x2348250 VA: 0x2348250
	private void CalculateBoneLengths(IKSolverFullBody solver) { }

	// RVA: 0x2348ECC Offset: 0x2348ECC VA: 0x2348ECC
	public void Reach(IKSolverFullBody solver) { }

	// RVA: 0x2349270 Offset: 0x2349270 VA: 0x2349270
	public Vector3 Push(IKSolverFullBody solver) { }

	// RVA: 0x2349654 Offset: 0x2349654 VA: 0x2349654
	public void SolveTrigonometric(IKSolverFullBody solver, bool calculateBendDirection = False) { }

	// RVA: 0x2349BD8 Offset: 0x2349BD8 VA: 0x2349BD8
	public void Stage1(IKSolverFullBody solver) { }

	// RVA: 0x234A1A8 Offset: 0x234A1A8 VA: 0x234A1A8
	public void Stage2(IKSolverFullBody solver, Vector3 position) { }

	// RVA: 0x234A440 Offset: 0x234A440 VA: 0x234A440
	public void SolveConstraintSystems(IKSolverFullBody solver) { }

	// RVA: 0x234A0A0 Offset: 0x234A0A0 VA: 0x234A0A0
	private Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length) { }

	// RVA: 0x23499C0 Offset: 0x23499C0 VA: 0x23499C0
	protected Vector3 GetDirToBendPoint(Vector3 direction, Vector3 bendDirection, float directionMagnitude) { }

	// RVA: 0x234A028 Offset: 0x234A028 VA: 0x234A028
	private void SolveChildConstraints(IKSolverFullBody solver) { }

	// RVA: 0x234A528 Offset: 0x234A528 VA: 0x234A528
	private void SolveLinearConstraint(IKSolver.Node node1, IKSolver.Node node2, float crossFade, float distance) { }

	// RVA: 0x2349F48 Offset: 0x2349F48 VA: 0x2349F48
	public void ForwardReach(Vector3 position) { }

	// RVA: 0x234A328 Offset: 0x234A328 VA: 0x234A328
	private void BackwardReach(Vector3 position) { }
}

// Namespace: 
[Serializable]
