// namespace: System.Data
// kind: class
// source: dump.cs lines 321797-321961

public class DataRelation // TypeDefIndex: 5324
{
	// Fields
	private DataSet _dataSet; // 0x10
	internal PropertyCollection _extendedProperties; // 0x18
	internal string _relationName; // 0x20
	private DataKey _childKey; // 0x28
	private DataKey _parentKey; // 0x30
	private UniqueConstraint _parentKeyConstraint; // 0x38
	private ForeignKeyConstraint _childKeyConstraint; // 0x40
	internal bool _nested; // 0x48
	internal bool _createConstraints; // 0x49
	private bool _checkMultipleNested; // 0x4A
	private static int s_objectTypeCount; // 0x0
	private readonly int _objectID; // 0x4C
	[CompilerGeneratedAttribute] // RVA: 0xDF918C Offset: 0xDF918C VA: 0xDF918C
	private PropertyChangedEventHandler PropertyChanging; // 0x50

	// Properties
	public virtual DataColumn[] ChildColumns { get; }
	internal DataColumn[] ChildColumnsReference { get; }
	internal DataKey ChildKey { get; }
	public virtual DataTable ChildTable { get; }
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF98A4 Offset: 0xDF98A4 VA: 0xDF98A4
	[BrowsableAttribute] // RVA: 0xDF98A4 Offset: 0xDF98A4 VA: 0xDF98A4
	public virtual DataSet DataSet { get; }
	public virtual DataColumn[] ParentColumns { get; }
	internal DataColumn[] ParentColumnsReference { get; }
	internal DataKey ParentKey { get; }
	public virtual DataTable ParentTable { get; }
	[DefaultValueAttribute] // RVA: 0xDF98E4 Offset: 0xDF98E4 VA: 0xDF98E4
	public virtual string RelationName { get; }
	[DefaultValueAttribute] // RVA: 0xDF991C Offset: 0xDF991C VA: 0xDF991C
	public virtual bool Nested { get; set; }
	public virtual UniqueConstraint ParentKeyConstraint { get; }
	public virtual ForeignKeyConstraint ChildKeyConstraint { get; }
	[BrowsableAttribute] // RVA: 0xDF9930 Offset: 0xDF9930 VA: 0xDF9930
	public PropertyCollection ExtendedProperties { get; }
	internal bool CheckMultipleNested { get; set; }
	internal int ObjectID { get; }

	// Methods

	// RVA: 0x2240C6C Offset: 0x2240C6C VA: 0x2240C6C
	public void .ctor(string relationName, DataColumn parentColumn, DataColumn childColumn, bool createConstraints) { }

	// RVA: 0x2241084 Offset: 0x2241084 VA: 0x2241084
	public void .ctor(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns) { }

	// RVA: 0x224108C Offset: 0x224108C VA: 0x224108C
	public void .ctor(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints) { }

	// RVA: 0x2241148 Offset: 0x2241148 VA: 0x2241148 Slot: 4
	public virtual DataColumn[] get_ChildColumns() { }

	// RVA: 0x2241290 Offset: 0x2241290 VA: 0x2241290
	internal DataColumn[] get_ChildColumnsReference() { }

	// RVA: 0x223B6DC Offset: 0x223B6DC VA: 0x223B6DC
	internal DataKey get_ChildKey() { }

	// RVA: 0x22412B4 Offset: 0x22412B4 VA: 0x22412B4 Slot: 5
	public virtual DataTable get_ChildTable() { }

	// RVA: 0x22412D8 Offset: 0x22412D8 VA: 0x22412D8 Slot: 6
	public virtual DataSet get_DataSet() { }

	// RVA: 0x22412FC Offset: 0x22412FC VA: 0x22412FC
	private static bool IsKeyNull(object[] values) { }

	// RVA: 0x22413D0 Offset: 0x22413D0 VA: 0x22413D0
	internal static DataRow[] GetChildRows(DataKey parentKey, DataKey childKey, DataRow parentRow, DataRowVersion version) { }

	// RVA: 0x22414A0 Offset: 0x22414A0 VA: 0x22414A0
	internal static DataRow[] GetParentRows(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version) { }

	// RVA: 0x2241540 Offset: 0x2241540 VA: 0x2241540
	internal static DataRow GetParentRow(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version) { }

