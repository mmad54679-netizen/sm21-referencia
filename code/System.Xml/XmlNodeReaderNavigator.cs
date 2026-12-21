// namespace: System.Xml
// kind: class
// source: dump.cs lines 186965-187164

internal class XmlNodeReaderNavigator // TypeDefIndex: 1957
{
	// Fields
	private XmlNode curNode; // 0x10
	private XmlNode elemNode; // 0x18
	private XmlNode logNode; // 0x20
	private int attrIndex; // 0x28
	private int logAttrIndex; // 0x2C
	private XmlNameTable nameTable; // 0x30
	private XmlDocument doc; // 0x38
	private int nAttrInd; // 0x40
	private int nDeclarationAttrCount; // 0x44
	private int nDocTypeAttrCount; // 0x48
	private int nLogLevel; // 0x4C
	private int nLogAttrInd; // 0x50
	private bool bLogOnAttrVal; // 0x54
	private bool bCreatedOnAttribute; // 0x55
	internal XmlNodeReaderNavigator.VirtualAttribute[] decNodeAttributes; // 0x58
	internal XmlNodeReaderNavigator.VirtualAttribute[] docTypeNodeAttributes; // 0x60
	private bool bOnAttrVal; // 0x68

	// Properties
	public XmlNodeType NodeType { get; }
	public string NamespaceURI { get; }
	public string Name { get; }
	public string LocalName { get; }
	internal bool CreatedOnAttribute { get; }
	public string Prefix { get; }
	public string Value { get; }
	public string BaseURI { get; }
	public XmlSpace XmlSpace { get; }
	public string XmlLang { get; }
	public bool IsEmptyElement { get; }
	public bool IsDefault { get; }
	public IXmlSchemaInfo SchemaInfo { get; }
	public XmlNameTable NameTable { get; }
	public int AttributeCount { get; }
	private bool IsOnDeclOrDocType { get; }
	public XmlDocument Document { get; }

	// Methods

	// RVA: 0x1E74108 Offset: 0x1E74108 VA: 0x1E74108
	public void .ctor(XmlNode node) { }

	// RVA: 0x1E758EC Offset: 0x1E758EC VA: 0x1E758EC
	public XmlNodeType get_NodeType() { }

	// RVA: 0x1E7460C Offset: 0x1E7460C VA: 0x1E7460C
	public string get_NamespaceURI() { }

	// RVA: 0x1E74354 Offset: 0x1E74354 VA: 0x1E74354
	public string get_Name() { }

	// RVA: 0x1E744CC Offset: 0x1E744CC VA: 0x1E744CC
	public string get_LocalName() { }

	// RVA: 0x1E77B0C Offset: 0x1E77B0C VA: 0x1E77B0C
	internal bool get_CreatedOnAttribute() { }

	// RVA: 0x1E77AE8 Offset: 0x1E77AE8 VA: 0x1E77AE8
	private bool IsLocalNameEmpty(XmlNodeType nt) { }

	// RVA: 0x1E746BC Offset: 0x1E746BC VA: 0x1E746BC
	public string get_Prefix() { }

	// RVA: 0x1E74758 Offset: 0x1E74758 VA: 0x1E74758
	public string get_Value() { }

	// RVA: 0x1E749EC Offset: 0x1E749EC VA: 0x1E749EC
	public string get_BaseURI() { }

	// RVA: 0x1E74C50 Offset: 0x1E74C50 VA: 0x1E74C50
	public XmlSpace get_XmlSpace() { }

	// RVA: 0x1E74D00 Offset: 0x1E74D00 VA: 0x1E74D00
	public string get_XmlLang() { }

	// RVA: 0x1E74A44 Offset: 0x1E74A44 VA: 0x1E74A44
	public bool get_IsEmptyElement() { }

	// RVA: 0x1E74B24 Offset: 0x1E74B24 VA: 0x1E74B24
	public bool get_IsDefault() { }

	// RVA: 0x1E74D6C Offset: 0x1E74D6C VA: 0x1E74D6C
	public IXmlSchemaInfo get_SchemaInfo() { }

	// RVA: 0x1E77C8C Offset: 0x1E77C8C VA: 0x1E77C8C
	public XmlNameTable get_NameTable() { }

	// RVA: 0x1E74DC8 Offset: 0x1E74DC8 VA: 0x1E74DC8
	public int get_AttributeCount() { }

	// RVA: 0x1E77D9C Offset: 0x1E77D9C VA: 0x1E77D9C
	private void CheckIndexCondition(int attributeIndex) { }

	// RVA: 0x1E77B14 Offset: 0x1E77B14 VA: 0x1E77B14
	private void InitDecAttr() { }

	// RVA: 0x1E77E38 Offset: 0x1E77E38 VA: 0x1E77E38
	public string GetDeclarationAttr(XmlDeclaration decl, string name) { }

