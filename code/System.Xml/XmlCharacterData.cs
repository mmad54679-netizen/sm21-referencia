// namespace: System.Xml
// kind: class
// source: dump.cs lines 185172-185212

public abstract class XmlCharacterData : XmlLinkedNode // TypeDefIndex: 1933
{
	// Fields
	private string data; // 0x20

	// Properties
	public override string Value { get; set; }
	public override string InnerText { get; set; }
	public virtual string Data { get; set; }

	// Methods

	// RVA: 0x1ABB49C Offset: 0x1ABB49C VA: 0x1ABB49C
	protected internal void .ctor(string data, XmlDocument doc) { }

	// RVA: 0x1ABC080 Offset: 0x1ABC080 VA: 0x1ABC080 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1ABC090 Offset: 0x1ABC090 VA: 0x1ABC090 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1ABC0A0 Offset: 0x1ABC0A0 VA: 0x1ABC0A0 Slot: 40
	public override string get_InnerText() { }

	// RVA: 0x1ABC0AC Offset: 0x1ABC0AC VA: 0x1ABC0AC Slot: 41
	public override void set_InnerText(string value) { }

	// RVA: 0x1ABC0B8 Offset: 0x1ABC0B8 VA: 0x1ABC0B8 Slot: 61
	public virtual string get_Data() { }

	// RVA: 0x1ABC114 Offset: 0x1ABC114 VA: 0x1ABC114 Slot: 62
	public virtual void set_Data(string value) { }

	// RVA: 0x1ABC1C4 Offset: 0x1ABC1C4 VA: 0x1ABC1C4
	internal bool CheckOnData(string data) { }

	// RVA: 0x1ABC1FC Offset: 0x1ABC1FC VA: 0x1ABC1FC
	internal bool DecideXPNodeTypeForTextNodes(XmlNode node, ref XPathNodeType xnt) { }
}

// Namespace: System.Xml
