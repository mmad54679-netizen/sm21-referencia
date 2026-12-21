// namespace: Obi
// kind: class
// source: dump.cs lines 406535-406565

public class ObiTetherConstraintsData : ObiConstraints<ObiTetherConstraintsBatch> // TypeDefIndex: 7508
{
	// Fields
	protected IConstraintsImpl<ITetherConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<ITetherConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x2321144 Offset: 0x2321144 VA: 0x2321144
	public IConstraintsImpl<ITetherConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x232114C Offset: 0x232114C VA: 0x232114C
	public void .ctor(ObiActor actor, ObiTetherConstraintsData source) { }

	// RVA: 0x23211B4 Offset: 0x23211B4 VA: 0x23211B4 Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x2321224 Offset: 0x2321224 VA: 0x2321224 Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x23212F0 Offset: 0x23212F0 VA: 0x23212F0 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x23213BC Offset: 0x23213BC VA: 0x23213BC Slot: 19
	public override ObiTetherConstraintsBatch CreateBatch(ObiTetherConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
