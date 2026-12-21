// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 198201-198341

internal sealed class SchemaAttDef : SchemaDeclBase, IDtdDefaultAttributeInfo, IDtdAttributeInfo // TypeDefIndex: 2258
{
	// Fields
	private string defExpanded; // 0x60
	private int lineNum; // 0x68
	private int linePos; // 0x6C
	private int valueLineNum; // 0x70
	private int valueLinePos; // 0x74
	private SchemaAttDef.Reserve reserved; // 0x78
	private bool defaultValueChecked; // 0x7C
	private XmlSchemaAttribute schemaAttribute; // 0x80
	public static readonly SchemaAttDef Empty; // 0x0

	// Properties
	private string System.Xml.IDtdAttributeInfo.Prefix { get; }
	private string System.Xml.IDtdAttributeInfo.LocalName { get; }
	private int System.Xml.IDtdAttributeInfo.LineNumber { get; }
	private int System.Xml.IDtdAttributeInfo.LinePosition { get; }
	private bool System.Xml.IDtdAttributeInfo.IsNonCDataType { get; }
	private bool System.Xml.IDtdAttributeInfo.IsDeclaredInExternal { get; }
	private bool System.Xml.IDtdAttributeInfo.IsXmlAttribute { get; }
	private string System.Xml.IDtdDefaultAttributeInfo.DefaultValueExpanded { get; }
	private object System.Xml.IDtdDefaultAttributeInfo.DefaultValueTyped { get; }
	private int System.Xml.IDtdDefaultAttributeInfo.ValueLineNumber { get; }
	private int System.Xml.IDtdDefaultAttributeInfo.ValueLinePosition { get; }
	internal int LinePosition { get; set; }
	internal int LineNumber { get; set; }
	internal int ValueLinePosition { get; set; }
	internal int ValueLineNumber { get; set; }
	internal string DefaultValueExpanded { get; set; }
	internal XmlTokenizedType TokenizedType { get; set; }
	internal SchemaAttDef.Reserve Reserved { get; set; }
	internal bool DefaultValueChecked { get; }
	internal XmlSchemaAttribute SchemaAttribute { get; set; }

	// Methods

	// RVA: 0x160DAF0 Offset: 0x160DAF0 VA: 0x160DAF0
	public void .ctor(XmlQualifiedName name, string prefix) { }

	// RVA: 0x160DAF8 Offset: 0x160DAF8 VA: 0x160DAF8
	public void .ctor(XmlQualifiedName name) { }

	// RVA: 0x160DB04 Offset: 0x160DB04 VA: 0x160DB04
	private void .ctor() { }

	// RVA: 0x160DB0C Offset: 0x160DB0C VA: 0x160DB0C Slot: 8
	private string System.Xml.IDtdAttributeInfo.get_Prefix() { }

	// RVA: 0x160DB14 Offset: 0x160DB14 VA: 0x160DB14 Slot: 9
	private string System.Xml.IDtdAttributeInfo.get_LocalName() { }

	// RVA: 0x160DB30 Offset: 0x160DB30 VA: 0x160DB30 Slot: 10
	private int System.Xml.IDtdAttributeInfo.get_LineNumber() { }

	// RVA: 0x160DB38 Offset: 0x160DB38 VA: 0x160DB38 Slot: 11
	private int System.Xml.IDtdAttributeInfo.get_LinePosition() { }

	// RVA: 0x160DB40 Offset: 0x160DB40 VA: 0x160DB40 Slot: 12
	private bool System.Xml.IDtdAttributeInfo.get_IsNonCDataType() { }

	// RVA: 0x160DB90 Offset: 0x160DB90 VA: 0x160DB90 Slot: 13
	private bool System.Xml.IDtdAttributeInfo.get_IsDeclaredInExternal() { }

	// RVA: 0x160DB98 Offset: 0x160DB98 VA: 0x160DB98 Slot: 14
	private bool System.Xml.IDtdAttributeInfo.get_IsXmlAttribute() { }

