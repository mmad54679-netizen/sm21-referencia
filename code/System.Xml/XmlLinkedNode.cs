// namespace: System.Xml
// kind: class
// source: dump.cs lines 186282-186303

public abstract class XmlLinkedNode : XmlNode // TypeDefIndex: 1946
{
	// Fields
	internal XmlLinkedNode next; // 0x18

	// Properties
	public override XmlNode PreviousSibling { get; }
	public override XmlNode NextSibling { get; }

	// Methods

	// RVA: 0x1C34BE8 Offset: 0x1C34BE8 VA: 0x1C34BE8
	internal void .ctor(XmlDocument doc) { }

	// RVA: 0x1C45154 Offset: 0x1C45154 VA: 0x1C45154 Slot: 14
	public override XmlNode get_PreviousSibling() { }

	// RVA: 0x1C451C0 Offset: 0x1C451C0 VA: 0x1C451C0 Slot: 15
	public override XmlNode get_NextSibling() { }
}

// Namespace: System.Xml
