// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173210-173251

internal abstract class CacheAxisQuery : BaseAxisQuery // TypeDefIndex: 1704
{
	// Fields
	protected List<XPathNavigator> outputBuffer; // 0x58

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }
	public override int Count { get; }
	public override QueryProps Properties { get; }

	// Methods

	// RVA: 0x24EBA0C Offset: 0x24EBA0C VA: 0x24EBA0C
	public void .ctor(Query qyInput, string name, string prefix, XPathNodeType typeTest) { }

	// RVA: 0x24EBAB0 Offset: 0x24EBAB0 VA: 0x24EBAB0
	protected void .ctor(CacheAxisQuery other) { }

	// RVA: 0x24EBB48 Offset: 0x24EBB48 VA: 0x24EBB48 Slot: 12
	public override void Reset() { }

	// RVA: 0x24EBB50 Offset: 0x24EBB50 VA: 0x24EBB50 Slot: 14
	public override object Evaluate(XPathNodeIterator context) { }

	// RVA: 0x24EBBC8 Offset: 0x24EBBC8 VA: 0x24EBBC8 Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24EBC5C Offset: 0x24EBC5C VA: 0x24EBC5C Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24EBCDC Offset: 0x24EBCDC VA: 0x24EBCDC Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24EBCE4 Offset: 0x24EBCE4 VA: 0x24EBCE4 Slot: 10
	public override int get_Count() { }

	// RVA: 0x24EBD34 Offset: 0x24EBD34 VA: 0x24EBD34 Slot: 17
	public override QueryProps get_Properties() { }
}

// Namespace: MS.Internal.Xml.XPath
