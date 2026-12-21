// namespace: System.Data
// kind: class
// source: dump.cs lines 327069-327295

internal sealed class Index // TypeDefIndex: 5411
{
	// Fields
	private readonly DataTable _table; // 0x10
	internal readonly IndexField[] _indexFields; // 0x18
	private readonly Comparison<DataRow> _comparison; // 0x20
	private readonly DataViewRowState _recordStates; // 0x28
	private WeakReference _rowFilter; // 0x30
	private Index.IndexTree _records; // 0x38
	private int _recordCount; // 0x40
	private int _refCount; // 0x44
	private Listeners<DataViewListener> _listeners; // 0x48
	private bool _suspendEvents; // 0x50
	private readonly bool _isSharable; // 0x51
	private readonly bool _hasRemoteAggregate; // 0x52
	private static int s_objectTypeCount; // 0x0
	private readonly int _objectID; // 0x54

	// Properties
	internal bool HasRemoteAggregate { get; }
	internal int ObjectID { get; }
	public DataViewRowState RecordStates { get; }
	public IFilter RowFilter { get; }
	public bool HasDuplicates { get; }
	public int RecordCount { get; }
	public int RefCount { get; }
	private bool DoListChanged { get; }
	internal DataTable Table { get; }

	// Methods

	// RVA: 0x1B67730 Offset: 0x1B67730 VA: 0x1B67730
	public void .ctor(DataTable table, IndexField[] indexFields, DataViewRowState recordStates, IFilter rowFilter) { }

	// RVA: 0x1B679A8 Offset: 0x1B679A8 VA: 0x1B679A8
	public void .ctor(DataTable table, Comparison<DataRow> comparison, DataViewRowState recordStates, IFilter rowFilter) { }

	// RVA: 0x1B67A0C Offset: 0x1B67A0C VA: 0x1B67A0C
	private static IndexField[] GetAllFields(DataColumnCollection columns) { }

	// RVA: 0x1B67740 Offset: 0x1B67740 VA: 0x1B67740
	private void .ctor(DataTable table, IndexField[] indexFields, Comparison<DataRow> comparison, DataViewRowState recordStates, IFilter rowFilter) { }

	// RVA: 0x1B67E2C Offset: 0x1B67E2C VA: 0x1B67E2C
	public bool Equal(IndexField[] indexDesc, DataViewRowState recordStates, IFilter rowFilter) { }

	// RVA: 0x1B67EF4 Offset: 0x1B67EF4 VA: 0x1B67EF4
	internal bool get_HasRemoteAggregate() { }

	// RVA: 0x1B67EFC Offset: 0x1B67EFC VA: 0x1B67EFC
	internal int get_ObjectID() { }

	// RVA: 0x1B67F04 Offset: 0x1B67F04 VA: 0x1B67F04
	public DataViewRowState get_RecordStates() { }

	// RVA: 0x1B67F0C Offset: 0x1B67F0C VA: 0x1B67F0C
	public IFilter get_RowFilter() { }

	// RVA: 0x1B67F8C Offset: 0x1B67F8C VA: 0x1B67F8C
	public int GetRecord(int recordIndex) { }

	// RVA: 0x1B67FF4 Offset: 0x1B67FF4 VA: 0x1B67FF4
	public bool get_HasDuplicates() { }

	// RVA: 0x1B6804C Offset: 0x1B6804C VA: 0x1B6804C
	public int get_RecordCount() { }

	// RVA: 0x1B68054 Offset: 0x1B68054 VA: 0x1B68054
	private bool AcceptRecord(int record) { }

	// RVA: 0x1B68084 Offset: 0x1B68084 VA: 0x1B68084
	private bool AcceptRecord(int record, IFilter filter) { }

	// RVA: 0x1B68248 Offset: 0x1B68248 VA: 0x1B68248
	internal void ListChangedAdd(DataViewListener listener) { }

	// RVA: 0x1B682B0 Offset: 0x1B682B0 VA: 0x1B682B0
	internal void ListChangedRemove(DataViewListener listener) { }

	// RVA: 0x1B68318 Offset: 0x1B68318 VA: 0x1B68318
	public int get_RefCount() { }

	// RVA: 0x1B68320 Offset: 0x1B68320 VA: 0x1B68320
	public void AddRef() { }

	// RVA: 0x1B68470 Offset: 0x1B68470 VA: 0x1B68470
	public int RemoveRef() { }

	// RVA: 0x1B685D0 Offset: 0x1B685D0 VA: 0x1B685D0
	private void ApplyChangeAction(int record, int action, int changeRecord) { }

	// RVA: 0x1B689D0 Offset: 0x1B689D0 VA: 0x1B689D0
	public bool CheckUnique() { }

	// RVA: 0x1B689EC Offset: 0x1B689EC VA: 0x1B689EC
	private int CompareRecords(int record1, int record2) { }

	// RVA: 0x1B68B50 Offset: 0x1B68B50 VA: 0x1B68B50
	private int CompareDataRows(int record1, int record2) { }

	// RVA: 0x1B68BF8 Offset: 0x1B68BF8 VA: 0x1B68BF8
	private int CompareDuplicateRecords(int record1, int record2) { }

	// RVA: 0x1B68D4C Offset: 0x1B68D4C VA: 0x1B68D4C
	private int CompareRecordToKey(int record1, object[] vals) { }

	// RVA: 0x1B68E28 Offset: 0x1B68E28 VA: 0x1B68E28
	public void DeleteRecordFromIndex(int recordIndex) { }

	// RVA: 0x1B68960 Offset: 0x1B68960 VA: 0x1B68960
	private void DeleteRecord(int recordIndex) { }

	// RVA: 0x1B68E30 Offset: 0x1B68E30 VA: 0x1B68E30
	private void DeleteRecord(int recordIndex, bool fireEvent) { }

