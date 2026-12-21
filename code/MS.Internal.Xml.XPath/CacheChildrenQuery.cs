// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173252-173284

internal sealed class CacheChildrenQuery : ChildrenQuery // TypeDefIndex: 1705
{
	// Fields
	private XPathNavigator nextInput; // 0x60
	private ClonableStack<XPathNavigator> elementStk; // 0x68
	private ClonableStack<int> positionStk; // 0x70
	private bool needInput; // 0x78

	// Methods

	// RVA: 0x24EBD3C Offset: 0x24EBD3C VA: 0x24EBD3C
	public void .ctor(Query qyInput, string name, string prefix, XPathNodeType type) { }

	// RVA: 0x24EBEB0 Offset: 0x24EBEB0 VA: 0x24EBEB0
	private void .ctor(CacheChildrenQuery other) { }

	// RVA: 0x24EC02C Offset: 0x24EC02C VA: 0x24EC02C Slot: 12
	public override void Reset() { }

	// RVA: 0x24EC13C Offset: 0x24EC13C VA: 0x24EC13C Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24EC2C4 Offset: 0x24EC2C4 VA: 0x24EC2C4
	private bool DecideNextNode() { }

	// RVA: 0x24EC270 Offset: 0x24EC270 VA: 0x24EC270
	private XPathNavigator GetNextInput() { }

	// RVA: 0x24EC4B0 Offset: 0x24EC4B0 VA: 0x24EC4B0 Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
