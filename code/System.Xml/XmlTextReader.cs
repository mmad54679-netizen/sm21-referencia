// namespace: System.Xml
// kind: class
// source: dump.cs lines 180368-180570

public class XmlTextReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver // TypeDefIndex: 1863
{
	// Fields
	private XmlTextReaderImpl impl; // 0x10

	// Properties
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
	public override int AttributeCount { get; }
	public override bool EOF { get; }
	public override ReadState ReadState { get; }
	public override XmlNameTable NameTable { get; }
	public override bool CanResolveEntity { get; }
	public override bool CanReadValueChunk { get; }
	public int LineNumber { get; }
	public int LinePosition { get; }
	public bool Namespaces { get; }
	public bool Normalization { get; set; }
	public WhitespaceHandling WhitespaceHandling { set; }
	public EntityHandling EntityHandling { set; }
	public XmlResolver XmlResolver { set; }
	internal XmlTextReaderImpl Impl { get; }
	internal override XmlNamespaceManager NamespaceManager { get; }
	internal bool XmlValidatingReaderCompatibilityMode { set; }
	internal override IDtdInfo DtdInfo { get; }

	// Methods

	// RVA: 0x257CE90 Offset: 0x257CE90 VA: 0x257CE90
	public void .ctor(Stream input) { }

	// RVA: 0x257CFC0 Offset: 0x257CFC0 VA: 0x257CFC0
	public void .ctor(string url, Stream input, XmlNameTable nt) { }

	// RVA: 0x257D154 Offset: 0x257D154 VA: 0x257D154
	public void .ctor(TextReader input) { }

	// RVA: 0x257D284 Offset: 0x257D284 VA: 0x257D284
	public void .ctor(TextReader input, XmlNameTable nt) { }

	// RVA: 0x257D3A0 Offset: 0x257D3A0 VA: 0x257D3A0 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x257D3C0 Offset: 0x257D3C0 VA: 0x257D3C0 Slot: 7
	public override string get_Name() { }

	// RVA: 0x257D3E0 Offset: 0x257D3E0 VA: 0x257D3E0 Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x257D400 Offset: 0x257D400 VA: 0x257D400 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x257D420 Offset: 0x257D420 VA: 0x257D420 Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x257D440 Offset: 0x257D440 VA: 0x257D440 Slot: 11
	public override string get_Value() { }

	// RVA: 0x257D460 Offset: 0x257D460 VA: 0x257D460 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x257D480 Offset: 0x257D480 VA: 0x257D480 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x257D4A4 Offset: 0x257D4A4 VA: 0x257D4A4 Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x257D4C8 Offset: 0x257D4C8 VA: 0x257D4C8 Slot: 15
	public override bool get_IsDefault() { }

	// RVA: 0x257D4EC Offset: 0x257D4EC VA: 0x257D4EC Slot: 16
	public override char get_QuoteChar() { }

	// RVA: 0x257D510 Offset: 0x257D510 VA: 0x257D510 Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x257D534 Offset: 0x257D534 VA: 0x257D534 Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x257D558 Offset: 0x257D558 VA: 0x257D558 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x257D57C Offset: 0x257D57C VA: 0x257D57C Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x257D5A0 Offset: 0x257D5A0 VA: 0x257D5A0 Slot: 23
	public override string GetAttribute(string localName, string namespaceURI) { }

	// RVA: 0x257D5C4 Offset: 0x257D5C4 VA: 0x257D5C4 Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x257D5E8 Offset: 0x257D5E8 VA: 0x257D5E8 Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x257D60C Offset: 0x257D60C VA: 0x257D60C Slot: 26
	public override void MoveToAttribute(int i) { }

	// RVA: 0x257D630 Offset: 0x257D630 VA: 0x257D630 Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x257D654 Offset: 0x257D654 VA: 0x257D654 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x257D678 Offset: 0x257D678 VA: 0x257D678 Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x257D69C Offset: 0x257D69C VA: 0x257D69C Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x257D6C0 Offset: 0x257D6C0 VA: 0x257D6C0 Slot: 31
	public override bool Read() { }

	// RVA: 0x257D6E4 Offset: 0x257D6E4 VA: 0x257D6E4 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x257D708 Offset: 0x257D708 VA: 0x257D708 Slot: 33
	public override void Close() { }

	// RVA: 0x257D72C Offset: 0x257D72C VA: 0x257D72C Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x257D750 Offset: 0x257D750 VA: 0x257D750 Slot: 35
	public override void Skip() { }

	// RVA: 0x257D774 Offset: 0x257D774 VA: 0x257D774 Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x257D798 Offset: 0x257D798 VA: 0x257D798 Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x257D7D4 Offset: 0x257D7D4 VA: 0x257D7D4 Slot: 38
	public override bool get_CanResolveEntity() { }

	// RVA: 0x257D7DC Offset: 0x257D7DC VA: 0x257D7DC Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x257D800 Offset: 0x257D800 VA: 0x257D800 Slot: 40
	public override bool get_CanReadValueChunk() { }

	// RVA: 0x257D808 Offset: 0x257D808 VA: 0x257D808 Slot: 42
	public override string ReadString() { }

	// RVA: 0x257D914 Offset: 0x257D914 VA: 0x257D914 Slot: 53
	public bool HasLineInfo() { }

	// RVA: 0x257D91C Offset: 0x257D91C VA: 0x257D91C Slot: 54
	public int get_LineNumber() { }

	// RVA: 0x257D960 Offset: 0x257D960 VA: 0x257D960 Slot: 55
	public int get_LinePosition() { }

	// RVA: 0x257D9A4 Offset: 0x257D9A4 VA: 0x257D9A4 Slot: 56
	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x257D9F8 Offset: 0x257D9F8 VA: 0x257D9F8 Slot: 57
	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	// RVA: 0x257DA1C Offset: 0x257DA1C VA: 0x257DA1C Slot: 58
	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	// RVA: 0x257DA70 Offset: 0x257DA70 VA: 0x257DA70
	public bool get_Namespaces() { }

	// RVA: 0x257DA8C Offset: 0x257DA8C VA: 0x257DA8C
	public bool get_Normalization() { }

	// RVA: 0x257DAA8 Offset: 0x257DAA8 VA: 0x257DAA8
	public void set_Normalization(bool value) { }

	// RVA: 0x257DBF8 Offset: 0x257DBF8 VA: 0x257DBF8
	public void set_WhitespaceHandling(WhitespaceHandling value) { }

	// RVA: 0x257DD08 Offset: 0x257DD08 VA: 0x257DD08
	public void set_EntityHandling(EntityHandling value) { }

	// RVA: 0x257DDD0 Offset: 0x257DDD0 VA: 0x257DDD0
	public void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x257DE54 Offset: 0x257DE54 VA: 0x257DE54
	internal XmlTextReaderImpl get_Impl() { }

	// RVA: 0x257DE5C Offset: 0x257DE5C VA: 0x257DE5C Slot: 51
	internal override XmlNamespaceManager get_NamespaceManager() { }

	// RVA: 0x257DE80 Offset: 0x257DE80 VA: 0x257DE80
	internal void set_XmlValidatingReaderCompatibilityMode(bool value) { }

	// RVA: 0x257DF64 Offset: 0x257DF64 VA: 0x257DF64 Slot: 52
	internal override IDtdInfo get_DtdInfo() { }
}

// Namespace: System.Xml
