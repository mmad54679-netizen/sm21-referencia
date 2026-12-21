// namespace: System.Xml
// kind: class
// source: dump.cs lines 184073-184367

internal class XsdValidatingReader : XmlReader, IXmlSchemaInfo, IXmlLineInfo, IXmlNamespaceResolver // TypeDefIndex: 1916
{
	// Fields
	private XmlReader coreReader; // 0x10
	private IXmlNamespaceResolver coreReaderNSResolver; // 0x18
	private IXmlNamespaceResolver thisNSResolver; // 0x20
	private XmlSchemaValidator validator; // 0x28
	private XmlResolver xmlResolver; // 0x30
	private ValidationEventHandler validationEvent; // 0x38
	private XsdValidatingReader.ValidatingReaderState validationState; // 0x40
	private XmlValueGetter valueGetter; // 0x48
	private XmlNamespaceManager nsManager; // 0x50
	private bool manageNamespaces; // 0x58
	private bool processInlineSchema; // 0x59
	private bool replayCache; // 0x5A
	private ValidatingReaderNodeData cachedNode; // 0x60
	private AttributePSVIInfo attributePSVI; // 0x68
	private int attributeCount; // 0x70
	private int coreReaderAttributeCount; // 0x74
	private int currentAttrIndex; // 0x78
	private AttributePSVIInfo[] attributePSVINodes; // 0x80
	private ArrayList defaultAttributes; // 0x88
	private Parser inlineSchemaParser; // 0x90
	private object atomicValue; // 0x98
	private XmlSchemaInfo xmlSchemaInfo; // 0xA0
	private string originalAtomicValueString; // 0xA8
	private XmlNameTable coreReaderNameTable; // 0xB0
	private XsdCachingReader cachingReader; // 0xB8
	private ValidatingReaderNodeData textNode; // 0xC0
	private string NsXmlNs; // 0xC8
	private string NsXs; // 0xD0
	private string NsXsi; // 0xD8
	private string XsiType; // 0xE0
	private string XsiNil; // 0xE8
	private string XsdSchema; // 0xF0
	private string XsiSchemaLocation; // 0xF8
	private string XsiNoNamespaceSchemaLocation; // 0x100
	private XmlCharType xmlCharType; // 0x108
	private IXmlLineInfo lineInfo; // 0x110
	private ReadContentAsBinaryHelper readBinaryHelper; // 0x118
	private XsdValidatingReader.ValidatingReaderState savedState; // 0x120
	private static Type TypeOfString; // 0x0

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
	public override IXmlSchemaInfo SchemaInfo { get; }
	public override Type ValueType { get; }
	public override int AttributeCount { get; }
	public override bool EOF { get; }
	public override ReadState ReadState { get; }
	public override XmlNameTable NameTable { get; }
	private bool System.Xml.Schema.IXmlSchemaInfo.IsDefault { get; }
	private bool System.Xml.Schema.IXmlSchemaInfo.IsNil { get; }
	private XmlSchemaValidity System.Xml.Schema.IXmlSchemaInfo.Validity { get; }
	private XmlSchemaSimpleType System.Xml.Schema.IXmlSchemaInfo.MemberType { get; }
	private XmlSchemaType System.Xml.Schema.IXmlSchemaInfo.SchemaType { get; }
	private XmlSchemaElement System.Xml.Schema.IXmlSchemaInfo.SchemaElement { get; }
	private XmlSchemaAttribute System.Xml.Schema.IXmlSchemaInfo.SchemaAttribute { get; }
	public int LineNumber { get; }
	public int LinePosition { get; }
	private XmlSchemaInfo AttributeSchemaInfo { get; }

	// Methods

	// RVA: 0x18D5DAC Offset: 0x18D5DAC VA: 0x18D5DAC
	internal void .ctor(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings, XmlSchemaObject partialValidationType) { }

	// RVA: 0x18D6384 Offset: 0x18D6384 VA: 0x18D6384
	internal void .ctor(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings) { }

	// RVA: 0x18D5F18 Offset: 0x18D5F18 VA: 0x18D5F18
	private void Init() { }

	// RVA: 0x18D6184 Offset: 0x18D6184 VA: 0x18D6184
	private void SetupValidator(XmlReaderSettings readerSettings, XmlReader reader, XmlSchemaObject partialValidationType) { }

	// RVA: 0x18D638C Offset: 0x18D638C VA: 0x18D638C Slot: 5
	public override XmlReaderSettings get_Settings() { }

