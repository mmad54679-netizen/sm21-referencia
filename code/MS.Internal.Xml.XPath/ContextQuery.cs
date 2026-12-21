// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173493-173541

internal class ContextQuery : Query // TypeDefIndex: 1711
{
	// Fields
	protected XPathNavigator contextNode; // 0x18

	// Properties
	public override XPathNavigator Current { get; }
	public override XPathResultType StaticType { get; }
	public override int CurrentPosition { get; }
	public override int Count { get; }
	public override QueryProps Properties { get; }

	// Methods

	// RVA: 0x24EA77C Offset: 0x24EA77C VA: 0x24EA77C
	public void .ctor() { }

	// RVA: 0x24EA7A8 Offset: 0x24EA7A8 VA: 0x24EA7A8
	protected void .ctor(ContextQuery other) { }

	// RVA: 0x24ECE80 Offset: 0x24ECE80 VA: 0x24ECE80 Slot: 12
	public override void Reset() { }

	// RVA: 0x24ECE88 Offset: 0x24ECE88 VA: 0x24ECE88 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24ECE90 Offset: 0x24ECE90 VA: 0x24ECE90 Slot: 14
	public override object Evaluate(XPathNodeIterator context) { }

	// RVA: 0x24ECED4 Offset: 0x24ECED4 VA: 0x24ECED4 Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24ECEF8 Offset: 0x24ECEF8 VA: 0x24ECEF8 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24ECF58 Offset: 0x24ECF58 VA: 0x24ECF58 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24ECF60 Offset: 0x24ECF60 VA: 0x24ECF60 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24ECF68 Offset: 0x24ECF68 VA: 0x24ECF68 Slot: 10
	public override int get_Count() { }

	// RVA: 0x24ECF70 Offset: 0x24ECF70 VA: 0x24ECF70 Slot: 17
	public override QueryProps get_Properties() { }
}

// Namespace: MS.Internal.Xml.XPath
