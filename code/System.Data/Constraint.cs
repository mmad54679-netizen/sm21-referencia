// namespace: System.Data
// kind: class
// source: dump.cs lines 319572-319663

public abstract class Constraint // TypeDefIndex: 5295
{
	// Fields
	private string _schemaName; // 0x10
	private bool _inCollection; // 0x18
	private DataSet _dataSet; // 0x20
	internal string _name; // 0x28
	internal PropertyCollection _extendedProperties; // 0x30

	// Properties
	[DefaultValueAttribute] // RVA: 0xDF93D0 Offset: 0xDF93D0 VA: 0xDF93D0
	public virtual string ConstraintName { get; set; }
	internal string SchemaName { get; set; }
	internal virtual bool InCollection { get; set; }
	public abstract DataTable Table { get; }
	[BrowsableAttribute] // RVA: 0xDF9408 Offset: 0xDF9408 VA: 0xDF9408
	public PropertyCollection ExtendedProperties { get; }
	[CLSCompliantAttribute] // RVA: 0xDF941C Offset: 0xDF941C VA: 0xDF941C
	protected virtual DataSet _DataSet { get; }

	// Methods

	// RVA: 0x2232DB0 Offset: 0x2232DB0 VA: 0x2232DB0 Slot: 4
	public virtual string get_ConstraintName() { }

	// RVA: 0x2232DB8 Offset: 0x2232DB8 VA: 0x2232DB8 Slot: 5
	public virtual void set_ConstraintName(string value) { }

	// RVA: 0x2233210 Offset: 0x2233210 VA: 0x2233210
	internal string get_SchemaName() { }

	// RVA: 0x2233258 Offset: 0x2233258 VA: 0x2233258
	internal void set_SchemaName(string value) { }

	// RVA: 0x223328C Offset: 0x223328C VA: 0x223328C Slot: 6
	internal virtual bool get_InCollection() { }

	// RVA: 0x2233294 Offset: 0x2233294 VA: 0x2233294 Slot: 7
	internal virtual void set_InCollection(bool value) { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract DataTable get_Table();

	// RVA: 0x22332E4 Offset: 0x22332E4 VA: 0x22332E4
	public PropertyCollection get_ExtendedProperties() { }

	// RVA: -1 Offset: -1 Slot: 9
	internal abstract bool ContainsColumn(DataColumn column);

	// RVA: -1 Offset: -1 Slot: 10
	internal abstract bool CanEnableConstraint();

	// RVA: -1 Offset: -1 Slot: 11
	internal abstract Constraint Clone(DataSet destination);

	// RVA: -1 Offset: -1 Slot: 12
	internal abstract Constraint Clone(DataSet destination, bool ignoreNSforTableLookup);

	// RVA: 0x2233350 Offset: 0x2233350 VA: 0x2233350
	internal void CheckConstraint() { }

	// RVA: -1 Offset: -1 Slot: 13
	internal abstract void CheckCanAddToCollection(ConstraintCollection constraint);

	// RVA: -1 Offset: -1 Slot: 14
	internal abstract bool CanBeRemovedFromCollection(ConstraintCollection constraint, bool fThrowException);

	// RVA: -1 Offset: -1 Slot: 15
	internal abstract void CheckConstraint(DataRow row, DataRowAction action);

	// RVA: -1 Offset: -1 Slot: 16
	internal abstract void CheckState();

	// RVA: 0x22333CC Offset: 0x22333CC VA: 0x22333CC
	protected void CheckStateForProperty() { }

	// RVA: 0x22334FC Offset: 0x22334FC VA: 0x22334FC Slot: 17
	protected virtual DataSet get__DataSet() { }

	// RVA: -1 Offset: -1 Slot: 18
	internal abstract bool IsConstraintViolated();

	// RVA: 0x2233504 Offset: 0x2233504 VA: 0x2233504 Slot: 3
	public override string ToString() { }

	// RVA: 0x2233510 Offset: 0x2233510 VA: 0x2233510
	protected void .ctor() { }
}

// Namespace: System.Data
[DefaultEventAttribute] // RVA: 0xDF854C Offset: 0xDF854C VA: 0xDF854C
[DefaultMemberAttribute] // RVA: 0xDF854C Offset: 0xDF854C VA: 0xDF854C
