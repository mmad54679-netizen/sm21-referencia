// namespace: System.Xml
// kind: class
// source: dump.cs lines 178613-178806

internal class XmlAsyncCheckReader : XmlReader // TypeDefIndex: 1845
{
	// Fields
	private readonly XmlReader coreReader; // 0x10
	private Task lastTask; // 0x18

	// Properties
	internal XmlReader CoreReader { get; }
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
	public override IXmlSchemaInfo SchemaInfo { get; }
	public override Type ValueType { get; }
	public override int AttributeCount { get; }
	public override bool EOF { get; }
	public override ReadState ReadState { get; }
	public override XmlNameTable NameTable { get; }
	public override bool CanResolveEntity { get; }
	public override bool CanReadValueChunk { get; }
	public override bool HasAttributes { get; }
	internal override XmlNamespaceManager NamespaceManager { get; }
	internal override IDtdInfo DtdInfo { get; }

	// Methods

	// RVA: 0x1AB5FE0 Offset: 0x1AB5FE0 VA: 0x1AB5FE0
	internal XmlReader get_CoreReader() { }

	// RVA: 0x1AB5FE8 Offset: 0x1AB5FE8 VA: 0x1AB5FE8
	public static XmlAsyncCheckReader CreateAsyncCheckWrapper(XmlReader reader) { }

	// RVA: 0x1AB6348 Offset: 0x1AB6348 VA: 0x1AB6348
	public void .ctor(XmlReader reader) { }

	// RVA: 0x1AB63F4 Offset: 0x1AB63F4 VA: 0x1AB63F4
	private void CheckAsync() { }

	// RVA: 0x1AB649C Offset: 0x1AB649C VA: 0x1AB649C Slot: 5
	public override XmlReaderSettings get_Settings() { }

	// RVA: 0x1AB6544 Offset: 0x1AB6544 VA: 0x1AB6544 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1AB6578 Offset: 0x1AB6578 VA: 0x1AB6578 Slot: 7
	public override string get_Name() { }

	// RVA: 0x1AB65AC Offset: 0x1AB65AC VA: 0x1AB65AC Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x1AB65E0 Offset: 0x1AB65E0 VA: 0x1AB65E0 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x1AB6614 Offset: 0x1AB6614 VA: 0x1AB6614 Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x1AB6648 Offset: 0x1AB6648 VA: 0x1AB6648 Slot: 11
	public override string get_Value() { }

	// RVA: 0x1AB667C Offset: 0x1AB667C VA: 0x1AB667C Slot: 12
	public override int get_Depth() { }

	// RVA: 0x1AB66B0 Offset: 0x1AB66B0 VA: 0x1AB66B0 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x1AB66E8 Offset: 0x1AB66E8 VA: 0x1AB66E8 Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x1AB6720 Offset: 0x1AB6720 VA: 0x1AB6720 Slot: 15
	public override bool get_IsDefault() { }

	// RVA: 0x1AB6758 Offset: 0x1AB6758 VA: 0x1AB6758 Slot: 16
	public override char get_QuoteChar() { }

	// RVA: 0x1AB6790 Offset: 0x1AB6790 VA: 0x1AB6790 Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x1AB67C8 Offset: 0x1AB67C8 VA: 0x1AB67C8 Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x1AB6800 Offset: 0x1AB6800 VA: 0x1AB6800 Slot: 19
	public override IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1AB6838 Offset: 0x1AB6838 VA: 0x1AB6838 Slot: 20
	public override Type get_ValueType() { }

	// RVA: 0x1AB6870 Offset: 0x1AB6870 VA: 0x1AB6870 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x1AB68A8 Offset: 0x1AB68A8 VA: 0x1AB68A8 Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x1AB68E8 Offset: 0x1AB68E8 VA: 0x1AB68E8 Slot: 23
	public override string GetAttribute(string name, string namespaceURI) { }

