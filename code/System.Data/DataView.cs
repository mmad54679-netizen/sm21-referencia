// namespace: System.Data
// kind: class
// source: dump.cs lines 324038-324276

public class DataView : MarshalByValueComponent, IBindingList, IList, ICollection, IEnumerable // TypeDefIndex: 5353
{
	// Fields
	private DataViewManager _dataViewManager; // 0x20
	private DataTable _table; // 0x28
	private bool _locked; // 0x30
	private Index _index; // 0x38
	private Dictionary<string, Index> _findIndexes; // 0x40
	private string _sort; // 0x48
	private Comparison<DataRow> _comparison; // 0x50
	private IFilter _rowFilter; // 0x58
	private DataViewRowState _recordStates; // 0x60
	private bool _shouldOpen; // 0x64
	private bool _open; // 0x65
	private bool _allowNew; // 0x66
	private bool _allowEdit; // 0x67
	private bool _allowDelete; // 0x68
	private bool _applyDefaultSort; // 0x69
	internal DataRow _addNewRow; // 0x70
	private ListChangedEventArgs _addNewMoved; // 0x78
	private ListChangedEventHandler _onListChanged; // 0x80
	internal static ListChangedEventArgs s_resetEventArgs; // 0x0
	private DataViewRowState _delayedRecordStates; // 0x88
	private bool _fEndInitInProgress; // 0x8C
	private Dictionary<DataRow, DataRowView> _rowViewCache; // 0x90
	private readonly Dictionary<DataRow, DataRowView> _rowViewBuffer; // 0x98
	private DataViewListener _dvListener; // 0xA0
	private static int s_objectTypeCount; // 0x8
	private readonly int _objectID; // 0xA8

