// namespace: System.Xml
// kind: class
// source: dump.cs lines 178916-179024

internal class XmlAsyncCheckWriter : XmlWriter // TypeDefIndex: 1850
{
	// Fields
	private readonly XmlWriter coreWriter; // 0x18
	private Task lastTask; // 0x20

	// Properties
	public override WriteState WriteState { get; }

	// Methods

	// RVA: 0x1AB7B70 Offset: 0x1AB7B70 VA: 0x1AB7B70
	public void .ctor(XmlWriter writer) { }

	// RVA: 0x1AB7BFC Offset: 0x1AB7BFC VA: 0x1AB7BFC
	private void CheckAsync() { }

	// RVA: 0x1AB7CA4 Offset: 0x1AB7CA4 VA: 0x1AB7CA4 Slot: 5
	public override void WriteStartDocument() { }

	// RVA: 0x1AB7CD8 Offset: 0x1AB7CD8 VA: 0x1AB7CD8 Slot: 6
	public override void WriteStartDocument(bool standalone) { }

	// RVA: 0x1AB7D14 Offset: 0x1AB7D14 VA: 0x1AB7D14 Slot: 7
	public override void WriteEndDocument() { }

	// RVA: 0x1AB7D48 Offset: 0x1AB7D48 VA: 0x1AB7D48 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1AB7DAC Offset: 0x1AB7DAC VA: 0x1AB7DAC Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1AB7E00 Offset: 0x1AB7E00 VA: 0x1AB7E00 Slot: 10
	public override void WriteEndElement() { }

	// RVA: 0x1AB7E34 Offset: 0x1AB7E34 VA: 0x1AB7E34 Slot: 11
	public override void WriteFullEndElement() { }

	// RVA: 0x1AB7E68 Offset: 0x1AB7E68 VA: 0x1AB7E68 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1AB7EBC Offset: 0x1AB7EBC VA: 0x1AB7EBC Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1AB7EF4 Offset: 0x1AB7EF4 VA: 0x1AB7EF4 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1AB7F34 Offset: 0x1AB7F34 VA: 0x1AB7F34 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x1AB7F74 Offset: 0x1AB7F74 VA: 0x1AB7F74 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x1AB7FC4 Offset: 0x1AB7FC4 VA: 0x1AB7FC4 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1AB8004 Offset: 0x1AB8004 VA: 0x1AB8004 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1AB8044 Offset: 0x1AB8044 VA: 0x1AB8044 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1AB8084 Offset: 0x1AB8084 VA: 0x1AB8084 Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x1AB80C4 Offset: 0x1AB80C4 VA: 0x1AB80C4 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1AB8114 Offset: 0x1AB8114 VA: 0x1AB8114 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1AB816C Offset: 0x1AB816C VA: 0x1AB816C Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1AB81C4 Offset: 0x1AB81C4 VA: 0x1AB81C4 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x1AB8204 Offset: 0x1AB8204 VA: 0x1AB8204 Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x1AB825C Offset: 0x1AB825C VA: 0x1AB825C Slot: 26
	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	// RVA: 0x1AB82B4 Offset: 0x1AB82B4 VA: 0x1AB82B4 Slot: 27
	public override WriteState get_WriteState() { }

	// RVA: 0x1AB82EC Offset: 0x1AB82EC VA: 0x1AB82EC Slot: 28
	public override void Close() { }

	// RVA: 0x1AB8324 Offset: 0x1AB8324 VA: 0x1AB8324 Slot: 29
	public override void Flush() { }

	// RVA: 0x1AB835C Offset: 0x1AB835C VA: 0x1AB835C Slot: 30
	public override string LookupPrefix(string ns) { }

	// RVA: 0x1AB839C Offset: 0x1AB839C VA: 0x1AB839C Slot: 31
	public override void WriteValue(string value) { }

	// RVA: 0x1AB83DC Offset: 0x1AB83DC VA: 0x1AB83DC Slot: 32
	public override void WriteAttributes(XmlReader reader, bool defattr) { }

	// RVA: 0x1AB842C Offset: 0x1AB842C VA: 0x1AB842C Slot: 33
	public override void WriteNode(XmlReader reader, bool defattr) { }

	// RVA: 0x1AB847C Offset: 0x1AB847C VA: 0x1AB847C Slot: 34
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.Xml
