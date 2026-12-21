// namespace: System.Xml
// kind: class
// source: dump.cs lines 185124-185171

public class XmlCDataSection : XmlCharacterData // TypeDefIndex: 1932
{
	// Properties
	public override string Name { get; }
	public override string LocalName { get; }
	public override XmlNodeType NodeType { get; }
	public override XmlNode ParentNode { get; }
	internal override XPathNodeType XPNodeType { get; }
	internal override bool IsText { get; }
	public override XmlNode PreviousText { get; }

	// Methods

	// RVA: 0x1ABB46C Offset: 0x1ABB46C VA: 0x1ABB46C
	protected internal void .ctor(string data, XmlDocument doc) { }

	// RVA: 0x1ABB4CC Offset: 0x1ABB4CC VA: 0x1ABB4CC Slot: 8
	public override string get_Name() { }

	// RVA: 0x1ABB4F8 Offset: 0x1ABB4F8 VA: 0x1ABB4F8 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1ABB524 Offset: 0x1ABB524 VA: 0x1ABB524 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1ABB52C Offset: 0x1ABB52C VA: 0x1ABB52C Slot: 12
	public override XmlNode get_ParentNode() { }

	// RVA: 0x1ABB5BC Offset: 0x1ABB5BC VA: 0x1ABB5BC Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1ABB61C Offset: 0x1ABB61C VA: 0x1ABB61C Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1ABB668 Offset: 0x1ABB668 VA: 0x1ABB668 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1ABB66C Offset: 0x1ABB66C VA: 0x1ABB66C Slot: 57
	internal override XPathNodeType get_XPNodeType() { }

	// RVA: 0x1ABB674 Offset: 0x1ABB674 VA: 0x1ABB674 Slot: 59
	internal override bool get_IsText() { }

	// RVA: 0x1ABB67C Offset: 0x1ABB67C VA: 0x1ABB67C Slot: 60
	public override XmlNode get_PreviousText() { }
}

// Namespace: System.Xml
