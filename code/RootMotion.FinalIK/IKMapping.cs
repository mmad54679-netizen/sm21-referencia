// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427556-427577

public class IKMapping // TypeDefIndex: 7961
{
	// Methods

	// RVA: 0x26D24CC Offset: 0x26D24CC VA: 0x26D24CC Slot: 4
	public virtual bool IsValid(IKSolver solver, ref string message) { }

	// RVA: 0x26D24D4 Offset: 0x26D24D4 VA: 0x26D24D4 Slot: 5
	public virtual void Initiate(IKSolverFullBody solver) { }

	// RVA: 0x26D24D8 Offset: 0x26D24D8 VA: 0x26D24D8
	protected bool BoneIsValid(Transform bone, IKSolver solver, ref string message, Warning.Logger logger) { }

	// RVA: 0x26D25FC Offset: 0x26D25FC VA: 0x26D25FC
	protected Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length) { }

	// RVA: 0x26D2704 Offset: 0x26D2704 VA: 0x26D2704
	public void .ctor() { }
}

// Namespace: 
[Serializable]
