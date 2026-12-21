// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428239-428328

public class IKSolverFABRIK : IKSolverHeuristic // TypeDefIndex: 7976
{
	// Fields
	public IKSolver.IterationDelegate OnPreIteration; // 0x88
	private bool[] limitedBones; // 0x90
	private Vector3[] solverLocalPositions; // 0x98

	// Properties
	protected override bool boneLengthCanBeZero { get; }

	// Methods

	// RVA: 0x26DBD70 Offset: 0x26DBD70 VA: 0x26DBD70
	public void SolveForward(Vector3 position) { }

	// RVA: 0x26DC4B8 Offset: 0x26DC4B8 VA: 0x26DC4B8
	public void SolveBackward(Vector3 position) { }

	// RVA: 0x26DC5F0 Offset: 0x26DC5F0 VA: 0x26DC5F0 Slot: 5
	public override Vector3 GetIKPosition() { }

	// RVA: 0x26DC688 Offset: 0x26DC688 VA: 0x26DC688 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x26DCC2C Offset: 0x26DCC2C VA: 0x26DCC2C Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x26DCF8C Offset: 0x26DCF8C VA: 0x26DCF8C Slot: 13
	protected override bool get_boneLengthCanBeZero() { }

	// RVA: 0x26DCF94 Offset: 0x26DCF94 VA: 0x26DCF94
	private Vector3 SolveJoint(Vector3 pos1, Vector3 pos2, float length) { }

	// RVA: 0x26DBE44 Offset: 0x26DBE44 VA: 0x26DBE44
	private void OnPreSolve() { }

	// RVA: 0x26DC59C Offset: 0x26DC59C VA: 0x26DC59C
	private void OnPostSolve() { }

	// RVA: 0x26DCF30 Offset: 0x26DCF30 VA: 0x26DCF30
	private void Solve(Vector3 targetPosition) { }

	// RVA: 0x26DC2E0 Offset: 0x26DC2E0 VA: 0x26DC2E0
	private void ForwardReach(Vector3 position) { }

	// RVA: 0x26DD7D4 Offset: 0x26DD7D4 VA: 0x26DD7D4
	private void SolverMove(int index, Vector3 offset) { }

	// RVA: 0x26DD8E4 Offset: 0x26DD8E4 VA: 0x26DD8E4
	private void SolverRotate(int index, Quaternion rotation, bool recursive) { }

	// RVA: 0x26DDA10 Offset: 0x26DDA10 VA: 0x26DDA10
	private void SolverRotateChildren(int index, Quaternion rotation) { }

	// RVA: 0x26DDB28 Offset: 0x26DDB28 VA: 0x26DDB28
	private void SolverMoveChildrenAroundPoint(int index, Quaternion rotation) { }

	// RVA: 0x26DC994 Offset: 0x26DC994 VA: 0x26DC994
	private Quaternion GetParentSolverRotation(int index) { }

	// RVA: 0x26DCAE0 Offset: 0x26DCAE0 VA: 0x26DCAE0
	private Vector3 GetParentSolverPosition(int index) { }

	// RVA: 0x26DDD14 Offset: 0x26DDD14 VA: 0x26DDD14
	private Quaternion GetLimitedRotation(int index, Quaternion q, out bool changed) { }

	// RVA: 0x26DD24C Offset: 0x26DD24C VA: 0x26DD24C
	private void LimitForward(int rotateBone, int limitBone) { }

	// RVA: 0x26DC58C Offset: 0x26DC58C VA: 0x26DC58C
	private void BackwardReach(Vector3 position) { }

	// RVA: 0x26DE47C Offset: 0x26DE47C VA: 0x26DE47C
	private void BackwardReachUnlimited(Vector3 position) { }

	// RVA: 0x26DDEE8 Offset: 0x26DDEE8 VA: 0x26DDEE8
	private void BackwardReachLimited(Vector3 position) { }

	// RVA: 0x26DD0AC Offset: 0x26DD0AC VA: 0x26DD0AC
	private void MapToSolverPositions() { }

	// RVA: 0x26DD188 Offset: 0x26DD188 VA: 0x26DD188
	private void MapToSolverPositionsLimited() { }

	// RVA: 0x26DE548 Offset: 0x26DE548 VA: 0x26DE548
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
