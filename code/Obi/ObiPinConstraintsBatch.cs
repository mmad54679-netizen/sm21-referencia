// namespace: Obi
// kind: class
// source: dump.cs lines 405887-405953

public class ObiPinConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7493
{
	// Fields
	protected ObiPinConstraintsData m_Constraints; // 0x58
	protected IPinConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE270D4 Offset: 0xE270D4 VA: 0xE270D4
	public List<ObiColliderHandle> pinBodies; // 0x68
	[HideInInspector] // RVA: 0xE270E4 Offset: 0xE270E4 VA: 0xE270E4
	public ObiNativeIntList colliderIndices; // 0x70
	[HideInInspector] // RVA: 0xE270F4 Offset: 0xE270F4 VA: 0xE270F4
	public ObiNativeVector4List offsets; // 0x78
	[HideInInspector] // RVA: 0xE27104 Offset: 0xE27104 VA: 0xE27104
	public ObiNativeQuaternionList restDarbouxVectors; // 0x80
	[HideInInspector] // RVA: 0xE27114 Offset: 0xE27114 VA: 0xE27114
	public ObiNativeFloatList stiffnesses; // 0x88
	[HideInInspector] // RVA: 0xE27124 Offset: 0xE27124 VA: 0xE27124
	public ObiNativeFloatList breakThresholds; // 0x90

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1C7B214 Offset: 0x1C7B214 VA: 0x1C7B214 Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1C7B21C Offset: 0x1C7B21C VA: 0x1C7B21C Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1C7B224 Offset: 0x1C7B224 VA: 0x1C7B224 Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x1C786E0 Offset: 0x1C786E0 VA: 0x1C786E0
	public void .ctor(ObiPinConstraintsData constraints, ObiPinConstraintsBatch source) { }

	// RVA: 0x1C7B22C Offset: 0x1C7B22C VA: 0x1C7B22C Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x1C78830 Offset: 0x1C78830 VA: 0x1C78830
	public void AddConstraint(int index, ObiColliderBase body, Vector3 offset, Quaternion restDarboux) { }

	// RVA: 0x1C7B538 Offset: 0x1C7B538 VA: 0x1C7B538 Slot: 35
	public override void Clear() { }

	// RVA: 0x1C7B60C Offset: 0x1C7B60C VA: 0x1C7B60C Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1C7B694 Offset: 0x1C7B694 VA: 0x1C7B694 Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1C7B7E4 Offset: 0x1C7B7E4 VA: 0x1C7B7E4 Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1C7BBDC Offset: 0x1C7BBDC VA: 0x1C7BBDC Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x1C78D18 Offset: 0x1C78D18 VA: 0x1C78D18
	public void UpdateColliderIndices() { }

	// RVA: 0x1C78C40 Offset: 0x1C78C40 VA: 0x1C78C40
	public void BreakConstraints(float stepTime) { }
}

// Namespace: Obi
[Serializable]
