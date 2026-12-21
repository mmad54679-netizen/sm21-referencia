// namespace: System.Xml
// kind: class
// source: dump.cs lines 179025-179153

internal class XmlAutoDetectWriter : XmlRawWriter // TypeDefIndex: 1851
{
	// Fields
	private XmlRawWriter wrapped; // 0x28
	private OnRemoveWriter onRemove; // 0x30
	private XmlWriterSettings writerSettings; // 0x38
	private XmlEventCache eventCache; // 0x40
	private TextWriter textWriter; // 0x48
	private Stream strm; // 0x50

	// Properties
	internal override IXmlNamespaceResolver NamespaceResolver { set; }
	internal override bool SupportsNamespaceDeclarationInChunks { get; }

	// Methods

	// RVA: 0x1ABA7FC Offset: 0x1ABA7FC VA: 0x1ABA7FC
	private void .ctor(XmlWriterSettings writerSettings) { }

	// RVA: 0x1ABA8B4 Offset: 0x1ABA8B4 VA: 0x1ABA8B4
	public void .ctor(TextWriter textWriter, XmlWriterSettings writerSettings) { }

	// RVA: 0x1ABA8E0 Offset: 0x1ABA8E0 VA: 0x1ABA8E0
	public void .ctor(Stream strm, XmlWriterSettings writerSettings) { }

	// RVA: 0x1ABA90C Offset: 0x1ABA90C VA: 0x1ABA90C Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1ABA990 Offset: 0x1ABA990 VA: 0x1ABA990 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1ABAC8C Offset: 0x1ABAC8C VA: 0x1ABAC8C Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1ABACF0 Offset: 0x1ABACF0 VA: 0x1ABACF0 Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1ABAD14 Offset: 0x1ABAD14 VA: 0x1ABAD14 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1ABADC8 Offset: 0x1ABADC8 VA: 0x1ABADC8 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x1ABADF8 Offset: 0x1ABADF8 VA: 0x1ABADF8 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x1ABAE28 Offset: 0x1ABAE28 VA: 0x1ABAE28 Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1ABAE58 Offset: 0x1ABAE58 VA: 0x1ABAE58 Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x1ABAEA4 Offset: 0x1ABAEA4 VA: 0x1ABAEA4 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1ABAEE0 Offset: 0x1ABAEE0 VA: 0x1ABAEE0 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1ABAF1C Offset: 0x1ABAF1C VA: 0x1ABAF1C Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x1ABAF68 Offset: 0x1ABAF68 VA: 0x1ABAF68 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1ABAFB8 Offset: 0x1ABAFB8 VA: 0x1ABAFB8 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1ABB008 Offset: 0x1ABB008 VA: 0x1ABB008 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1ABB068 Offset: 0x1ABB068 VA: 0x1ABB068 Slot: 25
	public override void WriteBase64(byte[] buffer, int index, int count) { }

	// RVA: 0x1ABB0D0 Offset: 0x1ABB0D0 VA: 0x1ABB0D0 Slot: 26
	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	// RVA: 0x1ABB138 Offset: 0x1ABB138 VA: 0x1ABB138 Slot: 28
	public override void Close() { }

	// RVA: 0x1ABB180 Offset: 0x1ABB180 VA: 0x1ABB180 Slot: 29
	public override void Flush() { }

	// RVA: 0x1ABB1C8 Offset: 0x1ABB1C8 VA: 0x1ABB1C8 Slot: 31
	public override void WriteValue(string value) { }

	// RVA: 0x1ABB218 Offset: 0x1ABB218 VA: 0x1ABB218 Slot: 35
	internal override void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	// RVA: 0x1ABB24C Offset: 0x1ABB24C VA: 0x1ABB24C Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x1ABB29C Offset: 0x1ABB29C VA: 0x1ABB29C Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x1ABB2EC Offset: 0x1ABB2EC VA: 0x1ABB2EC Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1ABB310 Offset: 0x1ABB310 VA: 0x1ABB310 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1ABB334 Offset: 0x1ABB334 VA: 0x1ABB334 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1ABB358 Offset: 0x1ABB358 VA: 0x1ABB358 Slot: 42
	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	// RVA: 0x1ABB3B8 Offset: 0x1ABB3B8 VA: 0x1ABB3B8 Slot: 43
	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	// RVA: 0x1ABB3DC Offset: 0x1ABB3DC VA: 0x1ABB3DC Slot: 44
	internal override void WriteStartNamespaceDeclaration(string prefix) { }

	// RVA: 0x1ABB42C Offset: 0x1ABB42C VA: 0x1ABB42C Slot: 45
	internal override void WriteEndNamespaceDeclaration() { }

	// RVA: 0x1ABAA18 Offset: 0x1ABAA18 VA: 0x1ABAA18
	private static bool IsHtmlTag(string tagName) { }

	// RVA: 0x1ABA980 Offset: 0x1ABA980 VA: 0x1ABA980
	private void EnsureWrappedWriter(XmlOutputMethod outMethod) { }

	// RVA: 0x1ABAD60 Offset: 0x1ABAD60 VA: 0x1ABAD60
	private bool TextBlockCreatesWriter(string textBlock) { }

	// RVA: 0x1ABAB38 Offset: 0x1ABAB38 VA: 0x1ABAB38
	private void CreateWrappedWriter(XmlOutputMethod outMethod) { }
}

// Namespace: System.Xml
