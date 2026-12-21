// namespace: Obi
// kind: class
// source: dump.cs lines 406073-406141

public class ObiStretchShearConstraintsBatch : ObiConstraintsBatch, IStructuralConstraintBatch // TypeDefIndex: 7496
{
	// Fields
	protected ObiStretchShearConstraintsData m_Constraints; // 0x58
	protected IStretchShearConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE27174 Offset: 0xE27174 VA: 0xE27174
	public ObiNativeIntList orientationIndices; // 0x68
	[HideInInspector] // RVA: 0xE27184 Offset: 0xE27184 VA: 0xE27184
	public ObiNativeFloatList restLengths; // 0x70
	[HideInInspector] // RVA: 0xE27194 Offset: 0xE27194 VA: 0xE27194
	public ObiNativeQuaternionList restOrientations; // 0x78
	[HideInInspector] // RVA: 0xE271A4 Offset: 0xE271A4 VA: 0xE271A4
	public ObiNativeVector3List stiffnesses; // 0x80

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1C8B3C0 Offset: 0x1C8B3C0 VA: 0x1C8B3C0 Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1C8B3C8 Offset: 0x1C8B3C8 VA: 0x1C8B3C8 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1C8B3D0 Offset: 0x1C8B3D0 VA: 0x1C8B3D0 Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x1C8B3D8 Offset: 0x1C8B3D8 VA: 0x1C8B3D8
	public void .ctor(ObiStretchShearConstraintsData constraints, ObiStretchShearConstraintsBatch source) { }

	// RVA: 0x1C8B4D8 Offset: 0x1C8B4D8 VA: 0x1C8B4D8 Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x1C8B6C0 Offset: 0x1C8B6C0 VA: 0x1C8B6C0
	public void AddConstraint(Vector2Int indices, int orientationIndex, float restLength, Quaternion restOrientation) { }

	// RVA: 0x1C8B840 Offset: 0x1C8B840 VA: 0x1C8B840 Slot: 35
	public override void Clear() { }

	// RVA: 0x1C8B8FC Offset: 0x1C8B8FC VA: 0x1C8B8FC Slot: 36
	public float GetRestLength(int index) { }

	// RVA: 0x1C8B964 Offset: 0x1C8B964 VA: 0x1C8B964 Slot: 37
	public void SetRestLength(int index, float restLength) { }

	// RVA: 0x1C8B9DC Offset: 0x1C8B9DC VA: 0x1C8B9DC Slot: 38
	public ParticlePair GetParticleIndices(int index) { }

	// RVA: 0x1C8BA84 Offset: 0x1C8BA84 VA: 0x1C8BA84 Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1C8BB3C Offset: 0x1C8BB3C VA: 0x1C8BB3C Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1C8BC4C Offset: 0x1C8BC4C VA: 0x1C8BC4C Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1C8C1DC Offset: 0x1C8C1DC VA: 0x1C8C1DC Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x1C8C328 Offset: 0x1C8C328 VA: 0x1C8C328
	public void SetParameters(float stretchCompliance, float shear1Compliance, float shear2Compliance) { }
}

// Namespace: Obi
[Serializable]
