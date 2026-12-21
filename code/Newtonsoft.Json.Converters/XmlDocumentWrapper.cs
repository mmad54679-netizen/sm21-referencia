// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 388544-388603

internal class XmlDocumentWrapper : XmlNodeWrapper, IXmlDocument, IXmlNode // TypeDefIndex: 6995
{
	// Fields
	private readonly XmlDocument _document; // 0x28

	// Properties
	[NullableAttribute] // RVA: 0xE2256C Offset: 0xE2256C VA: 0xE2256C
	public IXmlElement DocumentElement { get; }

	// Methods

	// RVA: 0x1A4AF40 Offset: 0x1A4AF40 VA: 0x1A4AF40
	public void .ctor(XmlDocument document) { }

	// RVA: 0x1A4AF70 Offset: 0x1A4AF70 VA: 0x1A4AF70 Slot: 15
	public IXmlNode CreateComment(string data) { }

	// RVA: 0x1A4B008 Offset: 0x1A4B008 VA: 0x1A4B008 Slot: 16
	public IXmlNode CreateTextNode(string text) { }

	// RVA: 0x1A4B0A0 Offset: 0x1A4B0A0 VA: 0x1A4B0A0 Slot: 17
	public IXmlNode CreateCDataSection(string data) { }

	// RVA: 0x1A4B138 Offset: 0x1A4B138 VA: 0x1A4B138 Slot: 18
	public IXmlNode CreateWhitespace(string text) { }

	// RVA: 0x1A4B1D0 Offset: 0x1A4B1D0 VA: 0x1A4B1D0 Slot: 19
	public IXmlNode CreateSignificantWhitespace(string text) { }

	[NullableContextAttribute] // RVA: 0xE1D5CC Offset: 0xE1D5CC VA: 0xE1D5CC
	// RVA: 0x1A4B268 Offset: 0x1A4B268 VA: 0x1A4B268 Slot: 20
	public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone) { }

	[NullableContextAttribute] // RVA: 0xE1D5E0 Offset: 0xE1D5E0 VA: 0xE1D5E0
	// RVA: 0x1A4B31C Offset: 0x1A4B31C VA: 0x1A4B31C Slot: 21
	public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	// RVA: 0x1A4B3D4 Offset: 0x1A4B3D4 VA: 0x1A4B3D4 Slot: 22
	public IXmlNode CreateProcessingInstruction(string target, string data) { }

	// RVA: 0x1A4B474 Offset: 0x1A4B474 VA: 0x1A4B474 Slot: 23
	public IXmlElement CreateElement(string elementName) { }

	// RVA: 0x1A4B538 Offset: 0x1A4B538 VA: 0x1A4B538 Slot: 24
	public IXmlElement CreateElement(string qualifiedName, string namespaceUri) { }

	// RVA: 0x1A4B5D4 Offset: 0x1A4B5D4 VA: 0x1A4B5D4 Slot: 25
	public IXmlNode CreateAttribute(string name, string value) { }

	// RVA: 0x1A4B6A4 Offset: 0x1A4B6A4 VA: 0x1A4B6A4 Slot: 26
	public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value) { }

	[NullableContextAttribute] // RVA: 0xE1D5F4 Offset: 0xE1D5F4 VA: 0xE1D5F4
	// RVA: 0x1A4B764 Offset: 0x1A4B764 VA: 0x1A4B764 Slot: 27
	public IXmlElement get_DocumentElement() { }
}

// Namespace: Newtonsoft.Json.Converters
[NullableContextAttribute] // RVA: 0xE15378 Offset: 0xE15378 VA: 0xE15378
[NullableAttribute] // RVA: 0xE15378 Offset: 0xE15378 VA: 0xE15378