	// RVA: 0x18D6464 Offset: 0x18D6464 VA: 0x18D6464 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x18D64F0 Offset: 0x18D64F0 VA: 0x18D64F0 Slot: 7
	public override string get_Name() { }

	// RVA: 0x18D6628 Offset: 0x18D6628 VA: 0x18D6628 Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x18D6668 Offset: 0x18D6668 VA: 0x18D6668 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x18D66A8 Offset: 0x18D66A8 VA: 0x18D66A8 Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x18D66E8 Offset: 0x18D66E8 VA: 0x18D66E8 Slot: 11
	public override string get_Value() { }

	// RVA: 0x18D6728 Offset: 0x18D6728 VA: 0x18D6728 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x18D6768 Offset: 0x18D6768 VA: 0x18D6768 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x18D678C Offset: 0x18D678C VA: 0x18D678C Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x18D67B0 Offset: 0x18D67B0 VA: 0x18D67B0 Slot: 15
	public override bool get_IsDefault() { }

	// RVA: 0x18D67E8 Offset: 0x18D67E8 VA: 0x18D67E8 Slot: 16
	public override char get_QuoteChar() { }

	// RVA: 0x18D680C Offset: 0x18D680C VA: 0x18D680C Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x18D6830 Offset: 0x18D6830 VA: 0x18D6830 Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x18D6854 Offset: 0x18D6854 VA: 0x18D6854 Slot: 19
	public override IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x18D6858 Offset: 0x18D6858 VA: 0x18D6858 Slot: 20
	public override Type get_ValueType() { }

	// RVA: 0x18D6944 Offset: 0x18D6944 VA: 0x18D6944 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x18D694C Offset: 0x18D694C VA: 0x18D694C Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x18D6B40 Offset: 0x18D6B40 VA: 0x18D6B40 Slot: 23
	public override string GetAttribute(string name, string namespaceURI) { }

	// RVA: 0x18D6DA4 Offset: 0x18D6DA4 VA: 0x18D6DA4 Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x18D6E94 Offset: 0x18D6E94 VA: 0x18D6E94 Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x18D70DC Offset: 0x18D70DC VA: 0x18D70DC Slot: 26
	public override void MoveToAttribute(int i) { }

	// RVA: 0x18D725C Offset: 0x18D725C VA: 0x18D725C Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x18D73A0 Offset: 0x18D73A0 VA: 0x18D73A0 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x18D74E8 Offset: 0x18D74E8 VA: 0x18D74E8 Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x18D7548 Offset: 0x18D7548 VA: 0x18D7548 Slot: 31
	public override bool Read() { }

	// RVA: 0x18D7964 Offset: 0x18D7964 VA: 0x18D7964 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x18D7988 Offset: 0x18D7988 VA: 0x18D7988 Slot: 33
	public override void Close() { }

	// RVA: 0x18D79C8 Offset: 0x18D79C8 VA: 0x18D79C8 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x18D7A00 Offset: 0x18D7A00 VA: 0x18D7A00 Slot: 35
	public override void Skip() { }

	// RVA: 0x18D7B74 Offset: 0x18D7B74 VA: 0x18D7B74 Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x18D7B7C Offset: 0x18D7B7C VA: 0x18D7B7C Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x18D7C40 Offset: 0x18D7C40 VA: 0x18D7C40 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x18D7CA0 Offset: 0x18D7CA0 VA: 0x18D7CA0 Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x18D7DF4 Offset: 0x18D7DF4 VA: 0x18D7DF4 Slot: 54
	private bool System.Xml.Schema.IXmlSchemaInfo.get_IsDefault() { }

	// RVA: 0x18D80F0 Offset: 0x18D80F0 VA: 0x18D80F0 Slot: 55
	private bool System.Xml.Schema.IXmlSchemaInfo.get_IsNil() { }

	// RVA: 0x18D8148 Offset: 0x18D8148 VA: 0x18D8148 Slot: 53
	private XmlSchemaValidity System.Xml.Schema.IXmlSchemaInfo.get_Validity() { }

	// RVA: 0x18D81E8 Offset: 0x18D81E8 VA: 0x18D81E8 Slot: 56
	private XmlSchemaSimpleType System.Xml.Schema.IXmlSchemaInfo.get_MemberType() { }

	// RVA: 0x18D8374 Offset: 0x18D8374 VA: 0x18D8374 Slot: 57
	private XmlSchemaType System.Xml.Schema.IXmlSchemaInfo.get_SchemaType() { }

