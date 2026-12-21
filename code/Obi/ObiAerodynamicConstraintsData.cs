// namespace: Obi
// kind: class
// source: dump.cs lines 406256-406286

public class ObiAerodynamicConstraintsData : ObiConstraints<ObiAerodynamicConstraintsBatch> // TypeDefIndex: 7499
{
	// Fields
	protected IConstraintsImpl<IAerodynamicConstraintsBatchImpl> m_Implementation; // 0x30

	// Properties
	public IConstraintsImpl<IAerodynamicConstraintsBatchImpl> implementation { get; }

	// Methods

	// RVA: 0x1E0C99C Offset: 0x1E0C99C VA: 0x1E0C99C
	public IConstraintsImpl<IAerodynamicConstraintsBatchImpl> get_implementation() { }

	// RVA: 0x1E0C9A4 Offset: 0x1E0C9A4 VA: 0x1E0C9A4
	public void .ctor(ObiActor actor, ObiAerodynamicConstraintsData source) { }

	// RVA: 0x1E0CA0C Offset: 0x1E0CA0C VA: 0x1E0CA0C Slot: 16
	public override IObiConstraints Clone(ObiActor actor) { }

	// RVA: 0x1E0CA7C Offset: 0x1E0CA7C VA: 0x1E0CA7C Slot: 17
	public override void CreateImplementation() { }

	// RVA: 0x1E0CB48 Offset: 0x1E0CB48 VA: 0x1E0CB48 Slot: 18
	public override void DestroyImplementation() { }

	// RVA: 0x1E0CC14 Offset: 0x1E0CC14 VA: 0x1E0CC14 Slot: 19
	public override ObiAerodynamicConstraintsBatch CreateBatch(ObiAerodynamicConstraintsBatch source) { }
}

// Namespace: Obi
[Serializable]
