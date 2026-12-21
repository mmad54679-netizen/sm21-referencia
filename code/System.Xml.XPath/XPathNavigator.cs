// namespace: System.Xml.XPath
// kind: class
// source: dump.cs lines 190005-190231

public abstract class XPathNavigator : XPathItem, ICloneable, IXPathNavigable, IXmlNamespaceResolver // TypeDefIndex: 2028
{
	// Fields
	internal static readonly XPathNavigatorKeyComparer comparer; // 0x0
	internal static readonly char[] NodeTypeLetter; // 0x8
	internal static readonly char[] UniqueIdTbl; // 0x10
	internal static readonly int[] ContentKindMasks; // 0x18

	// Properties
	public override XmlSchemaType XmlType { get; }
	public override object TypedValue { get; }
	public override Type ValueType { get; }
	public override bool ValueAsBoolean { get; }
	public override DateTime ValueAsDateTime { get; }
	public override double ValueAsDouble { get; }
	public override int ValueAsInt { get; }
	public override long ValueAsLong { get; }
	public abstract XmlNameTable NameTable { get; }
	public abstract XPathNodeType NodeType { get; }
	public abstract string LocalName { get; }
	public abstract string Name { get; }
	public abstract string NamespaceURI { get; }
	public abstract string Prefix { get; }
	public abstract string BaseURI { get; }
	public virtual string XmlLang { get; }
	public virtual object UnderlyingObject { get; }
	public virtual IXmlSchemaInfo SchemaInfo { get; }

	// Methods

	// RVA: 0x1AB204C Offset: 0x1AB204C VA: 0x1AB204C Slot: 3
	public override string ToString() { }

	// RVA: 0x1AB2058 Offset: 0x1AB2058 VA: 0x1AB2058 Slot: 4
	public override XmlSchemaType get_XmlType() { }

	// RVA: 0x1AB2200 Offset: 0x1AB2200 VA: 0x1AB2200 Slot: 6
	public override object get_TypedValue() { }

	// RVA: 0x1AB2504 Offset: 0x1AB2504 VA: 0x1AB2504 Slot: 7
	public override Type get_ValueType() { }

	// RVA: 0x1AB2728 Offset: 0x1AB2728 VA: 0x1AB2728 Slot: 8
	public override bool get_ValueAsBoolean() { }

	// RVA: 0x1AB2A10 Offset: 0x1AB2A10 VA: 0x1AB2A10 Slot: 9
	public override DateTime get_ValueAsDateTime() { }

	// RVA: 0x1AB2D00 Offset: 0x1AB2D00 VA: 0x1AB2D00 Slot: 10
	public override double get_ValueAsDouble() { }

	// RVA: 0x1AB2FF0 Offset: 0x1AB2FF0 VA: 0x1AB2FF0 Slot: 11
	public override int get_ValueAsInt() { }

	// RVA: 0x1AB32E0 Offset: 0x1AB32E0 VA: 0x1AB32E0 Slot: 12
	public override long get_ValueAsLong() { }

