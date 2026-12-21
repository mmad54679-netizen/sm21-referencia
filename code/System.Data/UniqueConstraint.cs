// namespace: System.Data
// kind: class
// source: dump.cs lines 327656-327758

public class UniqueConstraint : Constraint // TypeDefIndex: 5419
{
	// Fields
	private DataKey _key; // 0x38
	private Index _constraintIndex; // 0x40
	internal bool _bPrimaryKey; // 0x48

	// Properties
	internal Index ConstraintIndex { get; }
	[ReadOnlyAttribute] // RVA: 0xDFA19C Offset: 0xDFA19C VA: 0xDFA19C
	public virtual DataColumn[] Columns { get; }
	internal DataColumn[] ColumnsReference { get; }
	public bool IsPrimaryKey { get; }
	internal override bool InCollection { set; }
	internal DataKey Key { get; }
	[ReadOnlyAttribute] // RVA: 0xDFA1B0 Offset: 0xDFA1B0 VA: 0xDFA1B0
	public override DataTable Table { get; }

	// Methods

	// RVA: 0x1791014 Offset: 0x1791014 VA: 0x1791014
	public void .ctor(DataColumn column) { }

	// RVA: 0x17911F4 Offset: 0x17911F4 VA: 0x17911F4
	public void .ctor(string name, DataColumn[] columns) { }

	// RVA: 0x1791234 Offset: 0x1791234 VA: 0x1791234
	public void .ctor(DataColumn[] columns) { }

	// RVA: 0x1791268 Offset: 0x1791268 VA: 0x1791268
	public void .ctor(string name, DataColumn[] columns, bool isPrimaryKey) { }

	// RVA: 0x17912B4 Offset: 0x17912B4 VA: 0x17912B4
	internal Index get_ConstraintIndex() { }

	// RVA: 0x17912BC Offset: 0x17912BC VA: 0x17912BC
	internal void ConstraintIndexClear() { }

	// RVA: 0x17912EC Offset: 0x17912EC VA: 0x17912EC
	internal void ConstraintIndexInitialize() { }

	// RVA: 0x1791338 Offset: 0x1791338 VA: 0x1791338 Slot: 16
	internal override void CheckState() { }

	// RVA: 0x1791344 Offset: 0x1791344 VA: 0x1791344
	private void NonVirtualCheckState() { }

	// RVA: 0x1791350 Offset: 0x1791350 VA: 0x1791350 Slot: 13
	internal override void CheckCanAddToCollection(ConstraintCollection constraints) { }

	// RVA: 0x1791354 Offset: 0x1791354 VA: 0x1791354 Slot: 14
	internal override bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException) { }

	// RVA: 0x17914BC Offset: 0x17914BC VA: 0x17914BC Slot: 10
	internal override bool CanEnableConstraint() { }

	// RVA: 0x1791514 Offset: 0x1791514 VA: 0x1791514 Slot: 18
	internal override bool IsConstraintViolated() { }

	// RVA: 0x17917A8 Offset: 0x17917A8 VA: 0x17917A8 Slot: 15
	internal override void CheckConstraint(DataRow row, DataRowAction action) { }

	// RVA: 0x17918D0 Offset: 0x17918D0 VA: 0x17918D0 Slot: 9
	internal override bool ContainsColumn(DataColumn column) { }

	// RVA: 0x17918DC Offset: 0x17918DC VA: 0x17918DC Slot: 11
	internal override Constraint Clone(DataSet destination) { }

	// RVA: 0x17918EC Offset: 0x17918EC VA: 0x17918EC Slot: 12
	internal override Constraint Clone(DataSet destination, bool ignorNSforTableLookup) { }

	// RVA: 0x1791DAC Offset: 0x1791DAC VA: 0x1791DAC
	internal UniqueConstraint Clone(DataTable table) { }

	// RVA: 0x17921D8 Offset: 0x17921D8 VA: 0x17921D8 Slot: 19
	public virtual DataColumn[] get_Columns() { }

	// RVA: 0x17918C8 Offset: 0x17918C8 VA: 0x17918C8
	internal DataColumn[] get_ColumnsReference() { }

	// RVA: 0x17921E4 Offset: 0x17921E4 VA: 0x17921E4
	public bool get_IsPrimaryKey() { }

	// RVA: 0x17910D4 Offset: 0x17910D4 VA: 0x17910D4
	private void Create(string constraintName, DataColumn[] columns) { }

	// RVA: 0x1792234 Offset: 0x1792234 VA: 0x1792234 Slot: 0
	public override bool Equals(object key2) { }

	// RVA: 0x17922F4 Offset: 0x17922F4 VA: 0x17922F4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x17922FC Offset: 0x17922FC VA: 0x17922FC Slot: 7
	internal override void set_InCollection(bool value) { }

	// RVA: 0x1792350 Offset: 0x1792350 VA: 0x1792350
	internal DataKey get_Key() { }

	// RVA: 0x1792358 Offset: 0x1792358 VA: 0x1792358 Slot: 8
	public override DataTable get_Table() { }
}

// Namespace: System.Data
