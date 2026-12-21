// namespace: Obi
// kind: class
// source: dump.cs lines 406142-406197

public class ObiTetherConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7497
{
	// Fields
	protected ObiTetherConstraintsData m_Constraints; // 0x58
	protected ITetherConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE271B4 Offset: 0xE271B4 VA: 0xE271B4
	public ObiNativeVector2List maxLengthsScales; // 0x68
	[HideInInspector] // RVA: 0xE271C4 Offset: 0xE271C4 VA: 0xE271C4
	public ObiNativeFloatList stiffnesses; // 0x70

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x232053C Offset: 0x232053C VA: 0x232053C Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x2320544 Offset: 0x2320544 VA: 0x2320544 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x232054C Offset: 0x232054C VA: 0x232054C Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x2320554 Offset: 0x2320554 VA: 0x2320554
	public void .ctor(ObiTetherConstraintsData constraints, ObiTetherConstraintsBatch source) { }

	// RVA: 0x2320608 Offset: 0x2320608 VA: 0x2320608 Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x2320780 Offset: 0x2320780 VA: 0x2320780
	public void AddConstraint(Vector2Int indices, float maxLength, float scale) { }

	// RVA: 0x23208A0 Offset: 0x23208A0 VA: 0x23208A0 Slot: 35
	public override void Clear() { }

	// RVA: 0x2320934 Offset: 0x2320934 VA: 0x2320934 Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x23209EC Offset: 0x23209EC VA: 0x23209EC Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x2320AC4 Offset: 0x2320AC4 VA: 0x2320AC4 Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x2320F00 Offset: 0x2320F00 VA: 0x2320F00 Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x232104C Offset: 0x232104C VA: 0x232104C
	public void SetParameters(float compliance, float scale) { }
}

// Namespace: Obi
[Serializable]
