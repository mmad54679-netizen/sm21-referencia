// namespace: System.Xml
// kind: class
// source: dump.cs lines 187801-187825

internal class ReaderPositionInfo : PositionInfo // TypeDefIndex: 1971
{
	// Fields
	private IXmlLineInfo lineInfo; // 0x10

	// Properties
	public override int LineNumber { get; }
	public override int LinePosition { get; }

	// Methods

	// RVA: 0x194C244 Offset: 0x194C244 VA: 0x194C244
	public void .ctor(IXmlLineInfo lineInfo) { }

	// RVA: 0x194D034 Offset: 0x194D034 VA: 0x194D034 Slot: 7
	public override bool HasLineInfo() { }

	// RVA: 0x194D0E4 Offset: 0x194D0E4 VA: 0x194D0E4 Slot: 8
	public override int get_LineNumber() { }

	// RVA: 0x194D198 Offset: 0x194D198 VA: 0x194D198 Slot: 9
	public override int get_LinePosition() { }
}

// Namespace: System.Xml
