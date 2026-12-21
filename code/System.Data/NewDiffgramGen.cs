// namespace: System.Data
// kind: class
// source: dump.cs lines 328607-328659

internal sealed class NewDiffgramGen // TypeDefIndex: 5437
{
	// Fields
	internal XmlDocument _doc; // 0x10
	internal DataSet _ds; // 0x18
	internal DataTable _dt; // 0x20
	internal XmlWriter _xmlw; // 0x28
	private bool _fBefore; // 0x30
	private bool _fErrors; // 0x31
	internal Hashtable _rowsOrder; // 0x38
	private ArrayList _tables; // 0x40
	private bool _writeHierarchy; // 0x48

	// Methods

	// RVA: 0x1B6F3DC Offset: 0x1B6F3DC VA: 0x1B6F3DC
	internal void .ctor(DataSet ds) { }

	// RVA: 0x1B6F74C Offset: 0x1B6F74C VA: 0x1B6F74C
	internal void .ctor(DataTable dt, bool writeHierarchy) { }

	// RVA: 0x1B6F82C Offset: 0x1B6F82C VA: 0x1B6F82C
	private void CreateTableHierarchy(DataTable dt) { }

	// RVA: 0x1B6F4E8 Offset: 0x1B6F4E8 VA: 0x1B6F4E8
	private void DoAssignments(ArrayList tables) { }

	// RVA: 0x1B6FB28 Offset: 0x1B6FB28 VA: 0x1B6FB28
	private bool EmptyData() { }

	// RVA: 0x1B6FC24 Offset: 0x1B6FC24 VA: 0x1B6FC24
	internal void Save(XmlWriter xmlw) { }

	// RVA: 0x1B6FC2C Offset: 0x1B6FC2C VA: 0x1B6FC2C
	internal void Save(XmlWriter xmlw, DataTable table) { }

	// RVA: 0x1B6FFE4 Offset: 0x1B6FFE4 VA: 0x1B6FFE4
	private void GenerateTable(DataTable table) { }

	// RVA: 0x1B70064 Offset: 0x1B70064 VA: 0x1B70064
	private void GenerateTableErrors(DataTable table) { }

	// RVA: 0x1B70598 Offset: 0x1B70598 VA: 0x1B70598
	private void GenerateRow(DataRow row) { }

	// RVA: 0x1B70AC8 Offset: 0x1B70AC8 VA: 0x1B70AC8
	private void GenerateColumn(DataRow row, DataColumn col, DataRowVersion version) { }

	// RVA: 0x1B71414 Offset: 0x1B71414 VA: 0x1B71414
	internal static string QualifiedName(string prefix, string name) { }
}

// Namespace: System.Data
