// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175423-175498

internal sealed class XPathScanner // TypeDefIndex: 1766
{
	// Fields
	private string xpathExpr; // 0x10
	private int xpathExprIndex; // 0x18
	private XPathScanner.LexKind kind; // 0x1C
	private char currentChar; // 0x20
	private string name; // 0x28
	private string prefix; // 0x30
	private string stringValue; // 0x38
	private double numberValue; // 0x40
	private bool canBeFunction; // 0x48
	private XmlCharType xmlCharType; // 0x50

	// Properties
	public string SourceText { get; }
	private char CurerntChar { get; }
	public XPathScanner.LexKind Kind { get; }
	public string Name { get; }
	public string Prefix { get; }
	public string StringValue { get; }
	public double NumberValue { get; }
	public bool CanBeFunction { get; }

	// Methods

	// RVA: 0x1EF1318 Offset: 0x1EF1318 VA: 0x1EF1318
	public void .ctor(string xpathExpr) { }

	// RVA: 0x1EF17C0 Offset: 0x1EF17C0 VA: 0x1EF17C0
	public string get_SourceText() { }

	// RVA: 0x1EF17C8 Offset: 0x1EF17C8 VA: 0x1EF17C8
	private char get_CurerntChar() { }

	// RVA: 0x1EF13D0 Offset: 0x1EF13D0 VA: 0x1EF13D0
	private bool NextChar() { }

	// RVA: 0x1EF17D0 Offset: 0x1EF17D0 VA: 0x1EF17D0
	public XPathScanner.LexKind get_Kind() { }

	// RVA: 0x1EF17D8 Offset: 0x1EF17D8 VA: 0x1EF17D8
	public string get_Name() { }

	// RVA: 0x1EF17E0 Offset: 0x1EF17E0 VA: 0x1EF17E0
	public string get_Prefix() { }

	// RVA: 0x1EF17E8 Offset: 0x1EF17E8 VA: 0x1EF17E8
	public string get_StringValue() { }

	// RVA: 0x1EF17F0 Offset: 0x1EF17F0 VA: 0x1EF17F0
	public double get_NumberValue() { }

	// RVA: 0x1EF17F8 Offset: 0x1EF17F8 VA: 0x1EF17F8
	public bool get_CanBeFunction() { }

	// RVA: 0x1EF1800 Offset: 0x1EF1800 VA: 0x1EF1800
	private void SkipSpace() { }

	// RVA: 0x1EF1430 Offset: 0x1EF1430 VA: 0x1EF1430
	public bool NextLex() { }

	// RVA: 0x1EF19E0 Offset: 0x1EF19E0 VA: 0x1EF19E0
	private double ScanNumber() { }

	// RVA: 0x1EF1840 Offset: 0x1EF1840 VA: 0x1EF1840
	private double ScanFraction() { }

	// RVA: 0x1EF1908 Offset: 0x1EF1908 VA: 0x1EF1908
	private string ScanString() { }

	// RVA: 0x1EF1AD0 Offset: 0x1EF1AD0 VA: 0x1EF1AD0
	private string ScanName() { }
}

// Namespace: 
