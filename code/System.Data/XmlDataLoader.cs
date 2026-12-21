// namespace: System.Data
// kind: class
// source: dump.cs lines 328149-328268

internal sealed class XmlDataLoader // TypeDefIndex: 5428
{
	// Fields
	private DataSet _dataSet; // 0x10
	private XmlToDatasetMap _nodeToSchemaMap; // 0x18
	private Hashtable _nodeToRowMap; // 0x20
	private Stack _childRowsStack; // 0x28
	private Hashtable _htableExcludedNS; // 0x30
	private bool _fIsXdr; // 0x38
	internal bool _isDiffgram; // 0x39
	private XmlElement _topMostNode; // 0x40
	private bool _ignoreSchema; // 0x48
	private DataTable _dataTable; // 0x50
	private bool _isTableLevel; // 0x58
	private bool _fromInference; // 0x59
	private XmlReader _dataReader; // 0x60
	private object _XSD_XMLNS_NS; // 0x68
	private object _XDR_SCHEMA; // 0x70
	private object _XDRNS; // 0x78
	private object _SQL_SYNC; // 0x80
	private object _UPDGNS; // 0x88
	private object _XSD_SCHEMA; // 0x90
	private object _XSDNS; // 0x98
	private object _DFFNS; // 0xA0
	private object _MSDNS; // 0xA8
	private object _DIFFID; // 0xB0
	private object _HASCHANGES; // 0xB8
	private object _ROWORDER; // 0xC0

	// Properties
	internal bool FromInference { get; set; }

	// Methods

	// RVA: 0x25E5C90 Offset: 0x25E5C90 VA: 0x25E5C90
	internal void .ctor(DataSet dataset, bool IsXdr, bool ignoreSchema) { }

	// RVA: 0x25E5D2C Offset: 0x25E5D2C VA: 0x25E5D2C
	internal void .ctor(DataSet dataset, bool IsXdr, XmlElement topNode, bool ignoreSchema) { }

	// RVA: 0x25E5DF4 Offset: 0x25E5DF4 VA: 0x25E5DF4
	internal void .ctor(DataTable datatable, bool IsXdr, bool ignoreSchema) { }

	// RVA: 0x25E5E9C Offset: 0x25E5E9C VA: 0x25E5E9C
	internal void .ctor(DataTable datatable, bool IsXdr, XmlElement topNode, bool ignoreSchema) { }

	// RVA: 0x25E5F70 Offset: 0x25E5F70 VA: 0x25E5F70
	internal bool get_FromInference() { }

	// RVA: 0x25E5F78 Offset: 0x25E5F78 VA: 0x25E5F78
	internal void set_FromInference(bool value) { }

	// RVA: 0x25E5F84 Offset: 0x25E5F84 VA: 0x25E5F84
	private void AttachRows(DataRow parentRow, XmlNode parentElement) { }

	// RVA: 0x25E6198 Offset: 0x25E6198 VA: 0x25E6198
	private int CountNonNSAttributes(XmlNode node) { }

	// RVA: 0x25E6330 Offset: 0x25E6330 VA: 0x25E6330
	private string GetValueForTextOnlyColums(XmlNode n) { }

	// RVA: 0x25E657C Offset: 0x25E657C VA: 0x25E657C
	private string GetInitialTextFromNodes(ref XmlNode n) { }

	// RVA: 0x25E6754 Offset: 0x25E6754 VA: 0x25E6754
	private DataColumn GetTextOnlyColumn(DataRow row) { }

	// RVA: 0x25E60F0 Offset: 0x25E60F0 VA: 0x25E60F0
	internal DataRow GetRowFromElement(XmlElement e) { }

	// RVA: 0x25E681C Offset: 0x25E681C VA: 0x25E681C
	internal bool FColumnElement(XmlElement e) { }

	// RVA: 0x25E6290 Offset: 0x25E6290 VA: 0x25E6290
	private bool FExcludedNamespace(string ns) { }

	// RVA: 0x25E6914 Offset: 0x25E6914 VA: 0x25E6914
	private bool FIgnoreNamespace(XmlNode node) { }

	// RVA: 0x25E6BCC Offset: 0x25E6BCC VA: 0x25E6BCC
	private bool FIgnoreNamespace(XmlReader node) { }

	// RVA: 0x25E64FC Offset: 0x25E64FC VA: 0x25E64FC
	internal bool IsTextLikeNode(XmlNodeType n) { }

	// RVA: 0x25E67EC Offset: 0x25E67EC VA: 0x25E67EC
	internal bool IsTextOnly(DataColumn c) { }

	// RVA: 0x25E6C64 Offset: 0x25E6C64 VA: 0x25E6C64
	internal void LoadData(XmlDocument xdoc) { }

	// RVA: 0x25E70C4 Offset: 0x25E70C4 VA: 0x25E70C4
	private void LoadRowData(DataRow row, XmlElement rowElement) { }

	// RVA: 0x25E7C60 Offset: 0x25E7C60 VA: 0x25E7C60
	private void LoadRows(DataRow parentRow, XmlNode parentElement) { }

	// RVA: 0x25E7F5C Offset: 0x25E7F5C VA: 0x25E7F5C
	private void SetRowValueFromXmlText(DataRow row, DataColumn col, string xmlText) { }

	// RVA: 0x25E7FD4 Offset: 0x25E7FD4 VA: 0x25E7FD4
	private void InitNameTable() { }

	// RVA: 0x25E81B4 Offset: 0x25E81B4 VA: 0x25E81B4
	internal void LoadData(XmlReader reader) { }

	// RVA: 0x25E855C Offset: 0x25E855C VA: 0x25E855C
	private void LoadTopMostTable(DataTable table) { }

	// RVA: 0x25E90B8 Offset: 0x25E90B8 VA: 0x25E90B8
	private void LoadTable(DataTable table, bool isNested) { }

	// RVA: 0x25E9E2C Offset: 0x25E9E2C VA: 0x25E9E2C
	private void LoadColumn(DataColumn column, object[] foundColumns) { }

	// RVA: 0x25E8E9C Offset: 0x25E8E9C VA: 0x25E8E9C
	private bool ProcessXsdSchema() { }
}

// Namespace: System.Data
