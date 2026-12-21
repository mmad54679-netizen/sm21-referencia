// namespace: System.Xml
// kind: class
// source: dump.cs lines 187520-187577

public class XmlText : XmlCharacterData // TypeDefIndex: 1963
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

	// RVA: 0x1E86724 Offset: 0x1E86724 VA: 0x1E86724
	internal void .ctor(string strData) { }

	// RVA: 0x1E86730 Offset: 0x1E86730 VA: 0x1E86730
	protected internal void .ctor(string strData, XmlDocument doc) { }

	// RVA: 0x1E86738 Offset: 0x1E86738 VA: 0x1E86738 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1E86764 Offset: 0x1E86764 VA: 0x1E86764 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1E86790 Offset: 0x1E86790 VA: 0x1E86790 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1E86798 Offset: 0x1E86798 VA: 0x1E86798 Slot: 12
	public override XmlNode get_ParentNode() { }

	// RVA: 0x1E86828 Offset: 0x1E86828 VA: 0x1E86828 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1E86888 Offset: 0x1E86888 VA: 0x1E86888 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1E86898 Offset: 0x1E86898 VA: 0x1E86898 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1E8697C Offset: 0x1E8697C VA: 0x1E8697C Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1E869C8 Offset: 0x1E869C8 VA: 0x1E869C8 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1E869CC Offset: 0x1E869CC VA: 0x1E869CC Slot: 57
	internal override XPathNodeType get_XPNodeType() { }

	// RVA: 0x1E869D4 Offset: 0x1E869D4 VA: 0x1E869D4 Slot: 59
	internal override bool get_IsText() { }

	// RVA: 0x1E869DC Offset: 0x1E869DC VA: 0x1E869DC Slot: 60
	public override XmlNode get_PreviousText() { }
}

// Namespace: System.Xml