	// RVA: 0x160DBA8 Offset: 0x160DBA8 VA: 0x160DBA8 Slot: 4
	private string System.Xml.IDtdDefaultAttributeInfo.get_DefaultValueExpanded() { }

	// RVA: 0x160DC60 Offset: 0x160DC60 VA: 0x160DC60 Slot: 5
	private object System.Xml.IDtdDefaultAttributeInfo.get_DefaultValueTyped() { }

	// RVA: 0x160DC68 Offset: 0x160DC68 VA: 0x160DC68 Slot: 6
	private int System.Xml.IDtdDefaultAttributeInfo.get_ValueLineNumber() { }

	// RVA: 0x160DC70 Offset: 0x160DC70 VA: 0x160DC70 Slot: 7
	private int System.Xml.IDtdDefaultAttributeInfo.get_ValueLinePosition() { }

	// RVA: 0x160DC78 Offset: 0x160DC78 VA: 0x160DC78
	internal int get_LinePosition() { }

	// RVA: 0x160DC80 Offset: 0x160DC80 VA: 0x160DC80
	internal void set_LinePosition(int value) { }

	// RVA: 0x160DC88 Offset: 0x160DC88 VA: 0x160DC88
	internal int get_LineNumber() { }

	// RVA: 0x160DC90 Offset: 0x160DC90 VA: 0x160DC90
	internal void set_LineNumber(int value) { }

	// RVA: 0x160DC98 Offset: 0x160DC98 VA: 0x160DC98
	internal int get_ValueLinePosition() { }

	// RVA: 0x160DCA0 Offset: 0x160DCA0 VA: 0x160DCA0
	internal void set_ValueLinePosition(int value) { }

	// RVA: 0x160DCA8 Offset: 0x160DCA8 VA: 0x160DCA8
	internal int get_ValueLineNumber() { }

	// RVA: 0x160DCB0 Offset: 0x160DCB0 VA: 0x160DCB0
	internal void set_ValueLineNumber(int value) { }

	// RVA: 0x160DC04 Offset: 0x160DC04 VA: 0x160DC04
	internal string get_DefaultValueExpanded() { }

	// RVA: 0x160DCB8 Offset: 0x160DCB8 VA: 0x160DCB8
	internal void set_DefaultValueExpanded(string value) { }

	// RVA: 0x160DB70 Offset: 0x160DB70 VA: 0x160DB70
	internal XmlTokenizedType get_TokenizedType() { }

	// RVA: 0x160DCC0 Offset: 0x160DCC0 VA: 0x160DCC0
	internal void set_TokenizedType(XmlTokenizedType value) { }

	// RVA: 0x160DCEC Offset: 0x160DCEC VA: 0x160DCEC
	internal SchemaAttDef.Reserve get_Reserved() { }

	// RVA: 0x160DCF4 Offset: 0x160DCF4 VA: 0x160DCF4
	internal void set_Reserved(SchemaAttDef.Reserve value) { }

	// RVA: 0x160DCFC Offset: 0x160DCFC VA: 0x160DCFC
	internal bool get_DefaultValueChecked() { }

	// RVA: 0x160DD04 Offset: 0x160DD04 VA: 0x160DD04
	internal XmlSchemaAttribute get_SchemaAttribute() { }

	// RVA: 0x160DD0C Offset: 0x160DD0C VA: 0x160DD0C
	internal void set_SchemaAttribute(XmlSchemaAttribute value) { }

	// RVA: 0x160DD14 Offset: 0x160DD14 VA: 0x160DD14
	internal void CheckXmlSpace(IValidationEventHandling validationEventHandling) { }

	// RVA: 0x160DF40 Offset: 0x160DF40 VA: 0x160DF40
	internal SchemaAttDef Clone() { }

	// RVA: 0x160DFAC Offset: 0x160DFAC VA: 0x160DFAC
	private static void .cctor() { }
}

// Namespace: 
