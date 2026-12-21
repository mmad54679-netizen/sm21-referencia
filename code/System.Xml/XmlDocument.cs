// namespace: System.Xml
// kind: class
// source: dump.cs lines 185381-185769

public class XmlDocument : XmlNode // TypeDefIndex: 1938
{
	// Fields
	private XmlImplementation implementation; // 0x18
	private DomNameTable domNameTable; // 0x20
	private XmlLinkedNode lastChild; // 0x28
	private XmlNamedNodeMap entities; // 0x30
	private Hashtable htElementIdMap; // 0x38
	private Hashtable htElementIDAttrDecl; // 0x40
	private SchemaInfo schemaInfo; // 0x48
	private XmlSchemaSet schemas; // 0x50
	private bool reportValidity; // 0x58
	private bool actualLoadingStatus; // 0x59
	private XmlNodeChangedEventHandler onNodeInsertingDelegate; // 0x60
	private XmlNodeChangedEventHandler onNodeInsertedDelegate; // 0x68
	private XmlNodeChangedEventHandler onNodeRemovingDelegate; // 0x70
	private XmlNodeChangedEventHandler onNodeRemovedDelegate; // 0x78
	private XmlNodeChangedEventHandler onNodeChangingDelegate; // 0x80
	private XmlNodeChangedEventHandler onNodeChangedDelegate; // 0x88
	internal bool fEntRefNodesPresent; // 0x90
	internal bool fCDataNodesPresent; // 0x91
	private bool preserveWhitespace; // 0x92
	private bool isLoading; // 0x93
	internal string strDocumentName; // 0x98
	internal string strDocumentFragmentName; // 0xA0
	internal string strCommentName; // 0xA8
	internal string strTextName; // 0xB0
	internal string strCDataSectionName; // 0xB8
	internal string strEntityName; // 0xC0
	internal string strID; // 0xC8
	internal string strXmlns; // 0xD0
	internal string strXml; // 0xD8
	internal string strSpace; // 0xE0
	internal string strLang; // 0xE8
	internal string strEmpty; // 0xF0
	internal string strNonSignificantWhitespaceName; // 0xF8
	internal string strSignificantWhitespaceName; // 0x100
	internal string strReservedXmlns; // 0x108
	internal string strReservedXml; // 0x110
	internal string baseURI; // 0x118
	private XmlResolver resolver; // 0x120
	internal bool bSetResolver; // 0x128
	internal object objLock; // 0x130
	private XmlAttribute namespaceXml; // 0x138
	internal static EmptyEnumerator EmptyEnumerator; // 0x0
	internal static IXmlSchemaInfo NotKnownSchemaInfo; // 0x8
	internal static IXmlSchemaInfo ValidSchemaInfo; // 0x10
	internal static IXmlSchemaInfo InvalidSchemaInfo; // 0x18

	// Properties
	internal SchemaInfo DtdSchemaInfo { get; set; }
	public override XmlNodeType NodeType { get; }
	public override XmlNode ParentNode { get; }
	public virtual XmlDocumentType DocumentType { get; }
	internal virtual XmlDeclaration Declaration { get; }
	public XmlImplementation Implementation { get; }
	public override string Name { get; }
	public override string LocalName { get; }
	public XmlElement DocumentElement { get; }
	internal override bool IsContainer { get; }
	internal override XmlLinkedNode LastNode { get; set; }
	public override XmlDocument OwnerDocument { get; }
	public XmlSchemaSet Schemas { set; }
	internal bool CanReportValidity { get; }
	internal bool HasSetResolver { get; }
	public virtual XmlResolver XmlResolver { set; }
	public XmlNameTable NameTable { get; }
	public override bool IsReadOnly { get; }
	internal XmlNamedNodeMap Entities { get; set; }
	internal bool IsLoading { get; set; }
	internal bool ActualLoadingStatus { get; }
	public override string InnerText { set; }
	public override string InnerXml { set; }
	internal string Version { get; }
	internal string Encoding { get; }
	internal string Standalone { get; }
	public override IXmlSchemaInfo SchemaInfo { get; }
	public override string BaseURI { get; }
	internal override XPathNodeType XPNodeType { get; }
	internal bool HasEntityReferences { get; }
	internal XmlAttribute NamespaceXml { get; }

