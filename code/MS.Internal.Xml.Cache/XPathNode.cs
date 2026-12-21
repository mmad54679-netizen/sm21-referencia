// namespace: MS.Internal.Xml.Cache
// kind: struct
// source: dump.cs lines 175914-176032

internal struct XPathNode // TypeDefIndex: 1777
{
	// Fields
	private XPathNodeInfoAtom info; // 0x0
	private ushort idxSibling; // 0x8
	private ushort idxParent; // 0xA
	private ushort idxSimilar; // 0xC
	private ushort posOffset; // 0xE
	private uint props; // 0x10
	private string value; // 0x18

	// Properties
	public XPathNodeType NodeType { get; }
	public string Prefix { get; }
	public string LocalName { get; }
	public string Name { get; }
	public string NamespaceUri { get; }
	public XPathDocument Document { get; }
	public string BaseUri { get; }
	public int LineNumber { get; }
	public int LinePosition { get; }
	public int CollapsedLinePosition { get; }
	public XPathNodePageInfo PageInfo { get; }
	public bool IsXmlNamespaceNode { get; }
	public bool HasSibling { get; }
	public bool HasCollapsedText { get; }
	public bool HasAttribute { get; }
	public bool HasContentChild { get; }
	public bool HasElementChild { get; }
	public bool IsAttrNmsp { get; }
	public bool IsText { get; }
	public bool HasNamespaceDecls { get; }
	public string Value { get; }

	// Methods

	// RVA: 0xF5BFE4 Offset: 0xF5BFE4 VA: 0xF5BFE4
	public XPathNodeType get_NodeType() { }

	// RVA: 0xF5BFF0 Offset: 0xF5BFF0 VA: 0xF5BFF0
	public string get_Prefix() { }

	// RVA: 0xF5C00C Offset: 0xF5C00C VA: 0xF5C00C
	public string get_LocalName() { }

	// RVA: 0xF5C028 Offset: 0xF5C028 VA: 0xF5C028
	public string get_Name() { }

	// RVA: 0xF5C030 Offset: 0xF5C030 VA: 0xF5C030
	public string get_NamespaceUri() { }

	// RVA: 0xF5C04C Offset: 0xF5C04C VA: 0xF5C04C
	public XPathDocument get_Document() { }

	// RVA: 0xF5C068 Offset: 0xF5C068 VA: 0xF5C068
	public string get_BaseUri() { }

	// RVA: 0xF5C084 Offset: 0xF5C084 VA: 0xF5C084
	public int get_LineNumber() { }

	// RVA: 0xF5C0AC Offset: 0xF5C0AC VA: 0xF5C0AC
	public int get_LinePosition() { }

	// RVA: 0xF5C0D0 Offset: 0xF5C0D0 VA: 0xF5C0D0
	public int get_CollapsedLinePosition() { }

	// RVA: 0xF5C0FC Offset: 0xF5C0FC VA: 0xF5C0FC
	public XPathNodePageInfo get_PageInfo() { }

	// RVA: 0xF5C118 Offset: 0xF5C118 VA: 0xF5C118
	public int GetRoot(out XPathNode[] pageNode) { }

	// RVA: 0xF5C120 Offset: 0xF5C120 VA: 0xF5C120
	public int GetParent(out XPathNode[] pageNode) { }

	// RVA: 0xF5C144 Offset: 0xF5C144 VA: 0xF5C144
	public int GetSibling(out XPathNode[] pageNode) { }

	// RVA: 0xF5C168 Offset: 0xF5C168 VA: 0xF5C168
	public int GetSimilarElement(out XPathNode[] pageNode) { }

	// RVA: 0xF5C18C Offset: 0xF5C18C VA: 0xF5C18C
	public bool NameMatch(string localName, string namespaceName) { }

	// RVA: 0xF5C194 Offset: 0xF5C194 VA: 0xF5C194
	public bool ElementMatch(string localName, string namespaceName) { }

	// RVA: 0xF5C19C Offset: 0xF5C19C VA: 0xF5C19C
	public bool get_IsXmlNamespaceNode() { }

	// RVA: 0xF5C1A4 Offset: 0xF5C1A4 VA: 0xF5C1A4
	public bool get_HasSibling() { }

	// RVA: 0xF5C1B4 Offset: 0xF5C1B4 VA: 0xF5C1B4
	public bool get_HasCollapsedText() { }

	// RVA: 0xF5C1C0 Offset: 0xF5C1C0 VA: 0xF5C1C0
	public bool get_HasAttribute() { }

	// RVA: 0xF5C1CC Offset: 0xF5C1CC VA: 0xF5C1CC
	public bool get_HasContentChild() { }

	// RVA: 0xF5C1D8 Offset: 0xF5C1D8 VA: 0xF5C1D8
	public bool get_HasElementChild() { }

	// RVA: 0xF5C1E4 Offset: 0xF5C1E4 VA: 0xF5C1E4
	public bool get_IsAttrNmsp() { }

	// RVA: 0xF5C1FC Offset: 0xF5C1FC VA: 0xF5C1FC
	public bool get_IsText() { }

	// RVA: 0xF5C204 Offset: 0xF5C204 VA: 0xF5C204
	public bool get_HasNamespaceDecls() { }

	// RVA: 0xF5C210 Offset: 0xF5C210 VA: 0xF5C210
	public string get_Value() { }
}

// Namespace: MS.Internal.Xml.Cache
