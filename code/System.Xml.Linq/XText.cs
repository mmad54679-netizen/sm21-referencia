// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337315-337351

public class XText : XNode // TypeDefIndex: 5619
{
	// Fields
	internal string text; // 0x28

	// Properties
	public override XmlNodeType NodeType { get; }
	public string Value { get; set; }

	// Methods

	// RVA: 0x2B255AC Offset: 0x2B255AC VA: 0x2B255AC
	public void .ctor(string value) { }

	// RVA: 0x2B2564C Offset: 0x2B2564C VA: 0x2B2564C
	public void .ctor(XText other) { }

	// RVA: 0x2B2C5D0 Offset: 0x2B2C5D0 VA: 0x2B2C5D0 Slot: 7
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x2B2C5D8 Offset: 0x2B2C5D8 VA: 0x2B2C5D8
	public string get_Value() { }

	// RVA: 0x2B26F74 Offset: 0x2B26F74 VA: 0x2B26F74
	public void set_Value(string value) { }

	// RVA: 0x2B2C5E0 Offset: 0x2B2C5E0 VA: 0x2B2C5E0 Slot: 8
	public override void WriteTo(XmlWriter writer) { }

	// RVA: 0x2B2C6D4 Offset: 0x2B2C6D4 VA: 0x2B2C6D4 Slot: 9
	internal override void AppendText(StringBuilder sb) { }

	// RVA: 0x2B2C6F8 Offset: 0x2B2C6F8 VA: 0x2B2C6F8 Slot: 10
	internal override XNode CloneNode() { }
}

// Namespace: System.Xml.Linq
