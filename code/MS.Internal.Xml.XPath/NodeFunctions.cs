// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174321-174352

internal sealed class NodeFunctions : ValueQuery // TypeDefIndex: 1735
{
	// Fields
	private Query arg; // 0x18
	private Function.FunctionType funcType; // 0x20
	private XsltContext xsltContext; // 0x28

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24F3EF8 Offset: 0x24F3EF8 VA: 0x24F3EF8
	public void .ctor(Function.FunctionType funcType, Query arg) { }

	// RVA: 0x24F3F3C Offset: 0x24F3F3C VA: 0x24F3F3C Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24F3FB0 Offset: 0x24F3FB0 VA: 0x24F3FB0
	private XPathNavigator EvaluateArg(XPathNodeIterator context) { }

	// RVA: 0x24F4014 Offset: 0x24F4014 VA: 0x24F4014 Slot: 14
	public override object Evaluate(XPathNodeIterator context) { }

	// RVA: 0x24F4218 Offset: 0x24F4218 VA: 0x24F4218 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24F42B0 Offset: 0x24F42B0 VA: 0x24F42B0 Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
