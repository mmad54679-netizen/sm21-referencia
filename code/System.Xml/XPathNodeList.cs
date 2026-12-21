// namespace: System.Xml
// kind: class
// source: dump.cs lines 184818-184853

internal class XPathNodeList : XmlNodeList // TypeDefIndex: 1928
{
	// Fields
	private List<XmlNode> list; // 0x10
	private XPathNodeIterator nodeIterator; // 0x18
	private bool done; // 0x20
	private static readonly object[] nullparams; // 0x0

	// Properties
	public override int Count { get; }

	// Methods

	// RVA: 0x1AB5BB8 Offset: 0x1AB5BB8 VA: 0x1AB5BB8
	public void .ctor(XPathNodeIterator nodeIterator) { }

	// RVA: 0x1AB5C40 Offset: 0x1AB5C40 VA: 0x1AB5C40 Slot: 7
	public override int get_Count() { }

	// RVA: 0x1AB5D78 Offset: 0x1AB5D78 VA: 0x1AB5D78
	private XmlNode GetNode(XPathNavigator n) { }

	// RVA: 0x1AB5CA4 Offset: 0x1AB5CA4 VA: 0x1AB5CA4
	internal int ReadUntil(int index) { }

	// RVA: 0x1AB5E70 Offset: 0x1AB5E70 VA: 0x1AB5E70 Slot: 6
	public override XmlNode Item(int index) { }

	// RVA: 0x1AB5F18 Offset: 0x1AB5F18 VA: 0x1AB5F18 Slot: 8
	public override IEnumerator GetEnumerator() { }

	// RVA: 0x1AB5F7C Offset: 0x1AB5F7C VA: 0x1AB5F7C
	private static void .cctor() { }
}

// Namespace: System.Xml
