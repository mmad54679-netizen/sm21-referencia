// namespace: System.Xml
// kind: class
// source: dump.cs lines 187178-187357

public class XmlNodeReader : XmlReader, IXmlNamespaceResolver // TypeDefIndex: 1959
{
	// Fields
	private XmlNodeReaderNavigator readerNav; // 0x10
	private XmlNodeType nodeType; // 0x18
	private int curDepth; // 0x1C
	private ReadState readState; // 0x20
	private bool fEOF; // 0x24
	private bool bResolveEntity; // 0x25
	private bool bStartFromDocument; // 0x26
	private bool bInReadBinary; // 0x27
	private ReadContentAsBinaryHelper readBinaryHelper; // 0x28

	// Properties
	public override XmlNodeType NodeType { get; }
	public override string Name { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Prefix { get; }
	public override string Value { get; }
	public override int Depth { get; }
	public override string BaseURI { get; }
	public override bool CanResolveEntity { get; }
	public override bool IsEmptyElement { get; }
	public override bool IsDefault { get; }
	public override XmlSpace XmlSpace { get; }
	public override string XmlLang { get; }
	public override IXmlSchemaInfo SchemaInfo { get; }
	public override int AttributeCount { get; }
	public override bool EOF { get; }
	public override ReadState ReadState { get; }
	public override bool HasAttributes { get; }
	public override XmlNameTable NameTable { get; }
	internal override IDtdInfo DtdInfo { get; }

	// Methods

	// RVA: 0x1E74024 Offset: 0x1E74024 VA: 0x1E74024
	public void .ctor(XmlNode node) { }

	// RVA: 0x1E742B0 Offset: 0x1E742B0 VA: 0x1E742B0
	internal bool IsInReadingStates() { }

	// RVA: 0x1E742C0 Offset: 0x1E742C0 VA: 0x1E742C0 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1E742DC Offset: 0x1E742DC VA: 0x1E742DC Slot: 7
	public override string get_Name() { }

	// RVA: 0x1E74454 Offset: 0x1E74454 VA: 0x1E74454 Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x1E74580 Offset: 0x1E74580 VA: 0x1E74580 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x1E74630 Offset: 0x1E74630 VA: 0x1E74630 Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x1E746E0 Offset: 0x1E746E0 VA: 0x1E746E0 Slot: 11
	public override string get_Value() { }

	// RVA: 0x1E749B4 Offset: 0x1E749B4 VA: 0x1E749B4 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x1E749BC Offset: 0x1E749BC VA: 0x1E749BC Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x1E74A10 Offset: 0x1E74A10 VA: 0x1E74A10 Slot: 38
	public override bool get_CanResolveEntity() { }

	// RVA: 0x1E74A18 Offset: 0x1E74A18 VA: 0x1E74A18 Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x1E74AF8 Offset: 0x1E74AF8 VA: 0x1E74AF8 Slot: 15
	public override bool get_IsDefault() { }

	// RVA: 0x1E74C08 Offset: 0x1E74C08 VA: 0x1E74C08 Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x1E74C74 Offset: 0x1E74C74 VA: 0x1E74C74 Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x1E74D24 Offset: 0x1E74D24 VA: 0x1E74D24 Slot: 19
	public override IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1E74D90 Offset: 0x1E74D90 VA: 0x1E74D90 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x1E74F34 Offset: 0x1E74F34 VA: 0x1E74F34 Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x1E75100 Offset: 0x1E75100 VA: 0x1E75100 Slot: 23
	public override string GetAttribute(string name, string namespaceURI) { }

	// RVA: 0x1E7535C Offset: 0x1E7535C VA: 0x1E7535C Slot: 24
	public override string GetAttribute(int attributeIndex) { }

	// RVA: 0x1E755E0 Offset: 0x1E755E0 VA: 0x1E755E0 Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x1E7598C Offset: 0x1E7598C VA: 0x1E7598C Slot: 26
	public override void MoveToAttribute(int attributeIndex) { }

	// RVA: 0x1E75D60 Offset: 0x1E75D60 VA: 0x1E75D60 Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x1E75E40 Offset: 0x1E75E40 VA: 0x1E75E40 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x1E761B4 Offset: 0x1E761B4 VA: 0x1E761B4 Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x1E7632C Offset: 0x1E7632C VA: 0x1E7632C Slot: 31
	public override bool Read() { }

	// RVA: 0x1E76334 Offset: 0x1E76334 VA: 0x1E76334
	private bool Read(bool fSkipChildren) { }

	// RVA: 0x1E7643C Offset: 0x1E7643C VA: 0x1E7643C
	private bool ReadNextNode(bool fSkipChildren) { }

	// RVA: 0x1E76758 Offset: 0x1E76758 VA: 0x1E76758
	private void SetEndOfFile() { }

	// RVA: 0x1E76770 Offset: 0x1E76770 VA: 0x1E76770
	private bool ReadAtZeroLevel(bool fSkipChildren) { }

	// RVA: 0x1E76670 Offset: 0x1E76670 VA: 0x1E76670
	private bool ReadForward(bool fSkipChildren) { }

	// RVA: 0x1E765F8 Offset: 0x1E765F8 VA: 0x1E765F8
	private void ReSetReadingMarks() { }

	// RVA: 0x1E76884 Offset: 0x1E76884 VA: 0x1E76884 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x1E768A8 Offset: 0x1E768A8 VA: 0x1E768A8 Slot: 33
	public override void Close() { }

	// RVA: 0x1E768B4 Offset: 0x1E768B4 VA: 0x1E768B4 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x1E768BC Offset: 0x1E768BC VA: 0x1E768BC Slot: 35
	public override void Skip() { }

	// RVA: 0x1E768C4 Offset: 0x1E768C4 VA: 0x1E768C4 Slot: 42
	public override string ReadString() { }

	// RVA: 0x1E76B68 Offset: 0x1E76B68 VA: 0x1E76B68 Slot: 49
	public override bool get_HasAttributes() { }

	// RVA: 0x1E76B90 Offset: 0x1E76B90 VA: 0x1E76B90 Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x1E76BAC Offset: 0x1E76BAC VA: 0x1E76BAC Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x1E76E50 Offset: 0x1E76E50 VA: 0x1E76E50 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x1E76F00 Offset: 0x1E76F00 VA: 0x1E76F00 Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x1E7593C Offset: 0x1E7593C VA: 0x1E7593C
	private void FinishReadBinary() { }

	// RVA: 0x1E7711C Offset: 0x1E7711C VA: 0x1E7711C Slot: 53
	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x1E7758C Offset: 0x1E7758C VA: 0x1E7758C Slot: 55
	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	// RVA: 0x1E7792C Offset: 0x1E7792C VA: 0x1E7792C Slot: 54
	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	// RVA: 0x1E77AB8 Offset: 0x1E77AB8 VA: 0x1E77AB8 Slot: 52
	internal override IDtdInfo get_DtdInfo() { }
}

// Namespace: System.Xml
