// namespace: MS.Internal.Xml.Cache
// kind: class
// source: dump.cs lines 175637-175662

internal abstract class XPathDocumentBaseIterator : XPathNodeIterator // TypeDefIndex: 1771
{
	// Fields
	protected XPathDocumentNavigator ctxt; // 0x18
	protected int pos; // 0x20

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }

	// Methods

	// RVA: 0x24E6E68 Offset: 0x24E6E68 VA: 0x24E6E68
	protected void .ctor(XPathDocumentNavigator ctxt) { }

	// RVA: 0x24E6F20 Offset: 0x24E6F20 VA: 0x24E6F20
	protected void .ctor(XPathDocumentBaseIterator iter) { }

	// RVA: 0x24E6FAC Offset: 0x24E6FAC VA: 0x24E6FAC Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24E6FB4 Offset: 0x24E6FB4 VA: 0x24E6FB4 Slot: 9
	public override int get_CurrentPosition() { }
}

// Namespace: MS.Internal.Xml.Cache
