// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175235-175272

internal sealed class XPathEmptyIterator : ResetableIterator // TypeDefIndex: 1763
{
	// Fields
	public static XPathEmptyIterator Instance; // 0x0

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }
	public override int Count { get; }

	// Methods

	// RVA: 0x24FA9B4 Offset: 0x24FA9B4 VA: 0x24FA9B4
	private void .ctor() { }

	// RVA: 0x24FA9E0 Offset: 0x24FA9E0 VA: 0x24FA9E0 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24FA9E4 Offset: 0x24FA9E4 VA: 0x24FA9E4 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24FA9EC Offset: 0x24FA9EC VA: 0x24FA9EC Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24FA9F4 Offset: 0x24FA9F4 VA: 0x24FA9F4 Slot: 10
	public override int get_Count() { }

	// RVA: 0x24FA9FC Offset: 0x24FA9FC VA: 0x24FA9FC Slot: 7
	public override bool MoveNext() { }

	// RVA: 0x24FAA04 Offset: 0x24FAA04 VA: 0x24FAA04 Slot: 12
	public override void Reset() { }

	// RVA: 0x24FAA08 Offset: 0x24FAA08 VA: 0x24FAA08
	private static void .cctor() { }
}

// Namespace: MS.Internal.Xml.XPath
