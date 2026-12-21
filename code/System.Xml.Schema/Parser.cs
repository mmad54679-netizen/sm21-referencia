// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197924-197998

internal sealed class Parser // TypeDefIndex: 2254
{
	// Fields
	private SchemaType schemaType; // 0x10
	private XmlNameTable nameTable; // 0x18
	private SchemaNames schemaNames; // 0x20
	private ValidationEventHandler eventHandler; // 0x28
	private XmlNamespaceManager namespaceManager; // 0x30
	private XmlReader reader; // 0x38
	private PositionInfo positionInfo; // 0x40
	private bool isProcessNamespaces; // 0x48
	private int schemaXmlDepth; // 0x4C
	private int markupDepth; // 0x50
	private SchemaBuilder builder; // 0x58
	private XmlSchema schema; // 0x60
	private SchemaInfo xdrSchema; // 0x68
	private XmlResolver xmlResolver; // 0x70
	private XmlDocument dummyDocument; // 0x78
	private bool processMarkup; // 0x80
	private XmlNode parentNode; // 0x88
	private XmlNamespaceManager annotationNSManager; // 0x90
	private string xmlns; // 0x98
	private XmlCharType xmlCharType; // 0xA0

	// Properties
	public XmlSchema XmlSchema { get; }
	internal XmlResolver XmlResolver { set; }
	public SchemaInfo XdrSchema { get; }

	// Methods

	// RVA: 0x1600154 Offset: 0x1600154 VA: 0x1600154
	public void .ctor(SchemaType schemaType, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler) { }

	// RVA: 0x160020C Offset: 0x160020C VA: 0x160020C
	public SchemaType Parse(XmlReader reader, string targetNamespace) { }

	// RVA: 0x1600260 Offset: 0x1600260 VA: 0x1600260
	public void StartParsing(XmlReader reader, string targetNamespace) { }

	// RVA: 0x1600C54 Offset: 0x1600C54 VA: 0x1600C54
	private bool CheckSchemaRoot(SchemaType rootType, out string code) { }

	// RVA: 0x1600D40 Offset: 0x1600D40 VA: 0x1600D40
	public SchemaType FinishParsing() { }

	// RVA: 0x1600D48 Offset: 0x1600D48 VA: 0x1600D48
	public XmlSchema get_XmlSchema() { }

	// RVA: 0x1600D50 Offset: 0x1600D50 VA: 0x1600D50
	internal void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x1600D58 Offset: 0x1600D58 VA: 0x1600D58
	public SchemaInfo get_XdrSchema() { }

	// RVA: 0x16005E0 Offset: 0x16005E0 VA: 0x16005E0
	public bool ParseReaderNode() { }

	// RVA: 0x1600D60 Offset: 0x1600D60 VA: 0x1600D60
	private void ProcessAppInfoDocMarkup(bool root) { }

	// RVA: 0x1600F90 Offset: 0x1600F90 VA: 0x1600F90
	private XmlElement LoadElementNode(bool root) { }

	// RVA: 0x1601514 Offset: 0x1601514 VA: 0x1601514
	private XmlAttribute CreateXmlNsAttribute(string prefix, string value) { }

	// RVA: 0x160137C Offset: 0x160137C VA: 0x160137C
	private XmlAttribute LoadAttributeNode() { }

	// RVA: 0x1601638 Offset: 0x1601638 VA: 0x1601638
	private XmlEntityReference LoadEntityReferenceInAttribute() { }
}

// Namespace: System.Xml.Schema
