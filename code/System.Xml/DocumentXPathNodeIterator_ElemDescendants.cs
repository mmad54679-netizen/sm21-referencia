// namespace: System.Xml
// kind: class
// source: dump.cs lines 184642-184677

internal abstract class DocumentXPathNodeIterator_ElemDescendants : XPathNodeIterator // TypeDefIndex: 1920
{
	// Fields
	private DocumentXPathNavigator nav; // 0x18
	private int level; // 0x20
	private int position; // 0x24

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }

	// Methods

	// RVA: 0x1EFA858 Offset: 0x1EFA858 VA: 0x1EFA858
	internal void .ctor(DocumentXPathNavigator nav) { }

	// RVA: 0x1EFA8F4 Offset: 0x1EFA8F4 VA: 0x1EFA8F4
	internal void .ctor(DocumentXPathNodeIterator_ElemDescendants other) { }

	// RVA: -1 Offset: -1 Slot: 12
	protected abstract bool Match(XmlNode node);

	// RVA: 0x1EFB24C Offset: 0x1EFB24C VA: 0x1EFB24C Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x1EFB254 Offset: 0x1EFB254 VA: 0x1EFB254 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x1EFB25C Offset: 0x1EFB25C VA: 0x1EFB25C
	protected void SetPosition(int pos) { }

	// RVA: 0x1EFABC4 Offset: 0x1EFABC4 VA: 0x1EFABC4 Slot: 7
	public override bool MoveNext() { }
}

// Namespace: System.Xml
