// namespace: Obi
// kind: class
// source: dump.cs lines 406380-406410

public class ObiDistanceConstraintsData : ObiConstraints<ObiDistanceConstraintsBatch> // TypeDefIndex: 7503
{
	// Fields
	protected IConstraintsImpl<IDistanceConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IDistanceConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1998060 Offset: 0x1998060 VA: 0x1998060
	public IConstraintsImpl<IDistanceConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x198D7C4 Offset: 0x198D7C4 VA: 0x198D7C4
	public void .ctor(ObiActor actor, ObiDistanceConstraintsData source) { }

	// RVA: 0x1998068 Offset: 0x1998068 VA: 0x1998068 Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x19980D8 Offset: 0x19980D8 VA: 0x19980D8 Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x19981A4 Offset: 0x19981A4 VA: 0x19981A4 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1998270 Offset: 0x1998270 VA: 0x1998270 Slot: 19
	public override ObiDistanceConstraintsBatch CreateBatch(ObiDistanceConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
