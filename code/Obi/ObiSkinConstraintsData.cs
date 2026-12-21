// namespace: Obi
// kind: class
// source: dump.cs lines 406473-406503

public class ObiSkinConstraintsData : ObiConstraints<ObiSkinConstraintsBatch> // TypeDefIndex: 7506
{
	// Fields
	protected IConstraintsImpl<ISkinConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<ISkinConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1C7E8AC Offset: 0x1C7E8AC VA: 0x1C7E8AC
	public IConstraintsImpl<ISkinConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x1C7E8B4 Offset: 0x1C7E8B4 VA: 0x1C7E8B4
	public void .ctor(ObiActor actor, ObiSkinConstraintsData source) { }

	// RVA: 0x1C7E91C Offset: 0x1C7E91C VA: 0x1C7E91C Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x1C7E98C Offset: 0x1C7E98C VA: 0x1C7E98C Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x1C7EA58 Offset: 0x1C7EA58 VA: 0x1C7EA58 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1C7EB24 Offset: 0x1C7EB24 VA: 0x1C7EB24 Slot: 19
	public override ObiSkinConstraintsBatch CreateBatch(ObiSkinConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
