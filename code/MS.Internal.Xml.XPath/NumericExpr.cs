// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174405-174439

internal sealed class NumericExpr : ValueQuery // TypeDefIndex: 1737
{
	// Fields
	private Operator.Op op; // 0x14
	private Query opnd1; // 0x18
	private Query opnd2; // 0x20

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24F4A60 Offset: 0x24F4A60 VA: 0x24F4A60
	public void .ctor(Operator.Op op, Query opnd1, Query opnd2) { }

	// RVA: 0x24F4B7C Offset: 0x24F4B7C VA: 0x24F4B7C
	private void .ctor(NumericExpr other) { }

	// RVA: 0x24F4BD4 Offset: 0x24F4BD4 VA: 0x24F4BD4 Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24F4C28 Offset: 0x24F4C28 VA: 0x24F4C28 Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F4D24 Offset: 0x24F4D24 VA: 0x24F4D24
	private static double GetValue(Operator.Op op, double n1, double n2) { }

	// RVA: 0x24F4D70 Offset: 0x24F4D70 VA: 0x24F4D70 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24F4D78 Offset: 0x24F4D78 VA: 0x24F4D78 Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
