// namespace: Obi
// kind: class
// source: dump.cs lines 405502-405557

public class ObiBendTwistConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7488
{
	// Fields
	protected ObiBendTwistConstraintsData m_Constraints; // 0x58
	protected IBendTwistConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE26F1C Offset: 0xE26F1C VA: 0xE26F1C
	public ObiNativeQuaternionList restDarbouxVectors; // 0x68
	[HideInInspector] // RVA: 0xE26F2C Offset: 0xE26F2C VA: 0xE26F2C
	public ObiNativeVector3List stiffnesses; // 0x70

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1E0E088 Offset: 0x1E0E088 VA: 0x1E0E088 Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1E0E090 Offset: 0x1E0E090 VA: 0x1E0E090 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1E0E098 Offset: 0x1E0E098 VA: 0x1E0E098 Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x1E0E0A0 Offset: 0x1E0E0A0 VA: 0x1E0E0A0
	public void .ctor(ObiBendTwistConstraintsData constraints, ObiBendTwistConstraintsBatch source) { }

	// RVA: 0x1E0E154 Offset: 0x1E0E154 VA: 0x1E0E154 Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x1E0E2CC Offset: 0x1E0E2CC VA: 0x1E0E2CC
	public void AddConstraint(Vector2Int indices, Quaternion restDarboux) { }

	// RVA: 0x1E0E40C Offset: 0x1E0E40C VA: 0x1E0E40C Slot: 35
	public override void Clear() { }

	// RVA: 0x1E0E4A0 Offset: 0x1E0E4A0 VA: 0x1E0E4A0 Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1E0E558 Offset: 0x1E0E558 VA: 0x1E0E558 Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1E0E648 Offset: 0x1E0E648 VA: 0x1E0E648 Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1E0EAAC Offset: 0x1E0EAAC VA: 0x1E0EAAC Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x1E03048 Offset: 0x1E03048 VA: 0x1E03048
	public void SetParameters(float torsionCompliance, float bend1Compliance, float bend2Compliance) { }
}

// Namespace: Obi
[Serializable]