	// Properties
	[DefaultValueAttribute] // RVA: 0xDF9E24 Offset: 0xDF9E24 VA: 0xDF9E24
	public bool AllowDelete { get; }
	[DefaultValueAttribute] // RVA: 0xDF9E38 Offset: 0xDF9E38 VA: 0xDF9E38
	public bool AllowNew { get; }
	[BrowsableAttribute] // RVA: 0xDF9E4C Offset: 0xDF9E4C VA: 0xDF9E4C
	public int Count { get; }
	private int CountFromIndex { get; }
	[BrowsableAttribute] // RVA: 0xDF9E60 Offset: 0xDF9E60 VA: 0xDF9E60
	public DataViewManager DataViewManager { get; }
	[BrowsableAttribute] // RVA: 0xDF9E74 Offset: 0xDF9E74 VA: 0xDF9E74
	protected bool IsOpen { get; }
	[DefaultValueAttribute] // RVA: 0xDF9E88 Offset: 0xDF9E88 VA: 0xDF9E88
	public DataViewRowState RowStateFilter { get; }
	[DefaultValueAttribute] // RVA: 0xDF9F04 Offset: 0xDF9F04 VA: 0xDF9F04
	public string Sort { get; }
	internal Comparison<DataRow> SortComparison { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	[RefreshPropertiesAttribute] // RVA: 0xDF9F3C Offset: 0xDF9F3C VA: 0xDF9F3C
	[DefaultValueAttribute] // RVA: 0xDF9F3C Offset: 0xDF9F3C VA: 0xDF9F3C
	[TypeConverterAttribute] // RVA: 0xDF9F3C Offset: 0xDF9F3C VA: 0xDF9F3C
	public DataTable Table { get; }
	private object System.Collections.IList.Item { get; set; }
	public DataRowView Item { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	internal int ObjectID { get; }

	// Methods

	// RVA: 0x1F79DB8 Offset: 0x1F79DB8 VA: 0x1F79DB8
	internal void .ctor(DataTable table, bool locked) { }

	// RVA: 0x1F7A248 Offset: 0x1F7A248 VA: 0x1F7A248
	public bool get_AllowDelete() { }

	// RVA: 0x1F7A250 Offset: 0x1F7A250 VA: 0x1F7A250
	public bool get_AllowNew() { }

	// RVA: 0x1F7A258 Offset: 0x1F7A258 VA: 0x1F7A258 Slot: 22
	public int get_Count() { }

	// RVA: 0x1F7A2B0 Offset: 0x1F7A2B0 VA: 0x1F7A2B0
	private int get_CountFromIndex() { }

	// RVA: 0x1F7A2CC Offset: 0x1F7A2CC VA: 0x1F7A2CC
	public DataViewManager get_DataViewManager() { }

	// RVA: 0x1F7A2D4 Offset: 0x1F7A2D4 VA: 0x1F7A2D4
	protected bool get_IsOpen() { }

	// RVA: 0x1F7A2DC Offset: 0x1F7A2DC VA: 0x1F7A2DC
	public DataViewRowState get_RowStateFilter() { }

	// RVA: 0x1F7A2E4 Offset: 0x1F7A2E4 VA: 0x1F7A2E4
	public string get_Sort() { }

	// RVA: 0x1F7A33C Offset: 0x1F7A33C VA: 0x1F7A33C
	internal Comparison<DataRow> get_SortComparison() { }

	// RVA: 0x1F7A344 Offset: 0x1F7A344 VA: 0x1F7A344 Slot: 23
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x1F7A348 Offset: 0x1F7A348 VA: 0x1F7A348
	public DataTable get_Table() { }

	// RVA: 0x1F7A350 Offset: 0x1F7A350 VA: 0x1F7A350 Slot: 10
	private object System.Collections.IList.get_Item(int recordIndex) { }

	// RVA: 0x1F7A3A0 Offset: 0x1F7A3A0 VA: 0x1F7A3A0 Slot: 11
	private void System.Collections.IList.set_Item(int recordIndex, object value) { }

	// RVA: 0x1F7A378 Offset: 0x1F7A378 VA: 0x1F7A378
	public DataRowView get_Item(int recordIndex) { }

	// RVA: 0x1F7A558 Offset: 0x1F7A558 VA: 0x1F7A558 Slot: 25
	public virtual DataRowView AddNew() { }

	// RVA: 0x1F7A798 Offset: 0x1F7A798 VA: 0x1F7A798
	private void CheckOpen() { }

	// RVA: 0x1F7A95C Offset: 0x1F7A95C VA: 0x1F7A95C
	protected void Close() { }

	// RVA: 0x1F7A9BC Offset: 0x1F7A9BC VA: 0x1F7A9BC Slot: 21
	public void CopyTo(Array array, int index) { }

	// RVA: 0x1F7AB38 Offset: 0x1F7AB38 VA: 0x1F7AB38
	private void CopyTo(DataRowView[] array, int index) { }

	// RVA: 0x1F7ACD8 Offset: 0x1F7ACD8 VA: 0x1F7ACD8
	public void Delete(int index) { }

	// RVA: 0x1F7AD00 Offset: 0x1F7AD00 VA: 0x1F7AD00
	internal void Delete(DataRow row) { }

	// RVA: 0x1F7B038 Offset: 0x1F7B038 VA: 0x1F7B038 Slot: 8
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1F7AE68 Offset: 0x1F7AE68 VA: 0x1F7AE68
	internal void FinishAddNew(bool success) { }

	// RVA: 0x1F7B070 Offset: 0x1F7B070 VA: 0x1F7B070 Slot: 24
	public IEnumerator GetEnumerator() { }

	// RVA: 0x1F7B0F4 Offset: 0x1F7B0F4 VA: 0x1F7B0F4 Slot: 15
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x1F7B0FC Offset: 0x1F7B0FC VA: 0x1F7B0FC Slot: 16
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x1F7B104 Offset: 0x1F7B104 VA: 0x1F7B104 Slot: 12
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x1F7B1D0 Offset: 0x1F7B1D0 VA: 0x1F7B1D0 Slot: 14
	private void System.Collections.IList.Clear() { }

	// RVA: 0x1F7B25C Offset: 0x1F7B25C VA: 0x1F7B25C Slot: 13
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x1F7B2F8 Offset: 0x1F7B2F8 VA: 0x1F7B2F8 Slot: 17
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x1F7A83C Offset: 0x1F7A83C VA: 0x1F7A83C
	internal int IndexOf(DataRowView rowview) { }

	// RVA: 0x1F7B388 Offset: 0x1F7B388 VA: 0x1F7B388
	private int IndexOfDataRowView(DataRowView rowview) { }

	// RVA: 0x1F7B3E4 Offset: 0x1F7B3E4 VA: 0x1F7B3E4 Slot: 18
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x1F7B470 Offset: 0x1F7B470 VA: 0x1F7B470 Slot: 19
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x1F7B5D4 Offset: 0x1F7B5D4 VA: 0x1F7B5D4 Slot: 20
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x1F7B5FC Offset: 0x1F7B5FC VA: 0x1F7B5FC Slot: 26
	internal virtual IFilter GetFilter() { }

	// RVA: 0x1F7B604 Offset: 0x1F7B604 VA: 0x1F7B604
	private int GetRecord(int recordIndex) { }

	// RVA: 0x1F7A42C Offset: 0x1F7A42C VA: 0x1F7A42C
	internal DataRow GetRow(int index) { }

	// RVA: 0x1F7AAF8 Offset: 0x1F7AAF8 VA: 0x1F7AAF8
	private DataRowView GetRowView(int record) { }

	// RVA: 0x1F7A4F0 Offset: 0x1F7A4F0 VA: 0x1F7A4F0
	private DataRowView GetRowView(DataRow dr) { }

	// RVA: 0x1F7B7E4 Offset: 0x1F7B7E4 VA: 0x1F7B7E4 Slot: 27
	protected virtual void IndexListChanged(object sender, ListChangedEventArgs e) { }

	// RVA: 0x1F7B878 Offset: 0x1F7B878 VA: 0x1F7B878
	internal void IndexListChangedInternal(ListChangedEventArgs e) { }

	// RVA: 0x1F7B938 Offset: 0x1F7B938 VA: 0x1F7B938
	internal void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove) { }

	// RVA: 0x1F7BD54 Offset: 0x1F7BD54 VA: 0x1F7BD54 Slot: 28
	protected virtual void OnListChanged(ListChangedEventArgs e) { }

	// RVA: 0x1F7C08C Offset: 0x1F7C08C VA: 0x1F7C08C
	protected void Reset() { }

	// RVA: 0x1F7BB50 Offset: 0x1F7BB50 VA: 0x1F7BB50
	internal void ResetRowViewCache() { }

	// RVA: 0x1F7C0B4 Offset: 0x1F7C0B4 VA: 0x1F7C0B4
	internal void SetDataViewManager(DataViewManager dataViewManager) { }

	// RVA: 0x1F7C318 Offset: 0x1F7C318 VA: 0x1F7C318 Slot: 29
	internal virtual void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter) { }

