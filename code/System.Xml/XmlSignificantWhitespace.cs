// namespace: System.Xml
// kind: class
// source: dump.cs lines 187465-187519

public class XmlSignificantWhitespace : XmlCharacterData // TypeDefIndex: 1962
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

	// RVA: 0x1E7DDC4 Offset: 0x1E7DDC4 VA: 0x1E7DDC4
	protected internal void .ctor(string strData, XmlDocument doc) { }

	// RVA: 0x1E7DE9C Offset: 0x1E7DE9C VA: 0x1E7DE9C Slot: 8
	public override string get_Name() { }

	// RVA: 0x1E7DEC8 Offset: 0x1E7DEC8 VA: 0x1E7DEC8 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1E7DEF4 Offset: 0x1E7DEF4 VA: 0x1E7DEF4 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1E7DEFC Offset: 0x1E7DEFC VA: 0x1E7DEFC Slot: 12
	public override XmlNode get_ParentNode() { }

	// RVA: 0x1E7DF94 Offset: 0x1E7DF94 VA: 0x1E7DF94 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1E7DFF4 Offset: 0x1E7DFF4 VA: 0x1E7DFF4 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1E7E004 Offset: 0x1E7E004 VA: 0x1E7E004 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1E7E0C8 Offset: 0x1E7E0C8 VA: 0x1E7E0C8 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1E7E114 Offset: 0x1E7E114 VA: 0x1E7E114 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1E7E118 Offset: 0x1E7E118 VA: 0x1E7E118 Slot: 57
	internal override XPathNodeType get_XPNodeType() { }

	// RVA: 0x1E7E14C Offset: 0x1E7E14C VA: 0x1E7E14C Slot: 59
	internal override bool get_IsText() { }

	// RVA: 0x1E7E154 Offset: 0x1E7E154 VA: 0x1E7E154 Slot: 60
	public override XmlNode get_PreviousText() { }
}

// Namespace: System.Xml
