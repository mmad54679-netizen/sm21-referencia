// namespace: Obi
// kind: class
// source: dump.cs lines 405819-405886

public class ObiDistanceConstraintsBatch : ObiConstraintsBatch, IStructuralConstraintBatch // TypeDefIndex: 7492
{
	// Fields
	protected ObiDistanceConstraintsData m_Constraints; // 0x58
	protected IDistanceConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE270B4 Offset: 0xE270B4 VA: 0xE270B4
	public ObiNativeFloatList restLengths; // 0x68
	[HideInInspector] // RVA: 0xE270C4 Offset: 0xE270C4 VA: 0xE270C4
	public ObiNativeVector2List stiffnesses; // 0x70

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1997240 Offset: 0x1997240 VA: 0x1997240 Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1997248 Offset: 0x1997248 VA: 0x1997248 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1997250 Offset: 0x1997250 VA: 0x1997250 Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x198D82C Offset: 0x198D82C VA: 0x198D82C
	public void .ctor(ObiDistanceConstraintsData constraints, ObiDistanceConstraintsBatch source) { }

	// RVA: 0x198D8D8 Offset: 0x198D8D8 VA: 0x198D8D8
	public void AddConstraint(Vector2Int indices, float restLength) { }

	// RVA: 0x1997258 Offset: 0x1997258 VA: 0x1997258 Slot: 35
	public override void Clear() { }

	// RVA: 0x19972E8 Offset: 0x19972E8 VA: 0x19972E8 Slot: 36
	public float GetRestLength(int index) { }

	// RVA: 0x1997350 Offset: 0x1997350 VA: 0x1997350 Slot: 37
	public void SetRestLength(int index, float restLength) { }

	// RVA: 0x19973C8 Offset: 0x19973C8 VA: 0x19973C8 Slot: 38
	public ParticlePair GetParticleIndices(int index) { }

	// RVA: 0x1997470 Offset: 0x1997470 VA: 0x1997470 Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1997528 Offset: 0x1997528 VA: 0x1997528 Slot: 34
	protected override void CopyConstraint(ObiConstraintsBatch batch, int constraintIndex) { }

	// RVA: 0x19976CC Offset: 0x19976CC VA: 0x19976CC Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x19977A4 Offset: 0x19977A4 VA: 0x19977A4 Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x199791C Offset: 0x199791C VA: 0x199791C Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1997DA0 Offset: 0x1997DA0 VA: 0x1997DA0 Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x1997EEC Offset: 0x1997EEC VA: 0x1997EEC
	public void SetParameters(float compliance, float slack, float stretchingScale) { }
}

// Namespace: Obi
[Serializable]
