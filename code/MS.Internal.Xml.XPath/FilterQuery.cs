// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173753-173793

internal sealed class FilterQuery : BaseAxisQuery // TypeDefIndex: 1719
{
	// Fields
	private Query cond; // 0x58
	private bool noPosition; // 0x60

	// Properties
	public Query Condition { get; }
	public override QueryProps Properties { get; }

	// Methods

	// RVA: 0x24EE080 Offset: 0x24EE080 VA: 0x24EE080
	public void .ctor(Query qyParent, Query cond, bool noPosition) { }

	// RVA: 0x24EE0BC Offset: 0x24EE0BC VA: 0x24EE0BC
	private void .ctor(FilterQuery other) { }

	// RVA: 0x24EE0FC Offset: 0x24EE0FC VA: 0x24EE0FC Slot: 12
	public override void Reset() { }

	// RVA: 0x24EE148 Offset: 0x24EE148 VA: 0x24EE148
	public Query get_Condition() { }

	// RVA: 0x24EE150 Offset: 0x24EE150 VA: 0x24EE150 Slot: 13
	public override void SetXsltContext(XsltContext input) { }

	// RVA: 0x24EE23C Offset: 0x24EE23C VA: 0x24EE23C Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24EE298 Offset: 0x24EE298 VA: 0x24EE298
	internal bool EvaluatePredicate() { }

	// RVA: 0x24EE410 Offset: 0x24EE410 VA: 0x24EE410 Slot: 17
	public override QueryProps get_Properties() { }

	// RVA: 0x24EE444 Offset: 0x24EE444 VA: 0x24EE444 Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
