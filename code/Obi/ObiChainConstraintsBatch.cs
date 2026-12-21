// namespace: Obi
// kind: class
// source: dump.cs lines 405558-405614

public class ObiChainConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7489
{
	// Fields
	protected ObiChainConstraintsData m_Constraints; // 0x58
	protected IChainConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE26F3C Offset: 0xE26F3C VA: 0xE26F3C
	public ObiNativeIntList firstParticle; // 0x68
	[HideInInspector] // RVA: 0xE26F4C Offset: 0xE26F4C VA: 0xE26F4C
	public ObiNativeIntList numParticles; // 0x70
	[HideInInspector] // RVA: 0xE26F5C Offset: 0xE26F5C VA: 0xE26F5C
	public ObiNativeVector2List lengths; // 0x78

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1988188 Offset: 0x1988188 VA: 0x1988188 Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1988190 Offset: 0x1988190 VA: 0x1988190 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1988198 Offset: 0x1988198 VA: 0x1988198 Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x19881A0 Offset: 0x19881A0 VA: 0x19881A0
	public void .ctor(ObiChainConstraintsData constraints, ObiChainConstraintsBatch source) { }

	// RVA: 0x198846C Offset: 0x198846C VA: 0x198846C Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x1988604 Offset: 0x1988604 VA: 0x1988604
	public void AddConstraint(int[] indices, float restLength, float stretchStiffness, float compressionStiffness) { }

	// RVA: 0x1988780 Offset: 0x1988780 VA: 0x1988780 Slot: 35
	public override void Clear() { }

	// RVA: 0x1988884 Offset: 0x1988884 VA: 0x1988884 Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1988888 Offset: 0x1988888 VA: 0x1988888 Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1988930 Offset: 0x1988930 VA: 0x1988930 Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1988C5C Offset: 0x1988C5C VA: 0x1988C5C Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x1988DA8 Offset: 0x1988DA8 VA: 0x1988DA8
	public void SetParameters(float tightness) { }
}

// Namespace: Obi
