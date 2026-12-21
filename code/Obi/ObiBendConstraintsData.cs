// namespace: Obi
// kind: class
// source: dump.cs lines 406287-406317

public class ObiBendConstraintsData : ObiConstraints<ObiBendConstraintsBatch> // TypeDefIndex: 7500
{
	// Fields
	protected IConstraintsImpl<IBendConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IBendConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1E0DDAC Offset: 0x1E0DDAC VA: 0x1E0DDAC
	public IConstraintsImpl<IBendConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x1E0DDB4 Offset: 0x1E0DDB4 VA: 0x1E0DDB4
	public void .ctor(ObiActor actor, ObiBendConstraintsData source) { }

	// RVA: 0x1E0DE1C Offset: 0x1E0DE1C VA: 0x1E0DE1C Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x1E0DE8C Offset: 0x1E0DE8C VA: 0x1E0DE8C Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x1E0DF58 Offset: 0x1E0DF58 VA: 0x1E0DF58 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1E0E024 Offset: 0x1E0E024 VA: 0x1E0E024 Slot: 19
	public override ObiBendConstraintsBatch CreateBatch(ObiBendConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
