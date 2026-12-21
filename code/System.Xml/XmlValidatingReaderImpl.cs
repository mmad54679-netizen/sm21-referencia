// namespace: System.Xml
// kind: class
// source: dump.cs lines 182724-182962

internal sealed class XmlValidatingReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver // TypeDefIndex: 1890
{
	// Fields
	private XmlReader coreReader; // 0x10
	private XmlTextReaderImpl coreReaderImpl; // 0x18
	private IXmlNamespaceResolver coreReaderNSResolver; // 0x20
	private ValidationType validationType; // 0x28
	private BaseValidator validator; // 0x30
	private XmlSchemaCollection schemaCollection; // 0x38
	private bool processIdentityConstraints; // 0x40
	private XmlValidatingReaderImpl.ParsingFunction parsingFunction; // 0x44
	private XmlValidatingReaderImpl.ValidationEventHandling eventHandling; // 0x48
	private XmlParserContext parserContext; // 0x50
	private ReadContentAsBinaryHelper readBinaryHelper; // 0x58
	private XmlReader outerReader; // 0x60
	private static XmlResolver s_tempResolver; // 0x0

	// Properties
	public override XmlReaderSettings Settings { get; }
	public override XmlNodeType NodeType { get; }
	public override string Name { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Prefix { get; }
	public override string Value { get; }
	public override int Depth { get; }
	public override string BaseURI { get; }
	public override bool IsEmptyElement { get; }
	public override bool IsDefault { get; }
	public override char QuoteChar { get; }
	public override XmlSpace XmlSpace { get; }
	public override string XmlLang { get; }
	public override ReadState ReadState { get; }
	public override bool EOF { get; }
	public override XmlNameTable NameTable { get; }
	public override int AttributeCount { get; }
	public override bool CanResolveEntity { get; }
	public int LineNumber { get; }
	public int LinePosition { get; }
	internal ValidationType ValidationType { get; }
	internal XmlSchemaCollection Schemas { get; }
	internal bool Namespaces { get; }
	internal BaseValidator Validator { get; set; }
	internal override XmlNamespaceManager NamespaceManager { get; }
	internal bool StandAlone { get; }
	internal object SchemaTypeObject { set; }
	internal object TypedValueObject { get; set; }
	internal override IDtdInfo DtdInfo { get; }

	// Methods

	// RVA: 0x18C9840 Offset: 0x18C9840 VA: 0x18C9840
	internal void .ctor(XmlReader reader, ValidationEventHandler settingsEventHandler, bool processIdentityConstraints) { }

	// RVA: 0x18C9DF0 Offset: 0x18C9DF0 VA: 0x18C9DF0 Slot: 5
	public override XmlReaderSettings get_Settings() { }

	// RVA: 0x18C9EC8 Offset: 0x18C9EC8 VA: 0x18C9EC8 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x18C9EE8 Offset: 0x18C9EE8 VA: 0x18C9EE8 Slot: 7
	public override string get_Name() { }

	// RVA: 0x18C9F08 Offset: 0x18C9F08 VA: 0x18C9F08 Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x18C9F28 Offset: 0x18C9F28 VA: 0x18C9F28 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x18C9F48 Offset: 0x18C9F48 VA: 0x18C9F48 Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x18C9F68 Offset: 0x18C9F68 VA: 0x18C9F68 Slot: 11
	public override string get_Value() { }

	// RVA: 0x18C9F88 Offset: 0x18C9F88 VA: 0x18C9F88 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x18C9FA8 Offset: 0x18C9FA8 VA: 0x18C9FA8 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x18C9FCC Offset: 0x18C9FCC VA: 0x18C9FCC Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x18C9FF0 Offset: 0x18C9FF0 VA: 0x18C9FF0 Slot: 15
	public override bool get_IsDefault() { }

	// RVA: 0x18CA014 Offset: 0x18CA014 VA: 0x18CA014 Slot: 16
	public override char get_QuoteChar() { }

	// RVA: 0x18CA038 Offset: 0x18CA038 VA: 0x18CA038 Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x18CA05C Offset: 0x18CA05C VA: 0x18CA05C Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x18CA080 Offset: 0x18CA080 VA: 0x18CA080 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x18CA0B8 Offset: 0x18CA0B8 VA: 0x18CA0B8 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x18CA0DC Offset: 0x18CA0DC VA: 0x18CA0DC Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x18CA100 Offset: 0x18CA100 VA: 0x18CA100 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x18CA124 Offset: 0x18CA124 VA: 0x18CA124 Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x18CA148 Offset: 0x18CA148 VA: 0x18CA148 Slot: 23
	public override string GetAttribute(string localName, string namespaceURI) { }

	// RVA: 0x18CA16C Offset: 0x18CA16C VA: 0x18CA16C Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x18CA190 Offset: 0x18CA190 VA: 0x18CA190 Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x18CA1DC Offset: 0x18CA1DC VA: 0x18CA1DC Slot: 26
	public override void MoveToAttribute(int i) { }

	// RVA: 0x18CA218 Offset: 0x18CA218 VA: 0x18CA218 Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x18CA264 Offset: 0x18CA264 VA: 0x18CA264 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x18CA2B0 Offset: 0x18CA2B0 VA: 0x18CA2B0 Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x18CA2FC Offset: 0x18CA2FC VA: 0x18CA2FC Slot: 31
	public override bool Read() { }

	// RVA: 0x18CA6DC Offset: 0x18CA6DC VA: 0x18CA6DC Slot: 33
	public override void Close() { }

	// RVA: 0x18CA71C Offset: 0x18CA71C VA: 0x18CA71C Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x18CA740 Offset: 0x18CA740 VA: 0x18CA740 Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x18CA7AC Offset: 0x18CA7AC VA: 0x18CA7AC Slot: 38
	public override bool get_CanResolveEntity() { }

	// RVA: 0x18CA7B4 Offset: 0x18CA7B4 VA: 0x18CA7B4 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x18CA7E8 Offset: 0x18CA7E8 VA: 0x18CA7E8
	internal void MoveOffEntityReference() { }

	// RVA: 0x18CA8C0 Offset: 0x18CA8C0 VA: 0x18CA8C0 Slot: 42
	public override string ReadString() { }

	// RVA: 0x18CA8E8 Offset: 0x18CA8E8 VA: 0x18CA8E8 Slot: 53
	public bool HasLineInfo() { }

	// RVA: 0x18CA8F0 Offset: 0x18CA8F0 VA: 0x18CA8F0 Slot: 54
	public int get_LineNumber() { }

	// RVA: 0x18CA9F0 Offset: 0x18CA9F0 VA: 0x18CA9F0 Slot: 55
	public int get_LinePosition() { }

	// RVA: 0x18CAAF0 Offset: 0x18CAAF0 VA: 0x18CAAF0 Slot: 56
	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x18CABB4 Offset: 0x18CABB4 VA: 0x18CABB4 Slot: 57
	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	// RVA: 0x18CABC4 Offset: 0x18CABC4 VA: 0x18CABC4 Slot: 58
	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	// RVA: 0x18CAAF4 Offset: 0x18CAAF4 VA: 0x18CAAF4
	internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x18CABC8 Offset: 0x18CABC8 VA: 0x18CABC8
	internal string LookupPrefix(string namespaceName) { }

	// RVA: 0x18CAC8C Offset: 0x18CAC8C VA: 0x18CAC8C
	internal ValidationType get_ValidationType() { }

	// RVA: 0x18CAC94 Offset: 0x18CAC94 VA: 0x18CAC94
	internal XmlSchemaCollection get_Schemas() { }

	// RVA: 0x18C9824 Offset: 0x18C9824 VA: 0x18C9824
	internal bool get_Namespaces() { }

	// RVA: 0x18CA4D8 Offset: 0x18CA4D8 VA: 0x18CA4D8
	private void ParseDtdFromParserContext() { }

	// RVA: 0x18CAC9C Offset: 0x18CAC9C VA: 0x18CAC9C
	private void ValidateDtd() { }

	// RVA: 0x18CA650 Offset: 0x18CA650 VA: 0x18CA650
	private void ResolveEntityInternally() { }

	// RVA: 0x18C9CAC Offset: 0x18C9CAC VA: 0x18C9CAC
	private void SetupValidation(ValidationType valType) { }

	// RVA: 0x18C9B30 Offset: 0x18C9B30 VA: 0x18C9B30
	private XmlResolver GetResolver() { }

	// RVA: 0x18CA3DC Offset: 0x18CA3DC VA: 0x18CA3DC
	private void ProcessCoreReaderEvent() { }

	// RVA: 0x18CAD1C Offset: 0x18CAD1C VA: 0x18CAD1C
	internal BaseValidator get_Validator() { }

	// RVA: 0x18CAD24 Offset: 0x18CAD24 VA: 0x18CAD24
	internal void set_Validator(BaseValidator value) { }

	// RVA: 0x18CAD2C Offset: 0x18CAD2C VA: 0x18CAD2C Slot: 51
	internal override XmlNamespaceManager get_NamespaceManager() { }

	// RVA: 0x18CAD50 Offset: 0x18CAD50 VA: 0x18CAD50
	internal bool get_StandAlone() { }

	// RVA: 0x18CAD6C Offset: 0x18CAD6C VA: 0x18CAD6C
	internal void set_SchemaTypeObject(object value) { }

	// RVA: 0x18CAD88 Offset: 0x18CAD88 VA: 0x18CAD88
	internal object get_TypedValueObject() { }

	// RVA: 0x18CADA4 Offset: 0x18CADA4 VA: 0x18CADA4
	internal void set_TypedValueObject(object value) { }

	// RVA: 0x18CADC0 Offset: 0x18CADC0 VA: 0x18CADC0
	internal bool AddDefaultAttribute(SchemaAttDef attdef) { }

	// RVA: 0x18CADDC Offset: 0x18CADDC VA: 0x18CADDC Slot: 52
	internal override IDtdInfo get_DtdInfo() { }

	// RVA: 0x18CAE00 Offset: 0x18CAE00 VA: 0x18CAE00
	internal void ValidateDefaultAttributeOnUse(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader) { }
}

// Namespace: 