	// RVA: 0x1AB35D0 Offset: 0x1AB35D0 VA: 0x1AB35D0 Slot: 14
	public override object ValueAs(Type returnType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1AB38E0 Offset: 0x1AB38E0 VA: 0x1AB38E0 Slot: 15
	private object System.ICloneable.Clone() { }

	// RVA: 0x1AB38F0 Offset: 0x1AB38F0 VA: 0x1AB38F0 Slot: 20
	public virtual XPathNavigator CreateNavigator() { }

	// RVA: -1 Offset: -1 Slot: 21
	public abstract XmlNameTable get_NameTable();

	// RVA: 0x1AB3900 Offset: 0x1AB3900 VA: 0x1AB3900 Slot: 22
	public virtual string LookupNamespace(string prefix) { }

	// RVA: 0x1AB3A88 Offset: 0x1AB3A88 VA: 0x1AB3A88 Slot: 23
	public virtual string LookupPrefix(string namespaceURI) { }

	// RVA: 0x1AB3C64 Offset: 0x1AB3C64 VA: 0x1AB3C64 Slot: 24
	public virtual IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: -1 Offset: -1 Slot: 25
	public abstract XPathNavigator Clone();

	// RVA: -1 Offset: -1 Slot: 26
	public abstract XPathNodeType get_NodeType();

	// RVA: -1 Offset: -1 Slot: 27
	public abstract string get_LocalName();

	// RVA: -1 Offset: -1 Slot: 28
	public abstract string get_Name();

	// RVA: -1 Offset: -1 Slot: 29
	public abstract string get_NamespaceURI();

	// RVA: -1 Offset: -1 Slot: 30
	public abstract string get_Prefix();

	// RVA: -1 Offset: -1 Slot: 31
	public abstract string get_BaseURI();

	// RVA: 0x1AB3E64 Offset: 0x1AB3E64 VA: 0x1AB3E64 Slot: 32
	public virtual string get_XmlLang() { }

	// RVA: 0x1AB3F40 Offset: 0x1AB3F40 VA: 0x1AB3F40 Slot: 33
	public virtual object get_UnderlyingObject() { }

	// RVA: 0x1AB3F48 Offset: 0x1AB3F48 VA: 0x1AB3F48 Slot: 34
	public virtual bool MoveToAttribute(string localName, string namespaceURI) { }

	// RVA: -1 Offset: -1 Slot: 35
	public abstract bool MoveToFirstAttribute();

	// RVA: -1 Offset: -1 Slot: 36
	public abstract bool MoveToNextAttribute();

	// RVA: 0x1AB4014 Offset: 0x1AB4014 VA: 0x1AB4014 Slot: 37
	public virtual bool MoveToNamespace(string name) { }

	// RVA: -1 Offset: -1 Slot: 38
	public abstract bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope);

	// RVA: -1 Offset: -1 Slot: 39
	public abstract bool MoveToNextNamespace(XPathNamespaceScope namespaceScope);

	// RVA: 0x1AB40B8 Offset: 0x1AB40B8 VA: 0x1AB40B8
	public bool MoveToFirstNamespace() { }

	// RVA: 0x1AB40CC Offset: 0x1AB40CC VA: 0x1AB40CC
	public bool MoveToNextNamespace() { }

	// RVA: -1 Offset: -1 Slot: 40
	public abstract bool MoveToNext();

	// RVA: -1 Offset: -1 Slot: 41
	public abstract bool MoveToFirstChild();

	// RVA: -1 Offset: -1 Slot: 42
	public abstract bool MoveToParent();

	// RVA: 0x1AB40E0 Offset: 0x1AB40E0 VA: 0x1AB40E0 Slot: 43
	public virtual void MoveToRoot() { }

	// RVA: -1 Offset: -1 Slot: 44
	public abstract bool MoveTo(XPathNavigator other);

	// RVA: -1 Offset: -1 Slot: 45
	public abstract bool MoveToId(string id);

	// RVA: 0x1AB4114 Offset: 0x1AB4114 VA: 0x1AB4114 Slot: 46
	public virtual bool MoveToChild(string localName, string namespaceURI) { }

	// RVA: 0x1AB41FC Offset: 0x1AB41FC VA: 0x1AB41FC Slot: 47
	public virtual bool MoveToChild(XPathNodeType type) { }

	// RVA: 0x1AB4378 Offset: 0x1AB4378 VA: 0x1AB4378 Slot: 48
	public virtual bool MoveToFollowing(string localName, string namespaceURI, XPathNavigator end) { }

	// RVA: 0x1AB4650 Offset: 0x1AB4650 VA: 0x1AB4650 Slot: 49
	public virtual bool MoveToFollowing(XPathNodeType type, XPathNavigator end) { }

