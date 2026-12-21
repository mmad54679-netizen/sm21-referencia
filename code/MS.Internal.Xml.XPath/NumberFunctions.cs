// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174353-174404

internal sealed class NumberFunctions : ValueQuery // TypeDefIndex: 1736
{
	// Fields
	private Query arg; // 0x18
	private Function.FunctionType ftype; // 0x20

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24F434C Offset: 0x24F434C VA: 0x24F434C
	public void .ctor(Function.FunctionType ftype, Query arg) { }

	// RVA: 0x24F4390 Offset: 0x24F4390 VA: 0x24F4390
	private void .ctor(NumberFunctions other) { }

	// RVA: 0x24F43DC Offset: 0x24F43DC VA: 0x24F43DC Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24F1C44 Offset: 0x24F1C44 VA: 0x24F1C44
	internal static double Number(bool arg) { }

	// RVA: 0x24F114C Offset: 0x24F114C VA: 0x24F114C
	internal static double Number(string arg) { }

	// RVA: 0x24F43F8 Offset: 0x24F43F8 VA: 0x24F43F8 Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F44DC Offset: 0x24F44DC VA: 0x24F44DC
	private double Number(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F473C Offset: 0x24F473C VA: 0x24F473C
	private double Sum(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F47BC Offset: 0x24F47BC VA: 0x24F47BC
	private double Floor(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F4888 Offset: 0x24F4888 VA: 0x24F4888
	private double Ceiling(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F4954 Offset: 0x24F4954 VA: 0x24F4954
	private double Round(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F49F8 Offset: 0x24F49F8 VA: 0x24F49F8 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24F4A00 Offset: 0x24F4A00 VA: 0x24F4A00 Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