	// RVA: 0x22416B8 Offset: 0x22416B8 VA: 0x22416B8
	internal void SetDataSet(DataSet dataSet) { }

	// RVA: 0x22416CC Offset: 0x22416CC VA: 0x22416CC Slot: 7
	public virtual DataColumn[] get_ParentColumns() { }

	// RVA: 0x22416F0 Offset: 0x22416F0 VA: 0x22416F0
	internal DataColumn[] get_ParentColumnsReference() { }

	// RVA: 0x223B768 Offset: 0x223B768 VA: 0x223B768
	internal DataKey get_ParentKey() { }

	// RVA: 0x22416F8 Offset: 0x22416F8 VA: 0x22416F8 Slot: 8
	public virtual DataTable get_ParentTable() { }

	// RVA: 0x224171C Offset: 0x224171C VA: 0x224171C Slot: 9
	public virtual string get_RelationName() { }

	// RVA: 0x2241740 Offset: 0x2241740 VA: 0x2241740
	internal void CheckNamespaceValidityForNestedRelations(string ns) { }

	// RVA: 0x2241A54 Offset: 0x2241A54 VA: 0x2241A54
	internal void CheckNestedRelations() { }

	// RVA: 0x2241D90 Offset: 0x2241D90 VA: 0x2241D90 Slot: 10
	public virtual bool get_Nested() { }

	// RVA: 0x2241DB4 Offset: 0x2241DB4 VA: 0x2241DB4 Slot: 11
	public virtual void set_Nested(bool value) { }

	// RVA: 0x2243214 Offset: 0x2243214 VA: 0x2243214 Slot: 12
	public virtual UniqueConstraint get_ParentKeyConstraint() { }

	// RVA: 0x2243238 Offset: 0x2243238 VA: 0x2243238
	internal void SetParentKeyConstraint(UniqueConstraint value) { }

	// RVA: 0x2243240 Offset: 0x2243240 VA: 0x2243240 Slot: 13
	public virtual ForeignKeyConstraint get_ChildKeyConstraint() { }

	// RVA: 0x2243264 Offset: 0x2243264 VA: 0x2243264
	public PropertyCollection get_ExtendedProperties() { }

	// RVA: 0x22432D0 Offset: 0x22432D0 VA: 0x22432D0
	internal bool get_CheckMultipleNested() { }

	// RVA: 0x22432D8 Offset: 0x22432D8 VA: 0x22432D8
	internal void set_CheckMultipleNested(bool value) { }

	// RVA: 0x22432E4 Offset: 0x22432E4 VA: 0x22432E4
	internal void SetChildKeyConstraint(ForeignKeyConstraint value) { }

	// RVA: 0x22432EC Offset: 0x22432EC VA: 0x22432EC
	internal void CheckState() { }

	// RVA: 0x224116C Offset: 0x224116C VA: 0x224116C
	protected void CheckStateForProperty() { }

	// RVA: 0x2240E40 Offset: 0x2240E40 VA: 0x2240E40
	private void Create(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints) { }

	// RVA: 0x224351C Offset: 0x224351C VA: 0x224351C
	internal DataRelation Clone(DataSet destination) { }

	// RVA: 0x2243AC0 Offset: 0x2243AC0 VA: 0x2243AC0
	protected internal void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	// RVA: 0x22430A8 Offset: 0x22430A8 VA: 0x22430A8
	protected internal void RaisePropertyChanging(string name) { }

	// RVA: 0x2243B8C Offset: 0x2243B8C VA: 0x2243B8C Slot: 3
	public override string ToString() { }

	// RVA: 0x2242CA4 Offset: 0x2242CA4 VA: 0x2242CA4
	internal void ValidateMultipleNestedRelations() { }

	// RVA: 0x2243B98 Offset: 0x2243B98 VA: 0x2243B98
	private bool IsAutoGenerated(DataColumn col) { }

	// RVA: 0x2243D60 Offset: 0x2243D60 VA: 0x2243D60
	internal int get_ObjectID() { }
}

// Namespace: System.Data
[DefaultMemberAttribute] // RVA: 0xDF871C Offset: 0xDF871C VA: 0xDF871C
[DefaultPropertyAttribute] // RVA: 0xDF871C Offset: 0xDF871C VA: 0xDF871C
[DefaultEventAttribute] // RVA: 0xDF871C Offset: 0xDF871C VA: 0xDF871C
