// namespace: Obi
// kind: class
// source: dump.cs lines 406442-406472

public class ObiShapeMatchingConstraintsData : ObiConstraints<ObiShapeMatchingConstraintsBatch> // TypeDefIndex: 7505
{
	// Fields
	protected IConstraintsImpl<IShapeMatchingConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IShapeMatchingConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1C7DA48 Offset: 0x1C7DA48 VA: 0x1C7DA48
	public IConstraintsImpl<IShapeMatchingConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x1C7DA50 Offset: 0x1C7DA50 VA: 0x1C7DA50
	public void .ctor(ObiActor actor, ObiShapeMatchingConstraintsData source) { }

	// RVA: 0x1C7DAB8 Offset: 0x1C7DAB8 VA: 0x1C7DAB8 Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x1C7DB28 Offset: 0x1C7DB28 VA: 0x1C7DB28 Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x1C7DBF4 Offset: 0x1C7DBF4 VA: 0x1C7DBF4 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1C7DCC0 Offset: 0x1C7DCC0 VA: 0x1C7DCC0 Slot: 19
	public override ObiShapeMatchingConstraintsBatch CreateBatch(ObiShapeMatchingConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
