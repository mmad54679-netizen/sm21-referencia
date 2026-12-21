// namespace: MS.Internal.Xml.Cache
// kind: class
// source: dump.cs lines 176059-176118

internal abstract class XPathNodeHelper // TypeDefIndex: 1779
{
	// Methods

	// RVA: 0x24E85F4 Offset: 0x24E85F4 VA: 0x24E85F4
	public static int GetLocalNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp) { }

	// RVA: 0x24E8664 Offset: 0x24E8664 VA: 0x24E8664
	public static int GetInScopeNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp) { }

	// RVA: 0x24E81F8 Offset: 0x24E81F8 VA: 0x24E81F8
	public static bool GetFirstAttribute(ref XPathNode[] pageNode, ref int idxNode) { }

	// RVA: 0x24E825C Offset: 0x24E825C VA: 0x24E825C
	public static bool GetNextAttribute(ref XPathNode[] pageNode, ref int idxNode) { }

	// RVA: 0x24E8A30 Offset: 0x24E8A30 VA: 0x24E8A30
	public static bool GetContentChild(ref XPathNode[] pageNode, ref int idxNode) { }

	// RVA: 0x24E8900 Offset: 0x24E8900 VA: 0x24E8900
	public static bool GetContentSibling(ref XPathNode[] pageNode, ref int idxNode) { }

	// RVA: 0x24E8B4C Offset: 0x24E8B4C VA: 0x24E8B4C
	public static bool GetParent(ref XPathNode[] pageNode, ref int idxNode) { }

	// RVA: 0x24EA24C Offset: 0x24EA24C VA: 0x24EA24C
	public static int GetLocation(XPathNode[] pageNode, int idxNode) { }

	// RVA: 0x24E8E98 Offset: 0x24E8E98 VA: 0x24E8E98
	public static bool GetElementChild(ref XPathNode[] pageNode, ref int idxNode, string localName, string namespaceName) { }

	// RVA: 0x24E9048 Offset: 0x24E9048 VA: 0x24E9048
	public static bool GetElementSibling(ref XPathNode[] pageNode, ref int idxNode, string localName, string namespaceName) { }

	// RVA: 0x24E91E8 Offset: 0x24E91E8 VA: 0x24E91E8
	public static bool GetContentChild(ref XPathNode[] pageNode, ref int idxNode, XPathNodeType typ) { }

	// RVA: 0x24E9368 Offset: 0x24E9368 VA: 0x24E9368
	public static bool GetContentSibling(ref XPathNode[] pageNode, ref int idxNode, XPathNodeType typ) { }

	// RVA: 0x24E83A0 Offset: 0x24E83A0 VA: 0x24E83A0
	public static bool GetAttribute(ref XPathNode[] pageNode, ref int idxNode, string localName, string namespaceName) { }

	// RVA: 0x24E968C Offset: 0x24E968C VA: 0x24E968C
	public static bool GetElementFollowing(ref XPathNode[] pageCurrent, ref int idxCurrent, XPathNode[] pageEnd, int idxEnd, string localName, string namespaceName) { }

	// RVA: 0x24E9B90 Offset: 0x24E9B90 VA: 0x24E9B90
	public static bool GetContentFollowing(ref XPathNode[] pageCurrent, ref int idxCurrent, XPathNode[] pageEnd, int idxEnd, XPathNodeType typ) { }

	// RVA: 0x24E7BF0 Offset: 0x24E7BF0 VA: 0x24E7BF0
	public static bool GetTextFollowing(ref XPathNode[] pageCurrent, ref int idxCurrent, XPathNode[] pageEnd, int idxEnd) { }

	// RVA: 0x24E7B54 Offset: 0x24E7B54 VA: 0x24E7B54
	public static bool GetNonDescendant(ref XPathNode[] pageNode, ref int idxNode) { }

	// RVA: 0x24EA654 Offset: 0x24EA654 VA: 0x24EA654
	private static void GetChild(ref XPathNode[] pageNode, ref int idxNode) { }
}

// Namespace: MS.Internal.Xml.Cache
