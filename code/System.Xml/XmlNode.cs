// namespace: System.Xml
// kind: class
// source: dump.cs lines 186642-186891

public abstract class XmlNode : ICloneable, IEnumerable, IXPathNavigable // TypeDefIndex: 1953
{
	// Fields
	internal XmlNode parentNode; // 0x10

	// Properties
	public abstract string Name { get; }
	public virtual string Value { get; set; }
	public abstract XmlNodeType NodeType { get; }
	public virtual XmlNode ParentNode { get; }
	public virtual XmlNodeList ChildNodes { get; }
	public virtual XmlNode PreviousSibling { get; }
	public virtual XmlNode NextSibling { get; }
	public virtual XmlAttributeCollection Attributes { get; }
	public virtual XmlDocument OwnerDocument { get; }
	public virtual XmlNode FirstChild { get; }
	public virtual XmlNode LastChild { get; }
	internal virtual bool IsContainer { get; }
	internal virtual XmlLinkedNode LastNode { get; set; }
	public virtual bool HasChildNodes { get; }
	public virtual string NamespaceURI { get; }
	public virtual string Prefix { get; set; }
	public abstract string LocalName { get; }
	public virtual bool IsReadOnly { get; }
	public virtual string InnerText { get; set; }
	public virtual string InnerXml { set; }
	public virtual IXmlSchemaInfo SchemaInfo { get; }
	public virtual string BaseURI { get; }
	internal XmlDocument Document { get; }
	internal virtual XmlSpace XmlSpace { get; }
	internal virtual string XmlLang { get; }
	internal virtual XPathNodeType XPNodeType { get; }
	internal virtual string XPLocalName { get; }
	internal virtual bool IsText { get; }
	public virtual XmlNode PreviousText { get; }

	// Methods

	// RVA: 0x1E70A9C Offset: 0x1E70A9C VA: 0x1E70A9C
	internal void .ctor() { }

	// RVA: 0x1E70AA4 Offset: 0x1E70AA4 VA: 0x1E70AA4
	internal void .ctor(XmlDocument doc) { }

	// RVA: 0x1E70B54 Offset: 0x1E70B54 VA: 0x1E70B54 Slot: 7
	public virtual XPathNavigator CreateNavigator() { }

	// RVA: 0x1E70C00 Offset: 0x1E70C00 VA: 0x1E70C00
	public XmlNode SelectSingleNode(string xpath) { }

