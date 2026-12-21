// namespace: System.Data
// kind: class
// source: dump.cs lines 322190-322428

public class DataRow // TypeDefIndex: 5329
{
	// Fields
	private readonly DataTable _table; // 0x10
	private readonly DataColumnCollection _columns; // 0x18
	internal int _oldRecord; // 0x20
	internal int _newRecord; // 0x24
	internal int _tempRecord; // 0x28
	internal long _rowID; // 0x30
	internal DataRowAction _action; // 0x38
	internal bool _inChangingEvent; // 0x3C
	internal bool _inDeletingEvent; // 0x3D
	internal bool _inCascade; // 0x3E
	private DataColumn _lastChangedColumn; // 0x40
	private int _countColumnChange; // 0x48
	private DataError _error; // 0x50
	private int _rbTreeNodeId; // 0x58
	private static int s_objectTypeCount; // 0x0
	internal readonly int _objectID; // 0x5C

	// Properties
	internal DataColumn LastChangedColumn { get; set; }
	internal bool HasPropertyChanged { get; }
	internal int RBTreeNodeId { get; set; }
	public string RowError { get; set; }
	internal long rowID { get; set; }
	public DataRowState RowState { get; }
	public DataTable Table { get; }
	public string Item { set; }
	public object Item { get; set; }
	public object Item { get; }
	public object[] ItemArray { set; }
	public bool HasErrors { get; }

	// Methods

	// RVA: 0x22464CC Offset: 0x22464CC VA: 0x22464CC
	protected internal void .ctor(DataRowBuilder builder) { }

	// RVA: 0x2246574 Offset: 0x2246574 VA: 0x2246574
	internal DataColumn get_LastChangedColumn() { }

	// RVA: 0x2239FDC Offset: 0x2239FDC VA: 0x2239FDC
	internal void set_LastChangedColumn(DataColumn value) { }

	// RVA: 0x2246590 Offset: 0x2246590 VA: 0x2246590
	internal bool get_HasPropertyChanged() { }

	// RVA: 0x22465A0 Offset: 0x22465A0 VA: 0x22465A0
	internal int get_RBTreeNodeId() { }

	// RVA: 0x22465A8 Offset: 0x22465A8 VA: 0x22465A8
	internal void set_RBTreeNodeId(int value) { }

	// RVA: 0x2246650 Offset: 0x2246650 VA: 0x2246650
	public string get_RowError() { }

	// RVA: 0x223BC48 Offset: 0x223BC48 VA: 0x223BC48
	public void set_RowError(string value) { }

	// RVA: 0x22466B4 Offset: 0x22466B4 VA: 0x22466B4
	private void RowErrorChanged() { }

	// RVA: 0x2246714 Offset: 0x2246714 VA: 0x2246714
	internal long get_rowID() { }

	// RVA: 0x224671C Offset: 0x224671C VA: 0x224671C
	internal void set_rowID(long value) { }

	// RVA: 0x223AB20 Offset: 0x223AB20 VA: 0x223AB20
	public DataRowState get_RowState() { }

	// RVA: 0x2246738 Offset: 0x2246738 VA: 0x2246738
	public DataTable get_Table() { }

	// RVA: 0x224311C Offset: 0x224311C VA: 0x224311C
	internal void CheckForLoops(DataRelation rel) { }

	// RVA: 0x2246740 Offset: 0x2246740 VA: 0x2246740
	internal int GetNestedParentCount() { }

	// RVA: 0x2246814 Offset: 0x2246814 VA: 0x2246814
	public void set_Item(string columnName, object value) { }

	// RVA: 0x223AD1C Offset: 0x223AD1C VA: 0x223AD1C
	public object get_Item(DataColumn column) { }

	// RVA: 0x22468D4 Offset: 0x22468D4 VA: 0x22468D4
	public void set_Item(DataColumn column, object value) { }

	// RVA: 0x2246F10 Offset: 0x2246F10 VA: 0x2246F10
	public object get_Item(DataColumn column, DataRowVersion version) { }

	// RVA: 0x2246F68 Offset: 0x2246F68 VA: 0x2246F68
	public void set_ItemArray(object[] value) { }

	// RVA: 0x224730C Offset: 0x224730C VA: 0x224730C
	public void AcceptChanges() { }

	[EditorBrowsableAttribute] // RVA: 0xDF934C Offset: 0xDF934C VA: 0xDF934C
	// RVA: 0x22475F8 Offset: 0x22475F8 VA: 0x22475F8
	public void BeginEdit() { }

	// RVA: 0x2246C70 Offset: 0x2246C70 VA: 0x2246C70
	private bool BeginEditInternal() { }

	[EditorBrowsableAttribute] // RVA: 0xDF9360 Offset: 0xDF9360 VA: 0xDF9360
	// RVA: 0x2246DB8 Offset: 0x2246DB8 VA: 0x2246DB8
	public void CancelEdit() { }

	// RVA: 0x2246BC0 Offset: 0x2246BC0 VA: 0x2246BC0
	private void CheckColumn(DataColumn column) { }

	// RVA: 0x22475FC Offset: 0x22475FC VA: 0x22475FC
	internal void CheckInTable() { }

	// RVA: 0x2247660 Offset: 0x2247660 VA: 0x2247660
	public void Delete() { }

	[EditorBrowsableAttribute] // RVA: 0xDF9374 Offset: 0xDF9374 VA: 0xDF9374
	// RVA: 0x2246E38 Offset: 0x2246E38 VA: 0x2246E38
	public void EndEdit() { }

	// RVA: 0x22476EC Offset: 0x22476EC VA: 0x22476EC
	public void SetColumnError(int columnIndex, string error) { }

	// RVA: 0x223BD98 Offset: 0x223BD98 VA: 0x223BD98
	public void SetColumnError(DataColumn column, string error) { }

