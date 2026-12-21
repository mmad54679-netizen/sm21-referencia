// namespace: System.Xml
// kind: class
// source: dump.cs lines 182547-182627

internal class XmlUtf8RawTextWriterIndent : XmlUtf8RawTextWriter // TypeDefIndex: 1888
{
	// Fields
	protected int indentLevel; // 0x90
	protected bool newLineOnAttributes; // 0x94
	protected string indentChars; // 0x98
	protected bool mixedContent; // 0xA0
	private BitStack mixedContentStack; // 0xA8
	protected ConformanceLevel conformanceLevel; // 0xB0

	// Methods

	// RVA: 0x18C8F84 Offset: 0x18C8F84 VA: 0x18C8F84
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x18C90B8 Offset: 0x18C90B8 VA: 0x18C90B8 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x18C9170 Offset: 0x18C9170 VA: 0x18C9170 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x18C91E8 Offset: 0x18C91E8 VA: 0x18C91E8 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x18C9244 Offset: 0x18C9244 VA: 0x18C9244 Slot: 39
	internal override void OnRootElement(ConformanceLevel currentConformanceLevel) { }

	// RVA: 0x18C924C Offset: 0x18C924C VA: 0x18C924C Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x18C92D8 Offset: 0x18C92D8 VA: 0x18C92D8 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x18C9364 Offset: 0x18C9364 VA: 0x18C9364 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x18C93AC Offset: 0x18C93AC VA: 0x18C93AC Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x18C93B8 Offset: 0x18C93B8 VA: 0x18C93B8 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x18C93FC Offset: 0x18C93FC VA: 0x18C93FC Slot: 16
	public override void WriteProcessingInstruction(string target, string text) { }

	// RVA: 0x18C9450 Offset: 0x18C9450 VA: 0x18C9450 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x18C945C Offset: 0x18C945C VA: 0x18C945C Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x18C9468 Offset: 0x18C9468 VA: 0x18C9468 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x18C9474 Offset: 0x18C9474 VA: 0x18C9474 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x18C9480 Offset: 0x18C9480 VA: 0x18C9480 Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x18C948C Offset: 0x18C948C VA: 0x18C948C Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x18C9498 Offset: 0x18C9498 VA: 0x18C9498 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x18C94A4 Offset: 0x18C94A4 VA: 0x18C94A4 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x18C94B0 Offset: 0x18C94B0 VA: 0x18C94B0 Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x18C8FB0 Offset: 0x18C8FB0 VA: 0x18C8FB0
	private void Init(XmlWriterSettings settings) { }

	// RVA: 0x18C9124 Offset: 0x18C9124 VA: 0x18C9124
	private void WriteIndent() { }
}

// Namespace: System.Xml
[ObsoleteAttribute] // RVA: 0xD9D8C4 Offset: 0xD9D8C4 VA: 0xD9D8C4
