// namespace: System.Xml
// kind: class
// source: dump.cs lines 177414-177502

internal class HtmlEncodedRawTextWriter : XmlEncodedRawTextWriter // TypeDefIndex: 1811
{
	// Fields
	protected ByteStack elementScope; // 0xC0
	protected ElementProperties currentElementProperties; // 0xC8
	private AttributeProperties currentAttributeProperties; // 0xCC
	private bool endsWithAmpersand; // 0xD0
	private byte[] uriEscapingBuffer; // 0xD8
	private string mediaType; // 0xE0
	private bool doNotEscapeUriAttributes; // 0xE8
	protected static TernaryTreeReadOnly elementPropertySearch; // 0x0
	protected static TernaryTreeReadOnly attributePropertySearch; // 0x8

	// Methods

	// RVA: 0x1F05FDC Offset: 0x1F05FDC VA: 0x1F05FDC
	public void .ctor(TextWriter writer, XmlWriterSettings settings) { }

	// RVA: 0x1F0615C Offset: 0x1F0615C VA: 0x1F0615C
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x1F0618C Offset: 0x1F0618C VA: 0x1F0618C Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x1F06190 Offset: 0x1F06190 VA: 0x1F06190 Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x1F06194 Offset: 0x1F06194 VA: 0x1F06194 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1F063CC Offset: 0x1F063CC VA: 0x1F063CC Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F06514 Offset: 0x1F06514 VA: 0x1F06514 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1F06664 Offset: 0x1F06664 VA: 0x1F06664 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F06784 Offset: 0x1F06784 VA: 0x1F06784 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1F068A4 Offset: 0x1F068A4 VA: 0x1F068A4 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1F06A50 Offset: 0x1F06A50 VA: 0x1F06A50 Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1F06BCC Offset: 0x1F06BCC VA: 0x1F06BCC Slot: 16
	public override void WriteProcessingInstruction(string target, string text) { }

	// RVA: 0x1F06D2C Offset: 0x1F06D2C VA: 0x1F06D2C Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x1F06DFC Offset: 0x1F06DFC VA: 0x1F06DFC Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1F06E7C Offset: 0x1F06E7C VA: 0x1F06E7C Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1F06EFC Offset: 0x1F06EFC VA: 0x1F06EFC Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1F06F7C Offset: 0x1F06F7C VA: 0x1F06F7C Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1F0600C Offset: 0x1F0600C VA: 0x1F0600C
	private void Init(XmlWriterSettings settings) { }

	// RVA: 0x1F06578 Offset: 0x1F06578 VA: 0x1F06578
	protected void WriteMetaElement() { }

	// RVA: 0x1F06DE4 Offset: 0x1F06DE4 VA: 0x1F06DE4
	protected void WriteHtmlElementTextBlock(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1F06DA0 Offset: 0x1F06DA0 VA: 0x1F06DA0
	protected void WriteHtmlAttributeTextBlock(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1F0737C Offset: 0x1F0737C VA: 0x1F0737C
	private void WriteHtmlAttributeText(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1F07018 Offset: 0x1F07018 VA: 0x1F07018
	private void WriteUriAttributeText(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1F06AFC Offset: 0x1F06AFC VA: 0x1F06AFC
	private void OutputRestAmps() { }
}

// Namespace: System.Xml