	// RVA: 0x1AB481C Offset: 0x1AB481C VA: 0x1AB481C Slot: 50
	public virtual bool MoveToNext(string localName, string namespaceURI) { }

	// RVA: 0x1AB4914 Offset: 0x1AB4914 VA: 0x1AB4914 Slot: 51
	public virtual bool MoveToNext(XPathNodeType type) { }

	// RVA: -1 Offset: -1 Slot: 52
	public abstract bool IsSamePosition(XPathNavigator other);

	// RVA: 0x1AB4A04 Offset: 0x1AB4A04 VA: 0x1AB4A04 Slot: 53
	public virtual bool IsDescendant(XPathNavigator nav) { }

	// RVA: 0x1AB4A88 Offset: 0x1AB4A88 VA: 0x1AB4A88 Slot: 54
	public virtual XmlNodeOrder ComparePosition(XPathNavigator nav) { }

	// RVA: 0x1AB4F30 Offset: 0x1AB4F30 VA: 0x1AB4F30 Slot: 55
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1AB4F80 Offset: 0x1AB4F80 VA: 0x1AB4F80 Slot: 56
	public virtual XPathNodeIterator Select(string xpath) { }

	// RVA: 0x1AB4FBC Offset: 0x1AB4FBC VA: 0x1AB4FBC Slot: 57
	public virtual XPathNodeIterator Select(XPathExpression expr) { }

	// RVA: 0x1AB5078 Offset: 0x1AB5078 VA: 0x1AB5078 Slot: 58
	public virtual object Evaluate(XPathExpression expr) { }

	// RVA: 0x1AB508C Offset: 0x1AB508C VA: 0x1AB508C Slot: 59
	public virtual object Evaluate(XPathExpression expr, XPathNodeIterator context) { }

	// RVA: 0x1AB523C Offset: 0x1AB523C VA: 0x1AB523C Slot: 60
	public virtual XPathNodeIterator SelectChildren(XPathNodeType type) { }

	// RVA: 0x1AB52CC Offset: 0x1AB52CC VA: 0x1AB52CC Slot: 61
	public virtual XPathNodeIterator SelectChildren(string name, string namespaceURI) { }

	// RVA: 0x1AB5364 Offset: 0x1AB5364 VA: 0x1AB5364 Slot: 62
	public virtual XPathNodeIterator SelectDescendants(XPathNodeType type, bool matchSelf) { }

	// RVA: 0x1AB53FC Offset: 0x1AB53FC VA: 0x1AB53FC Slot: 63
	public virtual XPathNodeIterator SelectDescendants(string name, string namespaceURI, bool matchSelf) { }

	// RVA: 0x1AB4544 Offset: 0x1AB4544 VA: 0x1AB4544
	internal bool MoveToNonDescendant() { }

	// RVA: 0x1AB4D98 Offset: 0x1AB4D98 VA: 0x1AB4D98
	private static int GetDepth(XPathNavigator nav) { }

	// RVA: 0x1AB4DE0 Offset: 0x1AB4DE0 VA: 0x1AB4DE0
	private XmlNodeOrder CompareSiblings(XPathNavigator n1, XPathNavigator n2) { }

	// RVA: 0x1AB42E4 Offset: 0x1AB42E4 VA: 0x1AB42E4
	internal static int GetContentKindMask(XPathNodeType type) { }

	// RVA: 0x1AB54A4 Offset: 0x1AB54A4 VA: 0x1AB54A4
	internal static int GetKindMask(XPathNodeType type) { }

	// RVA: 0x1AB54D0 Offset: 0x1AB54D0 VA: 0x1AB54D0
	internal static bool IsText(XPathNodeType type) { }

	// RVA: 0x1AB54E0 Offset: 0x1AB54E0 VA: 0x1AB54E0
	protected void .ctor() { }

	// RVA: 0x1AB54E8 Offset: 0x1AB54E8 VA: 0x1AB54E8
	private static void .cctor() { }
}

// Namespace: System.Xml.XPath
