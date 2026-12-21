// namespace: Obi
// kind: class
// source: dump.cs lines 406198-406255

public class ObiVolumeConstraintsBatch : ObiConstraintsBatch // TypeDefIndex: 7498
{
	// Fields
	protected ObiVolumeConstraintsData m_Constraints; // 0x58
	protected IVolumeConstraintsBatchImpl m_BatchImpl; // 0x60
	[HideInInspector] // RVA: 0xE271D4 Offset: 0xE271D4 VA: 0xE271D4
	public ObiNativeIntList firstTriangle; // 0x68
	[HideInInspector] // RVA: 0xE271E4 Offset: 0xE271E4 VA: 0xE271E4
	public ObiNativeFloatList restVolumes; // 0x70
	[HideInInspector] // RVA: 0xE271F4 Offset: 0xE271F4 VA: 0xE271F4
	public ObiNativeVector2List pressureStiffness; // 0x78

	// Properties
	public override Oni.ConstraintType constraintType { get; }
	public override IObiConstraints constraints { get; }
	public override IConstraintsBatchImpl implementation { get; }

	// Methods

	// RVA: 0x232A1E8 Offset: 0x232A1E8 VA: 0x232A1E8 Slot: 26
	public override Oni.ConstraintType get_constraintType() { }

	// RVA: 0x232A1F0 Offset: 0x232A1F0 VA: 0x232A1F0 Slot: 28
	public override IObiConstraints get_constraints() { }

	// RVA: 0x232A1F8 Offset: 0x232A1F8 VA: 0x232A1F8 Slot: 27
	public override IConstraintsBatchImpl get_implementation() { }

	// RVA: 0x232A200 Offset: 0x232A200 VA: 0x232A200
	public void .ctor(ObiVolumeConstraintsData constraints, ObiVolumeConstraintsBatch source) { }

	// RVA: 0x232A2DC Offset: 0x232A2DC VA: 0x232A2DC Slot: 29
	public override IObiConstraintsBatch Clone(IObiConstraints constraints) { }

	// RVA: 0x232A484 Offset: 0x232A484 VA: 0x232A484
	public void AddConstraint(int[] triangles, float restVolume) { }

	// RVA: 0x232A5A0 Offset: 0x232A5A0 VA: 0x232A5A0 Slot: 35
	public override void Clear() { }

	// RVA: 0x232A644 Offset: 0x232A644 VA: 0x232A644 Slot: 31
	public override void GetParticlesInvolved(int index, List<int> particles) { }

	// RVA: 0x232A648 Offset: 0x232A648 VA: 0x232A648 Slot: 30
	protected override void SwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x232A6F8 Offset: 0x232A6F8 VA: 0x232A6F8 Slot: 32
	public override void AddToSolver() { }

	// RVA: 0x232AA70 Offset: 0x232AA70 VA: 0x232AA70 Slot: 33
	public override void RemoveFromSolver() { }

	// RVA: 0x232ABBC Offset: 0x232ABBC VA: 0x232ABBC
	public void SetParameters(float compliance, float pressure) { }
}

// Namespace: Obi
[Serializable]
