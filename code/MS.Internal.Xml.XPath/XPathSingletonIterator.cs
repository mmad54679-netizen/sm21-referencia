// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175595-175636

internal class XPathSingletonIterator : ResetableIterator // TypeDefIndex: 1770
{
	// Fields
	private XPathNavigator nav; // 0x18
	private int position; // 0x20

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }
	public override int Count { get; }

	// Methods

	// RVA: 0x1EF1E8C Offset: 0x1EF1E8C VA: 0x1EF1E8C
	public void .ctor(XPathNavigator nav) { }

	// RVA: 0x1EF1EB8 Offset: 0x1EF1EB8 VA: 0x1EF1EB8
	public void .ctor(XPathNavigator nav, bool moved) { }

	// RVA: 0x1EF1EFC Offset: 0x1EF1EFC VA: 0x1EF1EFC
	public void .ctor(XPathSingletonIterator it) { }

	// RVA: 0x1EF1F50 Offset: 0x1EF1F50 VA: 0x1EF1F50 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x1EF1FB0 Offset: 0x1EF1FB0 VA: 0x1EF1FB0 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x1EF1FB8 Offset: 0x1EF1FB8 VA: 0x1EF1FB8 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x1EF1FC0 Offset: 0x1EF1FC0 VA: 0x1EF1FC0 Slot: 10
	public override int get_Count() { }

	// RVA: 0x1EF1FC8 Offset: 0x1EF1FC8 VA: 0x1EF1FC8 Slot: 7
	public override bool MoveNext() { }

	// RVA: 0x1EF1FE8 Offset: 0x1EF1FE8 VA: 0x1EF1FE8 Slot: 12
	public override void Reset() { }
}

// Namespace: MS.Internal.Xml.Cache
