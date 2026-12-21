// namespace: System.Data
// kind: class
// source: dump.cs lines 319784-319812

internal class ConstraintEnumerator // TypeDefIndex: 5298
{
	// Fields
	private IEnumerator _tables; // 0x10
	private IEnumerator _constraints; // 0x18
	private Constraint _currentObject; // 0x20

	// Properties
	protected Constraint CurrentObject { get; }

	// Methods

	// RVA: 0x2235338 Offset: 0x2235338 VA: 0x2235338
	public void .ctor(DataSet dataSet) { }

	// RVA: 0x2235390 Offset: 0x2235390 VA: 0x2235390
	public bool GetNext() { }

	// RVA: 0x2235680 Offset: 0x2235680 VA: 0x2235680
	public Constraint GetConstraint() { }

	// RVA: 0x2235688 Offset: 0x2235688 VA: 0x2235688 Slot: 4
	protected virtual bool IsValidCandidate(Constraint constraint) { }

	// RVA: 0x2235690 Offset: 0x2235690 VA: 0x2235690
	protected Constraint get_CurrentObject() { }
}

// Namespace: System.Data
