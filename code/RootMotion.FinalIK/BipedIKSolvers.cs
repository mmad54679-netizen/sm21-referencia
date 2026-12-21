// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425319-425353

public class BipedIKSolvers // TypeDefIndex: 7915
{
	// Fields
	public IKSolverLimb leftFoot; // 0x10
	public IKSolverLimb rightFoot; // 0x18
	public IKSolverLimb leftHand; // 0x20
	public IKSolverLimb rightHand; // 0x28
	public IKSolverFABRIK spine; // 0x30
	public IKSolverLookAt lookAt; // 0x38
	public IKSolverAim aim; // 0x40
	public Constraints pelvis; // 0x48
	private IKSolverLimb[] _limbs; // 0x50
	private IKSolver[] _ikSolvers; // 0x58

	// Properties
	public IKSolverLimb[] limbs { get; }
	public IKSolver[] ikSolvers { get; }

	// Methods

	// RVA: 0x1D3A64C Offset: 0x1D3A64C VA: 0x1D3A64C
	public IKSolverLimb[] get_limbs() { }

	// RVA: 0x1D3AEC0 Offset: 0x1D3AEC0 VA: 0x1D3AEC0
	public IKSolver[] get_ikSolvers() { }

	// RVA: 0x1D3AA10 Offset: 0x1D3AA10 VA: 0x1D3AA10
	public void AssignReferences(BipedReferences references) { }

	// RVA: 0x1D3AD78 Offset: 0x1D3AD78 VA: 0x1D3AD78
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
