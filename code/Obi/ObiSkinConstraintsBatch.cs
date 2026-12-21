// namespace: Obi
// kind: class
// source: dump.cs lines 406016-406072

public class ObiSkinConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7495
{
	// Fields
	protected ObiSkinConstraintsData m_Constraints; // 0x58
	protected ISkinConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE27134 Offset: 0xE27134 VA: 0xE27134
	public ObiNativeVector4List skinPoints; // 0x68
	[HideInInspector] // RVA: 0xE27144 Offset: 0xE27144 VA: 0xE27144
	public ObiNativeVector4List skinNormals; // 0x70
	[HideInInspector] // RVA: 0xE27154 Offset: 0xE27154 VA: 0xE27154
	public ObiNativeFloatList skinRadiiBackstop; // 0x78
	[HideInInspector] // RVA: 0xE27164 Offset: 0xE27164 VA: 0xE27164
	public ObiNativeFloatList skinCompliance; // 0x80

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x1C7DD30 Offset: 0x1C7DD30 VA: 0x1C7DD30 Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x1C7DD38 Offset: 0x1C7DD38 VA: 0x1C7DD38 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x1C7DD40 Offset: 0x1C7DD40 VA: 0x1C7DD40 Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x1C7DD48 Offset: 0x1C7DD48 VA: 0x1C7DD48
	public void .ctor(ObiSkinConstraintsData constraints, ObiSkinConstraintsBatch source) { }

	// RVA: 0x1C7DE3C Offset: 0x1C7DE3C VA: 0x1C7DE3C Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x1C7E014 Offset: 0x1C7E014 VA: 0x1C7E014
	public void AddConstraint(int index, Vector4 point, Vector4 normal, float radius, float collisionRadius, float backstop, float stiffness) { }

	// RVA: 0x1C7E18C Offset: 0x1C7E18C VA: 0x1C7E18C Slot: 35
	public override void Clear() { }

	// RVA: 0x1C7E240 Offset: 0x1C7E240 VA: 0x1C7E240 Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x1C7E2C8 Offset: 0x1C7E2C8 VA: 0x1C7E2C8 Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1C7E3E8 Offset: 0x1C7E3E8 VA: 0x1C7E3E8 Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x1C7E760 Offset: 0x1C7E760 VA: 0x1C7E760 Slot: 33
	public override void RemoveFromSolver() { }
}

// Namespace: Obi
[Serializable]
