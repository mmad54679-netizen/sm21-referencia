// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175537-175576

internal class XPathSelectionIterator : ResetableIterator // TypeDefIndex: 1768
{
	// Fields
	private XPathNavigator nav; // 0x18
	private Query query; // 0x20
	private int position; // 0x28

	// Properties
	public override int Count { get; }
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }

	// Methods

	// RVA: 0x1EF1B4C Offset: 0x1EF1B4C VA: 0x1EF1B4C
	internal void .ctor(XPathNavigator nav, Query query) { }

	// RVA: 0x1EF1BA0 Offset: 0x1EF1BA0 VA: 0x1EF1BA0
	protected void .ctor(XPathSelectionIterator it) { }

	// RVA: 0x1EF1C78 Offset: 0x1EF1C78 VA: 0x1EF1C78 Slot: 12
	public override void Reset() { }

	// RVA: 0x1EF1C98 Offset: 0x1EF1C98 VA: 0x1EF1C98 Slot: 7
	public override bool MoveNext() { }

	// RVA: 0x1EF1D20 Offset: 0x1EF1D20 VA: 0x1EF1D20 Slot: 10
	public override int get_Count() { }

	// RVA: 0x1EF1D40 Offset: 0x1EF1D40 VA: 0x1EF1D40 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x1EF1D48 Offset: 0x1EF1D48 VA: 0x1EF1D48 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x1EF1D50 Offset: 0x1EF1D50 VA: 0x1EF1D50 Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