	// RVA: 0x1B690E0 Offset: 0x1B690E0 VA: 0x1B690E0
	public RBTree.RBTreeEnumerator<int> GetEnumerator(int startIndex) { }

	// RVA: 0x1B68968 Offset: 0x1B68968 VA: 0x1B68968
	public int GetIndex(int record) { }

	// RVA: 0x1B6884C Offset: 0x1B6884C VA: 0x1B6884C
	private int GetIndex(int record, int changeRecord) { }

	// RVA: 0x1B69150 Offset: 0x1B69150 VA: 0x1B69150
	public object[] GetUniqueKeyValues() { }

	// RVA: 0x1B69448 Offset: 0x1B69448 VA: 0x1B69448
	private int FindNodeByKey(object originalKey) { }

	// RVA: 0x1B69650 Offset: 0x1B69650 VA: 0x1B69650
	private int FindNodeByKeys(object[] originalKey) { }

	// RVA: 0x1B69860 Offset: 0x1B69860 VA: 0x1B69860
	private int FindNodeByKeyRecord(int record) { }

	// RVA: 0x1B69944 Offset: 0x1B69944 VA: 0x1B69944
	private Range GetRangeFromNode(int nodeId) { }

	// RVA: 0x1B69AE0 Offset: 0x1B69AE0 VA: 0x1B69AE0
	public Range FindRecords(object key) { }

	// RVA: 0x1B69B10 Offset: 0x1B69B10 VA: 0x1B69B10
	public Range FindRecords(object[] key) { }

	// RVA: 0x1B69B40 Offset: 0x1B69B40 VA: 0x1B69B40
	internal void FireResetEvent() { }

	// RVA: 0x1B69E04 Offset: 0x1B69E04 VA: 0x1B69E04
	private int GetChangeAction(DataViewRowState oldState, DataViewRowState newState) { }

	// RVA: 0x1B69E20 Offset: 0x1B69E20 VA: 0x1B69E20
	private static int GetReplaceAction(DataViewRowState oldState) { }

	// RVA: 0x1B69E48 Offset: 0x1B69E48 VA: 0x1B69E48
	public DataRow GetRow(int i) { }

	// RVA: 0x1B69E80 Offset: 0x1B69E80 VA: 0x1B69E80
	public DataRow[] GetRows(object[] values) { }

	// RVA: 0x1B69EB8 Offset: 0x1B69EB8 VA: 0x1B69EB8
	public DataRow[] GetRows(Range range) { }

	// RVA: 0x1B67AF0 Offset: 0x1B67AF0 VA: 0x1B67AF0
	private void InitRecords(IFilter filter) { }

	// RVA: 0x1B6A0CC Offset: 0x1B6A0CC VA: 0x1B6A0CC
	public int InsertRecordToIndex(int record) { }

	// RVA: 0x1B68678 Offset: 0x1B68678 VA: 0x1B68678
	private int InsertRecord(int record, bool fireEvent) { }

	// RVA: 0x1B6A120 Offset: 0x1B6A120 VA: 0x1B6A120
	public bool IsKeyInIndex(object key) { }

	// RVA: 0x1B6A13C Offset: 0x1B6A13C VA: 0x1B6A13C
	public bool IsKeyInIndex(object[] key) { }

	// RVA: 0x1B6A158 Offset: 0x1B6A158 VA: 0x1B6A158
	public bool IsKeyRecordInIndex(int record) { }

	// RVA: 0x1B69C1C Offset: 0x1B69C1C VA: 0x1B69C1C
	private bool get_DoListChanged() { }

	// RVA: 0x1B6A174 Offset: 0x1B6A174 VA: 0x1B6A174
	private void OnListChanged(ListChangedType changedType, int newIndex, int oldIndex) { }

	// RVA: 0x1B69048 Offset: 0x1B69048 VA: 0x1B69048
	private void OnListChanged(ListChangedType changedType, int index) { }

	// RVA: 0x1B69CA4 Offset: 0x1B69CA4 VA: 0x1B69CA4
	private void OnListChanged(ListChangedEventArgs e) { }

	// RVA: 0x1B68F40 Offset: 0x1B68F40 VA: 0x1B68F40
	private void MaintainDataView(ListChangedType changedType, int record, bool trackAddRemove) { }

	// RVA: 0x1B6A228 Offset: 0x1B6A228 VA: 0x1B6A228
	public void Reset() { }

	// RVA: 0x1B6A2E8 Offset: 0x1B6A2E8 VA: 0x1B6A2E8
	public void RecordChanged(int record) { }

	// RVA: 0x1B6A3C4 Offset: 0x1B6A3C4 VA: 0x1B6A3C4
	public void RecordChanged(int oldIndex, int newIndex) { }

	// RVA: 0x1B6A4F0 Offset: 0x1B6A4F0 VA: 0x1B6A4F0
	public void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState) { }

	// RVA: 0x1B6A5F0 Offset: 0x1B6A5F0 VA: 0x1B6A5F0
	public void RecordStateChanged(int oldRecord, DataViewRowState oldOldState, DataViewRowState oldNewState, int newRecord, DataViewRowState newOldState, DataViewRowState newNewState) { }

	// RVA: 0x1B6A944 Offset: 0x1B6A944 VA: 0x1B6A944
	internal DataTable get_Table() { }

	// RVA: 0x1B6928C Offset: 0x1B6928C VA: 0x1B6928C
	private void GetUniqueKeyValues(List<object[]> list, int curNodeId) { }

	// RVA: -1 Offset: -1
	internal static int IndexOfReference<T>(List<T> list, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB3290 Offset: 0x1FB3290 VA: 0x1FB3290
	|-Index.IndexOfReference<object>
	*/
}

// Namespace: 