	// Methods

	// RVA: 0x1C35468 Offset: 0x1C35468 VA: 0x1C35468
	public void .ctor() { }

	// RVA: 0x1C3581C Offset: 0x1C3581C VA: 0x1C3581C
	public void .ctor(XmlNameTable nt) { }

	// RVA: 0x1C35534 Offset: 0x1C35534 VA: 0x1C35534
	protected internal void .ctor(XmlImplementation imp) { }

	// RVA: 0x1C358D8 Offset: 0x1C358D8 VA: 0x1C358D8
	internal SchemaInfo get_DtdSchemaInfo() { }

	// RVA: 0x1C358E0 Offset: 0x1C358E0 VA: 0x1C358E0
	internal void set_DtdSchemaInfo(SchemaInfo value) { }

	// RVA: 0x1C358E8 Offset: 0x1C358E8 VA: 0x1C358E8
	internal static void CheckName(string name) { }

	// RVA: 0x1C35A84 Offset: 0x1C35A84 VA: 0x1C35A84
	internal XmlName AddXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	// RVA: 0x1C35AA0 Offset: 0x1C35AA0 VA: 0x1C35AA0
	internal XmlName GetXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	// RVA: 0x1C35ABC Offset: 0x1C35ABC VA: 0x1C35ABC
	internal XmlName AddAttrXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	// RVA: 0x1C35C28 Offset: 0x1C35C28 VA: 0x1C35C28
	internal bool AddIdInfo(XmlName eleName, XmlName attrName) { }

	// RVA: 0x1C35CF0 Offset: 0x1C35CF0 VA: 0x1C35CF0
	private XmlName GetIDInfoByElement_(XmlName eleName) { }

	// RVA: 0x1C35DCC Offset: 0x1C35DCC VA: 0x1C35DCC
	internal XmlName GetIDInfoByElement(XmlName eleName) { }

	// RVA: 0x1C35DE0 Offset: 0x1C35DE0 VA: 0x1C35DE0
	private WeakReference GetElement(ArrayList elementList, XmlElement elem) { }

	// RVA: 0x1C36384 Offset: 0x1C36384 VA: 0x1C36384
	internal void AddElementWithId(string id, XmlElement elem) { }

	// RVA: 0x1C3656C Offset: 0x1C3656C VA: 0x1C3656C
	internal void RemoveElementWithId(string id, XmlElement elem) { }

	// RVA: 0x1C366AC Offset: 0x1C366AC VA: 0x1C366AC Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1C367B8 Offset: 0x1C367B8 VA: 0x1C367B8 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1C367C0 Offset: 0x1C367C0 VA: 0x1C367C0 Slot: 12
	public override XmlNode get_ParentNode() { }

	// RVA: 0x1C367C8 Offset: 0x1C367C8 VA: 0x1C367C8 Slot: 61
	public virtual XmlDocumentType get_DocumentType() { }

	// RVA: 0x1C3685C Offset: 0x1C3685C VA: 0x1C3685C Slot: 62
	internal virtual XmlDeclaration get_Declaration() { }

	// RVA: 0x1C36908 Offset: 0x1C36908 VA: 0x1C36908
	public XmlImplementation get_Implementation() { }

	// RVA: 0x1C36910 Offset: 0x1C36910 VA: 0x1C36910 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1C36918 Offset: 0x1C36918 VA: 0x1C36918 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1C36920 Offset: 0x1C36920 VA: 0x1C36920
	public XmlElement get_DocumentElement() { }

	// RVA: 0x1C369B4 Offset: 0x1C369B4 VA: 0x1C369B4 Slot: 20
	internal override bool get_IsContainer() { }

	// RVA: 0x1C369BC Offset: 0x1C369BC VA: 0x1C369BC Slot: 21
	internal override XmlLinkedNode get_LastNode() { }

	// RVA: 0x1C369C4 Offset: 0x1C369C4 VA: 0x1C369C4 Slot: 22
	internal override void set_LastNode(XmlLinkedNode value) { }

	// RVA: 0x1C369CC Offset: 0x1C369CC VA: 0x1C369CC Slot: 17
	public override XmlDocument get_OwnerDocument() { }

