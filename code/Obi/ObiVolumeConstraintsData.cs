// namespace: Obi
// kind: class
// source: dump.cs lines 406566-406595

public class ObiVolumeConstraintsData : ObiConstraints<ObiVolumeConstraintsBatch> // TypeDefIndex: 7509
{
	// Fields
	protected IConstraintsImpl<IVolumeConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IVolumeConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x232AC6C Offset: 0x232AC6C VA: 0x232AC6C
	public IConstraintsImpl<IVolumeConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x232AC74 Offset: 0x232AC74 VA: 0x232AC74
	public void .ctor(ObiActor actor, ObiVolumeConstraintsData source) { }

	// RVA: 0x232ACDC Offset: 0x232ACDC VA: 0x232ACDC Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x232AD4C Offset: 0x232AD4C VA: 0x232AD4C Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x232AE18 Offset: 0x232AE18 VA: 0x232AE18 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x232AEE4 Offset: 0x232AEE4 VA: 0x232AEE4 Slot: 19
	public override ObiVolumeConstraintsBatch CreateBatch(ObiVolumeConstraintsBatch source) { }
}

// Namespace: Obi
