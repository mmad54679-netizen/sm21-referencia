// namespace: Obi
// kind: class
// source: dump.cs lines 405954-406015

public class ObiShapeMatchingConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7494
{
	// Fields
	protected ObiShapeMatchingConstraintsData m_Constraints; // 0x58
	protected IShapeMatchingConstraintsBatchImpl m_BatchImpl; // 0x60
	public ObiNativeIntList firstIndex; // 0x68
	public ObiNativeIntList numIndices; // 0x70
	public ObiNativeIntList explicitGroup; // 0x78
	public ObiNativeFloatList materialParameters; // 0x80
	public ObiNativeVector4List restComs; // 0x88
	public ObiNativeVector4List coms; // 0x90
	public ObiNativeQuaternionList orientations; // 0x98

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1C7CAAC Offset: 0x1C7CAAC VA: 0x1C7CAAC Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1C7CAB4 Offset: 0x1C7CAB4 VA: 0x1C7CAB4 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1C7CABC Offset: 0x1C7CABC VA: 0x1C7CABC Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x1C7CAC4 Offset: 0x1C7CAC4 VA: 0x1C7CAC4
	public void .ctor(ObiShapeMatchingConstraintsData constraints, ObiShapeMatchingConstraintsBatch source) { }

	// RVA: 0x1C7CC28 Offset: 0x1C7CC28 VA: 0x1C7CC28 Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x1C7CE3C Offset: 0x1C7CE3C VA: 0x1C7CE3C
	public void AddConstraint(int[] indices, bool isExplicit) { }

	// RVA: 0x1C7CF50 Offset: 0x1C7CF50 VA: 0x1C7CF50 Slot: 35
	public override void Clear() { }

	// RVA: 0x1C7CFFC Offset: 0x1C7CFFC VA: 0x1C7CFFC Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1C7D0D8 Offset: 0x1C7D0D8 VA: 0x1C7D0D8 Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1C7D218 Offset: 0x1C7D218 VA: 0x1C7D218 Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1C7D710 Offset: 0x1C7D710 VA: 0x1C7D710
	public void RecalculateRestShapeMatching() { }

	// RVA: 0x1C7D7CC Offset: 0x1C7D7CC VA: 0x1C7D7CC Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x1C7D918 Offset: 0x1C7D918 VA: 0x1C7D918
	public void SetParameters(float stiffness, float yield, float creep, float recovery, float maxDeformation) { }
}

// Namespace: Obi
[Serializable]
