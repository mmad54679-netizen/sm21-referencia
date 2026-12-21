// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174577-174607

internal sealed class PrecedingQuery : BaseAxisQuery // TypeDefIndex: 1743
{
	// Fields
	private XPathNodeIterator workIterator; // 0x58
	private ClonableStack<XPathNavigator> ancestorStk; // 0x60

	// Properties
	public override QueryProps Properties { get; }

	// Methods

	// RVA: 0x24F5470 Offset: 0x24F5470 VA: 0x24F5470
	public void .ctor(Query qyInput, string name, string prefix, XPathNodeType typeTest) { }

	// RVA: 0x24F5510 Offset: 0x24F5510 VA: 0x24F5510
	private void .ctor(PrecedingQuery other) { }

	// RVA: 0x24F55A4 Offset: 0x24F55A4 VA: 0x24F55A4 Slot: 12
	public override void Reset() { }

	// RVA: 0x24F561C Offset: 0x24F561C VA: 0x24F561C Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24F587C Offset: 0x24F587C VA: 0x24F587C Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24F58DC Offset: 0x24F58DC VA: 0x24F58DC Slot: 17
	public override QueryProps get_Properties() { }
}

// Namespace: MS.Internal.Xml.XPath