	// RVA: 0x1C369D4 Offset: 0x1C369D4 VA: 0x1C369D4
	public void set_Schemas(XmlSchemaSet value) { }

	// RVA: 0x1C369DC Offset: 0x1C369DC VA: 0x1C369DC
	internal bool get_CanReportValidity() { }

	// RVA: 0x1C369E4 Offset: 0x1C369E4 VA: 0x1C369E4
	internal bool get_HasSetResolver() { }

	// RVA: 0x1C369EC Offset: 0x1C369EC VA: 0x1C369EC
	internal XmlResolver GetResolver() { }

	// RVA: 0x1C369F4 Offset: 0x1C369F4 VA: 0x1C369F4 Slot: 63
	public virtual void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x1C36B68 Offset: 0x1C36B68 VA: 0x1C36B68 Slot: 29
	internal override bool IsValidChildType(XmlNodeType type) { }

	// RVA: 0x1C36C80 Offset: 0x1C36C80 VA: 0x1C36C80
	private bool HasNodeTypeInPrevSiblings(XmlNodeType nt, XmlNode refNode) { }

	// RVA: 0x1C36D3C Offset: 0x1C36D3C VA: 0x1C36D3C
	private bool HasNodeTypeInNextSiblings(XmlNodeType nt, XmlNode refNode) { }

	// RVA: 0x1C36DA4 Offset: 0x1C36DA4 VA: 0x1C36DA4 Slot: 30
	internal override bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1C36F0C Offset: 0x1C36F0C VA: 0x1C36F0C Slot: 31
	internal override bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	// RVA: 0x1C37008 Offset: 0x1C37008 VA: 0x1C37008
	public XmlAttribute CreateAttribute(string name) { }

	// RVA: 0x1C370D0 Offset: 0x1C370D0 VA: 0x1C370D0
	internal void SetDefaultNamespace(string prefix, string localName, ref string namespaceURI) { }

	// RVA: 0x1C37164 Offset: 0x1C37164 VA: 0x1C37164 Slot: 64
	public virtual XmlCDataSection CreateCDataSection(string data) { }

	// RVA: 0x1C371E0 Offset: 0x1C371E0 VA: 0x1C371E0 Slot: 65
	public virtual XmlComment CreateComment(string data) { }

	// RVA: 0x1C37254 Offset: 0x1C37254 VA: 0x1C37254 Slot: 66
	public virtual XmlDocumentType CreateDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	// RVA: 0x1C373BC Offset: 0x1C373BC VA: 0x1C373BC Slot: 67
	public virtual XmlDocumentFragment CreateDocumentFragment() { }

	// RVA: 0x1C374CC Offset: 0x1C374CC VA: 0x1C374CC
	public XmlElement CreateElement(string name) { }

	// RVA: 0x1C37584 Offset: 0x1C37584 VA: 0x1C37584
	internal void AddDefaultAttributes(XmlElement elem) { }

	// RVA: 0x1C377E8 Offset: 0x1C377E8 VA: 0x1C377E8
	private SchemaElementDecl GetSchemaElementDecl(XmlElement elem) { }

	// RVA: 0x1C378F0 Offset: 0x1C378F0 VA: 0x1C378F0
	private XmlAttribute PrepareDefaultAttribute(SchemaAttDef attdef, string attrPrefix, string attrLocalname, string attrNamespaceURI) { }

	// RVA: 0x1C379F4 Offset: 0x1C379F4 VA: 0x1C379F4 Slot: 68
	public virtual XmlEntityReference CreateEntityReference(string name) { }

	// RVA: 0x1C37B80 Offset: 0x1C37B80 VA: 0x1C37B80 Slot: 69
	public virtual XmlProcessingInstruction CreateProcessingInstruction(string target, string data) { }

	// RVA: 0x1C37BFC Offset: 0x1C37BFC VA: 0x1C37BFC Slot: 70
	public virtual XmlDeclaration CreateXmlDeclaration(string version, string encoding, string standalone) { }

	// RVA: 0x1C37C84 Offset: 0x1C37C84 VA: 0x1C37C84 Slot: 71
	public virtual XmlText CreateTextNode(string text) { }

