// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173285-173334

internal abstract class CacheOutputQuery : Query // TypeDefIndex: 1706
{
	// Fields
	internal Query input; // 0x18
	protected List<XPathNavigator> outputBuffer; // 0x20

	// Properties
	public override XPathNavigator Current { get; }
	public override XPathResultType StaticType { get; }
	public override int CurrentPosition { get; }
	public override int Count { get; }
	public override QueryProps Properties { get; }

	// Methods

	// RVA: 0x24EC510 Offset: 0x24EC510 VA: 0x24EC510
	public void .ctor(Query input) { }

	// RVA: 0x24EC5A0 Offset: 0x24EC5A0 VA: 0x24EC5A0
	protected void .ctor(CacheOutputQuery other) { }

	// RVA: 0x24EC64C Offset: 0x24EC64C VA: 0x24EC64C Slot: 12
	public override void Reset() { }

	// RVA: 0x24EC654 Offset: 0x24EC654 VA: 0x24EC654 Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24EC678 Offset: 0x24EC678 VA: 0x24EC678 Slot: 14
	public override object Evaluate(XPathNodeIterator context) { }

	// RVA: 0x24EC6FC Offset: 0x24EC6FC VA: 0x24EC6FC Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24EC790 Offset: 0x24EC790 VA: 0x24EC790 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24EC810 Offset: 0x24EC810 VA: 0x24EC810 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24EC818 Offset: 0x24EC818 VA: 0x24EC818 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24EC820 Offset: 0x24EC820 VA: 0x24EC820 Slot: 10
	public override int get_Count() { }

	// RVA: 0x24EC870 Offset: 0x24EC870 VA: 0x24EC870 Slot: 17
	public override QueryProps get_Properties() { }
}

// Namespace: MS.Internal.Xml.XPath
