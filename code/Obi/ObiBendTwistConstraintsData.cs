// namespace: Obi
// kind: class
// source: dump.cs lines 406318-406348

public class ObiBendTwistConstraintsData : ObiConstraints<ObiBendTwistConstraintsBatch> // TypeDefIndex: 7501
{
	// Fields
	protected IConstraintsImpl<IBendTwistConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IBendTwistConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1E0EBF8 Offset: 0x1E0EBF8 VA: 0x1E0EBF8
	public IConstraintsImpl<IBendTwistConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x1E0EC00 Offset: 0x1E0EC00 VA: 0x1E0EC00
	public void .ctor(ObiActor actor, ObiBendTwistConstraintsData source) { }

	// RVA: 0x1E0EC68 Offset: 0x1E0EC68 VA: 0x1E0EC68 Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x1E0ECD8 Offset: 0x1E0ECD8 VA: 0x1E0ECD8 Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x1E0EDA4 Offset: 0x1E0EDA4 VA: 0x1E0EDA4 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1E0EE70 Offset: 0x1E0EE70 VA: 0x1E0EE70 Slot: 19
	public override ObiBendTwistConstraintsBatch CreateBatch(ObiBendTwistConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
