// namespace: System.Xml
// kind: class
// source: dump.cs lines 177558-177643

internal class HtmlUtf8RawTextWriter : XmlUtf8RawTextWriter // TypeDefIndex: 1814
{
	// Fields
	protected ByteStack elementScope; // 0x90
	protected ElementProperties currentElementProperties; // 0x98
	private AttributeProperties currentAttributeProperties; // 0x9C
	private bool endsWithAmpersand; // 0xA0
	private byte[] uriEscapingBuffer; // 0xA8
	private string mediaType; // 0xB0
	private bool doNotEscapeUriAttributes; // 0xB8
	protected static TernaryTreeReadOnly elementPropertySearch; // 0x0
	protected static TernaryTreeReadOnly attributePropertySearch; // 0x8

	// Methods

	// RVA: 0x1F07BB0 Offset: 0x1F07BB0 VA: 0x1F07BB0
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x1F07D30 Offset: 0x1F07D30 VA: 0x1F07D30 Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x1F07D34 Offset: 0x1F07D34 VA: 0x1F07D34 Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x1F07D38 Offset: 0x1F07D38 VA: 0x1F07D38 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1F07F50 Offset: 0x1F07F50 VA: 0x1F07F50 Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F08078 Offset: 0x1F08078 VA: 0x1F08078 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1F081C8 Offset: 0x1F081C8 VA: 0x1F081C8 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F082C0 Offset: 0x1F082C0 VA: 0x1F082C0 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F083B8 Offset: 0x1F083B8 VA: 0x1F083B8 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1F08544 Offset: 0x1F08544 VA: 0x1F08544 Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1F086A0 Offset: 0x1F086A0 VA: 0x1F086A0 Slot: 16
	public override void WriteProcessingInstruction(string target, string text) { }

	// RVA: 0x1F087CC Offset: 0x1F087CC VA: 0x1F087CC Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x1F0887C Offset: 0x1F0887C VA: 0x1F0887C Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1F088FC Offset: 0x1F088FC VA: 0x1F088FC Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1F0897C Offset: 0x1F0897C VA: 0x1F0897C Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1F089FC Offset: 0x1F089FC VA: 0x1F089FC Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1F07BE0 Offset: 0x1F07BE0 VA: 0x1F07BE0
	private void Init(XmlWriterSettings settings) { }

	// RVA: 0x1F080DC Offset: 0x1F080DC VA: 0x1F080DC
	protected void WriteMetaElement() { }

	// RVA: 0x1F08864 Offset: 0x1F08864 VA: 0x1F08864
	protected void WriteHtmlElementTextBlock(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1F08820 Offset: 0x1F08820 VA: 0x1F08820
	protected void WriteHtmlAttributeTextBlock(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1F08D94 Offset: 0x1F08D94 VA: 0x1F08D94
	private void WriteHtmlAttributeText(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1F08A4C Offset: 0x1F08A4C VA: 0x1F08A4C
	private void WriteUriAttributeText(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1F085D0 Offset: 0x1F085D0 VA: 0x1F085D0
	private void OutputRestAmps() { }
}

// Namespace: System.Xml
