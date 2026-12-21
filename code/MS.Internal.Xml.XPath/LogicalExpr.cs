// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174097-174226

internal sealed class LogicalExpr : ValueQuery // TypeDefIndex: 1730
{
	// Fields
	private Operator.Op op; // 0x14
	private Query opnd1; // 0x18
	private Query opnd2; // 0x20
	private static readonly LogicalExpr.cmpXslt[][] CompXsltE; // 0x0
	private static readonly LogicalExpr.cmpXslt[][] CompXsltO; // 0x8

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24F0678 Offset: 0x24F0678 VA: 0x24F0678
	public void .ctor(Operator.Op op, Query opnd1, Query opnd2) { }

	// RVA: 0x24F06BC Offset: 0x24F06BC VA: 0x24F06BC
	private void .ctor(LogicalExpr other) { }

	// RVA: 0x24F0714 Offset: 0x24F0714 VA: 0x24F0714 Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24F0768 Offset: 0x24F0768 VA: 0x24F0768 Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F0CE8 Offset: 0x24F0CE8 VA: 0x24F0CE8
	private static bool cmpQueryQueryE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F0F54 Offset: 0x24F0F54 VA: 0x24F0F54
	private static bool cmpQueryQueryO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F1224 Offset: 0x24F1224 VA: 0x24F1224
	private static bool cmpQueryNumber(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F13A4 Offset: 0x24F13A4 VA: 0x24F13A4
	private static bool cmpQueryStringE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F14F0 Offset: 0x24F14F0 VA: 0x24F14F0
	private static bool cmpQueryStringO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F16AC Offset: 0x24F16AC VA: 0x24F16AC
	private static bool cmpRtfQueryE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F1870 Offset: 0x24F1870 VA: 0x24F1870
	private static bool cmpRtfQueryO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F19CC Offset: 0x24F19CC VA: 0x24F19CC
	private static bool cmpQueryBoolE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F1AEC Offset: 0x24F1AEC VA: 0x24F1AEC
	private static bool cmpQueryBoolO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F1AD4 Offset: 0x24F1AD4 VA: 0x24F1AD4
	private static bool cmpBoolBoolE(Operator.Op op, bool n1, bool n2) { }

	// RVA: 0x24F1C58 Offset: 0x24F1C58 VA: 0x24F1C58
	private static bool cmpBoolBoolE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F1D54 Offset: 0x24F1D54 VA: 0x24F1D54
	private static bool cmpBoolBoolO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F1EA0 Offset: 0x24F1EA0 VA: 0x24F1EA0
	private static bool cmpBoolNumberE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F1FA8 Offset: 0x24F1FA8 VA: 0x24F1FA8
	private static bool cmpBoolNumberO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F20F0 Offset: 0x24F20F0 VA: 0x24F20F0
	private static bool cmpBoolStringE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F21E4 Offset: 0x24F21E4 VA: 0x24F21E4
	private static bool cmpRtfBoolE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F22C0 Offset: 0x24F22C0 VA: 0x24F22C0
	private static bool cmpBoolStringO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F2404 Offset: 0x24F2404 VA: 0x24F2404
	private static bool cmpRtfBoolO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F11B4 Offset: 0x24F11B4 VA: 0x24F11B4
	private static bool cmpNumberNumber(Operator.Op op, double n1, double n2) { }

	// RVA: 0x24F1654 Offset: 0x24F1654 VA: 0x24F1654
	private static bool cmpNumberNumberO(Operator.Op op, double n1, double n2) { }

	// RVA: 0x24F252C Offset: 0x24F252C VA: 0x24F252C
	private static bool cmpNumberNumber(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F267C Offset: 0x24F267C VA: 0x24F267C
	private static bool cmpStringNumber(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F27C8 Offset: 0x24F27C8 VA: 0x24F27C8
	private static bool cmpRtfNumber(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F14B4 Offset: 0x24F14B4 VA: 0x24F14B4
	private static bool cmpStringStringE(Operator.Op op, string n1, string n2) { }

	// RVA: 0x24F28F4 Offset: 0x24F28F4 VA: 0x24F28F4
	private static bool cmpStringStringE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F29C0 Offset: 0x24F29C0 VA: 0x24F29C0
	private static bool cmpRtfStringE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F2A78 Offset: 0x24F2A78 VA: 0x24F2A78
	private static bool cmpRtfRtfE(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F2B1C Offset: 0x24F2B1C VA: 0x24F2B1C
	private static bool cmpStringStringO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F2C40 Offset: 0x24F2C40 VA: 0x24F2C40
	private static bool cmpRtfStringO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F2D48 Offset: 0x24F2D48 VA: 0x24F2D48
	private static bool cmpRtfRtfO(Operator.Op op, object val1, object val2) { }

	// RVA: 0x24F2E30 Offset: 0x24F2E30 VA: 0x24F2E30 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24F17BC Offset: 0x24F17BC VA: 0x24F17BC
	private static string Rtf(object o) { }

	// RVA: 0x24F2E90 Offset: 0x24F2E90 VA: 0x24F2E90 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24F2E98 Offset: 0x24F2E98 VA: 0x24F2E98
	private static void .cctor() { }
}

// Namespace: 
