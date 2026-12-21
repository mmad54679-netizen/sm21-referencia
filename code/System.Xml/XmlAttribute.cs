// namespace: System.Xml
// kind: class
// source: dump.cs lines 184880-185041

public class XmlAttribute : XmlNode // TypeDefIndex: 1930
{
	// Fields
	private XmlName name; // 0x18
	private XmlLinkedNode lastChild; // 0x20

	// Properties
	internal int LocalNameHash { get; }
	internal XmlName XmlName { get; set; }
	public override XmlNode ParentNode { get; }
	public override string Name { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Prefix { get; set; }
	public override XmlNodeType NodeType { get; }
	public override XmlDocument OwnerDocument { get; }
	public override string Value { get; set; }
	public override IXmlSchemaInfo SchemaInfo { get; }
	public override string InnerText { set; }
	internal override bool IsContainer { get; }
	internal override XmlLinkedNode LastNode { get; set; }
	public virtual bool Specified { get; }
	public virtual XmlElement OwnerElement { get; }
	public override string InnerXml { set; }
	public override string BaseURI { get; }
	internal override XmlSpace XmlSpace { get; }
	internal override string XmlLang { get; }
	internal override XPathNodeType XPNodeType { get; }
	internal override string XPLocalName { get; }
	internal bool IsNamespace { get; }

	// Methods

	// RVA: 0x1AB84AC Offset: 0x1AB84AC VA: 0x1AB84AC
	internal void .ctor(XmlName name, XmlDocument doc) { }

	// RVA: 0x1AB85CC Offset: 0x1AB85CC VA: 0x1AB85CC
	internal int get_LocalNameHash() { }

	// RVA: 0x1AB85E8 Offset: 0x1AB85E8 VA: 0x1AB85E8
	protected internal void .ctor(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	// RVA: 0x1AB862C Offset: 0x1AB862C VA: 0x1AB862C
	internal XmlName get_XmlName() { }

	// RVA: 0x1AB8634 Offset: 0x1AB8634 VA: 0x1AB8634
	internal void set_XmlName(XmlName value) { }

	// RVA: 0x1AB863C Offset: 0x1AB863C VA: 0x1AB863C Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1AB8708 Offset: 0x1AB8708 VA: 0x1AB8708 Slot: 12
	public override XmlNode get_ParentNode() { }

	// RVA: 0x1AB8710 Offset: 0x1AB8710 VA: 0x1AB8710 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1AB872C Offset: 0x1AB872C VA: 0x1AB872C Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1AB8748 Offset: 0x1AB8748 VA: 0x1AB8748 Slot: 35
	public override string get_NamespaceURI() { }

	// RVA: 0x1AB8764 Offset: 0x1AB8764 VA: 0x1AB8764 Slot: 36
	public override string get_Prefix() { }

	// RVA: 0x1AB8780 Offset: 0x1AB8780 VA: 0x1AB8780 Slot: 37
	public override void set_Prefix(string value) { }

	// RVA: 0x1AB8824 Offset: 0x1AB8824 VA: 0x1AB8824 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1AB882C Offset: 0x1AB882C VA: 0x1AB882C Slot: 17
	public override XmlDocument get_OwnerDocument() { }

	// RVA: 0x1AB8848 Offset: 0x1AB8848 VA: 0x1AB8848 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1AB8858 Offset: 0x1AB8858 VA: 0x1AB8858 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1AB8868 Offset: 0x1AB8868 VA: 0x1AB8868 Slot: 43
	public override IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1AB8870 Offset: 0x1AB8870 VA: 0x1AB8870 Slot: 41
	public override void set_InnerText(string value) { }

	// RVA: 0x1AB88E4 Offset: 0x1AB88E4 VA: 0x1AB88E4
	internal bool PrepareOwnerElementInElementIdAttrMap() { }

	// RVA: 0x1AB89A4 Offset: 0x1AB89A4 VA: 0x1AB89A4
	internal void ResetOwnerElementInElementIdAttrMap(string oldInnerText) { }

	// RVA: 0x1AB8BF8 Offset: 0x1AB8BF8 VA: 0x1AB8BF8 Slot: 20
	internal override bool get_IsContainer() { }

	// RVA: 0x1AB8C00 Offset: 0x1AB8C00 VA: 0x1AB8C00 Slot: 28
	internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	// RVA: 0x1AB8D7C Offset: 0x1AB8D7C VA: 0x1AB8D7C Slot: 21
	internal override XmlLinkedNode get_LastNode() { }

	// RVA: 0x1AB8D84 Offset: 0x1AB8D84 VA: 0x1AB8D84 Slot: 22
	internal override void set_LastNode(XmlLinkedNode value) { }

	// RVA: 0x1AB8D8C Offset: 0x1AB8D8C VA: 0x1AB8D8C Slot: 29
	internal override bool IsValidChildType(XmlNodeType type) { }

	// RVA: 0x1AB8DA4 Offset: 0x1AB8DA4 VA: 0x1AB8DA4 Slot: 61
	public virtual bool get_Specified() { }

	// RVA: 0x1AB8DAC Offset: 0x1AB8DAC VA: 0x1AB8DAC Slot: 23
	public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1AB8E40 Offset: 0x1AB8E40 VA: 0x1AB8E40 Slot: 24
	public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1AB8ED4 Offset: 0x1AB8ED4 VA: 0x1AB8ED4 Slot: 25
	public override XmlNode RemoveChild(XmlNode oldChild) { }

	// RVA: 0x1AB8F5C Offset: 0x1AB8F5C VA: 0x1AB8F5C Slot: 26
	public override XmlNode PrependChild(XmlNode newChild) { }

	// RVA: 0x1AB8FE4 Offset: 0x1AB8FE4 VA: 0x1AB8FE4 Slot: 27
	public override XmlNode AppendChild(XmlNode newChild) { }

	// RVA: 0x1AB906C Offset: 0x1AB906C VA: 0x1AB906C Slot: 62
	public virtual XmlElement get_OwnerElement() { }

	// RVA: 0x1AB90F0 Offset: 0x1AB90F0 VA: 0x1AB90F0 Slot: 42
	public override void set_InnerXml(string value) { }

	// RVA: 0x1AB9184 Offset: 0x1AB9184 VA: 0x1AB9184 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1AB923C Offset: 0x1AB923C VA: 0x1AB923C Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1AB92A8 Offset: 0x1AB92A8 VA: 0x1AB92A8 Slot: 44
	public override string get_BaseURI() { }

	// RVA: 0x1AB9348 Offset: 0x1AB9348 VA: 0x1AB9348 Slot: 49
	internal override void SetParent(XmlNode node) { }

	// RVA: 0x1AB9350 Offset: 0x1AB9350 VA: 0x1AB9350 Slot: 55
	internal override XmlSpace get_XmlSpace() { }

	// RVA: 0x1AB93B4 Offset: 0x1AB93B4 VA: 0x1AB93B4 Slot: 56
	internal override string get_XmlLang() { }

	// RVA: 0x1AB9454 Offset: 0x1AB9454 VA: 0x1AB9454 Slot: 57
	internal override XPathNodeType get_XPNodeType() { }

	// RVA: 0x1AB94A4 Offset: 0x1AB94A4 VA: 0x1AB94A4 Slot: 58
	internal override string get_XPLocalName() { }

	// RVA: 0x1AB9474 Offset: 0x1AB9474 VA: 0x1AB9474
	internal bool get_IsNamespace() { }
}

// Namespace: System.Xml
[DefaultMemberAttribute] // RVA: 0xD9D934 Offset: 0xD9D934 VA: 0xD9D934
