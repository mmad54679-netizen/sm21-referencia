// namespace: System.Xml
// kind: class
// source: dump.cs lines 179738-179854

internal abstract class XmlRawWriter : XmlWriter // TypeDefIndex: 1858
{
	// Fields
	protected XmlRawWriterBase64Encoder base64Encoder; // 0x18
	protected IXmlNamespaceResolver resolver; // 0x20

	// Properties
	public override WriteState WriteState { get; }
	internal virtual IXmlNamespaceResolver NamespaceResolver { set; }
	internal virtual bool SupportsNamespaceDeclarationInChunks { get; }

	// Methods

	// RVA: 0x1E79C3C Offset: 0x1E79C3C VA: 0x1E79C3C Slot: 5
	public override void WriteStartDocument() { }

	// RVA: 0x1E79CBC Offset: 0x1E79CBC VA: 0x1E79CBC Slot: 6
	public override void WriteStartDocument(bool standalone) { }

	// RVA: 0x1E79D3C Offset: 0x1E79D3C VA: 0x1E79D3C Slot: 7
	public override void WriteEndDocument() { }

	// RVA: 0x1E79DBC Offset: 0x1E79DBC VA: 0x1E79DBC Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1E79DC0 Offset: 0x1E79DC0 VA: 0x1E79DC0 Slot: 10
	public override void WriteEndElement() { }

	// RVA: 0x1E79E40 Offset: 0x1E79E40 VA: 0x1E79E40 Slot: 11
	public override void WriteFullEndElement() { }

	// RVA: 0x1E79EC0 Offset: 0x1E79EC0 VA: 0x1E79EC0 Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x1E79F90 Offset: 0x1E79F90 VA: 0x1E79F90 Slot: 30
	public override string LookupPrefix(string ns) { }

	// RVA: 0x1E7A010 Offset: 0x1E7A010 VA: 0x1E7A010 Slot: 27
	public override WriteState get_WriteState() { }

	// RVA: 0x1E7A090 Offset: 0x1E7A090 VA: 0x1E7A090 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1E7A0A0 Offset: 0x1E7A0A0 VA: 0x1E7A0A0 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1E7A144 Offset: 0x1E7A144 VA: 0x1E7A144 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1E7A1F8 Offset: 0x1E7A1F8 VA: 0x1E7A1F8 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1E7A208 Offset: 0x1E7A208 VA: 0x1E7A208 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1E7A244 Offset: 0x1E7A244 VA: 0x1E7A244 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1E7A280 Offset: 0x1E7A280 VA: 0x1E7A280 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x1E7A290 Offset: 0x1E7A290 VA: 0x1E7A290 Slot: 31
	public override void WriteValue(string value) { }

	// RVA: 0x1E7A2A0 Offset: 0x1E7A2A0 VA: 0x1E7A2A0 Slot: 32
	public override void WriteAttributes(XmlReader reader, bool defattr) { }

	// RVA: 0x1E7A320 Offset: 0x1E7A320 VA: 0x1E7A320 Slot: 33
	public override void WriteNode(XmlReader reader, bool defattr) { }

	// RVA: 0x1E7A3A0 Offset: 0x1E7A3A0 VA: 0x1E7A3A0 Slot: 35
	internal virtual void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	// RVA: 0x1E7A3A8 Offset: 0x1E7A3A8 VA: 0x1E7A3A8 Slot: 36
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x1E7A3AC Offset: 0x1E7A3AC VA: 0x1E7A3AC Slot: 37
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

	// RVA: -1 Offset: -1 Slot: 38
	internal abstract void StartElementContent();

	// RVA: 0x1E7A3B0 Offset: 0x1E7A3B0 VA: 0x1E7A3B0 Slot: 39
	internal virtual void OnRootElement(ConformanceLevel conformanceLevel) { }

	// RVA: -1 Offset: -1 Slot: 40
	internal abstract void WriteEndElement(string prefix, string localName, string ns);

	// RVA: 0x1E7A3B4 Offset: 0x1E7A3B4 VA: 0x1E7A3B4 Slot: 41
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: -1 Offset: -1 Slot: 42
	internal abstract void WriteNamespaceDeclaration(string prefix, string ns);

	// RVA: 0x1E7A3C4 Offset: 0x1E7A3C4 VA: 0x1E7A3C4 Slot: 43
	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	// RVA: 0x1E7A3CC Offset: 0x1E7A3CC VA: 0x1E7A3CC Slot: 44
	internal virtual void WriteStartNamespaceDeclaration(string prefix) { }

	// RVA: 0x1E7A42C Offset: 0x1E7A42C VA: 0x1E7A42C Slot: 45
	internal virtual void WriteEndNamespaceDeclaration() { }

	// RVA: 0x1E7A48C Offset: 0x1E7A48C VA: 0x1E7A48C Slot: 46
	internal virtual void WriteEndBase64() { }

	// RVA: 0x1E7A4A8 Offset: 0x1E7A4A8 VA: 0x1E7A4A8 Slot: 47
	internal virtual void Close(WriteState currentState) { }

	// RVA: 0x1E7A4B8 Offset: 0x1E7A4B8 VA: 0x1E7A4B8
	protected void .ctor() { }
}

// Namespace: System.Xml
[DebuggerDisplayAttribute] // RVA: 0xD9D810 Offset: 0xD9D810 VA: 0xD9D810
[DefaultMemberAttribute] // RVA: 0xD9D810 Offset: 0xD9D810 VA: 0xD9D810
[DebuggerDisplayAttribute] // RVA: 0xD9D810 Offset: 0xD9D810 VA: 0xD9D810
