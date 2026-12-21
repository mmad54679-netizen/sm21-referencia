// namespace: System.Xml
// kind: class
// source: dump.cs lines 178401-178478

internal class TextUtf8RawTextWriter : XmlUtf8RawTextWriter // TypeDefIndex: 1841
{
	// Properties
	internal override bool SupportsNamespaceDeclarationInChunks { get; }

	// Methods

	// RVA: 0x1AAE580 Offset: 0x1AAE580 VA: 0x1AAE580
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x1AAE588 Offset: 0x1AAE588 VA: 0x1AAE588 Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x1AAE58C Offset: 0x1AAE58C VA: 0x1AAE58C Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x1AAE590 Offset: 0x1AAE590 VA: 0x1AAE590 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1AAE594 Offset: 0x1AAE594 VA: 0x1AAE594 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1AAE598 Offset: 0x1AAE598 VA: 0x1AAE598 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1AAE59C Offset: 0x1AAE59C VA: 0x1AAE59C Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1AAE5A0 Offset: 0x1AAE5A0 VA: 0x1AAE5A0 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1AAE5A4 Offset: 0x1AAE5A4 VA: 0x1AAE5A4 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1AAE5B0 Offset: 0x1AAE5B0 VA: 0x1AAE5B0 Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1AAE5B8 Offset: 0x1AAE5B8 VA: 0x1AAE5B8 Slot: 42
	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	// RVA: 0x1AAE5BC Offset: 0x1AAE5BC VA: 0x1AAE5BC Slot: 43
	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	// RVA: 0x1AAE5C4 Offset: 0x1AAE5C4 VA: 0x1AAE5C4 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1AAE5CC Offset: 0x1AAE5CC VA: 0x1AAE5CC Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x1AAE5D0 Offset: 0x1AAE5D0 VA: 0x1AAE5D0 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x1AAE5D4 Offset: 0x1AAE5D4 VA: 0x1AAE5D4 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1AAE5D8 Offset: 0x1AAE5D8 VA: 0x1AAE5D8 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1AAE5DC Offset: 0x1AAE5DC VA: 0x1AAE5DC Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1AAE5E0 Offset: 0x1AAE5E0 VA: 0x1AAE5E0 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1AAE5F4 Offset: 0x1AAE5F4 VA: 0x1AAE5F4 Slot: 20
	public override void WriteString(string textBlock) { }

	// RVA: 0x1AAE608 Offset: 0x1AAE608 VA: 0x1AAE608 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1AAE61C Offset: 0x1AAE61C VA: 0x1AAE61C Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1AAE630 Offset: 0x1AAE630 VA: 0x1AAE630 Slot: 24
	public override void WriteRaw(string data) { }
}

// Namespace: System.Xml
