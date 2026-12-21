// namespace: Obi
// kind: class
// source: dump.cs lines 405392-405445

public class ObiAerodynamicConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7486
{
	// Fields
	protected ObiAerodynamicConstraintsData m_Constraints; // 0x58
	protected IAerodynamicConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE26EEC Offset: 0xE26EEC VA: 0xE26EEC
	public ObiNativeFloatList aerodynamicCoeffs; // 0x68

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1E0C0CC Offset: 0x1E0C0CC VA: 0x1E0C0CC Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1E0C0D4 Offset: 0x1E0C0D4 VA: 0x1E0C0D4 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1E0C0DC Offset: 0x1E0C0DC VA: 0x1E0C0DC Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x1E0C0E4 Offset: 0x1E0C0E4 VA: 0x1E0C0E4
	public void .ctor(ObiAerodynamicConstraintsData constraints, ObiAerodynamicConstraintsBatch source) { }

	// RVA: 0x1E0C170 Offset: 0x1E0C170 VA: 0x1E0C170 Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x1E0C2A8 Offset: 0x1E0C2A8 VA: 0x1E0C2A8
	public void AddConstraint(int index, float area, float drag, float lift) { }

	// RVA: 0x1E0C37C Offset: 0x1E0C37C VA: 0x1E0C37C Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1E0C404 Offset: 0x1E0C404 VA: 0x1E0C404 Slot: 35
	public override void Clear() { }

	// RVA: 0x1E0C480 Offset: 0x1E0C480 VA: 0x1E0C480 Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1E0C548 Offset: 0x1E0C548 VA: 0x1E0C548 Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1E0C850 Offset: 0x1E0C850 VA: 0x1E0C850 Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x1E0329C Offset: 0x1E0329C VA: 0x1E0329C
	public void SetParameters(float drag, float lift) { }
}

// Namespace: Obi
[Serializable]
