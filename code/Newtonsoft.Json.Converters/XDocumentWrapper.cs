// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 389012-389083

internal class XDocumentWrapper : XContainerWrapper, IXmlDocument, IXmlNode // TypeDefIndex: 7007
{
	// Properties
	private XDocument Document { get; }
	public override List<IXmlNode> ChildNodes { get; }
	protected override bool HasChildNodes { get; }
	[NullableAttribute] // RVA: 0xE2260C Offset: 0xE2260C VA: 0xE2260C
	public IXmlElement DocumentElement { get; }

	// Methods

	// RVA: 0x1A495B4 Offset: 0x1A495B4 VA: 0x1A495B4
	private XDocument get_Document() { }

	// RVA: 0x1A492A8 Offset: 0x1A492A8 VA: 0x1A492A8
	public void .ctor(XDocument document) { }

	// RVA: 0x1A49634 Offset: 0x1A49634 VA: 0x1A49634 Slot: 15
	public override List<IXmlNode> get_ChildNodes() { }

	// RVA: 0x1A49778 Offset: 0x1A49778 VA: 0x1A49778 Slot: 21
	protected override bool get_HasChildNodes() { }

	// RVA: 0x1A497C0 Offset: 0x1A497C0 VA: 0x1A497C0 Slot: 22
	public IXmlNode CreateComment(string text) { }

	// RVA: 0x1A49844 Offset: 0x1A49844 VA: 0x1A49844 Slot: 23
	public IXmlNode CreateTextNode(string text) { }

	// RVA: 0x1A498C8 Offset: 0x1A498C8 VA: 0x1A498C8 Slot: 24
	public IXmlNode CreateCDataSection(string data) { }

	// RVA: 0x1A4994C Offset: 0x1A4994C VA: 0x1A4994C Slot: 25
	public IXmlNode CreateWhitespace(string text) { }

	// RVA: 0x1A499D0 Offset: 0x1A499D0 VA: 0x1A499D0 Slot: 26
	public IXmlNode CreateSignificantWhitespace(string text) { }

	[NullableContextAttribute] // RVA: 0xE1D71C Offset: 0xE1D71C VA: 0xE1D71C
	// RVA: 0x1A49A54 Offset: 0x1A49A54 VA: 0x1A49A54 Slot: 27
	public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone) { }

	[NullableContextAttribute] // RVA: 0xE1D730 Offset: 0xE1D730 VA: 0xE1D730
	// RVA: 0x1A49AF0 Offset: 0x1A49AF0 VA: 0x1A49AF0 Slot: 28
	public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	// RVA: 0x1A49B9C Offset: 0x1A49B9C VA: 0x1A49B9C Slot: 29
	public IXmlNode CreateProcessingInstruction(string target, string data) { }

	// RVA: 0x1A49C30 Offset: 0x1A49C30 VA: 0x1A49C30 Slot: 30
	public IXmlElement CreateElement(string elementName) { }

	// RVA: 0x1A49CC8 Offset: 0x1A49CC8 VA: 0x1A49CC8 Slot: 31
	public IXmlElement CreateElement(string qualifiedName, string namespaceUri) { }

	// RVA: 0x1A49D78 Offset: 0x1A49D78 VA: 0x1A49D78 Slot: 32
	public IXmlNode CreateAttribute(string name, string value) { }

	// RVA: 0x1A49E20 Offset: 0x1A49E20 VA: 0x1A49E20 Slot: 33
	public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value) { }

	[NullableContextAttribute] // RVA: 0xE1D744 Offset: 0xE1D744 VA: 0xE1D744
	// RVA: 0x1A49ED8 Offset: 0x1A49ED8 VA: 0x1A49ED8 Slot: 34
	public IXmlElement get_DocumentElement() { }

	// RVA: 0x1A49F7C Offset: 0x1A49F7C VA: 0x1A49F7C Slot: 19
	public override IXmlNode AppendChild(IXmlNode newChild) { }
}

// Namespace: Newtonsoft.Json.Converters
[NullableAttribute] // RVA: 0xE1559C Offset: 0xE1559C VA: 0xE1559C
[NullableContextAttribute] // RVA: 0xE1559C Offset: 0xE1559C VA: 0xE1559C
