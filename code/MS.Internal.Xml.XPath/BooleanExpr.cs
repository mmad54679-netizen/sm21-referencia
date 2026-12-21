// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173132-173163

internal sealed class BooleanExpr : ValueQuery // TypeDefIndex: 1702
{
	// Fields
	private Query opnd1; // 0x18
	private Query opnd2; // 0x20
	private bool isOr; // 0x28

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24EB0DC Offset: 0x24EB0DC VA: 0x24EB0DC
	public void .ctor(Operator.Op op, Query opnd1, Query opnd2) { }

	// RVA: 0x24EB278 Offset: 0x24EB278 VA: 0x24EB278
	private void .ctor(BooleanExpr other) { }

	// RVA: 0x24EB308 Offset: 0x24EB308 VA: 0x24EB308 Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24EB35C Offset: 0x24EB35C VA: 0x24EB35C Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24EB43C Offset: 0x24EB43C VA: 0x24EB43C Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24EB49C Offset: 0x24EB49C VA: 0x24EB49C Slot: 16
	public override XPathResultType get_StaticType() { }
}

// Namespace: MS.Internal.Xml.XPath
