// namespace: System.Xml
// kind: class
// source: dump.cs lines 179365-179447

internal class XmlEncodedRawTextWriterIndent : XmlEncodedRawTextWriter // TypeDefIndex: 1853
{
	// Fields
	protected int indentLevel; // 0xC0
	protected bool newLineOnAttributes; // 0xC4
	protected string indentChars; // 0xC8
	protected bool mixedContent; // 0xD0
	private BitStack mixedContentStack; // 0xD8
	protected ConformanceLevel conformanceLevel; // 0xE0

	// Methods

	// RVA: 0x1C41748 Offset: 0x1C41748 VA: 0x1C41748
	public void .ctor(TextWriter writer, XmlWriterSettings settings) { }

	// RVA: 0x1C4187C Offset: 0x1C4187C VA: 0x1C4187C
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x1C418A8 Offset: 0x1C418A8 VA: 0x1C418A8 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1C41960 Offset: 0x1C41960 VA: 0x1C41960 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C419D8 Offset: 0x1C419D8 VA: 0x1C419D8 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1C41A34 Offset: 0x1C41A34 VA: 0x1C41A34 Slot: 39
	internal override void OnRootElement(ConformanceLevel currentConformanceLevel) { }

	// RVA: 0x1C41A3C Offset: 0x1C41A3C VA: 0x1C41A3C Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C41AC8 Offset: 0x1C41AC8 VA: 0x1C41AC8 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C41B54 Offset: 0x1C41B54 VA: 0x1C41B54 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1C41B9C Offset: 0x1C41B9C VA: 0x1C41B9C Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1C41BA8 Offset: 0x1C41BA8 VA: 0x1C41BA8 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x1C41BEC Offset: 0x1C41BEC VA: 0x1C41BEC Slot: 16
	public override void WriteProcessingInstruction(string target, string text) { }

	// RVA: 0x1C41C40 Offset: 0x1C41C40 VA: 0x1C41C40 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1C41C4C Offset: 0x1C41C4C VA: 0x1C41C4C Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1C41C58 Offset: 0x1C41C58 VA: 0x1C41C58 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1C41C64 Offset: 0x1C41C64 VA: 0x1C41C64 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1C41C70 Offset: 0x1C41C70 VA: 0x1C41C70 Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x1C41C7C Offset: 0x1C41C7C VA: 0x1C41C7C Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1C41C88 Offset: 0x1C41C88 VA: 0x1C41C88 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1C41C94 Offset: 0x1C41C94 VA: 0x1C41C94 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x1C41CA0 Offset: 0x1C41CA0 VA: 0x1C41CA0 Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x1C41774 Offset: 0x1C41774 VA: 0x1C41774
	private void Init(XmlWriterSettings settings) { }

	// RVA: 0x1C41914 Offset: 0x1C41914 VA: 0x1C41914
	private void WriteIndent() { }
}

// Namespace: System.Xml
