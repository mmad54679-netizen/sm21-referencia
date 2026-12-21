// namespace: Obi
// kind: class
// source: dump.cs lines 406411-406441

public class ObiPinConstraintsData : ObiConstraints<ObiPinConstraintsBatch> // TypeDefIndex: 7504
{
	// Fields
	protected IConstraintsImpl<IPinConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IPinConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1C7BD28 Offset: 0x1C7BD28 VA: 0x1C7BD28
	public IConstraintsImpl<IPinConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x1C7BD30 Offset: 0x1C7BD30 VA: 0x1C7BD30
	public void .ctor(ObiActor actor, ObiPinConstraintsData source) { }

	// RVA: 0x1C7BD98 Offset: 0x1C7BD98 VA: 0x1C7BD98 Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x1C7BE08 Offset: 0x1C7BE08 VA: 0x1C7BE08 Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x1C7BED4 Offset: 0x1C7BED4 VA: 0x1C7BED4 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1C7BFA0 Offset: 0x1C7BFA0 VA: 0x1C7BFA0 Slot: 19
	public override ObiPinConstraintsBatch CreateBatch(ObiPinConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