	// RVA: 0x1E70C2C Offset: 0x1E70C2C VA: 0x1E70C2C
	public XmlNodeList SelectNodes(string xpath) { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract string get_Name();

	// RVA: 0x1E70CD4 Offset: 0x1E70CD4 VA: 0x1E70CD4 Slot: 9
	public virtual string get_Value() { }

	// RVA: 0x1E70CDC Offset: 0x1E70CDC VA: 0x1E70CDC Slot: 10
	public virtual void set_Value(string value) { }

	// RVA: -1 Offset: -1 Slot: 11
	public abstract XmlNodeType get_NodeType();

	// RVA: 0x1E70E0C Offset: 0x1E70E0C VA: 0x1E70E0C Slot: 12
	public virtual XmlNode get_ParentNode() { }

	// RVA: 0x1E70F00 Offset: 0x1E70F00 VA: 0x1E70F00 Slot: 13
	public virtual XmlNodeList get_ChildNodes() { }

	// RVA: 0x1E70F64 Offset: 0x1E70F64 VA: 0x1E70F64 Slot: 14
	public virtual XmlNode get_PreviousSibling() { }

	// RVA: 0x1E70F6C Offset: 0x1E70F6C VA: 0x1E70F6C Slot: 15
	public virtual XmlNode get_NextSibling() { }

	// RVA: 0x1E70F74 Offset: 0x1E70F74 VA: 0x1E70F74 Slot: 16
	public virtual XmlAttributeCollection get_Attributes() { }

	// RVA: 0x1E70F7C Offset: 0x1E70F7C VA: 0x1E70F7C Slot: 17
	public virtual XmlDocument get_OwnerDocument() { }

	// RVA: 0x1E71044 Offset: 0x1E71044 VA: 0x1E71044 Slot: 18
	public virtual XmlNode get_FirstChild() { }

	// RVA: 0x1E7106C Offset: 0x1E7106C VA: 0x1E7106C Slot: 19
	public virtual XmlNode get_LastChild() { }

	// RVA: 0x1E7107C Offset: 0x1E7107C VA: 0x1E7107C Slot: 20
	internal virtual bool get_IsContainer() { }

	// RVA: 0x1E71084 Offset: 0x1E71084 VA: 0x1E71084 Slot: 21
	internal virtual XmlLinkedNode get_LastNode() { }

	// RVA: 0x1E7108C Offset: 0x1E7108C VA: 0x1E7108C Slot: 22
	internal virtual void set_LastNode(XmlLinkedNode value) { }

	// RVA: 0x1E71090 Offset: 0x1E71090 VA: 0x1E71090
	internal bool AncestorNode(XmlNode node) { }

	// RVA: 0x1E710F0 Offset: 0x1E710F0 VA: 0x1E710F0
	internal bool IsConnected() { }

	// RVA: 0x1E7114C Offset: 0x1E7114C VA: 0x1E7114C Slot: 23
	public virtual XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1E71710 Offset: 0x1E71710 VA: 0x1E71710 Slot: 24
	public virtual XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1E71C68 Offset: 0x1E71C68 VA: 0x1E71C68 Slot: 25
	public virtual XmlNode RemoveChild(XmlNode oldChild) { }

	// RVA: 0x1E71FE0 Offset: 0x1E71FE0 VA: 0x1E71FE0 Slot: 26
	public virtual XmlNode PrependChild(XmlNode newChild) { }

	// RVA: 0x1E7202C Offset: 0x1E7202C VA: 0x1E7202C Slot: 27
	public virtual XmlNode AppendChild(XmlNode newChild) { }

	// RVA: 0x1E724DC Offset: 0x1E724DC VA: 0x1E724DC Slot: 28
	internal virtual XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	// RVA: 0x1E72688 Offset: 0x1E72688 VA: 0x1E72688 Slot: 29
	internal virtual bool IsValidChildType(XmlNodeType type) { }

	// RVA: 0x1E72690 Offset: 0x1E72690 VA: 0x1E72690 Slot: 30
	internal virtual bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1E72698 Offset: 0x1E72698 VA: 0x1E72698 Slot: 31
	internal virtual bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1E726A0 Offset: 0x1E726A0 VA: 0x1E726A0 Slot: 32
	public virtual bool get_HasChildNodes() { }

	// RVA: -1 Offset: -1 Slot: 33
	public abstract XmlNode CloneNode(bool deep);

	// RVA: 0x1E726C8 Offset: 0x1E726C8 VA: 0x1E726C8 Slot: 34
	internal virtual void CopyChildren(XmlDocument doc, XmlNode container, bool deep) { }

	// RVA: 0x1E7276C Offset: 0x1E7276C VA: 0x1E7276C Slot: 35
	public virtual string get_NamespaceURI() { }

	// RVA: 0x1E727BC Offset: 0x1E727BC VA: 0x1E727BC Slot: 36
	public virtual string get_Prefix() { }

	// RVA: 0x1E7280C Offset: 0x1E7280C VA: 0x1E7280C Slot: 37
	public virtual void set_Prefix(string value) { }

	// RVA: -1 Offset: -1 Slot: 38
	public abstract string get_LocalName();

	// RVA: 0x1E72810 Offset: 0x1E72810 VA: 0x1E72810 Slot: 39
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x1E72840 Offset: 0x1E72840 VA: 0x1E72840
	internal static bool HasReadOnlyParent(XmlNode n) { }

	// RVA: 0x1E72914 Offset: 0x1E72914 VA: 0x1E72914 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1E72928 Offset: 0x1E72928 VA: 0x1E72928 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1E7298C Offset: 0x1E7298C VA: 0x1E7298C
	public IEnumerator GetEnumerator() { }

	// RVA: 0x1E729F0 Offset: 0x1E729F0 VA: 0x1E729F0
	private void AppendChildText(StringBuilder builder) { }

	// RVA: 0x1E72AF8 Offset: 0x1E72AF8 VA: 0x1E72AF8 Slot: 40
	public virtual string get_InnerText() { }

	// RVA: 0x1E72BFC Offset: 0x1E72BFC VA: 0x1E72BFC Slot: 41
	public virtual void set_InnerText(string value) { }

	// RVA: 0x1E72CD8 Offset: 0x1E72CD8 VA: 0x1E72CD8 Slot: 42
	public virtual void set_InnerXml(string value) { }

	// RVA: 0x1E72D58 Offset: 0x1E72D58 VA: 0x1E72D58 Slot: 43
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1E72DC0 Offset: 0x1E72DC0 VA: 0x1E72DC0 Slot: 44
	public virtual string get_BaseURI() { }

	// RVA: -1 Offset: -1 Slot: 45
	public abstract void WriteTo(XmlWriter w);

	// RVA: -1 Offset: -1 Slot: 46
	public abstract void WriteContentTo(XmlWriter w);

	// RVA: 0x1E72EE0 Offset: 0x1E72EE0 VA: 0x1E72EE0 Slot: 47
	public virtual void RemoveAll() { }

	// RVA: 0x1E72F54 Offset: 0x1E72F54 VA: 0x1E72F54
	internal XmlDocument get_Document() { }

	// RVA: 0x1E73008 Offset: 0x1E73008 VA: 0x1E73008 Slot: 48
	public virtual string GetPrefixOfNamespace(string namespaceURI) { }

	// RVA: 0x1E73078 Offset: 0x1E73078 VA: 0x1E73078
	internal string GetPrefixOfNamespaceStrict(string namespaceURI) { }

	// RVA: 0x1E733DC Offset: 0x1E733DC VA: 0x1E733DC Slot: 49
	internal virtual void SetParent(XmlNode node) { }

	// RVA: 0x1E73418 Offset: 0x1E73418 VA: 0x1E73418 Slot: 50
	internal virtual void SetParentForLoad(XmlNode node) { }

	// RVA: 0x1E73420 Offset: 0x1E73420 VA: 0x1E73420
	internal static void SplitName(string name, out string prefix, out string localName) { }

	// RVA: 0x1E734F4 Offset: 0x1E734F4 VA: 0x1E734F4 Slot: 51
	internal virtual XmlNode FindChild(XmlNodeType type) { }

	// RVA: 0x1E7355C Offset: 0x1E7355C VA: 0x1E7355C Slot: 52
	internal virtual XmlNodeChangedEventArgs GetEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action) { }

