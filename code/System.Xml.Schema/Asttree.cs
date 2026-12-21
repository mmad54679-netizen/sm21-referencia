// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193626-193664

internal class Asttree // TypeDefIndex: 2126
{
	// Fields
	private ArrayList fAxisArray; // 0x10
	private string xpathexpr; // 0x18
	private bool isField; // 0x20
	private XmlNamespaceManager nsmgr; // 0x28

	// Properties
	internal ArrayList SubtreeArray { get; }

	// Methods

	// RVA: 0x194EAD8 Offset: 0x194EAD8 VA: 0x194EAD8
	internal ArrayList get_SubtreeArray() { }

	// RVA: 0x194EAE0 Offset: 0x194EAE0 VA: 0x194EAE0
	public void .ctor(string xPath, bool isField, XmlNamespaceManager nsmgr) { }

	// RVA: 0x194F340 Offset: 0x194F340 VA: 0x194F340
	private static bool IsNameTest(Axis ast) { }

	// RVA: 0x194F374 Offset: 0x194F374 VA: 0x194F374
	internal static bool IsAttribute(Axis ast) { }

	// RVA: 0x194F3A8 Offset: 0x194F3A8 VA: 0x194F3A8
	private static bool IsDescendantOrSelf(Axis ast) { }

	// RVA: 0x194F3E8 Offset: 0x194F3E8 VA: 0x194F3E8
	internal static bool IsSelf(Axis ast) { }

	// RVA: 0x194EB34 Offset: 0x194EB34 VA: 0x194EB34
	public void CompileXPath(string xPath, bool isField, XmlNamespaceManager nsmgr) { }

	// RVA: 0x194F428 Offset: 0x194F428 VA: 0x194F428
	private void SetURN(Axis axis, XmlNamespaceManager nsmgr) { }
}

// Namespace: System.Xml.Schema