	// RVA: 0x1C37CF8 Offset: 0x1C37CF8 VA: 0x1C37CF8 Slot: 72
	public virtual XmlSignificantWhitespace CreateSignificantWhitespace(string text) { }

	// RVA: 0x1C37D6C Offset: 0x1C37D6C VA: 0x1C37D6C Slot: 7
	public override XPathNavigator CreateNavigator() { }

	// RVA: 0x1C37D80 Offset: 0x1C37D80 VA: 0x1C37D80 Slot: 73
	protected internal virtual XPathNavigator CreateNavigator(XmlNode node) { }

	// RVA: 0x1C380C8 Offset: 0x1C380C8 VA: 0x1C380C8
	internal static bool IsTextNode(XmlNodeType nt) { }

	// RVA: 0x1C37F08 Offset: 0x1C37F08 VA: 0x1C37F08
	private XmlNode NormalizeText(XmlNode n) { }

	// RVA: 0x1C380EC Offset: 0x1C380EC VA: 0x1C380EC Slot: 74
	public virtual XmlWhitespace CreateWhitespace(string text) { }

	// RVA: 0x1C38160 Offset: 0x1C38160 VA: 0x1C38160
	public XmlAttribute CreateAttribute(string qualifiedName, string namespaceURI) { }

	// RVA: 0x1C3820C Offset: 0x1C3820C VA: 0x1C3820C
	public XmlElement CreateElement(string qualifiedName, string namespaceURI) { }

	// RVA: 0x1C382B8 Offset: 0x1C382B8 VA: 0x1C382B8 Slot: 75
	public virtual XmlElement GetElementById(string elementId) { }

	// RVA: 0x1C38628 Offset: 0x1C38628 VA: 0x1C38628
	private XmlNode ImportNodeInternal(XmlNode node, bool deep) { }

	// RVA: 0x1C38AC0 Offset: 0x1C38AC0 VA: 0x1C38AC0
	private void ImportAttributes(XmlNode fromElem, XmlNode toElem) { }

	// RVA: 0x1C36718 Offset: 0x1C36718 VA: 0x1C36718
	private void ImportChildren(XmlNode fromNode, XmlNode toNode, bool deep) { }

	// RVA: 0x1C358BC Offset: 0x1C358BC VA: 0x1C358BC
	public XmlNameTable get_NameTable() { }

	// RVA: 0x1C38BE0 Offset: 0x1C38BE0 VA: 0x1C38BE0 Slot: 76
	public virtual XmlAttribute CreateAttribute(string prefix, string localName, string namespaceURI) { }

	// RVA: 0x1C38C84 Offset: 0x1C38C84 VA: 0x1C38C84 Slot: 77
	protected internal virtual XmlAttribute CreateDefaultAttribute(string prefix, string localName, string namespaceURI) { }

	// RVA: 0x1C38D10 Offset: 0x1C38D10 VA: 0x1C38D10 Slot: 78
	public virtual XmlElement CreateElement(string prefix, string localName, string namespaceURI) { }

	// RVA: 0x1C38F00 Offset: 0x1C38F00 VA: 0x1C38F00 Slot: 39
	public override bool get_IsReadOnly() { }

	// RVA: 0x1C38F08 Offset: 0x1C38F08 VA: 0x1C38F08
	internal XmlNamedNodeMap get_Entities() { }

	// RVA: 0x1C38FA4 Offset: 0x1C38FA4 VA: 0x1C38FA4
	internal void set_Entities(XmlNamedNodeMap value) { }

	// RVA: 0x1C38FAC Offset: 0x1C38FAC VA: 0x1C38FAC
	internal bool get_IsLoading() { }

	// RVA: 0x1C38FB4 Offset: 0x1C38FB4 VA: 0x1C38FB4
	internal void set_IsLoading(bool value) { }

	// RVA: 0x1C38FC0 Offset: 0x1C38FC0 VA: 0x1C38FC0
	internal bool get_ActualLoadingStatus() { }

	// RVA: 0x1C38FC8 Offset: 0x1C38FC8 VA: 0x1C38FC8 Slot: 79
	public virtual XmlNode ReadNode(XmlReader reader) { }

