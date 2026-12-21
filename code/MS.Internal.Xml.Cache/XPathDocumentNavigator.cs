// namespace: MS.Internal.Xml.Cache
// kind: class
// source: dump.cs lines 175753-175913

internal sealed class XPathDocumentNavigator : XPathNavigator, IXmlLineInfo // TypeDefIndex: 1776
{
	// Fields
	private XPathNode[] pageCurrent; // 0x10
	private XPathNode[] pageParent; // 0x18
	private int idxCurrent; // 0x20
	private int idxParent; // 0x24
	private string atomizedLocalName; // 0x28

	// Properties
	public override string Value { get; }
	public override XPathNodeType NodeType { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Name { get; }
	public override string Prefix { get; }
	public override string BaseURI { get; }
	public override XmlNameTable NameTable { get; }
	public override object UnderlyingObject { get; }
	public int LineNumber { get; }
	public int LinePosition { get; }

	// Methods

	// RVA: 0x24E78B4 Offset: 0x24E78B4 VA: 0x24E78B4
	public void .ctor(XPathNode[] pageCurrent, int idxCurrent, XPathNode[] pageParent, int idxParent) { }

	// RVA: 0x24E6EE0 Offset: 0x24E6EE0 VA: 0x24E6EE0
	public void .ctor(XPathDocumentNavigator nav) { }

	// RVA: 0x24E7948 Offset: 0x24E7948 VA: 0x24E7948 Slot: 5
	public override string get_Value() { }

	// RVA: 0x24E7D5C Offset: 0x24E7D5C VA: 0x24E7D5C Slot: 25
	public override XPathNavigator Clone() { }

	// RVA: 0x24E7DE0 Offset: 0x24E7DE0 VA: 0x24E7DE0 Slot: 26
	public override XPathNodeType get_NodeType() { }

	// RVA: 0x24E7E30 Offset: 0x24E7E30 VA: 0x24E7E30 Slot: 27
	public override string get_LocalName() { }

	// RVA: 0x24E7E94 Offset: 0x24E7E94 VA: 0x24E7E94 Slot: 29
	public override string get_NamespaceURI() { }

	// RVA: 0x24E7EF8 Offset: 0x24E7EF8 VA: 0x24E7EF8 Slot: 28
	public override string get_Name() { }

	// RVA: 0x24E7FB8 Offset: 0x24E7FB8 VA: 0x24E7FB8 Slot: 30
	public override string get_Prefix() { }

	// RVA: 0x24E801C Offset: 0x24E801C VA: 0x24E801C Slot: 31
	public override string get_BaseURI() { }

	// RVA: 0x24E8140 Offset: 0x24E8140 VA: 0x24E8140 Slot: 21
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x24E81AC Offset: 0x24E81AC VA: 0x24E81AC Slot: 35
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x24E824C Offset: 0x24E824C VA: 0x24E824C Slot: 36
	public override bool MoveToNextAttribute() { }

	// RVA: 0x24E82E4 Offset: 0x24E82E4 VA: 0x24E82E4 Slot: 34
	public override bool MoveToAttribute(string localName, string namespaceURI) { }

	// RVA: 0x24E84F4 Offset: 0x24E84F4 VA: 0x24E84F4 Slot: 38
	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope) { }

	// RVA: 0x24E87DC Offset: 0x24E87DC VA: 0x24E87DC Slot: 39
	public override bool MoveToNextNamespace(XPathNamespaceScope scope) { }

	// RVA: 0x24E88F0 Offset: 0x24E88F0 VA: 0x24E88F0 Slot: 40
	public override bool MoveToNext() { }

	// RVA: 0x24E897C Offset: 0x24E897C VA: 0x24E897C Slot: 41
	public override bool MoveToFirstChild() { }

	// RVA: 0x24E8B20 Offset: 0x24E8B20 VA: 0x24E8B20 Slot: 42
	public override bool MoveToParent() { }

	// RVA: 0x24E8BB0 Offset: 0x24E8BB0 VA: 0x24E8BB0 Slot: 44
	public override bool MoveTo(XPathNavigator other) { }

	// RVA: 0x24E8C50 Offset: 0x24E8C50 VA: 0x24E8C50 Slot: 45
	public override bool MoveToId(string id) { }