	// RVA: 0x2247778 Offset: 0x2247778 VA: 0x2247778
	public string GetColumnError(DataColumn column) { }

	// RVA: 0x2247804 Offset: 0x2247804 VA: 0x2247804
	public void ClearErrors() { }

	// RVA: 0x223E59C Offset: 0x223E59C VA: 0x223E59C
	internal void ClearError(DataColumn column) { }

	// RVA: 0x224783C Offset: 0x224783C VA: 0x224783C
	public bool get_HasErrors() { }

	// RVA: 0x2247880 Offset: 0x2247880 VA: 0x2247880
	public DataColumn[] GetColumnsInError() { }

	// RVA: 0x2247960 Offset: 0x2247960 VA: 0x2247960
	public DataRow[] GetChildRows(DataRelation relation) { }

	// RVA: 0x2247968 Offset: 0x2247968 VA: 0x2247968
	public DataRow[] GetChildRows(DataRelation relation, DataRowVersion version) { }

	// RVA: 0x2246844 Offset: 0x2246844 VA: 0x2246844
	internal DataColumn GetDataColumn(string columnName) { }

	// RVA: 0x224320C Offset: 0x224320C VA: 0x224320C
	public DataRow GetParentRow(DataRelation relation) { }

	// RVA: 0x2247AA8 Offset: 0x2247AA8 VA: 0x2247AA8
	public DataRow GetParentRow(DataRelation relation, DataRowVersion version) { }

	// RVA: 0x2247BD8 Offset: 0x2247BD8 VA: 0x2247BD8
	internal DataRow GetNestedParentRow(DataRowVersion version) { }

	// RVA: 0x2247CA0 Offset: 0x2247CA0 VA: 0x2247CA0
	public DataRow[] GetParentRows(DataRelation relation) { }

	// RVA: 0x2247CA8 Offset: 0x2247CA8 VA: 0x2247CA8
	public DataRow[] GetParentRows(DataRelation relation, DataRowVersion version) { }

	// RVA: 0x2247DE8 Offset: 0x2247DE8 VA: 0x2247DE8
	internal object[] GetColumnValues(DataColumn[] columns) { }

	// RVA: 0x2247DF0 Offset: 0x2247DF0 VA: 0x2247DF0
	internal object[] GetColumnValues(DataColumn[] columns, DataRowVersion version) { }

	// RVA: 0x2247E48 Offset: 0x2247E48 VA: 0x2247E48
	internal object[] GetKeyValues(DataKey key) { }

	// RVA: 0x2241470 Offset: 0x2241470 VA: 0x2241470
	internal object[] GetKeyValues(DataKey key, DataRowVersion version) { }

	// RVA: 0x223AA14 Offset: 0x223AA14 VA: 0x223AA14
	internal int GetCurrentRecordNo() { }

	// RVA: 0x223AA98 Offset: 0x223AA98 VA: 0x223AA98
	internal int GetDefaultRecord() { }

	// RVA: 0x2247E74 Offset: 0x2247E74 VA: 0x2247E74
	internal int GetOriginalRecordNo() { }

	// RVA: 0x2246D54 Offset: 0x2246D54 VA: 0x2246D54
	private int GetProposedRecordNo() { }

	// RVA: 0x2238464 Offset: 0x2238464 VA: 0x2238464
	internal int GetRecordFromVersion(DataRowVersion version) { }

	// RVA: 0x2247ED8 Offset: 0x2247ED8 VA: 0x2247ED8
	internal DataRowVersion GetDefaultRowVersion(DataViewRowState viewState) { }

	// RVA: 0x2247F14 Offset: 0x2247F14 VA: 0x2247F14
	internal DataViewRowState GetRecordState(int record) { }

	// RVA: 0x2247F70 Offset: 0x2247F70 VA: 0x2247F70
	internal bool HasKeyChanged(DataKey key) { }

	// RVA: 0x2247F7C Offset: 0x2247F7C VA: 0x2247F7C
	internal bool HasKeyChanged(DataKey key, DataRowVersion version1, DataRowVersion version2) { }

	// RVA: 0x223A954 Offset: 0x223A954 VA: 0x223A954
	public bool HasVersion(DataRowVersion version) { }

	// RVA: 0x2248004 Offset: 0x2248004 VA: 0x2248004
	internal bool HaveValuesChanged(DataColumn[] columns) { }

	// RVA: 0x2248010 Offset: 0x2248010 VA: 0x2248010
	internal bool HaveValuesChanged(DataColumn[] columns, DataRowVersion version1, DataRowVersion version2) { }

	// RVA: 0x22480CC Offset: 0x22480CC VA: 0x22480CC
	public void RejectChanges() { }

	// RVA: 0x224672C Offset: 0x224672C VA: 0x224672C
	internal void ResetLastChangedColumn() { }

	// RVA: 0x2248634 Offset: 0x2248634 VA: 0x2248634
	internal void SetKeyValues(DataKey key, object[] keyValues) { }

	// RVA: 0x2248758 Offset: 0x2248758 VA: 0x2248758
	internal void SetNestedParentRow(DataRow parentRow, bool setNonNested) { }

	// RVA: 0x2248AC4 Offset: 0x2248AC4 VA: 0x2248AC4
	internal void SetParentRowToDBNull() { }

	// RVA: 0x2248D1C Offset: 0x2248D1C VA: 0x2248D1C
	internal void SetParentRowToDBNull(DataRelation relation) { }

	// RVA: 0x2248E94 Offset: 0x2248E94 VA: 0x2248E94
	internal int CopyValuesIntoStore(ArrayList storeList, ArrayList nullbitList, int storeIndex) { }
}

// Namespace: System.Data
