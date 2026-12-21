// namespace: Newtonsoft.Json.Converters
// kind: interface
// source: dump.cs lines 388768-388820

internal interface IXmlDocument : IXmlNode // TypeDefIndex: 7000
{
	// Properties
	[NullableAttribute] // RVA: 0xE225BC Offset: 0xE225BC VA: 0xE225BC
	public abstract IXmlElement DocumentElement { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract IXmlNode CreateComment(string text);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract IXmlNode CreateTextNode(string text);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract IXmlNode CreateCDataSection(string data);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract IXmlNode CreateWhitespace(string text);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract IXmlNode CreateSignificantWhitespace(string text);

	[NullableContextAttribute] // RVA: 0xE1D680 Offset: 0xE1D680 VA: 0xE1D680
	// RVA: -1 Offset: -1 Slot: 5
	public abstract IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);

	[NullableContextAttribute] // RVA: 0xE1D694 Offset: 0xE1D694 VA: 0xE1D694
	// RVA: -1 Offset: -1 Slot: 6
	public abstract IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract IXmlNode CreateProcessingInstruction(string target, string data);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract IXmlElement CreateElement(string elementName);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract IXmlElement CreateElement(string qualifiedName, string namespaceUri);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract IXmlNode CreateAttribute(string name, string value);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value);

	[NullableContextAttribute] // RVA: 0xE1D6A8 Offset: 0xE1D6A8 VA: 0xE1D6A8
	// RVA: -1 Offset: -1 Slot: 12
	public abstract IXmlElement get_DocumentElement();
}

// Namespace: Newtonsoft.Json.Converters
[NullableContextAttribute] // RVA: 0xE1548C Offset: 0xE1548C VA: 0xE1548C
