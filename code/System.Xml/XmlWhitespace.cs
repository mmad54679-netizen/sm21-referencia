// namespace: System.Xml
// kind: class
// source: dump.cs lines 187621-187675

public class XmlWhitespace : XmlCharacterData // TypeDefIndex: 1965
{
	// Properties
	public override string Name { get; }
	public override string LocalName { get; }
	public override XmlNodeType NodeType { get; }
	public override XmlNode ParentNode { get; }
	public override string Value { get; set; }
	internal override XPathNodeType XPNodeType { get; }
	internal override bool IsText { get; }
	public override XmlNode PreviousText { get; }

	// Methods

	// RVA: 0x18D2B78 Offset: 0x18D2B78 VA: 0x18D2B78
	protected internal void .ctor(string strData, XmlDocument doc) { }

	// RVA: 0x18D2C50 Offset: 0x18D2C50 VA: 0x18D2C50 Slot: 8
	public override string get_Name() { }

	// RVA: 0x18D2C7C Offset: 0x18D2C7C VA: 0x18D2C7C Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x18D2CA8 Offset: 0x18D2CA8 VA: 0x18D2CA8 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x18D2CB0 Offset: 0x18D2CB0 VA: 0x18D2CB0 Slot: 12
	public override XmlNode get_ParentNode() { }

	// RVA: 0x18D2D4C Offset: 0x18D2D4C VA: 0x18D2D4C Slot: 9
	public override string get_Value() { }

	// RVA: 0x18D2D5C Offset: 0x18D2D5C VA: 0x18D2D5C Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x18D2E20 Offset: 0x18D2E20 VA: 0x18D2E20 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x18D2E80 Offset: 0x18D2E80 VA: 0x18D2E80 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x18D2ECC Offset: 0x18D2ECC VA: 0x18D2ECC Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x18D2ED0 Offset: 0x18D2ED0 VA: 0x18D2ED0 Slot: 57
	internal override XPathNodeType get_XPNodeType() { }

	// RVA: 0x18D2F04 Offset: 0x18D2F04 VA: 0x18D2F04 Slot: 59
	internal override bool get_IsText() { }

	// RVA: 0x18D2F0C Offset: 0x18D2F0C VA: 0x18D2F0C Slot: 60
	public override XmlNode get_PreviousText() { }
}

// Namespace: System.Xml
