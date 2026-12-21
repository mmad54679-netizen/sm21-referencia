// namespace: System.Xml
// kind: class
// source: dump.cs lines 177644-177682

internal class HtmlUtf8RawTextWriterIndent : HtmlUtf8RawTextWriter // TypeDefIndex: 1815
{
	// Fields
	private int indentLevel; // 0xBC
	private int endBlockPos; // 0xC0
	private string indentChars; // 0xC8
	private bool newLineOnAttributes; // 0xD0

	// Methods

	// RVA: 0x194B0B4 Offset: 0x194B0B4 VA: 0x194B0B4
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x194B120 Offset: 0x194B120 VA: 0x194B120 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x194B14C Offset: 0x194B14C VA: 0x194B14C Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x194B364 Offset: 0x194B364 VA: 0x194B364 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x194B3F0 Offset: 0x194B3F0 VA: 0x194B3F0 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x194B494 Offset: 0x194B494 VA: 0x194B494 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x194B510 Offset: 0x194B510 VA: 0x194B510 Slot: 48
	protected override void FlushBuffer() { }

	// RVA: 0x194B0F8 Offset: 0x194B0F8 VA: 0x194B0F8
	private void Init(XmlWriterSettings settings) { }

	// RVA: 0x194B310 Offset: 0x194B310 VA: 0x194B310
	private void WriteIndent() { }
}

// Namespace: System.Xml
