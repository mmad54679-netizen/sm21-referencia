// namespace: System.Data
// kind: class
// source: dump.cs lines 327759-327821

internal sealed class XDRSchema : XMLSchema // TypeDefIndex: 5420
{
	// Fields
	internal string _schemaName; // 0x10
	internal string _schemaUri; // 0x18
	internal XmlElement _schemaRoot; // 0x20
	internal DataSet _ds; // 0x28
	private static readonly char[] s_colonArray; // 0x0
	private static XDRSchema.NameType[] s_mapNameTypeXdr; // 0x8
	private static XDRSchema.NameType s_enumerationNameType; // 0x10

	// Methods

	// RVA: 0x17924C0 Offset: 0x17924C0 VA: 0x17924C0
	internal void .ctor(DataSet ds, bool fInline) { }

	// RVA: 0x1792548 Offset: 0x1792548 VA: 0x1792548
	internal void LoadSchema(XmlElement schemaRoot, DataSet ds) { }

	// RVA: 0x1792954 Offset: 0x1792954 VA: 0x1792954
	internal XmlElement FindTypeNode(XmlElement node) { }

	// RVA: 0x1792C34 Offset: 0x1792C34 VA: 0x1792C34
	internal bool IsTextOnlyContent(XmlElement node) { }

	// RVA: 0x1792DAC Offset: 0x1792DAC VA: 0x1792DAC
	internal bool IsXDRField(XmlElement node, XmlElement typeNode) { }

	// RVA: 0x179279C Offset: 0x179279C VA: 0x179279C
	internal DataTable HandleTable(XmlElement node) { }

	// RVA: 0x17936F0 Offset: 0x17936F0 VA: 0x17936F0
	private static XDRSchema.NameType FindNameType(string name) { }

	// RVA: 0x17937E0 Offset: 0x17937E0 VA: 0x17937E0
	private Type ParseDataType(string dt, string dtValues) { }

	// RVA: 0x179391C Offset: 0x179391C VA: 0x179391C
	internal string GetInstanceName(XmlElement node) { }

	// RVA: 0x1793A0C Offset: 0x1793A0C VA: 0x1793A0C
	internal void HandleColumn(XmlElement node, DataTable table) { }

	// RVA: 0x1792EF0 Offset: 0x1792EF0 VA: 0x1792EF0
	internal void GetMinMax(XmlElement elNode, ref int minOccurs, ref int maxOccurs) { }

	// RVA: 0x17942F4 Offset: 0x17942F4 VA: 0x17942F4
	internal void GetMinMax(XmlElement elNode, bool isAttribute, ref int minOccurs, ref int maxOccurs) { }

	// RVA: 0x1794A04 Offset: 0x1794A04 VA: 0x1794A04
	internal void HandleTypeNode(XmlElement typeNode, DataTable table, ArrayList tableChildren) { }

	// RVA: 0x179311C Offset: 0x179311C VA: 0x179311C
	internal DataTable InstantiateTable(DataSet dataSet, XmlElement node, XmlElement typeNode) { }

	// RVA: 0x1792F00 Offset: 0x1792F00 VA: 0x1792F00
	internal DataTable InstantiateSimpleTable(DataSet dataSet, XmlElement node) { }

	// RVA: 0x1794BD0 Offset: 0x1794BD0 VA: 0x1794BD0
	private static void .cctor() { }
}

// Namespace: 
