// namespace: System.Data
// kind: class
// source: dump.cs lines 323884-323999

public sealed class DataTableCollection : InternalDataCollectionBase // TypeDefIndex: 5349
{
	// Fields
	private readonly DataSet _dataSet; // 0x10
	private readonly ArrayList _list; // 0x18
	private int _defaultNameIndex; // 0x20
	private DataTable[] _delayedAddRangeTables; // 0x28
	private CollectionChangeEventHandler _onCollectionChangedDelegate; // 0x30
	private CollectionChangeEventHandler _onCollectionChangingDelegate; // 0x38
	private static int s_objectTypeCount; // 0x0
	private readonly int _objectID; // 0x40

	// Properties
	protected override ArrayList List { get; }
	internal int ObjectID { get; }
	public DataTable Item { get; }
	public DataTable Item { get; }
	public DataTable Item { get; }

	// Methods

	// RVA: 0x1F768FC Offset: 0x1F768FC VA: 0x1F768FC
	internal void .ctor(DataSet dataSet) { }

	// RVA: 0x1F76A20 Offset: 0x1F76A20 VA: 0x1F76A20 Slot: 11
	protected override ArrayList get_List() { }

	// RVA: 0x1F76A28 Offset: 0x1F76A28 VA: 0x1F76A28
	internal int get_ObjectID() { }

	// RVA: 0x1F76300 Offset: 0x1F76300 VA: 0x1F76300
	public DataTable get_Item(int index) { }

	// RVA: 0x1F76AC8 Offset: 0x1F76AC8 VA: 0x1F76AC8
	public DataTable get_Item(string name) { }

	// RVA: 0x1F76E50 Offset: 0x1F76E50 VA: 0x1F76E50
	public DataTable get_Item(string name, string tableNamespace) { }

	// RVA: 0x1F77150 Offset: 0x1F77150 VA: 0x1F77150
	internal DataTable GetTable(string name, string ns) { }

	// RVA: 0x1F77274 Offset: 0x1F77274 VA: 0x1F77274
	internal DataTable GetTableSmart(string name, string ns) { }

	// RVA: 0x1F773B8 Offset: 0x1F773B8 VA: 0x1F773B8
	public void Add(DataTable table) { }

	// RVA: 0x1F777E8 Offset: 0x1F777E8 VA: 0x1F777E8
	private void ArrayAdd(DataTable table) { }

	// RVA: 0x1F778D8 Offset: 0x1F778D8 VA: 0x1F778D8
	internal string AssignName() { }

	// RVA: 0x1F776B8 Offset: 0x1F776B8 VA: 0x1F776B8
	private void BaseAdd(DataTable table) { }

	// RVA: 0x1F77D08 Offset: 0x1F77D08 VA: 0x1F77D08
	private void BaseGroupSwitch(DataTable[] oldArray, int oldLength, DataTable[] newArray, int newLength) { }

	// RVA: 0x1F77E90 Offset: 0x1F77E90 VA: 0x1F77E90
	private void BaseRemove(DataTable table) { }

	// RVA: 0x1F77F0C Offset: 0x1F77F0C VA: 0x1F77F0C
	internal bool CanRemove(DataTable table, bool fThrowException) { }

	// RVA: 0x1F78580 Offset: 0x1F78580 VA: 0x1F78580
	public void Clear() { }

	// RVA: 0x1F779DC Offset: 0x1F779DC VA: 0x1F779DC
	public bool Contains(string name) { }

	// RVA: 0x1F787E4 Offset: 0x1F787E4 VA: 0x1F787E4
	internal bool Contains(string name, string tableNamespace, bool checkProperty, bool caseSensitive) { }

	// RVA: 0x1F78970 Offset: 0x1F78970 VA: 0x1F78970
	internal bool Contains(string name, bool caseSensitive) { }

	// RVA: 0x1F78AAC Offset: 0x1F78AAC VA: 0x1F78AAC
	public int IndexOf(DataTable table) { }

	// RVA: 0x1F78BA0 Offset: 0x1F78BA0 VA: 0x1F78BA0
	public int IndexOf(string tableName) { }

	// RVA: 0x1F78BBC Offset: 0x1F78BBC VA: 0x1F78BBC
	internal int IndexOf(string tableName, string tableNamespace, bool chekforNull) { }

	// RVA: 0x1F78C68 Offset: 0x1F78C68 VA: 0x1F78C68
	internal void ReplaceFromInference(List<DataTable> tableList) { }

	// RVA: 0x1F76BB8 Offset: 0x1F76BB8 VA: 0x1F76BB8
	internal int InternalIndexOf(string tableName) { }

	// RVA: 0x1F76FAC Offset: 0x1F76FAC VA: 0x1F76FAC
	internal int InternalIndexOf(string tableName, string tableNamespace) { }

	// RVA: 0x1F77924 Offset: 0x1F77924 VA: 0x1F77924
	private string MakeName(int index) { }

	// RVA: 0x1F7780C Offset: 0x1F7780C VA: 0x1F7780C
	private void OnCollectionChanged(CollectionChangeEventArgs ccevent) { }

	// RVA: 0x1F775EC Offset: 0x1F775EC VA: 0x1F775EC
	private void OnCollectionChanging(CollectionChangeEventArgs ccevent) { }

	// RVA: 0x1F77AE0 Offset: 0x1F77AE0 VA: 0x1F77AE0
	internal void RegisterName(string name, string tbNamespace) { }

	// RVA: 0x1F78D14 Offset: 0x1F78D14 VA: 0x1F78D14
	public void Remove(DataTable table) { }

	// RVA: 0x1F782D0 Offset: 0x1F782D0 VA: 0x1F782D0
	internal void UnregisterName(string name) { }
}

// Namespace: System.Data
