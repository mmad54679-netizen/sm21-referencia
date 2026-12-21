// namespace: System.Data
// kind: class
// source: dump.cs lines 325632-325777

public class ForeignKeyConstraint : Constraint // TypeDefIndex: 5388
{
	// Fields
	internal Rule _deleteRule; // 0x38
	internal Rule _updateRule; // 0x3C
	internal AcceptRejectRule _acceptRejectRule; // 0x40
	private DataKey _childKey; // 0x48
	private DataKey _parentKey; // 0x50

	// Properties
	internal DataKey ChildKey { get; }
	[ReadOnlyAttribute] // RVA: 0xDF9FDC Offset: 0xDF9FDC VA: 0xDF9FDC
	public virtual DataColumn[] Columns { get; }
	[ReadOnlyAttribute] // RVA: 0xDF9FF0 Offset: 0xDF9FF0 VA: 0xDF9FF0
	public override DataTable Table { get; }
	[DefaultValueAttribute] // RVA: 0xDFA004 Offset: 0xDFA004 VA: 0xDFA004
	public virtual AcceptRejectRule AcceptRejectRule { get; set; }
	[DefaultValueAttribute] // RVA: 0xDFA07C Offset: 0xDFA07C VA: 0xDFA07C
	public virtual Rule DeleteRule { get; set; }
	[ReadOnlyAttribute] // RVA: 0xDFA0F8 Offset: 0xDFA0F8 VA: 0xDFA0F8
	public virtual DataColumn[] RelatedColumns { get; }
	internal DataColumn[] RelatedColumnsReference { get; }
	internal DataKey ParentKey { get; }
	[ReadOnlyAttribute] // RVA: 0xDFA10C Offset: 0xDFA10C VA: 0xDFA10C
	public virtual DataTable RelatedTable { get; }
	[DefaultValueAttribute] // RVA: 0xDFA120 Offset: 0xDFA120 VA: 0xDFA120
	public virtual Rule UpdateRule { get; set; }

	// Methods

	// RVA: 0x1F874B8 Offset: 0x1F874B8 VA: 0x1F874B8
	public void .ctor(DataColumn[] parentColumns, DataColumn[] childColumns) { }

	// RVA: 0x1F87504 Offset: 0x1F87504 VA: 0x1F87504
	public void .ctor(string constraintName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	// RVA: 0x1F876EC Offset: 0x1F876EC VA: 0x1F876EC
	internal DataKey get_ChildKey() { }

	// RVA: 0x1F87714 Offset: 0x1F87714 VA: 0x1F87714 Slot: 19
	public virtual DataColumn[] get_Columns() { }

	// RVA: 0x1F87740 Offset: 0x1F87740 VA: 0x1F87740 Slot: 8
	public override DataTable get_Table() { }

	// RVA: 0x1F8776C Offset: 0x1F8776C VA: 0x1F8776C Slot: 13
	internal override void CheckCanAddToCollection(ConstraintCollection constraints) { }

	// RVA: 0x1F878B0 Offset: 0x1F878B0 VA: 0x1F878B0 Slot: 14
	internal override bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException) { }

	// RVA: 0x1F878B8 Offset: 0x1F878B8 VA: 0x1F878B8
	internal bool IsKeyNull(object[] values) { }

	// RVA: 0x1F8798C Offset: 0x1F8798C VA: 0x1F8798C Slot: 18
	internal override bool IsConstraintViolated() { }

	// RVA: 0x1F87B88 Offset: 0x1F87B88 VA: 0x1F87B88 Slot: 10
	internal override bool CanEnableConstraint() { }

	// RVA: 0x1F87CFC Offset: 0x1F87CFC VA: 0x1F87CFC
	internal void CascadeCommit(DataRow row) { }

	// RVA: 0x1F87E78 Offset: 0x1F87E78 VA: 0x1F87E78
	internal void CascadeDelete(DataRow row) { }

	// RVA: 0x1F88358 Offset: 0x1F88358 VA: 0x1F88358
	internal void CascadeRollback(DataRow row) { }

