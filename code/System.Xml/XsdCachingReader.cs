// namespace: System.Xml
// kind: class
// source: dump.cs lines 183826-184023

internal class XsdCachingReader : XmlReader, IXmlLineInfo // TypeDefIndex: 1912
{
	// Fields
	private XmlReader coreReader; // 0x10
	private XmlNameTable coreReaderNameTable; // 0x18
	private ValidatingReaderNodeData[] contentEvents; // 0x20
	private ValidatingReaderNodeData[] attributeEvents; // 0x28
	private ValidatingReaderNodeData cachedNode; // 0x30
	private XsdCachingReader.CachingReaderState cacheState; // 0x38
	private int contentIndex; // 0x3C
	private int attributeCount; // 0x40
	private bool returnOriginalStringValues; // 0x44
	private CachingEventHandler cacheHandler; // 0x48
	private int currentAttrIndex; // 0x50
	private int currentContentIndex; // 0x54
	private bool readAhead; // 0x58
	private IXmlLineInfo lineInfo; // 0x60
	private ValidatingReaderNodeData textNode; // 0x68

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
	public override int AttributeCount { get; }
	public override bool EOF { get; }
	public override ReadState ReadState { get; }
	public override XmlNameTable NameTable { get; }
	private int System.Xml.IXmlLineInfo.LineNumber { get; }
	private int System.Xml.IXmlLineInfo.LinePosition { get; }

	// Methods

	// RVA: 0x18D45C8 Offset: 0x18D45C8 VA: 0x18D45C8
	internal void .ctor(XmlReader reader, IXmlLineInfo lineInfo, CachingEventHandler handlerMethod) { }

	// RVA: 0x18D4688 Offset: 0x18D4688 VA: 0x18D4688
	private void Init() { }

	// RVA: 0x18D4ADC Offset: 0x18D4ADC VA: 0x18D4ADC
	internal void Reset(XmlReader reader) { }

	// RVA: 0x18D4AE4 Offset: 0x18D4AE4 VA: 0x18D4AE4 Slot: 5
	public override XmlReaderSettings get_Settings() { }

	// RVA: 0x18D4B04 Offset: 0x18D4B04 VA: 0x18D4B04 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x18D4B20 Offset: 0x18D4B20 VA: 0x18D4B20 Slot: 7
	public override string get_Name() { }

	// RVA: 0x18D4B44 Offset: 0x18D4B44 VA: 0x18D4B44 Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x18D4B60 Offset: 0x18D4B60 VA: 0x18D4B60 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x18D4B7C Offset: 0x18D4B7C VA: 0x18D4B7C Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x18D4B98 Offset: 0x18D4B98 VA: 0x18D4B98 Slot: 11
	public override string get_Value() { }

	// RVA: 0x18D4BC8 Offset: 0x18D4BC8 VA: 0x18D4BC8 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x18D4BE4 Offset: 0x18D4BE4 VA: 0x18D4BE4 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x18D4C08 Offset: 0x18D4C08 VA: 0x18D4C08 Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x18D4C10 Offset: 0x18D4C10 VA: 0x18D4C10 Slot: 15
	public override bool get_IsDefault() { }

	// RVA: 0x18D4C18 Offset: 0x18D4C18 VA: 0x18D4C18 Slot: 16
	public override char get_QuoteChar() { }

	// RVA: 0x18D4C3C Offset: 0x18D4C3C VA: 0x18D4C3C Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x18D4C60 Offset: 0x18D4C60 VA: 0x18D4C60 Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x18D4C84 Offset: 0x18D4C84 VA: 0x18D4C84 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x18D4C8C Offset: 0x18D4C8C VA: 0x18D4C8C Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x18D4E94 Offset: 0x18D4E94 VA: 0x18D4E94 Slot: 23
	public override string GetAttribute(string name, string namespaceURI) { }

	// RVA: 0x18D4FCC Offset: 0x18D4FCC VA: 0x18D4FCC Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x18D5098 Offset: 0x18D5098 VA: 0x18D5098 Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x18D5134 Offset: 0x18D5134 VA: 0x18D5134 Slot: 26
	public override void MoveToAttribute(int i) { }