	// RVA: 0x1E736B8 Offset: 0x1E736B8 VA: 0x1E736B8 Slot: 53
	internal virtual void BeforeEvent(XmlNodeChangedEventArgs args) { }

	// RVA: 0x1E7370C Offset: 0x1E7370C VA: 0x1E7370C Slot: 54
	internal virtual void AfterEvent(XmlNodeChangedEventArgs args) { }

	// RVA: 0x1E73760 Offset: 0x1E73760 VA: 0x1E73760 Slot: 55
	internal virtual XmlSpace get_XmlSpace() { }

	// RVA: 0x1E738C0 Offset: 0x1E738C0 VA: 0x1E738C0 Slot: 56
	internal virtual string get_XmlLang() { }

	// RVA: 0x1E739B4 Offset: 0x1E739B4 VA: 0x1E739B4 Slot: 57
	internal virtual XPathNodeType get_XPNodeType() { }

	// RVA: 0x1E739BC Offset: 0x1E739BC VA: 0x1E739BC Slot: 58
	internal virtual string get_XPLocalName() { }

	// RVA: 0x1E73A0C Offset: 0x1E73A0C VA: 0x1E73A0C Slot: 59
	internal virtual bool get_IsText() { }

	// RVA: 0x1E73A14 Offset: 0x1E73A14 VA: 0x1E73A14 Slot: 60
	public virtual XmlNode get_PreviousText() { }

	// RVA: 0x1E716C0 Offset: 0x1E716C0 VA: 0x1E716C0
	internal static void NestTextNodes(XmlNode prevNode, XmlNode nextNode) { }

	// RVA: 0x1E716D8 Offset: 0x1E716D8 VA: 0x1E716D8
	internal static void UnnestTextNodes(XmlNode prevNode, XmlNode nextNode) { }
}

// Namespace: System.Xml