	// RVA: 0x1AB6938 Offset: 0x1AB6938 VA: 0x1AB6938 Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x1AB6978 Offset: 0x1AB6978 VA: 0x1AB6978 Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x1AB69B8 Offset: 0x1AB69B8 VA: 0x1AB69B8 Slot: 26
	public override void MoveToAttribute(int i) { }

	// RVA: 0x1AB69F8 Offset: 0x1AB69F8 VA: 0x1AB69F8 Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x1AB6A30 Offset: 0x1AB6A30 VA: 0x1AB6A30 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x1AB6A68 Offset: 0x1AB6A68 VA: 0x1AB6A68 Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x1AB6AA0 Offset: 0x1AB6AA0 VA: 0x1AB6AA0 Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x1AB6AD8 Offset: 0x1AB6AD8 VA: 0x1AB6AD8 Slot: 31
	public override bool Read() { }

	// RVA: 0x1AB6B10 Offset: 0x1AB6B10 VA: 0x1AB6B10 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x1AB6B48 Offset: 0x1AB6B48 VA: 0x1AB6B48 Slot: 33
	public override void Close() { }

	// RVA: 0x1AB6B80 Offset: 0x1AB6B80 VA: 0x1AB6B80 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x1AB6BB8 Offset: 0x1AB6BB8 VA: 0x1AB6BB8 Slot: 35
	public override void Skip() { }

	// RVA: 0x1AB6BF0 Offset: 0x1AB6BF0 VA: 0x1AB6BF0 Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x1AB6C28 Offset: 0x1AB6C28 VA: 0x1AB6C28 Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x1AB6C68 Offset: 0x1AB6C68 VA: 0x1AB6C68 Slot: 38
	public override bool get_CanResolveEntity() { }

	// RVA: 0x1AB6CA0 Offset: 0x1AB6CA0 VA: 0x1AB6CA0 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x1AB6CD8 Offset: 0x1AB6CD8 VA: 0x1AB6CD8 Slot: 40
	public override bool get_CanReadValueChunk() { }

	// RVA: 0x1AB6D10 Offset: 0x1AB6D10 VA: 0x1AB6D10 Slot: 41
	public override int ReadValueChunk(char[] buffer, int index, int count) { }

	// RVA: 0x1AB6D68 Offset: 0x1AB6D68 VA: 0x1AB6D68 Slot: 42
	public override string ReadString() { }

	// RVA: 0x1AB6DA0 Offset: 0x1AB6DA0 VA: 0x1AB6DA0 Slot: 43
	public override XmlNodeType MoveToContent() { }

	// RVA: 0x1AB6DD8 Offset: 0x1AB6DD8 VA: 0x1AB6DD8 Slot: 44
	public override void ReadStartElement() { }

	// RVA: 0x1AB6E10 Offset: 0x1AB6E10 VA: 0x1AB6E10 Slot: 45
	public override string ReadElementString() { }

	// RVA: 0x1AB6E48 Offset: 0x1AB6E48 VA: 0x1AB6E48 Slot: 46
	public override void ReadEndElement() { }

	// RVA: 0x1AB6E80 Offset: 0x1AB6E80 VA: 0x1AB6E80 Slot: 47
	public override bool IsStartElement(string localname, string ns) { }

	// RVA: 0x1AB6ED0 Offset: 0x1AB6ED0 VA: 0x1AB6ED0 Slot: 48
	public override string ReadInnerXml() { }

	// RVA: 0x1AB6F08 Offset: 0x1AB6F08 VA: 0x1AB6F08 Slot: 49
	public override bool get_HasAttributes() { }

	// RVA: 0x1AB6F40 Offset: 0x1AB6F40 VA: 0x1AB6F40 Slot: 50
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1AB6F70 Offset: 0x1AB6F70 VA: 0x1AB6F70 Slot: 51
	internal override XmlNamespaceManager get_NamespaceManager() { }

	// RVA: 0x1AB6FA8 Offset: 0x1AB6FA8 VA: 0x1AB6FA8 Slot: 52
	internal override IDtdInfo get_DtdInfo() { }
}

// Namespace: System.Xml