	// RVA: 0x1C391EC Offset: 0x1C391EC VA: 0x1C391EC
	private XmlTextReader SetupReader(XmlTextReader tr) { }

	// RVA: 0x1C39250 Offset: 0x1C39250 VA: 0x1C39250 Slot: 80
	public virtual void Load(TextReader txtReader) { }

	// RVA: 0x1C39340 Offset: 0x1C39340 VA: 0x1C39340 Slot: 81
	public virtual void Load(XmlReader reader) { }

	// RVA: 0x1C39664 Offset: 0x1C39664 VA: 0x1C39664 Slot: 82
	public virtual void LoadXml(string xml) { }

	// RVA: 0x1C39774 Offset: 0x1C39774 VA: 0x1C39774 Slot: 41
	public override void set_InnerText(string value) { }

	// RVA: 0x1C397F4 Offset: 0x1C397F4 VA: 0x1C397F4 Slot: 42
	public override void set_InnerXml(string value) { }

	// RVA: 0x1C39804 Offset: 0x1C39804 VA: 0x1C39804 Slot: 83
	public virtual void Save(XmlWriter w) { }

	// RVA: 0x1C39A1C Offset: 0x1C39A1C VA: 0x1C39A1C Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1C39A2C Offset: 0x1C39A2C VA: 0x1C39A2C Slot: 46
	public override void WriteContentTo(XmlWriter xw) { }

	// RVA: 0x1C39C9C Offset: 0x1C39C9C VA: 0x1C39C9C Slot: 52
	internal override XmlNodeChangedEventArgs GetEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action) { }

	// RVA: 0x1C39D9C Offset: 0x1C39D9C VA: 0x1C39D9C
	internal XmlNodeChangedEventArgs GetInsertEventArgsForLoad(XmlNode node, XmlNode newParent) { }

	// RVA: 0x1C39E5C Offset: 0x1C39E5C VA: 0x1C39E5C Slot: 53
	internal override void BeforeEvent(XmlNodeChangedEventArgs args) { }

	// RVA: 0x1C39EA8 Offset: 0x1C39EA8 VA: 0x1C39EA8 Slot: 54
	internal override void AfterEvent(XmlNodeChangedEventArgs args) { }

	// RVA: 0x1C39EF4 Offset: 0x1C39EF4 VA: 0x1C39EF4
	internal XmlAttribute GetDefaultAttribute(XmlElement elem, string attrPrefix, string attrLocalname, string attrNamespaceURI) { }

	// RVA: 0x1C3A170 Offset: 0x1C3A170 VA: 0x1C3A170
	internal string get_Version() { }

	// RVA: 0x1C3A198 Offset: 0x1C3A198 VA: 0x1C3A198
	internal string get_Encoding() { }

	// RVA: 0x1C399F4 Offset: 0x1C399F4 VA: 0x1C399F4
	internal string get_Standalone() { }

	// RVA: 0x1C3A1C0 Offset: 0x1C3A1C0 VA: 0x1C3A1C0
	internal XmlEntity GetEntityNode(string name) { }

	// RVA: 0x1C3A304 Offset: 0x1C3A304 VA: 0x1C3A304 Slot: 43
	public override IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1C3A47C Offset: 0x1C3A47C VA: 0x1C3A47C Slot: 44
	public override string get_BaseURI() { }

	// RVA: 0x1C3A484 Offset: 0x1C3A484 VA: 0x1C3A484
	internal void SetBaseURI(string inBaseURI) { }

	// RVA: 0x1C3A48C Offset: 0x1C3A48C VA: 0x1C3A48C Slot: 28
	internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	// RVA: 0x1C3A66C Offset: 0x1C3A66C VA: 0x1C3A66C Slot: 57
	internal override XPathNodeType get_XPNodeType() { }

	// RVA: 0x1C3A674 Offset: 0x1C3A674 VA: 0x1C3A674
	internal bool get_HasEntityReferences() { }

	// RVA: 0x1C3A67C Offset: 0x1C3A67C VA: 0x1C3A67C
	internal XmlAttribute get_NamespaceXml() { }

	// RVA: 0x1C3A730 Offset: 0x1C3A730 VA: 0x1C3A730
	private static void .cctor() { }
}

// Namespace: System.Xml
