// namespace: System.Xml
// kind: class
// source: dump.cs lines 186534-186583

public class XmlNamedNodeMap : IEnumerable // TypeDefIndex: 1950
{
	// Fields
	internal XmlNode parent; // 0x10
	internal XmlNamedNodeMap.SmallXmlNodeList nodes; // 0x18

	// Properties
	public virtual int Count { get; }

	// Methods

	// RVA: 0x1C38F78 Offset: 0x1C38F78 VA: 0x1C38F78
	internal void .ctor(XmlNode parent) { }

	// RVA: 0x1C49390 Offset: 0x1C49390 VA: 0x1C49390 Slot: 5
	public virtual XmlNode GetNamedItem(string name) { }

	// RVA: 0x1C49610 Offset: 0x1C49610 VA: 0x1C49610 Slot: 6
	public virtual XmlNode SetNamedItem(XmlNode node) { }

	// RVA: 0x1C4985C Offset: 0x1C4985C VA: 0x1C4985C Slot: 7
	public virtual int get_Count() { }

	// RVA: 0x1C49910 Offset: 0x1C49910 VA: 0x1C49910 Slot: 8
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x1C49438 Offset: 0x1C49438 VA: 0x1C49438
	internal int FindNodeOffset(string name) { }

	// RVA: 0x1C496D0 Offset: 0x1C496D0 VA: 0x1C496D0
	internal int FindNodeOffset(string localName, string namespaceURI) { }

	// RVA: 0x1C49A08 Offset: 0x1C49A08 VA: 0x1C49A08 Slot: 9
	internal virtual XmlNode AddNode(XmlNode node) { }

	// RVA: 0x1C49CC0 Offset: 0x1C49CC0 VA: 0x1C49CC0 Slot: 10
	internal virtual XmlNode AddNodeForLoad(XmlNode node, XmlDocument doc) { }

	// RVA: 0x1C49D68 Offset: 0x1C49D68 VA: 0x1C49D68 Slot: 11
	internal virtual XmlNode RemoveNodeAt(int i) { }

	// RVA: 0x1C49804 Offset: 0x1C49804 VA: 0x1C49804
	internal XmlNode ReplaceNodeAt(int i, XmlNode node) { }

	// RVA: 0x1C49FC8 Offset: 0x1C49FC8 VA: 0x1C49FC8 Slot: 12
	internal virtual XmlNode InsertNodeAt(int i, XmlNode node) { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xD9D96C Offset: 0xD9D96C VA: 0xD9D96C
