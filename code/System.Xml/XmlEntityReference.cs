// namespace: System.Xml
// kind: class
// source: dump.cs lines 186170-186247

public class XmlEntityReference : XmlLinkedNode // TypeDefIndex: 1943
{
	// Fields
	private string name; // 0x20
	private XmlLinkedNode lastChild; // 0x28

	// Properties
	public override string Name { get; }
	public override string LocalName { get; }
	public override string Value { get; set; }
	public override XmlNodeType NodeType { get; }
	public override bool IsReadOnly { get; }
	internal override bool IsContainer { get; }
	internal override XmlLinkedNode LastNode { get; set; }
	public override string BaseURI { get; }
	internal string ChildBaseURI { get; }

	// Methods

	// RVA: 0x1C37A64 Offset: 0x1C37A64 VA: 0x1C37A64
	protected internal void .ctor(string name, XmlDocument doc) { }

	// RVA: 0x1C42038 Offset: 0x1C42038 VA: 0x1C42038 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1C42040 Offset: 0x1C42040 VA: 0x1C42040 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1C42048 Offset: 0x1C42048 VA: 0x1C42048 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1C42050 Offset: 0x1C42050 VA: 0x1C42050 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1C420D0 Offset: 0x1C420D0 VA: 0x1C420D0 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1C420D8 Offset: 0x1C420D8 VA: 0x1C420D8 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1C4211C Offset: 0x1C4211C VA: 0x1C4211C Slot: 39
	public override bool get_IsReadOnly() { }

	// RVA: 0x1C42124 Offset: 0x1C42124 VA: 0x1C42124 Slot: 20
	internal override bool get_IsContainer() { }

	// RVA: 0x1C4212C Offset: 0x1C4212C VA: 0x1C4212C Slot: 49
	internal override void SetParent(XmlNode node) { }

	// RVA: 0x1C42728 Offset: 0x1C42728 VA: 0x1C42728 Slot: 50
	internal override void SetParentForLoad(XmlNode node) { }

	// RVA: 0x1C42738 Offset: 0x1C42738 VA: 0x1C42738 Slot: 21
	internal override XmlLinkedNode get_LastNode() { }

	// RVA: 0x1C42740 Offset: 0x1C42740 VA: 0x1C42740 Slot: 22
	internal override void set_LastNode(XmlLinkedNode value) { }

	// RVA: 0x1C42748 Offset: 0x1C42748 VA: 0x1C42748 Slot: 29
	internal override bool IsValidChildType(XmlNodeType type) { }

	// RVA: 0x1C4276C Offset: 0x1C4276C VA: 0x1C4276C Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1C42798 Offset: 0x1C42798 VA: 0x1C42798 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1C42A08 Offset: 0x1C42A08 VA: 0x1C42A08 Slot: 44
	public override string get_BaseURI() { }

	// RVA: 0x1C42A3C Offset: 0x1C42A3C VA: 0x1C42A3C
	private string ConstructBaseURI(string baseURI, string systemId) { }

	// RVA: 0x1C42B24 Offset: 0x1C42B24 VA: 0x1C42B24
	internal string get_ChildBaseURI() { }
}

// Namespace: System.Xml
