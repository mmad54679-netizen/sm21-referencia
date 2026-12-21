// namespace: System.Xml
// kind: class
// source: dump.cs lines 178320-178400

internal class TextEncodedRawTextWriter : XmlEncodedRawTextWriter // TypeDefIndex: 1840
{
	// Properties
	internal override bool SupportsNamespaceDeclarationInChunks { get; }

	// Methods

	// RVA: 0x1AAE4B4 Offset: 0x1AAE4B4 VA: 0x1AAE4B4
	public void .ctor(TextWriter writer, XmlWriterSettings settings) { }

	// RVA: 0x1AAE4BC Offset: 0x1AAE4BC VA: 0x1AAE4BC
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x1AAE4C4 Offset: 0x1AAE4C4 VA: 0x1AAE4C4 Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x1AAE4C8 Offset: 0x1AAE4C8 VA: 0x1AAE4C8 Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x1AAE4CC Offset: 0x1AAE4CC VA: 0x1AAE4CC Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1AAE4D0 Offset: 0x1AAE4D0 VA: 0x1AAE4D0 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1AAE4D4 Offset: 0x1AAE4D4 VA: 0x1AAE4D4 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1AAE4D8 Offset: 0x1AAE4D8 VA: 0x1AAE4D8 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1AAE4DC Offset: 0x1AAE4DC VA: 0x1AAE4DC Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1AAE4E0 Offset: 0x1AAE4E0 VA: 0x1AAE4E0 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1AAE4EC Offset: 0x1AAE4EC VA: 0x1AAE4EC Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1AAE4F4 Offset: 0x1AAE4F4 VA: 0x1AAE4F4 Slot: 42
	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	// RVA: 0x1AAE4F8 Offset: 0x1AAE4F8 VA: 0x1AAE4F8 Slot: 43
	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	// RVA: 0x1AAE500 Offset: 0x1AAE500 VA: 0x1AAE500 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1AAE508 Offset: 0x1AAE508 VA: 0x1AAE508 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x1AAE50C Offset: 0x1AAE50C VA: 0x1AAE50C Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x1AAE510 Offset: 0x1AAE510 VA: 0x1AAE510 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1AAE514 Offset: 0x1AAE514 VA: 0x1AAE514 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1AAE518 Offset: 0x1AAE518 VA: 0x1AAE518 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1AAE51C Offset: 0x1AAE51C VA: 0x1AAE51C Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1AAE530 Offset: 0x1AAE530 VA: 0x1AAE530 Slot: 20
	public override void WriteString(string textBlock) { }

	// RVA: 0x1AAE544 Offset: 0x1AAE544 VA: 0x1AAE544 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1AAE558 Offset: 0x1AAE558 VA: 0x1AAE558 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1AAE56C Offset: 0x1AAE56C VA: 0x1AAE56C Slot: 24
	public override void WriteRaw(string data) { }
}

// Namespace: System.Xml