	// RVA: 0x1E77F08 Offset: 0x1E77F08 VA: 0x1E77F08
	public string GetDeclarationAttr(int i) { }

	// RVA: 0x1E77F68 Offset: 0x1E77F68 VA: 0x1E77F68
	public int GetDecAttrInd(string name) { }

	// RVA: 0x1E77C94 Offset: 0x1E77C94 VA: 0x1E77C94
	private void InitDocTypeAttr() { }

	// RVA: 0x1E7800C Offset: 0x1E7800C VA: 0x1E7800C
	public string GetDocumentTypeAttr(XmlDocumentType docType, string name) { }

	// RVA: 0x1E780B4 Offset: 0x1E780B4 VA: 0x1E780B4
	public string GetDocumentTypeAttr(int i) { }

	// RVA: 0x1E78114 Offset: 0x1E78114 VA: 0x1E78114
	public int GetDocTypeAttrInd(string name) { }

	// RVA: 0x1E781B8 Offset: 0x1E781B8 VA: 0x1E781B8
	private string GetAttributeFromElement(XmlElement elem, string name) { }

	// RVA: 0x1E74F60 Offset: 0x1E74F60 VA: 0x1E74F60
	public string GetAttribute(string name) { }

	// RVA: 0x1E78200 Offset: 0x1E78200 VA: 0x1E78200
	private string GetAttributeFromElement(XmlElement elem, string name, string ns) { }

	// RVA: 0x1E7519C Offset: 0x1E7519C VA: 0x1E7519C
	public string GetAttribute(string name, string ns) { }

	// RVA: 0x1E75400 Offset: 0x1E75400 VA: 0x1E75400
	public string GetAttribute(int attributeIndex) { }

	// RVA: 0x1E75F30 Offset: 0x1E75F30 VA: 0x1E75F30
	public void LogMove(int level) { }

	// RVA: 0x1E75960 Offset: 0x1E75960 VA: 0x1E75960
	public void RollBackMove(ref int level) { }

	// RVA: 0x1E7824C Offset: 0x1E7824C VA: 0x1E7824C
	private bool get_IsOnDeclOrDocType() { }

	// RVA: 0x1E75F54 Offset: 0x1E75F54 VA: 0x1E75F54
	public void ResetToAttribute(ref int level) { }

	// RVA: 0x1E756B4 Offset: 0x1E756B4 VA: 0x1E756B4
	public void ResetMove(ref int level, ref XmlNodeType nt) { }

	// RVA: 0x1E75884 Offset: 0x1E75884 VA: 0x1E75884
	public bool MoveToAttribute(string name) { }

	// RVA: 0x1E783E8 Offset: 0x1E783E8 VA: 0x1E783E8
	private bool MoveToAttributeFromElement(XmlElement elem, string name, string ns) { }

	// RVA: 0x1E78288 Offset: 0x1E78288 VA: 0x1E78288
	public bool MoveToAttribute(string name, string namespaceURI) { }

	// RVA: 0x1E75B7C Offset: 0x1E75B7C VA: 0x1E75B7C
	public void MoveToAttribute(int attributeIndex) { }

	// RVA: 0x1E75FEC Offset: 0x1E75FEC VA: 0x1E75FEC
	public bool MoveToNextAttribute(ref int level) { }

	// RVA: 0x1E76838 Offset: 0x1E76838 VA: 0x1E76838
	public bool MoveToParent() { }

	// RVA: 0x1E7661C Offset: 0x1E7661C VA: 0x1E7661C
	public bool MoveToFirstChild() { }

	// RVA: 0x1E784AC Offset: 0x1E784AC VA: 0x1E784AC
	private bool MoveToNextSibling(XmlNode node) { }

	// RVA: 0x1E767EC Offset: 0x1E767EC VA: 0x1E767EC
	public bool MoveToNext() { }

	// RVA: 0x1E762A0 Offset: 0x1E762A0 VA: 0x1E762A0
	public bool MoveToElement() { }

	// RVA: 0x1E76BE8 Offset: 0x1E76BE8 VA: 0x1E76BE8
	public string LookupNamespace(string prefix) { }

	// RVA: 0x1E7799C Offset: 0x1E7799C VA: 0x1E7799C
	internal string DefaultLookupNamespace(string prefix) { }

	// RVA: 0x1E775A4 Offset: 0x1E775A4 VA: 0x1E775A4
	internal string LookupPrefix(string namespaceName) { }

	// RVA: 0x1E77134 Offset: 0x1E77134 VA: 0x1E77134
	internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x1E76F58 Offset: 0x1E76F58 VA: 0x1E76F58
	public bool ReadAttributeValue(ref int level, ref bool bResolveEntity, ref XmlNodeType nt) { }

	// RVA: 0x1E78504 Offset: 0x1E78504 VA: 0x1E78504
	public XmlDocument get_Document() { }
}

// Namespace: 
