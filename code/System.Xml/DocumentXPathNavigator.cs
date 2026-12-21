// namespace: System.Xml
// kind: class
// source: dump.cs lines 184388-184606

internal sealed class DocumentXPathNavigator : XPathNavigator, IHasXmlNode // TypeDefIndex: 1918
{
	// Fields
	private XmlDocument document; // 0x10
	private XmlNode source; // 0x18
	private int attributeIndex; // 0x20
	private XmlElement namespaceParent; // 0x28

	// Properties
	public override XmlNameTable NameTable { get; }
	public override XPathNodeType NodeType { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Name { get; }
	public override string Prefix { get; }
	public override string Value { get; }
	private string ValueDocument { get; }
	private string ValueText { get; }
	public override string BaseURI { get; }
	public override string XmlLang { get; }
	public override object UnderlyingObject { get; }
	public override IXmlSchemaInfo SchemaInfo { get; }

	// Methods

	// RVA: 0x1EF71C4 Offset: 0x1EF71C4 VA: 0x1EF71C4
	public void .ctor(XmlDocument document, XmlNode node) { }

	// RVA: 0x1EF7334 Offset: 0x1EF7334 VA: 0x1EF7334
	public void .ctor(DocumentXPathNavigator other) { }

	// RVA: 0x1EF73D4 Offset: 0x1EF73D4 VA: 0x1EF73D4 Slot: 25
	public override XPathNavigator Clone() { }

	// RVA: 0x1EF7434 Offset: 0x1EF7434 VA: 0x1EF7434 Slot: 21
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x1EF7450 Offset: 0x1EF7450 VA: 0x1EF7450 Slot: 26
	public override XPathNodeType get_NodeType() { }

	// RVA: 0x1EF74D4 Offset: 0x1EF74D4 VA: 0x1EF74D4 Slot: 27
	public override string get_LocalName() { }

	// RVA: 0x1EF74F8 Offset: 0x1EF74F8 VA: 0x1EF74F8 Slot: 29
	public override string get_NamespaceURI() { }

	// RVA: 0x1EF75B8 Offset: 0x1EF75B8 VA: 0x1EF75B8 Slot: 28
	public override string get_Name() { }

	// RVA: 0x1EF76EC Offset: 0x1EF76EC VA: 0x1EF76EC Slot: 30
	public override string get_Prefix() { }

	// RVA: 0x1EF77AC Offset: 0x1EF77AC VA: 0x1EF77AC Slot: 5
	public override string get_Value() { }

	// RVA: 0x1EF7858 Offset: 0x1EF7858 VA: 0x1EF7858
	private string get_ValueDocument() { }

	// RVA: 0x1EF78DC Offset: 0x1EF78DC VA: 0x1EF78DC
	private string get_ValueText() { }

	// RVA: 0x1EF7A5C Offset: 0x1EF7A5C VA: 0x1EF7A5C Slot: 31
	public override string get_BaseURI() { }

	// RVA: 0x1EF7A80 Offset: 0x1EF7A80 VA: 0x1EF7A80 Slot: 32
	public override string get_XmlLang() { }

	// RVA: 0x1EF7AA4 Offset: 0x1EF7AA4 VA: 0x1EF7AA4 Slot: 33
	public override object get_UnderlyingObject() { }

	// RVA: 0x1EF7AC8 Offset: 0x1EF7AC8 VA: 0x1EF7AC8 Slot: 34
	public override bool MoveToAttribute(string localName, string namespaceURI) { }

	// RVA: 0x1EF7C58 Offset: 0x1EF7C58 VA: 0x1EF7C58 Slot: 35
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x1EF7D90 Offset: 0x1EF7D90 VA: 0x1EF7D90 Slot: 36
	public override bool MoveToNextAttribute() { }

	// RVA: 0x1EF8000 Offset: 0x1EF8000 VA: 0x1EF8000 Slot: 37
	public override bool MoveToNamespace(string name) { }

	// RVA: 0x1EF8200 Offset: 0x1EF8200 VA: 0x1EF8200 Slot: 38
	public override bool MoveToFirstNamespace(XPathNamespaceScope scope) { }

	// RVA: 0x1EF844C Offset: 0x1EF844C VA: 0x1EF844C
	private static bool MoveToFirstNamespaceLocal(XmlAttributeCollection attributes, ref int index) { }

	// RVA: 0x1EF84C4 Offset: 0x1EF84C4 VA: 0x1EF84C4
	private static bool MoveToFirstNamespaceGlobal(ref XmlAttributeCollection attributes, ref int index) { }

	// RVA: 0x1EF875C Offset: 0x1EF875C VA: 0x1EF875C Slot: 39
	public override bool MoveToNextNamespace(XPathNamespaceScope scope) { }

	// RVA: 0x1EF8A18 Offset: 0x1EF8A18 VA: 0x1EF8A18
	private static bool MoveToNextNamespaceLocal(XmlAttributeCollection attributes, ref int index) { }

	// RVA: 0x1EF8610 Offset: 0x1EF8610 VA: 0x1EF8610
	private static bool MoveToNextNamespaceGlobal(ref XmlAttributeCollection attributes, ref int index) { }

	// RVA: 0x1EF8A84 Offset: 0x1EF8A84 VA: 0x1EF8A84
	private bool PathHasDuplicateNamespace(XmlElement top, XmlElement bottom, string localName) { }

	// RVA: 0x1EF8B88 Offset: 0x1EF8B88 VA: 0x1EF8B88 Slot: 22
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x1EF8BE8 Offset: 0x1EF8BE8 VA: 0x1EF8BE8 Slot: 40
	public override bool MoveToNext() { }

	// RVA: 0x1EF8E64 Offset: 0x1EF8E64 VA: 0x1EF8E64 Slot: 41
	public override bool MoveToFirstChild() { }

	// RVA: 0x1EF8FA0 Offset: 0x1EF8FA0 VA: 0x1EF8FA0 Slot: 42
	public override bool MoveToParent() { }

	// RVA: 0x1EF9088 Offset: 0x1EF9088 VA: 0x1EF9088 Slot: 43
	public override void MoveToRoot() { }

	// RVA: 0x1EF9168 Offset: 0x1EF9168 VA: 0x1EF9168 Slot: 44
	public override bool MoveTo(XPathNavigator other) { }

	// RVA: 0x1EF9210 Offset: 0x1EF9210 VA: 0x1EF9210 Slot: 45
	public override bool MoveToId(string id) { }

	// RVA: 0x1EF9258 Offset: 0x1EF9258 VA: 0x1EF9258 Slot: 46
	public override bool MoveToChild(string localName, string namespaceUri) { }

	// RVA: 0x1EF9340 Offset: 0x1EF9340 VA: 0x1EF9340 Slot: 47
	public override bool MoveToChild(XPathNodeType type) { }

	// RVA: 0x1EF9440 Offset: 0x1EF9440 VA: 0x1EF9440 Slot: 48
	public override bool MoveToFollowing(string localName, string namespaceUri, XPathNavigator end) { }

	// RVA: 0x1EF967C Offset: 0x1EF967C VA: 0x1EF967C Slot: 49
	public override bool MoveToFollowing(XPathNodeType type, XPathNavigator end) { }

	// RVA: 0x1EF9904 Offset: 0x1EF9904 VA: 0x1EF9904 Slot: 50
	public override bool MoveToNext(string localName, string namespaceUri) { }

	// RVA: 0x1EF99C4 Offset: 0x1EF99C4 VA: 0x1EF99C4 Slot: 51
	public override bool MoveToNext(XPathNodeType type) { }

	// RVA: 0x1EF9B10 Offset: 0x1EF9B10 VA: 0x1EF9B10 Slot: 52
	public override bool IsSamePosition(XPathNavigator other) { }

	// RVA: 0x1EF9BBC Offset: 0x1EF9BBC VA: 0x1EF9BBC Slot: 53
	public override bool IsDescendant(XPathNavigator other) { }

	// RVA: 0x1EF9D1C Offset: 0x1EF9D1C VA: 0x1EF9D1C Slot: 55
	public override IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1EF9D40 Offset: 0x1EF9D40 VA: 0x1EF9D40
	private static XmlNode OwnerNode(XmlNode node) { }

	// RVA: 0x1EF9DF8 Offset: 0x1EF9DF8 VA: 0x1EF9DF8
	private static int GetDepth(XmlNode node) { }

	// RVA: 0x1EF9E2C Offset: 0x1EF9E2C VA: 0x1EF9E2C
	private XmlNodeOrder Compare(XmlNode node1, XmlNode node2) { }

	// RVA: 0x1EFA008 Offset: 0x1EFA008 VA: 0x1EFA008 Slot: 54
	public override XmlNodeOrder ComparePosition(XPathNavigator other) { }

	// RVA: 0x1EFA22C Offset: 0x1EFA22C VA: 0x1EFA22C Slot: 64
	private XmlNode System.Xml.IHasXmlNode.GetNode() { }

	// RVA: 0x1EFA234 Offset: 0x1EFA234 VA: 0x1EFA234 Slot: 63
	public override XPathNodeIterator SelectDescendants(string localName, string namespaceURI, bool matchSelf) { }

	// RVA: 0x1EFA498 Offset: 0x1EFA498 VA: 0x1EFA498 Slot: 62
	public override XPathNodeIterator SelectDescendants(XPathNodeType nt, bool includeSelf) { }

	// RVA: 0x1EF724C Offset: 0x1EF724C VA: 0x1EF724C
	internal void ResetPosition(XmlNode node) { }

	// RVA: 0x1EF7F6C Offset: 0x1EF7F6C VA: 0x1EF7F6C
	private static bool ResetAttributePosition(XmlAttribute attribute, XmlAttributeCollection attributes, out int index) { }

	// RVA: 0x1EF7EC8 Offset: 0x1EF7EC8 VA: 0x1EF7EC8
	private static bool CheckAttributePosition(XmlAttribute attribute, out XmlAttributeCollection attributes, int index) { }

	// RVA: 0x1EF7488 Offset: 0x1EF7488 VA: 0x1EF7488
	private void CalibrateText() { }

	// RVA: 0x1EF8D28 Offset: 0x1EF8D28 VA: 0x1EF8D28
	private XmlNode ParentNode(XmlNode node) { }

	// RVA: 0x1EFA5EC Offset: 0x1EFA5EC VA: 0x1EFA5EC
	private XmlNode ParentNodeTail(XmlNode parent) { }

	// RVA: 0x1EF8F14 Offset: 0x1EF8F14 VA: 0x1EF8F14
	private XmlNode FirstChild(XmlNode node) { }

	// RVA: 0x1EFA640 Offset: 0x1EFA640 VA: 0x1EFA640
	private XmlNode FirstChildTail(XmlNode child) { }

	// RVA: 0x1EF79FC Offset: 0x1EF79FC VA: 0x1EF79FC
	private XmlNode NextSibling(XmlNode node) { }

	// RVA: 0x1EFA698 Offset: 0x1EFA698 VA: 0x1EFA698
	private XmlNode NextSiblingTail(XmlNode node, XmlNode sibling) { }

	// RVA: 0x1EFA58C Offset: 0x1EFA58C VA: 0x1EFA58C
	private XmlNode PreviousText(XmlNode node) { }

	// RVA: 0x1EFA750 Offset: 0x1EFA750 VA: 0x1EFA750
	private XmlNode PreviousTextTail(XmlNode node, XmlNode text) { }

	// RVA: 0x1EF9C4C Offset: 0x1EF9C4C VA: 0x1EF9C4C
	private static bool IsDescendant(XmlNode top, XmlNode bottom) { }

	// RVA: 0x1EF8DAC Offset: 0x1EF8DAC VA: 0x1EF8DAC
	private static bool IsValidChild(XmlNode parent, XmlNode child) { }

	// RVA: 0x1EF8CD0 Offset: 0x1EF8CD0 VA: 0x1EF8CD0
	private XmlNode TextEnd(XmlNode node) { }
}

// Namespace: System.Xml
