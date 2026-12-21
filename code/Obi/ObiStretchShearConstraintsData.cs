// namespace: Obi
// kind: class
// source: dump.cs lines 406504-406534

public class ObiStretchShearConstraintsData : ObiConstraints<ObiStretchShearConstraintsBatch> // TypeDefIndex: 7507
{
	// Fields
	protected IConstraintsImpl<IStretchShearConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IStretchShearConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1C8C3FC Offset: 0x1C8C3FC VA: 0x1C8C3FC
	public IConstraintsImpl<IStretchShearConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x1C8C404 Offset: 0x1C8C404 VA: 0x1C8C404
	public void .ctor(ObiActor actor, ObiStretchShearConstraintsData source) { }

	// RVA: 0x1C8C46C Offset: 0x1C8C46C VA: 0x1C8C46C Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x1C8C4DC Offset: 0x1C8C4DC VA: 0x1C8C4DC Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x1C8C5A8 Offset: 0x1C8C5A8 VA: 0x1C8C5A8 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1C8C674 Offset: 0x1C8C674 VA: 0x1C8C674 Slot: 19
	public override ObiStretchShearConstraintsBatch CreateBatch(ObiStretchShearConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
