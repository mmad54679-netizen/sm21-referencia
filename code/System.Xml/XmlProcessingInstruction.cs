// namespace: System.Xml
// kind: class
// source: dump.cs lines 187403-187464

public class XmlProcessingInstruction : XmlLinkedNode // TypeDefIndex: 1961
{
	// Fields
	private string target; // 0x20
	private string data; // 0x28

	// Properties
	public override string Name { get; }
	public override string LocalName { get; }
	public override string Value { get; set; }
	public string Data { set; }
	public override string InnerText { get; set; }
	public override XmlNodeType NodeType { get; }
	internal override string XPLocalName { get; }
	internal override XPathNodeType XPNodeType { get; }

	// Methods

	// RVA: 0x1E78A50 Offset: 0x1E78A50 VA: 0x1E78A50
	protected internal void .ctor(string target, string data, XmlDocument doc) { }

	// RVA: 0x1E78A8C Offset: 0x1E78A8C VA: 0x1E78A8C Slot: 8
	public override string get_Name() { }

	// RVA: 0x1E78AE8 Offset: 0x1E78AE8 VA: 0x1E78AE8 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1E78AF4 Offset: 0x1E78AF4 VA: 0x1E78AF4 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1E78AFC Offset: 0x1E78AFC VA: 0x1E78AFC Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1E78B00 Offset: 0x1E78B00 VA: 0x1E78B00
	public void set_Data(string value) { }

	// RVA: 0x1E78BB0 Offset: 0x1E78BB0 VA: 0x1E78BB0 Slot: 40
	public override string get_InnerText() { }

	// RVA: 0x1E78BB8 Offset: 0x1E78BB8 VA: 0x1E78BB8 Slot: 41
	public override void set_InnerText(string value) { }

	// RVA: 0x1E78BBC Offset: 0x1E78BBC VA: 0x1E78BBC Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1E78BC4 Offset: 0x1E78BC4 VA: 0x1E78BC4 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1E78C08 Offset: 0x1E78C08 VA: 0x1E78C08 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1E78C34 Offset: 0x1E78C34 VA: 0x1E78C34 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1E78C38 Offset: 0x1E78C38 VA: 0x1E78C38 Slot: 58
	internal override string get_XPLocalName() { }

	// RVA: 0x1E78C44 Offset: 0x1E78C44 VA: 0x1E78C44 Slot: 57
	internal override XPathNodeType get_XPNodeType() { }
}

// Namespace: System.Xml
