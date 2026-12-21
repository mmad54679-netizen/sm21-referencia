// namespace: System.Data
// kind: class
// source: dump.cs lines 324387-324428

public class DataViewSetting // TypeDefIndex: 5358
{
	// Fields
	private DataViewManager _dataViewManager; // 0x10
	private DataTable _table; // 0x18
	private string _sort; // 0x20
	private string _rowFilter; // 0x28
	private DataViewRowState _rowStateFilter; // 0x30
	private bool _applyDefaultSort; // 0x34

	// Properties
	public bool ApplyDefaultSort { get; }
	public string RowFilter { get; }
	public DataViewRowState RowStateFilter { get; }
	public string Sort { get; }

	// Methods

	// RVA: 0x1F7D8C8 Offset: 0x1F7D8C8 VA: 0x1F7D8C8
	internal void .ctor() { }

	// RVA: 0x1F7D93C Offset: 0x1F7D93C VA: 0x1F7D93C
	public bool get_ApplyDefaultSort() { }

	// RVA: 0x1F7D944 Offset: 0x1F7D944 VA: 0x1F7D944
	internal void SetDataViewManager(DataViewManager dataViewManager) { }

	// RVA: 0x1F7D958 Offset: 0x1F7D958 VA: 0x1F7D958
	internal void SetDataTable(DataTable table) { }

	// RVA: 0x1F7D96C Offset: 0x1F7D96C VA: 0x1F7D96C
	public string get_RowFilter() { }

	// RVA: 0x1F7D974 Offset: 0x1F7D974 VA: 0x1F7D974
	public DataViewRowState get_RowStateFilter() { }

	// RVA: 0x1F7D97C Offset: 0x1F7D97C VA: 0x1F7D97C
	public string get_Sort() { }
}

// Namespace: System.Data
[DefaultMemberAttribute] // RVA: 0xDF8B74 Offset: 0xDF8B74 VA: 0xDF8B74
