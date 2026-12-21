// namespace: System.Data
// kind: class
// source: dump.cs lines 327838-327881

internal sealed class XMLDiffLoader // TypeDefIndex: 5422
{
	// Fields
	private ArrayList _tables; // 0x10
	private DataSet _dataSet; // 0x18
	private DataTable _dataTable; // 0x20

	// Methods

	// RVA: 0x1795BC8 Offset: 0x1795BC8 VA: 0x1795BC8
	internal void LoadDiffGram(DataSet ds, XmlReader dataTextReader) { }

	// RVA: 0x179639C Offset: 0x179639C VA: 0x179639C
	private void CreateTablesHierarchy(DataTable dt) { }

	// RVA: 0x1796698 Offset: 0x1796698 VA: 0x1796698
	internal void LoadDiffGram(DataTable dt, XmlReader dataTextReader) { }

	// RVA: 0x1795D5C Offset: 0x1795D5C VA: 0x1795D5C
	internal void ProcessDiffs(DataSet ds, XmlReader ssync) { }

	// RVA: 0x1796874 Offset: 0x1796874 VA: 0x1796874
	internal void ProcessDiffs(ArrayList tableList, XmlReader ssync) { }

	// RVA: 0x179600C Offset: 0x179600C VA: 0x179600C
	internal void ProcessErrors(DataSet ds, XmlReader ssync) { }

	// RVA: 0x1796B18 Offset: 0x1796B18 VA: 0x1796B18
	internal void ProcessErrors(ArrayList dt, XmlReader ssync) { }

	// RVA: 0x1797DCC Offset: 0x1797DCC VA: 0x1797DCC
	private DataTable GetTable(string tableName, string ns) { }

	// RVA: 0x1797010 Offset: 0x1797010 VA: 0x1797010
	private int ReadOldRowData(DataSet ds, ref DataTable table, ref int pos, XmlReader row) { }

	// RVA: 0x1796FA4 Offset: 0x1796FA4 VA: 0x1796FA4
	internal void SkipWhitespaces(XmlReader reader) { }

	// RVA: 0x1797FA8 Offset: 0x1797FA8 VA: 0x1797FA8
	public void .ctor() { }
}

// Namespace: System.Data
