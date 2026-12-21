// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173164-173209

internal sealed class BooleanFunctions : ValueQuery // TypeDefIndex: 1703
{
	// Fields
	private Query arg; // 0x18
	private Function.FunctionType funcType; // 0x20

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24EB234 Offset: 0x24EB234 VA: 0x24EB234
	public void .ctor(Function.FunctionType funcType, Query arg) { }

	// RVA: 0x24EB4A4 Offset: 0x24EB4A4 VA: 0x24EB4A4
	private void .ctor(BooleanFunctions other) { }

	// RVA: 0x24EB4F0 Offset: 0x24EB4F0 VA: 0x24EB4F0 Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24EB50C Offset: 0x24EB50C VA: 0x24EB50C Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24EB8F8 Offset: 0x24EB8F8 VA: 0x24EB8F8
	internal static bool toBoolean(double number) { }

	// RVA: 0x24EB984 Offset: 0x24EB984 VA: 0x24EB984
	internal static bool toBoolean(string str) { }

	// RVA: 0x24EB648 Offset: 0x24EB648 VA: 0x24EB648
	internal bool toBoolean(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24EB9A4 Offset: 0x24EB9A4 VA: 0x24EB9A4 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24EB788 Offset: 0x24EB788 VA: 0x24EB788
	private bool Not(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24EB82C Offset: 0x24EB82C VA: 0x24EB82C
	private bool Lang(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24EB9AC Offset: 0x24EB9AC VA: 0x24EB9AC Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
