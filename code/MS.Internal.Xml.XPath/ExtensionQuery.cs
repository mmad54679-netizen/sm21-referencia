// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173673-173721

internal abstract class ExtensionQuery : Query // TypeDefIndex: 1717
{
	// Fields
	protected string prefix; // 0x18
	protected string name; // 0x20
	protected XsltContext xsltContext; // 0x28
	private ResetableIterator queryIterator; // 0x30

	// Properties
	public override XPathNavigator Current { get; }
	public override int CurrentPosition { get; }
	protected string QName { get; }
	public override int Count { get; }
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24ED7C0 Offset: 0x24ED7C0 VA: 0x24ED7C0
	public void .ctor(string prefix, string name) { }

	// RVA: 0x24ED800 Offset: 0x24ED800 VA: 0x24ED800
	protected void .ctor(ExtensionQuery other) { }

	// RVA: 0x24ED8D4 Offset: 0x24ED8D4 VA: 0x24ED8D4 Slot: 12
	public override void Reset() { }

	// RVA: 0x24ED8EC Offset: 0x24ED8EC VA: 0x24ED8EC Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24ED990 Offset: 0x24ED990 VA: 0x24ED990 Slot: 15
	public override XPathNavigator Advance() { }

	// RVA: 0x24EDA30 Offset: 0x24EDA30 VA: 0x24EDA30 Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24EDA48 Offset: 0x24EDA48 VA: 0x24EDA48
	protected object ProcessResult(object value) { }

	// RVA: 0x24EDF8C Offset: 0x24EDF8C VA: 0x24EDF8C
	protected string get_QName() { }

	// RVA: 0x24EE004 Offset: 0x24EE004 VA: 0x24EE004 Slot: 10
	public override int get_Count() { }

	// RVA: 0x24EE020 Offset: 0x24EE020 VA: 0x24EE020 Slot: 16
	public override XPathResultType get_StaticType() { }
}

// Namespace: MS.Internal.Xml.XPath
