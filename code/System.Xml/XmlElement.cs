// namespace: System.Xml
// kind: class
// source: dump.cs lines 185918-186087

public class XmlElement : XmlLinkedNode // TypeDefIndex: 1941
{
	// Fields
	private XmlName name; // 0x20
	private XmlAttributeCollection attributes; // 0x28
	private XmlLinkedNode lastChild; // 0x30

	// Properties
	internal XmlName XmlName { get; set; }
	public override string Name { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Prefix { get; set; }
	public override XmlNodeType NodeType { get; }
	public override XmlNode ParentNode { get; }
	public override XmlDocument OwnerDocument { get; }
	internal override bool IsContainer { get; }
	public bool IsEmpty { get; set; }
	internal override XmlLinkedNode LastNode { get; set; }
	public override XmlAttributeCollection Attributes { get; }
	public virtual bool HasAttributes { get; }
	public override IXmlSchemaInfo SchemaInfo { get; }
	public override string InnerXml { set; }
	public override string InnerText { get; set; }
	public override XmlNode NextSibling { get; }
	internal override XPathNodeType XPNodeType { get; }
	internal override string XPLocalName { get; }

	// Methods

	// RVA: 0x1C38DD4 Offset: 0x1C38DD4 VA: 0x1C38DD4
	internal void .ctor(XmlName name, bool empty, XmlDocument doc) { }

	// RVA: 0x1C3C1EC Offset: 0x1C3C1EC VA: 0x1C3C1EC
	protected internal void .ctor(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	// RVA: 0x1C3C238 Offset: 0x1C3C238 VA: 0x1C3C238
	internal XmlName get_XmlName() { }

	// RVA: 0x1C3C240 Offset: 0x1C3C240 VA: 0x1C3C240
	internal void set_XmlName(XmlName value) { }

	// RVA: 0x1C3C248 Offset: 0x1C3C248 VA: 0x1C3C248 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1C3C788 Offset: 0x1C3C788 VA: 0x1C3C788 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1C3C934 Offset: 0x1C3C934 VA: 0x1C3C934 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1C3C950 Offset: 0x1C3C950 VA: 0x1C3C950 Slot: 35
	public override string get_NamespaceURI() { }

	// RVA: 0x1C3C96C Offset: 0x1C3C96C VA: 0x1C3C96C Slot: 36
	public override string get_Prefix() { }

	// RVA: 0x1C3C988 Offset: 0x1C3C988 VA: 0x1C3C988 Slot: 37
	public override void set_Prefix(string value) { }

	// RVA: 0x1C3CA30 Offset: 0x1C3CA30 VA: 0x1C3CA30 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1C3CA38 Offset: 0x1C3CA38 VA: 0x1C3CA38 Slot: 12
	public override XmlNode get_ParentNode() { }

	// RVA: 0x1C3CA40 Offset: 0x1C3CA40 VA: 0x1C3CA40 Slot: 17
	public override XmlDocument get_OwnerDocument() { }

	// RVA: 0x1C3CA5C Offset: 0x1C3CA5C VA: 0x1C3CA5C Slot: 20
	internal override bool get_IsContainer() { }

	// RVA: 0x1C3CA64 Offset: 0x1C3CA64 VA: 0x1C3CA64 Slot: 28
	internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	// RVA: 0x1C3C730 Offset: 0x1C3C730 VA: 0x1C3C730
	public bool get_IsEmpty() { }

	// RVA: 0x1C3C740 Offset: 0x1C3C740 VA: 0x1C3C740
	public void set_IsEmpty(bool value) { }

	// RVA: 0x1C3CBEC Offset: 0x1C3CBEC VA: 0x1C3CBEC Slot: 21
	internal override XmlLinkedNode get_LastNode() { }

	// RVA: 0x1C3CBFC Offset: 0x1C3CBFC VA: 0x1C3CBFC Slot: 22
	internal override void set_LastNode(XmlLinkedNode value) { }

	// RVA: 0x1C3CC04 Offset: 0x1C3CC04 VA: 0x1C3CC04 Slot: 29
	internal override bool IsValidChildType(XmlNodeType type) { }

	// RVA: 0x1C3CC28 Offset: 0x1C3CC28 VA: 0x1C3CC28 Slot: 16
	public override XmlAttributeCollection get_Attributes() { }

	// RVA: 0x1C3CD38 Offset: 0x1C3CD38 VA: 0x1C3CD38 Slot: 61
	public virtual bool get_HasAttributes() { }

	// RVA: 0x1C3CD64 Offset: 0x1C3CD64 VA: 0x1C3CD64 Slot: 62
	public virtual string GetAttribute(string name) { }

	// RVA: 0x1C3CDF8 Offset: 0x1C3CDF8 VA: 0x1C3CDF8 Slot: 63
	public virtual void SetAttribute(string name, string value) { }

	// RVA: 0x1C3CEB0 Offset: 0x1C3CEB0 VA: 0x1C3CEB0 Slot: 64
	public virtual XmlAttribute GetAttributeNode(string name) { }

	// RVA: 0x1C3CF1C Offset: 0x1C3CF1C VA: 0x1C3CF1C Slot: 65
	public virtual XmlAttribute SetAttributeNode(XmlAttribute newAttr) { }

	// RVA: 0x1C3D03C Offset: 0x1C3D03C VA: 0x1C3D03C Slot: 66
	public virtual string GetAttribute(string localName, string namespaceURI) { }

	// RVA: 0x1C3D0D8 Offset: 0x1C3D0D8 VA: 0x1C3D0D8 Slot: 67
	public virtual string SetAttribute(string localName, string namespaceURI, string value) { }

	// RVA: 0x1C3D1F0 Offset: 0x1C3D1F0 VA: 0x1C3D1F0 Slot: 68
	public virtual XmlAttribute GetAttributeNode(string localName, string namespaceURI) { }

	// RVA: 0x1C3D270 Offset: 0x1C3D270 VA: 0x1C3D270 Slot: 69
	public virtual XmlAttribute SetAttributeNode(string localName, string namespaceURI) { }

	// RVA: 0x1C3D358 Offset: 0x1C3D358 VA: 0x1C3D358 Slot: 70
	public virtual bool HasAttribute(string name) { }

	// RVA: 0x1C3D380 Offset: 0x1C3D380 VA: 0x1C3D380 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1C3D498 Offset: 0x1C3D498 VA: 0x1C3D498
	private static void WriteElementTo(XmlWriter writer, XmlElement e) { }

	// RVA: 0x1C3D67C Offset: 0x1C3D67C VA: 0x1C3D67C
	private void WriteStartElement(XmlWriter w) { }

	// RVA: 0x1C3D79C Offset: 0x1C3D79C VA: 0x1C3D79C Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1C3D808 Offset: 0x1C3D808 VA: 0x1C3D808 Slot: 71
	public virtual void RemoveAllAttributes() { }

	// RVA: 0x1C3D854 Offset: 0x1C3D854 VA: 0x1C3D854 Slot: 47
	public override void RemoveAll() { }

	// RVA: 0x1C3CBE4 Offset: 0x1C3CBE4 VA: 0x1C3CBE4
	internal void RemoveAllChildren() { }

	// RVA: 0x1C3D888 Offset: 0x1C3D888 VA: 0x1C3D888 Slot: 43
	public override IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1C3D890 Offset: 0x1C3D890 VA: 0x1C3D890 Slot: 42
	public override void set_InnerXml(string value) { }

	// RVA: 0x1C3D9A0 Offset: 0x1C3D9A0 VA: 0x1C3D9A0 Slot: 40
	public override string get_InnerText() { }

	// RVA: 0x1C3D9A8 Offset: 0x1C3D9A8 VA: 0x1C3D9A8 Slot: 41
	public override void set_InnerText(string value) { }

	// RVA: 0x1C3DA70 Offset: 0x1C3DA70 VA: 0x1C3DA70 Slot: 15
	public override XmlNode get_NextSibling() { }

	// RVA: 0x1C3DAB8 Offset: 0x1C3DAB8 VA: 0x1C3DAB8 Slot: 49
	internal override void SetParent(XmlNode node) { }

	// RVA: 0x1C3DAC0 Offset: 0x1C3DAC0 VA: 0x1C3DAC0 Slot: 57
	internal override XPathNodeType get_XPNodeType() { }

	// RVA: 0x1C3DAC8 Offset: 0x1C3DAC8 VA: 0x1C3DAC8 Slot: 58
	internal override string get_XPLocalName() { }
}

// Namespace: System.Xml
