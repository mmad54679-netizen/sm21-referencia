// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 426704-426730

public abstract class IK : SolverManager // TypeDefIndex: 7944
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 7
	public abstract IKSolver GetIKSolver();

	// RVA: 0x2359548 Offset: 0x2359548 VA: 0x2359548 Slot: 5
	protected override void UpdateSolver() { }

	// RVA: 0x23595D0 Offset: 0x23595D0 VA: 0x23595D0 Slot: 4
	protected override void InitiateSolver() { }

	// RVA: 0x2359644 Offset: 0x2359644 VA: 0x2359644 Slot: 6
	protected override void FixTransforms() { }

	// RVA: -1 Offset: -1 Slot: 8
	protected abstract void OpenUserManual();

	// RVA: -1 Offset: -1 Slot: 9
	protected abstract void OpenScriptReference();

	// RVA: 0x2342CA0 Offset: 0x2342CA0 VA: 0x2342CA0
	protected void .ctor() { }
}

// Namespace: RootMotion.FinalIK
