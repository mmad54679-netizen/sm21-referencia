// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173630-173672

internal sealed class EmptyQuery : Query // TypeDefIndex: 1716
{
	// Properties
	public override int CurrentPosition { get; }
	public override int Count { get; }
	public override QueryProps Properties { get; }
	public override XPathResultType StaticType { get; }
	public override XPathNavigator Current { get; }

	// Methods

	// RVA: 0x24ED758 Offset: 0x24ED758 VA: 0x24ED758 Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24ED760 Offset: 0x24ED760 VA: 0x24ED760 Slot: 6
	public override XPathNodeIterator Clone() { }

	// RVA: 0x24ED764 Offset: 0x24ED764 VA: 0x24ED764 Slot: 14
	public override object Evaluate(XPathNodeIterator context) { }

	// RVA: 0x24ED768 Offset: 0x24ED768 VA: 0x24ED768 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24ED770 Offset: 0x24ED770 VA: 0x24ED770 Slot: 10
	public override int get_Count() { }

	// RVA: 0x24ED778 Offset: 0x24ED778 VA: 0x24ED778 Slot: 17
	public override QueryProps get_Properties() { }

	// RVA: 0x24ED780 Offset: 0x24ED780 VA: 0x24ED780 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24ED788 Offset: 0x24ED788 VA: 0x24ED788 Slot: 12
	public override void Reset() { }

	// RVA: 0x24ED78C Offset: 0x24ED78C VA: 0x24ED78C Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24ED794 Offset: 0x24ED794 VA: 0x24ED794
	public void .ctor() { }
}

// Namespace: MS.Internal.Xml.XPath
