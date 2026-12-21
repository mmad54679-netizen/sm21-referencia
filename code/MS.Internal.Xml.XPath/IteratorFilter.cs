// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174064-174096

internal class IteratorFilter : XPathNodeIterator // TypeDefIndex: 1729
{
	// Fields
	private XPathNodeIterator innerIterator; // 0x18
	private string name; // 0x20
	private int position; // 0x28

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }

	// Methods

	// RVA: 0x24EC9D4 Offset: 0x24EC9D4 VA: 0x24EC9D4
	internal void .ctor(XPathNodeIterator innerIterator, string name) { }

	// RVA: 0x24F0510 Offset: 0x24F0510 VA: 0x24F0510
	private void .ctor(IteratorFilter it) { }

	// RVA: 0x24F0568 Offset: 0x24F0568 VA: 0x24F0568 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24F05C8 Offset: 0x24F05C8 VA: 0x24F05C8 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24F05E8 Offset: 0x24F05E8 VA: 0x24F05E8 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24F05F0 Offset: 0x24F05F0 VA: 0x24F05F0 Slot: 7
	public override bool MoveNext() { }
}

// Namespace: MS.Internal.Xml.XPath
