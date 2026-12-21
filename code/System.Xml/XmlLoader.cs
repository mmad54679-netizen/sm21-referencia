// namespace: System.Xml
// kind: class
// source: dump.cs lines 186304-186395

internal class XmlLoader // TypeDefIndex: 1947
{
	// Fields
	private XmlDocument doc; // 0x10
	private XmlReader reader; // 0x18
	private bool preserveWhitespace; // 0x20

	// Methods

	// RVA: 0x1C39090 Offset: 0x1C39090 VA: 0x1C39090
	public void .ctor() { }

	// RVA: 0x1C39434 Offset: 0x1C39434 VA: 0x1C39434
	internal void Load(XmlDocument doc, XmlReader reader, bool preserveWhitespace) { }

	// RVA: 0x1C45214 Offset: 0x1C45214 VA: 0x1C45214
	private void LoadDocSequence(XmlDocument parentDoc) { }

	// RVA: 0x1C39098 Offset: 0x1C39098 VA: 0x1C39098
	internal XmlNode ReadCurrentNode(XmlDocument doc, XmlReader reader) { }

	// RVA: 0x1C45284 Offset: 0x1C45284 VA: 0x1C45284
	private XmlNode LoadNode(bool skipOverWhitespace) { }

	// RVA: 0x1C45834 Offset: 0x1C45834 VA: 0x1C45834
	private XmlAttribute LoadAttributeNode() { }

	// RVA: 0x1C461C8 Offset: 0x1C461C8 VA: 0x1C461C8
	private XmlAttribute LoadDefaultAttribute() { }

	// RVA: 0x1C46368 Offset: 0x1C46368 VA: 0x1C46368
	private void LoadAttributeValue(XmlNode parent, bool direct) { }

	// RVA: 0x1C45B68 Offset: 0x1C45B68 VA: 0x1C45B68
	private XmlEntityReference LoadEntityReferenceNode(bool direct) { }

	// RVA: 0x1C45D58 Offset: 0x1C45D58 VA: 0x1C45D58
	private XmlDeclaration LoadDeclarationNode() { }

	// RVA: 0x1C45F04 Offset: 0x1C45F04 VA: 0x1C45F04
	private XmlDocumentType LoadDocumentTypeNode() { }

	// RVA: 0x1C46658 Offset: 0x1C46658 VA: 0x1C46658
	private XmlNode LoadNodeDirect() { }

	// RVA: 0x1C47460 Offset: 0x1C47460 VA: 0x1C47460
	private XmlAttribute LoadAttributeNodeDirect() { }

	// RVA: 0x1C3AFD0 Offset: 0x1C3AFD0 VA: 0x1C3AFD0
	internal void ParseDocumentType(XmlDocumentType dtNode) { }

	// RVA: 0x1C475A8 Offset: 0x1C475A8 VA: 0x1C475A8
	private void ParseDocumentType(XmlDocumentType dtNode, bool bUseResolver, XmlResolver resolver) { }

	// RVA: 0x1C46A74 Offset: 0x1C46A74 VA: 0x1C46A74
	private void LoadDocumentType(IDtdInfo dtdInfo, XmlDocumentType dtNode) { }

	// RVA: 0x1C479F8 Offset: 0x1C479F8 VA: 0x1C479F8
	private XmlParserContext GetContext(XmlNode node) { }

	// RVA: 0x1C3A994 Offset: 0x1C3A994 VA: 0x1C3A994
	internal XmlNamespaceManager ParsePartialContent(XmlNode parentNode, string innerxmltext, XmlNodeType nt) { }

	// RVA: 0x1C3D918 Offset: 0x1C3D918 VA: 0x1C3D918
	internal void LoadInnerXmlElement(XmlElement node, string innerxmltext) { }

	// RVA: 0x1C48730 Offset: 0x1C48730 VA: 0x1C48730
	internal void LoadInnerXmlAttribute(XmlAttribute node, string innerxmltext) { }

	// RVA: 0x1C48490 Offset: 0x1C48490 VA: 0x1C48490
	private void RemoveDuplicateNamespace(XmlElement elem, XmlNamespaceManager mgr, bool fCheckElemAttrs) { }

	// RVA: 0x1C48738 Offset: 0x1C48738 VA: 0x1C48738
	private string EntitizeName(string name) { }

	// RVA: 0x1C41EFC Offset: 0x1C41EFC VA: 0x1C41EFC
	internal void ExpandEntity(XmlEntity ent) { }

	// RVA: 0x1C421FC Offset: 0x1C421FC VA: 0x1C421FC
	internal void ExpandEntityReference(XmlEntityReference eref) { }

	// RVA: 0x1C48228 Offset: 0x1C48228 VA: 0x1C48228
	private XmlReader CreateInnerXmlReader(string xmlFragment, XmlNodeType nt, XmlParserContext context, XmlDocument doc) { }

	// RVA: 0x1C35198 Offset: 0x1C35198 VA: 0x1C35198
	internal static void ParseXmlDeclarationValue(string strValue, out string version, out string encoding, out string standalone) { }

	// RVA: 0x1C460AC Offset: 0x1C460AC VA: 0x1C460AC
	internal static Exception UnexpectedNodeType(XmlNodeType nodetype) { }
}

// Namespace: System.Xml
