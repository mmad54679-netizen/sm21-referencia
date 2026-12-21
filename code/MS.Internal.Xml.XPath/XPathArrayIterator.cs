// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175107-175148

internal class XPathArrayIterator : ResetableIterator // TypeDefIndex: 1759
{
	// Fields
	protected IList list; // 0x18
	protected int index; // 0x20

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }
	public override int Count { get; }

	// Methods

	// RVA: 0x24F9EA8 Offset: 0x24F9EA8 VA: 0x24F9EA8
	public void .ctor(XPathArrayIterator it) { }

	// RVA: 0x24EDE34 Offset: 0x24EDE34 VA: 0x24EDE34
	public void .ctor(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F9EF0 Offset: 0x24F9EF0 VA: 0x24F9EF0 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24F9F50 Offset: 0x24F9F50 VA: 0x24F9F50 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24FA0F4 Offset: 0x24FA0F4 VA: 0x24FA0F4 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24FA0FC Offset: 0x24FA0FC VA: 0x24FA0FC Slot: 10
	public override int get_Count() { }

	// RVA: 0x24FA1B0 Offset: 0x24FA1B0 VA: 0x24FA1B0 Slot: 7
	public override bool MoveNext() { }

	// RVA: 0x24FA294 Offset: 0x24FA294 VA: 0x24FA294 Slot: 12
	public override void Reset() { }

	// RVA: 0x24FA29C Offset: 0x24FA29C VA: 0x24FA29C Slot: 11
	public override IEnumerator GetEnumerator() { }
}

// Namespace: MS.Internal.Xml.XPath