	// RVA: 0x18D83DC Offset: 0x18D83DC VA: 0x18D83DC Slot: 58
	private XmlSchemaElement System.Xml.Schema.IXmlSchemaInfo.get_SchemaElement() { }

	// RVA: 0x18D843C Offset: 0x18D843C VA: 0x18D843C Slot: 59
	private XmlSchemaAttribute System.Xml.Schema.IXmlSchemaInfo.get_SchemaAttribute() { }

	// RVA: 0x18D848C Offset: 0x18D848C VA: 0x18D848C Slot: 60
	public bool HasLineInfo() { }

	// RVA: 0x18D8494 Offset: 0x18D8494 VA: 0x18D8494 Slot: 61
	public int get_LineNumber() { }

	// RVA: 0x18D8554 Offset: 0x18D8554 VA: 0x18D8554 Slot: 62
	public int get_LinePosition() { }

	// RVA: 0x18D8614 Offset: 0x18D8614 VA: 0x18D8614 Slot: 63
	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x18D86EC Offset: 0x18D86EC VA: 0x18D86EC Slot: 64
	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	// RVA: 0x18D87C8 Offset: 0x18D87C8 VA: 0x18D87C8 Slot: 65
	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	// RVA: 0x18D88A4 Offset: 0x18D88A4 VA: 0x18D88A4
	private object GetStringValue() { }

	// RVA: 0x18D6928 Offset: 0x18D6928 VA: 0x18D6928
	private XmlSchemaInfo get_AttributeSchemaInfo() { }

	// RVA: 0x18D76A4 Offset: 0x18D76A4 VA: 0x18D76A4
	private void ProcessReaderEvent() { }

	// RVA: 0x18D88C4 Offset: 0x18D88C4 VA: 0x18D88C4
	private void ProcessElementEvent() { }

	// RVA: 0x18D8D58 Offset: 0x18D8D58 VA: 0x18D8D58
	private void ProcessEndElementEvent() { }

	// RVA: 0x18D8EEC Offset: 0x18D8EEC VA: 0x18D8EEC
	private void ValidateAttributes() { }

	// RVA: 0x18D791C Offset: 0x18D791C VA: 0x18D791C
	private void ClearAttributesInfo() { }

	// RVA: 0x18D6F50 Offset: 0x18D6F50 VA: 0x18D6F50
	private AttributePSVIInfo GetAttributePSVI(string name) { }

	// RVA: 0x18D9364 Offset: 0x18D9364 VA: 0x18D9364
	private AttributePSVIInfo GetAttributePSVI(string localName, string ns) { }

	// RVA: 0x18D69BC Offset: 0x18D69BC VA: 0x18D69BC
	private ValidatingReaderNodeData GetDefaultAttribute(string name, bool updatePosition) { }

	// RVA: 0x18D6C50 Offset: 0x18D6C50 VA: 0x18D6C50
	private ValidatingReaderNodeData GetDefaultAttribute(string attrLocalName, string ns, bool updatePosition) { }

	// RVA: 0x18D9204 Offset: 0x18D9204 VA: 0x18D9204
	private AttributePSVIInfo AddAttributePSVI(int attIndex) { }

	// RVA: 0x18D8E98 Offset: 0x18D8E98 VA: 0x18D8E98
	private bool IsXSDRoot(string localName, string ns) { }

	// RVA: 0x18D7860 Offset: 0x18D7860 VA: 0x18D7860
	private void ProcessInlineSchema() { }

	// RVA: 0x18D9420 Offset: 0x18D9420 VA: 0x18D9420
	private void ReadAheadForMemberType() { }

	// RVA: 0x18D7E88 Offset: 0x18D7E88 VA: 0x18D7E88
	private void GetIsDefault() { }

	// RVA: 0x18D8274 Offset: 0x18D8274 VA: 0x18D8274
	private void GetMemberType() { }

	// RVA: 0x18D9130 Offset: 0x18D9130 VA: 0x18D9130
	private XsdCachingReader GetCachingReader() { }

	// RVA: 0x18D7D5C Offset: 0x18D7D5C VA: 0x18D7D5C
	internal ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth) { }

	// RVA: 0x18D95E4 Offset: 0x18D95E4 VA: 0x18D95E4
	internal void CachingCallBack(XsdCachingReader cachingReader) { }

	// RVA: 0x18D9098 Offset: 0x18D9098 VA: 0x18D9098
	private string GetOriginalAtomicValueStringOfElement() { }
}

// Namespace: 
