// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174853-174923

internal sealed class StringFunctions : ValueQuery // TypeDefIndex: 1753
{
	// Fields
	private Function.FunctionType funcType; // 0x14
	private IList<Query> argList; // 0x18
	private static readonly CompareInfo compareInfo; // 0x0

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24F7304 Offset: 0x24F7304 VA: 0x24F7304
	public void .ctor(Function.FunctionType funcType, IList<Query> argList) { }

	// RVA: 0x24F7628 Offset: 0x24F7628 VA: 0x24F7628
	private void .ctor(StringFunctions other) { }

	// RVA: 0x24F7810 Offset: 0x24F7810 VA: 0x24F7810 Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24F797C Offset: 0x24F797C VA: 0x24F797C Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F03F0 Offset: 0x24F03F0 VA: 0x24F03F0
	internal static string toString(double num) { }

	// RVA: 0x24F0454 Offset: 0x24F0454 VA: 0x24F0454
	internal static string toString(bool b) { }

	// RVA: 0x24F7AF0 Offset: 0x24F7AF0 VA: 0x24F7AF0
	private string toString(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F9358 Offset: 0x24F9358 VA: 0x24F9358 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24F7E7C Offset: 0x24F7E7C VA: 0x24F7E7C
	private string Concat(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F8044 Offset: 0x24F8044 VA: 0x24F8044
	private bool StartsWith(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F8208 Offset: 0x24F8208 VA: 0x24F8208
	private bool Contains(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F83E8 Offset: 0x24F83E8 VA: 0x24F83E8
	private string SubstringBefore(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F860C Offset: 0x24F860C VA: 0x24F860C
	private string SubstringAfter(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F882C Offset: 0x24F882C VA: 0x24F882C
	private string Substring(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F8C40 Offset: 0x24F8C40 VA: 0x24F8C40
	private double StringLength(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F8DD4 Offset: 0x24F8DD4 VA: 0x24F8DD4
	private string Normalize(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F9070 Offset: 0x24F9070 VA: 0x24F9070
	private string Translate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F938C Offset: 0x24F938C VA: 0x24F938C Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24F93EC Offset: 0x24F93EC VA: 0x24F93EC
	private static void .cctor() { }
}

// Namespace: MS.Internal.Xml.XPath