	// RVA: 0x18D5200 Offset: 0x18D5200 VA: 0x18D5200 Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x18D5250 Offset: 0x18D5250 VA: 0x18D5250 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x18D52B4 Offset: 0x18D52B4 VA: 0x18D52B4 Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x18D530C Offset: 0x18D530C VA: 0x18D530C Slot: 31
	public override bool Read() { }

	// RVA: 0x18D55F0 Offset: 0x18D55F0 VA: 0x18D55F0
	internal ValidatingReaderNodeData RecordTextNode(string textValue, string originalStringValue, int depth, int lineNo, int linePos) { }

	// RVA: 0x18D566C Offset: 0x18D566C VA: 0x18D566C
	internal void SwitchTextNodeAndEndElement(string textValue, string originalStringValue) { }

	// RVA: 0x18D5778 Offset: 0x18D5778 VA: 0x18D5778
	internal void RecordEndElementNode() { }

	// RVA: 0x18D58B0 Offset: 0x18D58B0 VA: 0x18D58B0 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x18D58E8 Offset: 0x18D58E8 VA: 0x18D58E8 Slot: 33
	public override void Close() { }

	// RVA: 0x18D5928 Offset: 0x18D5928 VA: 0x18D5928 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x18D594C Offset: 0x18D594C VA: 0x18D594C Slot: 35
	public override void Skip() { }

	// RVA: 0x18D5A5C Offset: 0x18D5A5C VA: 0x18D5A5C Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x18D5A64 Offset: 0x18D5A64 VA: 0x18D5A64 Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x18D5A88 Offset: 0x18D5A88 VA: 0x18D5A88 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x18D5AE8 Offset: 0x18D5AE8 VA: 0x18D5AE8 Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x18D5BD4 Offset: 0x18D5BD4 VA: 0x18D5BD4 Slot: 53
	private bool System.Xml.IXmlLineInfo.HasLineInfo() { }

	// RVA: 0x18D5BDC Offset: 0x18D5BDC VA: 0x18D5BDC Slot: 54
	private int System.Xml.IXmlLineInfo.get_LineNumber() { }

	// RVA: 0x18D5BF8 Offset: 0x18D5BF8 VA: 0x18D5BF8 Slot: 55
	private int System.Xml.IXmlLineInfo.get_LinePosition() { }

	// RVA: 0x18D5C14 Offset: 0x18D5C14 VA: 0x18D5C14
	internal void SetToReplayMode() { }

	// RVA: 0x18D5C34 Offset: 0x18D5C34 VA: 0x18D5C34
	internal XmlReader GetCoreReader() { }

	// RVA: 0x18D5C3C Offset: 0x18D5C3C VA: 0x18D5C3C
	internal IXmlLineInfo GetLineInfo() { }

	// RVA: 0x18D55E0 Offset: 0x18D55E0 VA: 0x18D55E0
	private void ClearAttributesInfo() { }

	// RVA: 0x18D5C44 Offset: 0x18D5C44 VA: 0x18D5C44
	private ValidatingReaderNodeData AddAttribute(int attIndex) { }

	// RVA: 0x18D47E8 Offset: 0x18D47E8 VA: 0x18D47E8
	private ValidatingReaderNodeData AddContent(XmlNodeType nodeType) { }

	// RVA: 0x18D4960 Offset: 0x18D4960 VA: 0x18D4960
	private void RecordAttributes() { }

	// RVA: 0x18D4D24 Offset: 0x18D4D24 VA: 0x18D4D24
	private int GetAttributeIndexWithoutPrefix(string name) { }

	// RVA: 0x18D4DE0 Offset: 0x18D4DE0 VA: 0x18D4DE0
	private int GetAttributeIndexWithPrefix(string name) { }

	// RVA: 0x18D5B3C Offset: 0x18D5B3C VA: 0x18D5B3C
	private ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth) { }
}

// Namespace: 
