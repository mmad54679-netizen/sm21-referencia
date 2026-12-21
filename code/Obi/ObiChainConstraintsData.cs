// namespace: Obi
// kind: class
// source: dump.cs lines 406349-406379

public class ObiChainConstraintsData : ObiConstraints<ObiChainConstraintsBatch> // TypeDefIndex: 7502
{
	// Fields
	protected IConstraintsImpl<IChainConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IChainConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1988E90 Offset: 0x1988E90 VA: 0x1988E90
	public IConstraintsImpl<IChainConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x1988E98 Offset: 0x1988E98 VA: 0x1988E98
	public void .ctor(ObiActor actor, ObiChainConstraintsData source) { }

	// RVA: 0x1988F00 Offset: 0x1988F00 VA: 0x1988F00 Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x1988F70 Offset: 0x1988F70 VA: 0x1988F70 Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x198903C Offset: 0x198903C VA: 0x198903C Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1989108 Offset: 0x1989108 VA: 0x1989108 Slot: 19
	public override ObiChainConstraintsBatch CreateBatch(ObiChainConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
