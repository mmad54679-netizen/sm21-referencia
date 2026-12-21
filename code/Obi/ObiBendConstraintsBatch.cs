// namespace: Obi
// kind: class
// source: dump.cs lines 405446-405501

public class ObiBendConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7487
{
	// Fields
	protected ObiBendConstraintsData m_Constraints; // 0x58
	protected IBendConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE26EFC Offset: 0xE26EFC VA: 0xE26EFC
	public ObiNativeFloatList restBends; // 0x68
	[HideInInspector] // RVA: 0xE26F0C Offset: 0xE26F0C VA: 0xE26F0C
	public ObiNativeVector2List bendingStiffnesses; // 0x70

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1E0D154 Offset: 0x1E0D154 VA: 0x1E0D154 Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1E0D15C Offset: 0x1E0D15C VA: 0x1E0D15C Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1E0D164 Offset: 0x1E0D164 VA: 0x1E0D164 Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x1E0D16C Offset: 0x1E0D16C VA: 0x1E0D16C
	public void .ctor(ObiBendConstraintsData constraints, ObiBendConstraintsBatch source) { }

	// RVA: 0x1E0D220 Offset: 0x1E0D220 VA: 0x1E0D220 Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x1E0D398 Offset: 0x1E0D398 VA: 0x1E0D398
	public void AddConstraint(Vector3Int indices, float restBend) { }

	// RVA: 0x1E0D4EC Offset: 0x1E0D4EC VA: 0x1E0D4EC Slot: 35
	public override void Clear() { }

	// RVA: 0x1E0D580 Offset: 0x1E0D580 VA: 0x1E0D580 Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1E0D65C Offset: 0x1E0D65C VA: 0x1E0D65C Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1E0D74C Offset: 0x1E0D74C VA: 0x1E0D74C Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1E0DC60 Offset: 0x1E0DC60 VA: 0x1E0DC60 Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x1E02B90 Offset: 0x1E02B90 VA: 0x1E02B90
	public void SetParameters(float compliance, float maxBending) { }
}

// Namespace: Obi
[Serializable]
