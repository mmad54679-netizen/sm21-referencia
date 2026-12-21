// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 389301-389359

internal class XElementWrapper : XContainerWrapper, IXmlElement, IXmlNode // TypeDefIndex: 7014
{
	// Fields
	[NullableAttribute] // RVA: 0xE1A2D0 Offset: 0xE1A2D0 VA: 0xE1A2D0
	private List<IXmlNode> _attributes; // 0x20

	// Properties
	private XElement Element { get; }
	public override List<IXmlNode> Attributes { get; }
	[NullableAttribute] // RVA: 0xE226AC Offset: 0xE226AC VA: 0xE226AC
	public override string Value { get; }
	[NullableAttribute] // RVA: 0xE226C0 Offset: 0xE226C0 VA: 0xE226C0
	public override string LocalName { get; }
	[NullableAttribute] // RVA: 0xE226D4 Offset: 0xE226D4 VA: 0xE226D4
	public override string NamespaceUri { get; }
	public bool IsEmpty { get; }

	// Methods

	// RVA: 0x1A4A034 Offset: 0x1A4A034 VA: 0x1A4A034
	private XElement get_Element() { }

	// RVA: 0x1A492D4 Offset: 0x1A492D4 VA: 0x1A492D4
	public void .ctor(XElement element) { }

	// RVA: 0x1A4A0B4 Offset: 0x1A4A0B4 VA: 0x1A4A0B4 Slot: 22
	public void SetAttributeNode(IXmlNode attribute) { }

	// RVA: 0x1A4A16C Offset: 0x1A4A16C VA: 0x1A4A16C Slot: 16
	public override List<IXmlNode> get_Attributes() { }

	// RVA: 0x1A4A584 Offset: 0x1A4A584 VA: 0x1A4A584
	private bool HasImplicitNamespaceAttribute(string namespaceUri) { }

	// RVA: 0x1A4A9CC Offset: 0x1A4A9CC VA: 0x1A4A9CC Slot: 19
	public override IXmlNode AppendChild(IXmlNode newChild) { }

	[NullableContextAttribute] // RVA: 0xE1D848 Offset: 0xE1D848 VA: 0xE1D848
	// RVA: 0x1A4A9F0 Offset: 0x1A4A9F0 VA: 0x1A4A9F0 Slot: 18
	public override string get_Value() { }

	[NullableContextAttribute] // RVA: 0xE1D85C Offset: 0xE1D85C VA: 0xE1D85C
	// RVA: 0x1A4AA10 Offset: 0x1A4AA10 VA: 0x1A4AA10 Slot: 14
	public override string get_LocalName() { }

	[NullableContextAttribute] // RVA: 0xE1D870 Offset: 0xE1D870 VA: 0xE1D870
	// RVA: 0x1A4AA38 Offset: 0x1A4AA38 VA: 0x1A4AA38 Slot: 20
	public override string get_NamespaceUri() { }

	// RVA: 0x1A4A988 Offset: 0x1A4A988 VA: 0x1A4A988 Slot: 23
	public string GetPrefixOfNamespace(string namespaceUri) { }

	// RVA: 0x1A4AA60 Offset: 0x1A4AA60 VA: 0x1A4AA60 Slot: 24
	public bool get_IsEmpty() { }
}

// Namespace: Newtonsoft.Json.Converters
[NullableAttribute] // RVA: 0xE1575C Offset: 0xE1575C VA: 0xE1575C
[NullableContextAttribute] // RVA: 0xE1575C Offset: 0xE1575C VA: 0xE1575C
