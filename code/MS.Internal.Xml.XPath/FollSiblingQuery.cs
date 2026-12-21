// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173819-173850

internal sealed class FollSiblingQuery : BaseAxisQuery // TypeDefIndex: 1721
{
	// Fields
	private ClonableStack<XPathNavigator> elementStk; // 0x58
	private List<XPathNavigator> parentStk; // 0x60
	private XPathNavigator nextInput; // 0x68

	// Methods

	// RVA: 0x24EE4A4 Offset: 0x24EE4A4 VA: 0x24EE4A4
	public void .ctor(Query qyInput, string name, string prefix, XPathNodeType type) { }

	// RVA: 0x24EE56C Offset: 0x24EE56C VA: 0x24EE56C
	private void .ctor(FollSiblingQuery other) { }

	// RVA: 0x24EE634 Offset: 0x24EE634 VA: 0x24EE634 Slot: 12
	public override void Reset() { }

	// RVA: 0x24EE6BC Offset: 0x24EE6BC VA: 0x24EE6BC
	private bool Visited(XPathNavigator nav) { }

	// RVA: 0x24EE7BC Offset: 0x24EE7BC VA: 0x24EE7BC
	private XPathNavigator FetchInput() { }

	// RVA: 0x24EE828 Offset: 0x24EE828 VA: 0x24EE828 Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24EE9C4 Offset: 0x24EE9C4 VA: 0x24EE9C4 Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
