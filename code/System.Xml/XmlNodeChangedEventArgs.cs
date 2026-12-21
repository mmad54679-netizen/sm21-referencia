// namespace: System.Xml
// kind: class
// source: dump.cs lines 186892-186914

public class XmlNodeChangedEventArgs : EventArgs // TypeDefIndex: 1954
{
	// Fields
	private XmlNodeChangedAction action; // 0x10
	private XmlNode node; // 0x18
	private XmlNode oldParent; // 0x20
	private XmlNode newParent; // 0x28
	private string oldValue; // 0x30
	private string newValue; // 0x38

	// Properties
	public XmlNodeChangedAction Action { get; }

	// Methods

	// RVA: 0x1E73A1C Offset: 0x1E73A1C VA: 0x1E73A1C
	public void .ctor(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action) { }

	// RVA: 0x1E73AC8 Offset: 0x1E73AC8 VA: 0x1E73AC8
	public XmlNodeChangedAction get_Action() { }
}

// Namespace: System.Xml
