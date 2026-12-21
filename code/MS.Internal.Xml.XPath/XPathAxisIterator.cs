// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175149-175189

internal abstract class XPathAxisIterator : XPathNodeIterator // TypeDefIndex: 1760
{
	// Fields
	internal XPathNavigator nav; // 0x18
	internal XPathNodeType type; // 0x20
	internal string name; // 0x28
	internal string uri; // 0x30
	internal int position; // 0x38
	internal bool matchSelf; // 0x3C
	internal bool first; // 0x3D

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }
	protected virtual bool Matches { get; }

	// Methods

	// RVA: 0x24FA34C Offset: 0x24FA34C VA: 0x24FA34C
	public void .ctor(XPathNavigator nav, bool matchSelf) { }

	// RVA: 0x24FA394 Offset: 0x24FA394 VA: 0x24FA394
	public void .ctor(XPathNavigator nav, XPathNodeType type, bool matchSelf) { }

	// RVA: 0x24FA3E4 Offset: 0x24FA3E4 VA: 0x24FA3E4
	public void .ctor(XPathNavigator nav, string name, string namespaceURI, bool matchSelf) { }

	// RVA: 0x24FA4C8 Offset: 0x24FA4C8 VA: 0x24FA4C8
	public void .ctor(XPathAxisIterator it) { }

	// RVA: 0x24FA54C Offset: 0x24FA54C VA: 0x24FA54C Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24FA554 Offset: 0x24FA554 VA: 0x24FA554 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24FA55C Offset: 0x24FA55C VA: 0x24FA55C Slot: 12
	protected virtual bool get_Matches() { }
}

// Namespace: MS.Internal.Xml.XPath