	// RVA: 0x24E8CCC Offset: 0x24E8CCC VA: 0x24E8CCC Slot: 52
	public override bool IsSamePosition(XPathNavigator other) { }

	// RVA: 0x24E8D88 Offset: 0x24E8D88 VA: 0x24E8D88 Slot: 43
	public override void MoveToRoot() { }

	// RVA: 0x24E8E18 Offset: 0x24E8E18 VA: 0x24E8E18 Slot: 46
	public override bool MoveToChild(string localName, string namespaceURI) { }

	// RVA: 0x24E8FC8 Offset: 0x24E8FC8 VA: 0x24E8FC8 Slot: 50
	public override bool MoveToNext(string localName, string namespaceURI) { }

	// RVA: 0x24E9124 Offset: 0x24E9124 VA: 0x24E9124 Slot: 47
	public override bool MoveToChild(XPathNodeType type) { }

	// RVA: 0x24E9350 Offset: 0x24E9350 VA: 0x24E9350 Slot: 51
	public override bool MoveToNext(XPathNodeType type) { }

	// RVA: 0x24E9498 Offset: 0x24E9498 VA: 0x24E9498 Slot: 48
	public override bool MoveToFollowing(string localName, string namespaceURI, XPathNavigator end) { }

	// RVA: 0x24E9918 Offset: 0x24E9918 VA: 0x24E9918 Slot: 49
	public override bool MoveToFollowing(XPathNodeType type, XPathNavigator end) { }

	// RVA: 0x24E9D24 Offset: 0x24E9D24 VA: 0x24E9D24 Slot: 60
	public override XPathNodeIterator SelectChildren(XPathNodeType type) { }

	// RVA: 0x24E9D94 Offset: 0x24E9D94 VA: 0x24E9D94 Slot: 61
	public override XPathNodeIterator SelectChildren(string name, string namespaceURI) { }

	// RVA: 0x24E9E38 Offset: 0x24E9E38 VA: 0x24E9E38 Slot: 62
	public override XPathNodeIterator SelectDescendants(XPathNodeType type, bool matchSelf) { }

	// RVA: 0x24E9EB0 Offset: 0x24E9EB0 VA: 0x24E9EB0 Slot: 63
	public override XPathNodeIterator SelectDescendants(string name, string namespaceURI, bool matchSelf) { }

	// RVA: 0x24E9F6C Offset: 0x24E9F6C VA: 0x24E9F6C Slot: 54
	public override XmlNodeOrder ComparePosition(XPathNavigator other) { }

	// RVA: 0x24EA138 Offset: 0x24EA138 VA: 0x24EA138 Slot: 53
	public override bool IsDescendant(XPathNavigator other) { }

	// RVA: 0x24EA094 Offset: 0x24EA094 VA: 0x24EA094
	private int GetPrimaryLocation() { }

	// RVA: 0x24EA0B4 Offset: 0x24EA0B4 VA: 0x24EA0B4
	private int GetSecondaryLocation() { }

	// RVA: 0x24EA290 Offset: 0x24EA290 VA: 0x24EA290 Slot: 33
	public override object get_UnderlyingObject() { }

	// RVA: 0x24EA2A0 Offset: 0x24EA2A0 VA: 0x24EA2A0 Slot: 64
	public bool HasLineInfo() { }

	// RVA: 0x24EA2F0 Offset: 0x24EA2F0 VA: 0x24EA2F0 Slot: 65
	public int get_LineNumber() { }

	// RVA: 0x24EA3B0 Offset: 0x24EA3B0 VA: 0x24EA3B0 Slot: 66
	public int get_LinePosition() { }

	// RVA: 0x24EA4B8 Offset: 0x24EA4B8 VA: 0x24EA4B8
	public int GetPositionHashCode() { }

	// RVA: 0x24E7414 Offset: 0x24E7414 VA: 0x24E7414
	public bool IsElementMatch(string localName, string namespaceURI) { }

	// RVA: 0x24E77F8 Offset: 0x24E77F8 VA: 0x24E77F8
	public bool IsKindMatch(XPathNodeType typ) { }

	// RVA: 0x24E95D8 Offset: 0x24E95D8 VA: 0x24E95D8
	private int GetFollowingEnd(XPathDocumentNavigator end, bool useParentOfVirtual, out XPathNode[] pageEnd) { }
}

// Namespace: MS.Internal.Xml.Cache
