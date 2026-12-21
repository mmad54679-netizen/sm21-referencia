// namespace: System.Data
// kind: class
// source: dump.cs lines 328283-328349

internal sealed class XmlToDatasetMap // TypeDefIndex: 5430
{
	// Fields
	private XmlToDatasetMap.XmlNodeIdHashtable _tableSchemaMap; // 0x10
	private XmlToDatasetMap.TableSchemaInfo _lastTableSchemaInfo; // 0x18

	// Methods

	// RVA: 0x25E6F94 Offset: 0x25E6F94 VA: 0x25E6F94
	public void .ctor(DataSet dataSet, XmlNameTable nameTable) { }

	// RVA: 0x25E84DC Offset: 0x25E84DC VA: 0x25E84DC
	public void .ctor(XmlNameTable nameTable, DataSet dataSet) { }

	// RVA: 0x25E6F54 Offset: 0x25E6F54 VA: 0x25E6F54
	public void .ctor(DataTable dataTable, XmlNameTable nameTable) { }

	// RVA: 0x25E851C Offset: 0x25E851C VA: 0x25E851C
	public void .ctor(XmlNameTable nameTable, DataTable dataTable) { }

	// RVA: 0x25E7FA8 Offset: 0x25E7FA8 VA: 0x25E7FA8
	internal static bool IsMappedColumn(DataColumn c) { }

	// RVA: 0x25F0638 Offset: 0x25F0638 VA: 0x25F0638
	private XmlToDatasetMap.TableSchemaInfo AddTableSchema(DataTable table, XmlNameTable nameTable) { }

	// RVA: 0x25F082C Offset: 0x25F082C VA: 0x25F082C
	private XmlToDatasetMap.TableSchemaInfo AddTableSchema(XmlNameTable nameTable, DataTable table) { }

	// RVA: 0x25F0998 Offset: 0x25F0998 VA: 0x25F0998
	private bool AddColumnSchema(DataColumn col, XmlNameTable nameTable, XmlToDatasetMap.XmlNodeIdHashtable columns) { }

	// RVA: 0x25F0C1C Offset: 0x25F0C1C VA: 0x25F0C1C
	private bool AddColumnSchema(XmlNameTable nameTable, DataColumn col, XmlToDatasetMap.XmlNodeIdHashtable columns) { }

	// RVA: 0x25EE9C0 Offset: 0x25EE9C0 VA: 0x25EE9C0
	private void BuildIdentityMap(DataSet dataSet, XmlNameTable nameTable) { }

	// RVA: 0x25EEF54 Offset: 0x25EEF54 VA: 0x25EEF54
	private void BuildIdentityMap(XmlNameTable nameTable, DataSet dataSet) { }

	// RVA: 0x25EF970 Offset: 0x25EF970 VA: 0x25EF970
	private void BuildIdentityMap(DataTable dataTable, XmlNameTable nameTable) { }

	// RVA: 0x25EFC3C Offset: 0x25EFC3C VA: 0x25EFC3C
	private void BuildIdentityMap(XmlNameTable nameTable, DataTable dataTable) { }

	// RVA: 0x25F0E50 Offset: 0x25F0E50 VA: 0x25F0E50
	private ArrayList GetSelfAndDescendants(DataTable dt) { }

	// RVA: 0x25E69FC Offset: 0x25E69FC VA: 0x25E69FC
	public object GetColumnSchema(XmlNode node, bool fIgnoreNamespace) { }

	// RVA: 0x25E9D08 Offset: 0x25E9D08 VA: 0x25E9D08
	public object GetColumnSchema(DataTable table, XmlReader dataReader, bool fIgnoreNamespace) { }

	// RVA: 0x25E6FD4 Offset: 0x25E6FD4 VA: 0x25E6FD4
	public object GetSchemaForNode(XmlNode node, bool fIgnoreNamespace) { }

	// RVA: 0x25E8DDC Offset: 0x25E8DDC VA: 0x25E8DDC
	public DataTable GetTableForNode(XmlReader node, bool fIgnoreNamespace) { }

	// RVA: 0x25F0AC8 Offset: 0x25F0AC8 VA: 0x25F0AC8
	private void HandleSpecialColumn(DataColumn col, XmlNameTable nameTable, XmlToDatasetMap.XmlNodeIdHashtable columns) { }
}

// Namespace: 
