// namespace: System.Data
// kind: class
// source: dump.cs lines 328707-328806

internal sealed class DataTextWriter : XmlWriter // TypeDefIndex: 5439
{
	// Fields
	private XmlWriter _xmltextWriter; // 0x18

	// Properties
	internal Stream BaseStream { get; }
	public override WriteState WriteState { get; }

	// Methods

	// RVA: 0x1F79900 Offset: 0x1F79900 VA: 0x1F79900
	internal static XmlWriter CreateWriter(XmlWriter xw) { }

	// RVA: 0x1F79964 Offset: 0x1F79964 VA: 0x1F79964
	private void .ctor(XmlWriter w) { }

	// RVA: 0x1F79990 Offset: 0x1F79990 VA: 0x1F79990
	internal Stream get_BaseStream() { }

	// RVA: 0x1F79A2C Offset: 0x1F79A2C VA: 0x1F79A2C Slot: 5
	public override void WriteStartDocument() { }

	// RVA: 0x1F79A4C Offset: 0x1F79A4C VA: 0x1F79A4C Slot: 6
	public override void WriteStartDocument(bool standalone) { }

	// RVA: 0x1F79A70 Offset: 0x1F79A70 VA: 0x1F79A70 Slot: 7
	public override void WriteEndDocument() { }

	// RVA: 0x1F79A90 Offset: 0x1F79A90 VA: 0x1F79A90 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1F79AB0 Offset: 0x1F79AB0 VA: 0x1F79AB0 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F79AD0 Offset: 0x1F79AD0 VA: 0x1F79AD0 Slot: 10
	public override void WriteEndElement() { }

	// RVA: 0x1F79AF0 Offset: 0x1F79AF0 VA: 0x1F79AF0 Slot: 11
	public override void WriteFullEndElement() { }

	// RVA: 0x1F79B10 Offset: 0x1F79B10 VA: 0x1F79B10 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1F79B30 Offset: 0x1F79B30 VA: 0x1F79B30 Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1F79B54 Offset: 0x1F79B54 VA: 0x1F79B54 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1F79B78 Offset: 0x1F79B78 VA: 0x1F79B78 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x1F79B9C Offset: 0x1F79B9C VA: 0x1F79B9C Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x1F79BC0 Offset: 0x1F79BC0 VA: 0x1F79BC0 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1F79BE4 Offset: 0x1F79BE4 VA: 0x1F79BE4 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1F79C08 Offset: 0x1F79C08 VA: 0x1F79C08 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1F79C2C Offset: 0x1F79C2C VA: 0x1F79C2C Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x1F79C50 Offset: 0x1F79C50 VA: 0x1F79C50 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1F79C74 Offset: 0x1F79C74 VA: 0x1F79C74 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1F79C98 Offset: 0x1F79C98 VA: 0x1F79C98 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1F79CBC Offset: 0x1F79CBC VA: 0x1F79CBC Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x1F79CE0 Offset: 0x1F79CE0 VA: 0x1F79CE0 Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x1F79D04 Offset: 0x1F79D04 VA: 0x1F79D04 Slot: 26
	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	// RVA: 0x1F79D28 Offset: 0x1F79D28 VA: 0x1F79D28 Slot: 27
	public override WriteState get_WriteState() { }

	// RVA: 0x1F79D4C Offset: 0x1F79D4C VA: 0x1F79D4C Slot: 28
	public override void Close() { }

	// RVA: 0x1F79D70 Offset: 0x1F79D70 VA: 0x1F79D70 Slot: 29
	public override void Flush() { }

	// RVA: 0x1F79D94 Offset: 0x1F79D94 VA: 0x1F79D94 Slot: 30
	public override string LookupPrefix(string ns) { }
}

// Namespace: System.Data
