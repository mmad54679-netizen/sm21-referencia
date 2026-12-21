// namespace: System.Data
// kind: class
// source: dump.cs lines 328660-328706

internal sealed class XmlDataTreeWriter // TypeDefIndex: 5438
{
	// Fields
	private XmlWriter _xmlw; // 0x10
	private DataSet _ds; // 0x18
	private DataTable _dt; // 0x20
	private ArrayList _dTables; // 0x28
	private DataTable[] _topLevelTables; // 0x30
	private bool _fFromTable; // 0x38
	private bool _isDiffgram; // 0x39
	private Hashtable _rowsOrder; // 0x40
	private bool _writeHierarchy; // 0x48

	// Methods

	// RVA: 0x25EA728 Offset: 0x25EA728 VA: 0x25EA728
	internal void .ctor(DataSet ds) { }

	// RVA: 0x25EA9D4 Offset: 0x25EA9D4 VA: 0x25EA9D4
	internal void .ctor(DataTable dt, bool writeHierarchy) { }

	// RVA: 0x25EAE24 Offset: 0x25EAE24 VA: 0x25EAE24
	private DataTable[] CreateToplevelTables() { }

	// RVA: 0x25EAB28 Offset: 0x25EAB28 VA: 0x25EAB28
	private void CreateTablesHierarchy(DataTable dt) { }

	// RVA: 0x25EB120 Offset: 0x25EB120 VA: 0x25EB120
	internal static bool RowHasErrors(DataRow row) { }

	// RVA: 0x25EB1F4 Offset: 0x25EB1F4 VA: 0x25EB1F4
	internal void SaveDiffgramData(XmlWriter xw, Hashtable rowsOrder) { }

	// RVA: 0x25ECF10 Offset: 0x25ECF10 VA: 0x25ECF10
	internal void Save(XmlWriter xw, bool writeSchema) { }

	// RVA: 0x25ED7BC Offset: 0x25ED7BC VA: 0x25ED7BC
	private ArrayList GetNestedChildRelations(DataRow row) { }

	// RVA: 0x25EB7D4 Offset: 0x25EB7D4 VA: 0x25EB7D4
	internal void XmlDataRowWriter(DataRow row, string encodedTableName) { }

	// RVA: 0x25EDB00 Offset: 0x25EDB00 VA: 0x25EDB00
	internal static bool PreserveSpace(object value) { }
}

// Namespace: System.Data