	// RVA: 0x1F88580 Offset: 0x1F88580 VA: 0x1F88580
	internal void CascadeUpdate(DataRow row) { }

	// RVA: 0x1F88A2C Offset: 0x1F88A2C VA: 0x1F88A2C
	internal void CheckCanClearParentTable(DataTable table) { }

	// RVA: 0x1F88B28 Offset: 0x1F88B28 VA: 0x1F88B28
	internal void CheckCanRemoveParentRow(DataRow row) { }

	// RVA: 0x1F88C1C Offset: 0x1F88C1C VA: 0x1F88C1C
	internal void CheckCascade(DataRow row, DataRowAction action) { }

	// RVA: 0x1F88D04 Offset: 0x1F88D04 VA: 0x1F88D04 Slot: 15
	internal override void CheckConstraint(DataRow childRow, DataRowAction action) { }

	// RVA: 0x1F89008 Offset: 0x1F89008 VA: 0x1F89008
	private void NonVirtualCheckState() { }

	// RVA: 0x1F89250 Offset: 0x1F89250 VA: 0x1F89250 Slot: 16
	internal override void CheckState() { }

	// RVA: 0x1F89254 Offset: 0x1F89254 VA: 0x1F89254 Slot: 20
	public virtual AcceptRejectRule get_AcceptRejectRule() { }

	// RVA: 0x1F8927C Offset: 0x1F8927C VA: 0x1F8927C Slot: 21
	public virtual void set_AcceptRejectRule(AcceptRejectRule value) { }

	// RVA: 0x1F89310 Offset: 0x1F89310 VA: 0x1F89310 Slot: 9
	internal override bool ContainsColumn(DataColumn column) { }

	// RVA: 0x1F8935C Offset: 0x1F8935C VA: 0x1F8935C Slot: 11
	internal override Constraint Clone(DataSet destination) { }

	// RVA: 0x1F8936C Offset: 0x1F8936C VA: 0x1F8936C Slot: 12
	internal override Constraint Clone(DataSet destination, bool ignorNSforTableLookup) { }

	// RVA: 0x1F89A1C Offset: 0x1F89A1C VA: 0x1F89A1C
	internal ForeignKeyConstraint Clone(DataTable destination) { }

	// RVA: 0x1F87554 Offset: 0x1F87554 VA: 0x1F87554
	private void Create(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	// RVA: 0x1F89F88 Offset: 0x1F89F88 VA: 0x1F89F88 Slot: 22
	public virtual Rule get_DeleteRule() { }

	// RVA: 0x1F89FB0 Offset: 0x1F89FB0 VA: 0x1F89FB0 Slot: 23
	public virtual void set_DeleteRule(Rule value) { }

	// RVA: 0x1F8A044 Offset: 0x1F8A044 VA: 0x1F8A044 Slot: 0
	public override bool Equals(object key) { }

	// RVA: 0x1F8A13C Offset: 0x1F8A13C VA: 0x1F8A13C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1F8A144 Offset: 0x1F8A144 VA: 0x1F8A144 Slot: 24
	public virtual DataColumn[] get_RelatedColumns() { }

	// RVA: 0x1F899F4 Offset: 0x1F899F4 VA: 0x1F899F4
	internal DataColumn[] get_RelatedColumnsReference() { }

	// RVA: 0x1F88BF4 Offset: 0x1F88BF4 VA: 0x1F88BF4
	internal DataKey get_ParentKey() { }

	// RVA: 0x1F8A170 Offset: 0x1F8A170 VA: 0x1F8A170
	internal DataRelation FindParentRelation() { }

	// RVA: 0x1F8A240 Offset: 0x1F8A240 VA: 0x1F8A240 Slot: 25
	public virtual DataTable get_RelatedTable() { }

	// RVA: 0x1F8A26C Offset: 0x1F8A26C VA: 0x1F8A26C Slot: 26
	public virtual Rule get_UpdateRule() { }

	// RVA: 0x1F8A294 Offset: 0x1F8A294 VA: 0x1F8A294 Slot: 27
	public virtual void set_UpdateRule(Rule value) { }
}

// Namespace: System.Data