	// RVA: 0x1F7C320 Offset: 0x1F7C320 VA: 0x1F7C320
	internal void SetIndex2(string newSort, DataViewRowState newRowStates, IFilter newRowFilter, bool fireEvent) { }

	// RVA: 0x1F7A9A0 Offset: 0x1F7A9A0 VA: 0x1F7A9A0
	protected void UpdateIndex() { }

	// RVA: 0x1F7C7AC Offset: 0x1F7C7AC VA: 0x1F7C7AC Slot: 30
	protected virtual void UpdateIndex(bool force) { }

	// RVA: 0x1F7C4E0 Offset: 0x1F7C4E0 VA: 0x1F7C4E0
	internal void UpdateIndex(bool force, bool fireEvent) { }

	// RVA: 0x1F7C938 Offset: 0x1F7C938 VA: 0x1F7C938
	internal void ChildRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	// RVA: 0x1F7CB40 Offset: 0x1F7CB40 VA: 0x1F7CB40
	internal void ParentRelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	// RVA: 0x1F7CD48 Offset: 0x1F7CD48 VA: 0x1F7CD48 Slot: 31
	protected virtual void ColumnCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	// RVA: 0x1F7CF50 Offset: 0x1F7CF50 VA: 0x1F7CF50
	internal void ColumnCollectionChangedInternal(object sender, CollectionChangeEventArgs e) { }

	// RVA: 0x1F7CF60 Offset: 0x1F7CF60 VA: 0x1F7CF60
	internal int get_ObjectID() { }

	// RVA: 0x1F7CF68 Offset: 0x1F7CF68 VA: 0x1F7CF68
	private static void .cctor() { }
}

// Namespace: 
