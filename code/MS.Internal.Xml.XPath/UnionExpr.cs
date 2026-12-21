// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174924-174981

internal sealed class UnionExpr : Query // TypeDefIndex: 1754
{
	// Fields
	internal Query qy1; // 0x18
	internal Query qy2; // 0x20
	private bool advance1; // 0x28
	private bool advance2; // 0x29
	private XPathNavigator currentNode; // 0x30
	private XPathNavigator nextNode; // 0x38

	// Properties
	public override XPathResultType StaticType { get; }
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }

	// Methods

	// RVA: 0x24F69F4 Offset: 0x24F69F4 VA: 0x24F69F4
	public void .ctor(Query query1, Query query2) { }

	// RVA: 0x24F947C Offset: 0x24F947C VA: 0x24F947C
	private void .ctor(UnionExpr other) { }

	// RVA: 0x24F9514 Offset: 0x24F9514 VA: 0x24F9514 Slot: 12
	public override void Reset() { }

	// RVA: 0x24F9568 Offset: 0x24F9568 VA: 0x24F9568 Slot: 13
	public override void SetXsltContext(XsltContext xsltContext) { }

	// RVA: 0x24F95BC Offset: 0x24F95BC VA: 0x24F95BC Slot: 14
	public override object Evaluate(XPathNodeIterator context) { }

	// RVA: 0x24F962C Offset: 0x24F962C VA: 0x24F962C
	private XPathNavigator ProcessSamePosition(XPathNavigator result) { }

	// RVA: 0x24F9640 Offset: 0x24F9640 VA: 0x24F9640
	private XPathNavigator ProcessBeforePosition(XPathNavigator res1, XPathNavigator res2) { }

	// RVA: 0x24F9654 Offset: 0x24F9654 VA: 0x24F9654
	private XPathNavigator ProcessAfterPosition(XPathNavigator res1, XPathNavigator res2) { }

	// RVA: 0x24F9668 Offset: 0x24F9668 VA: 0x24F9668 Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24F975C Offset: 0x24F975C VA: 0x24F975C Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24F9764 Offset: 0x24F9764 VA: 0x24F9764 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24F97C4 Offset: 0x24F97C4 VA: 0x24F97C4 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24F97CC Offset: 0x24F97CC VA: 0x24F97CC Slot: 9
	public override int get_CurrentPosition() { }
}

// Namespace: MS.Internal.Xml.XPath
