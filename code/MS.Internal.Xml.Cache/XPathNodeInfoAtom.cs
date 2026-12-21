// namespace: MS.Internal.Xml.Cache
// kind: class
// source: dump.cs lines 176144-176209

internal sealed class XPathNodeInfoAtom // TypeDefIndex: 1781
{
	// Fields
	private string localName; // 0x10
	private string namespaceUri; // 0x18
	private string prefix; // 0x20
	private string baseUri; // 0x28
	private XPathNode[] pageParent; // 0x30
	private XPathNode[] pageSibling; // 0x38
	private XPathNode[] pageSimilar; // 0x40
	private XPathDocument doc; // 0x48
	private int lineNumBase; // 0x50
	private int linePosBase; // 0x54
	private XPathNodePageInfo pageInfo; // 0x58

	// Properties
	public XPathNodePageInfo PageInfo { get; }
	public string LocalName { get; }
	public string NamespaceUri { get; }
	public string Prefix { get; }
	public string BaseUri { get; }
	public XPathNode[] SiblingPage { get; }
	public XPathNode[] SimilarElementPage { get; }
	public XPathNode[] ParentPage { get; }
	public XPathDocument Document { get; }
	public int LineNumberBase { get; }
	public int LinePositionBase { get; }

	// Methods

	// RVA: 0x24EA6B8 Offset: 0x24EA6B8 VA: 0x24EA6B8
	public XPathNodePageInfo get_PageInfo() { }

	// RVA: 0x24EA6C0 Offset: 0x24EA6C0 VA: 0x24EA6C0
	public string get_LocalName() { }

	// RVA: 0x24EA6C8 Offset: 0x24EA6C8 VA: 0x24EA6C8
	public string get_NamespaceUri() { }

	// RVA: 0x24EA6D0 Offset: 0x24EA6D0 VA: 0x24EA6D0
	public string get_Prefix() { }

	// RVA: 0x24EA6D8 Offset: 0x24EA6D8 VA: 0x24EA6D8
	public string get_BaseUri() { }

	// RVA: 0x24EA6E0 Offset: 0x24EA6E0 VA: 0x24EA6E0
	public XPathNode[] get_SiblingPage() { }

	// RVA: 0x24EA6E8 Offset: 0x24EA6E8 VA: 0x24EA6E8
	public XPathNode[] get_SimilarElementPage() { }

	// RVA: 0x24EA6F0 Offset: 0x24EA6F0 VA: 0x24EA6F0
	public XPathNode[] get_ParentPage() { }

	// RVA: 0x24EA6F8 Offset: 0x24EA6F8 VA: 0x24EA6F8
	public XPathDocument get_Document() { }

	// RVA: 0x24EA700 Offset: 0x24EA700 VA: 0x24EA700
	public int get_LineNumberBase() { }

	// RVA: 0x24EA708 Offset: 0x24EA708 VA: 0x24EA708
	public int get_LinePositionBase() { }
}

// Namespace: System
[AttributeUsageAttribute] // RVA: 0xD9D780 Offset: 0xD9D780 VA: 0xD9D780
