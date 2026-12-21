// namespace: System.Xml
// kind: class
// source: dump.cs lines 185770-185840

public class XmlDocumentFragment : XmlNode // TypeDefIndex: 1939
{
	// Fields
	private XmlLinkedNode lastChild; // 0x18

	// Properties
	public override string Name { get; }
	public override string LocalName { get; }
	public override XmlNodeType NodeType { get; }
	public override XmlNode ParentNode { get; }
	public override XmlDocument OwnerDocument { get; }
	public override string InnerXml { set; }
	internal override bool IsContainer { get; }
	internal override XmlLinkedNode LastNode { get; set; }
	internal override XPathNodeType XPNodeType { get; }

	// Methods

	// RVA: 0x1C3741C Offset: 0x1C3741C VA: 0x1C3741C
	protected internal void .ctor(XmlDocument ownerDocument) { }

	// RVA: 0x1C3A818 Offset: 0x1C3A818 VA: 0x1C3A818 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1C3A844 Offset: 0x1C3A844 VA: 0x1C3A844 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1C3A870 Offset: 0x1C3A870 VA: 0x1C3A870 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1C3A878 Offset: 0x1C3A878 VA: 0x1C3A878 Slot: 12
	public override XmlNode get_ParentNode() { }

	// RVA: 0x1C3A880 Offset: 0x1C3A880 VA: 0x1C3A880 Slot: 17
	public override XmlDocument get_OwnerDocument() { }

	// RVA: 0x1C3A900 Offset: 0x1C3A900 VA: 0x1C3A900 Slot: 42
	public override void set_InnerXml(string value) { }

	// RVA: 0x1C3AB58 Offset: 0x1C3AB58 VA: 0x1C3AB58 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1C3ABE0 Offset: 0x1C3ABE0 VA: 0x1C3ABE0 Slot: 20
	internal override bool get_IsContainer() { }

	// RVA: 0x1C3ABE8 Offset: 0x1C3ABE8 VA: 0x1C3ABE8 Slot: 21
	internal override XmlLinkedNode get_LastNode() { }

	// RVA: 0x1C3ABF0 Offset: 0x1C3ABF0 VA: 0x1C3ABF0 Slot: 22
	internal override void set_LastNode(XmlLinkedNode value) { }

	// RVA: 0x1C3ABF8 Offset: 0x1C3ABF8 VA: 0x1C3ABF8 Slot: 29
	internal override bool IsValidChildType(XmlNodeType type) { }

	// RVA: 0x1C3AC68 Offset: 0x1C3AC68 VA: 0x1C3AC68 Slot: 31
	internal override bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1C3ACDC Offset: 0x1C3ACDC VA: 0x1C3ACDC Slot: 30
	internal override bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1C3AD48 Offset: 0x1C3AD48 VA: 0x1C3AD48 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1C3AD58 Offset: 0x1C3AD58 VA: 0x1C3AD58 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1C3AFC8 Offset: 0x1C3AFC8 VA: 0x1C3AFC8 Slot: 57
	internal override XPathNodeType get_XPNodeType() { }
}

// Namespace: System.Xml
