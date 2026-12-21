// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174649-174707

internal abstract class Query : ResetableIterator // TypeDefIndex: 1746
{
	// Properties
	public override int Count { get; }
	public abstract XPathResultType StaticType { get; }
	public virtual QueryProps Properties { get; }

	// Methods

	// RVA: 0x24EADC4 Offset: 0x24EADC4 VA: 0x24EADC4
	public void .ctor() { }

	// RVA: 0x24EADF0 Offset: 0x24EADF0 VA: 0x24EADF0
	protected void .ctor(Query other) { }

	// RVA: 0x24F5950 Offset: 0x24F5950 VA: 0x24F5950 Slot: 7
	public override bool MoveNext() { }

	// RVA: 0x24F5978 Offset: 0x24F5978 VA: 0x24F5978 Slot: 10
	public override int get_Count() { }

	// RVA: 0x24F5A58 Offset: 0x24F5A58 VA: 0x24F5A58 Slot: 13
	public virtual void SetXsltContext(XsltContext context) { }

	// RVA: -1 Offset: -1 Slot: 14
	public abstract object Evaluate(XPathNodeIterator nodeIterator);

	// RVA: -1 Offset: -1 Slot: 15
	public abstract XPathNavigator Advance();

	// RVA: -1 Offset: -1 Slot: 16
	public abstract XPathResultType get_StaticType();

	// RVA: 0x24F58E4 Offset: 0x24F58E4 VA: 0x24F58E4 Slot: 17
	public virtual QueryProps get_Properties() { }

	// RVA: 0x24EAE28 Offset: 0x24EAE28 VA: 0x24EAE28
	public static Query Clone(Query input) { }

	// RVA: 0x24EC878 Offset: 0x24EC878 VA: 0x24EC878
	protected static XPathNodeIterator Clone(XPathNodeIterator input) { }

	// RVA: 0x24EC014 Offset: 0x24EC014 VA: 0x24EC014
	protected static XPathNavigator Clone(XPathNavigator input) { }

	// RVA: 0x24ED590 Offset: 0x24ED590 VA: 0x24ED590
	public bool Insert(List<XPathNavigator> buffer, XPathNavigator nav) { }

	// RVA: 0x24F5A5C Offset: 0x24F5A5C VA: 0x24F5A5C
	private static int GetMedian(int l, int r) { }

	// RVA: 0x24EC398 Offset: 0x24EC398 VA: 0x24EC398
	public static XmlNodeOrder CompareNodes(XPathNavigator l, XPathNavigator r) { }

	// RVA: 0x24F021C Offset: 0x24F021C VA: 0x24F021C
	protected XPathResultType GetXPathType(object value) { }
}

// Namespace: MS.Internal.Xml.XPath
