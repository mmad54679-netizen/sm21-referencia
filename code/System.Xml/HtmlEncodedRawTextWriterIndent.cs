// namespace: System.Xml
// kind: class
// source: dump.cs lines 177503-177544

internal class HtmlEncodedRawTextWriterIndent : HtmlEncodedRawTextWriter // TypeDefIndex: 1812
{
	// Fields
	private int indentLevel; // 0xEC
	private int endBlockPos; // 0xF0
	private string indentChars; // 0xF8
	private bool newLineOnAttributes; // 0x100

	// Methods

	// RVA: 0x1F07610 Offset: 0x1F07610 VA: 0x1F07610
	public void .ctor(TextWriter writer, XmlWriterSettings settings) { }

	// RVA: 0x1F07688 Offset: 0x1F07688 VA: 0x1F07688
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x1F076D8 Offset: 0x1F076D8 VA: 0x1F076D8 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1F07700 Offset: 0x1F07700 VA: 0x1F07700 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F07930 Offset: 0x1F07930 VA: 0x1F07930 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1F079B8 Offset: 0x1F079B8 VA: 0x1F079B8 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F07A58 Offset: 0x1F07A58 VA: 0x1F07A58 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1F07AD0 Offset: 0x1F07AD0 VA: 0x1F07AD0 Slot: 48
	protected override void FlushBuffer() { }

	// RVA: 0x1F07660 Offset: 0x1F07660 VA: 0x1F07660
	private void Init(XmlWriterSettings settings) { }

	// RVA: 0x1F078DC Offset: 0x1F078DC VA: 0x1F078DC
	private void WriteIndent() { }
}

// Namespace: System.Xml
