// namespace: System.Xml.XPath
// kind: class
// source: dump.cs lines 189815-189858

public class XPathDocument // TypeDefIndex: 2022
{
	// Fields
	private XPathNode[] pageText; // 0x10
	private XPathNode[] pageRoot; // 0x18
	private XPathNode[] pageXmlNmsp; // 0x20
	private int idxText; // 0x28
	private int idxRoot; // 0x2C
	private int idxXmlNmsp; // 0x30
	private XmlNameTable nameTable; // 0x38
	private bool hasLineInfo; // 0x40
	private Dictionary<XPathNodeRef, XPathNodeRef> mapNmsp; // 0x48
	private Dictionary<string, XPathNodeRef> idValueMap; // 0x50

	// Properties
	internal XmlNameTable NameTable { get; }
	internal bool HasLineInfo { get; }

	// Methods

	// RVA: 0x1AB13F8 Offset: 0x1AB13F8 VA: 0x1AB13F8
	internal XmlNameTable get_NameTable() { }

	// RVA: 0x1AB1400 Offset: 0x1AB1400 VA: 0x1AB1400
	internal bool get_HasLineInfo() { }

	// RVA: 0x1AB1408 Offset: 0x1AB1408 VA: 0x1AB1408
	internal int GetCollapsedTextNode(out XPathNode[] pageText) { }

	// RVA: 0x1AB1418 Offset: 0x1AB1418 VA: 0x1AB1418
	internal int GetRootNode(out XPathNode[] pageRoot) { }

	// RVA: 0x1AB1428 Offset: 0x1AB1428 VA: 0x1AB1428
	internal int GetXmlNamespaceNode(out XPathNode[] pageXmlNmsp) { }

	// RVA: 0x1AB1438 Offset: 0x1AB1438 VA: 0x1AB1438
	internal int LookupNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp) { }

	// RVA: 0x1AB1510 Offset: 0x1AB1510 VA: 0x1AB1510
	internal int LookupIdElement(string id, out XPathNode[] pageElem) { }
}

// Namespace: System.Xml.XPath
[Serializable]
