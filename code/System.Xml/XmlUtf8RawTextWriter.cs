// namespace: System.Xml
// kind: class
// source: dump.cs lines 182348-182546

internal class XmlUtf8RawTextWriter : XmlRawWriter // TypeDefIndex: 1887
{
	// Fields
	private readonly bool useAsync; // 0x28
	protected byte[] bufBytes; // 0x30
	protected Stream stream; // 0x38
	protected Encoding encoding; // 0x40
	protected XmlCharType xmlCharType; // 0x48
	protected int bufPos; // 0x50
	protected int textPos; // 0x54
	protected int contentPos; // 0x58
	protected int cdataPos; // 0x5C
	protected int attrEndPos; // 0x60
	protected int bufLen; // 0x64
	protected bool writeToNull; // 0x68
	protected bool hadDoubleBracket; // 0x69
	protected bool inAttributeValue; // 0x6A
	protected NewLineHandling newLineHandling; // 0x6C
	protected bool closeOutput; // 0x70
	protected bool omitXmlDeclaration; // 0x71
	protected string newLineChars; // 0x78
	protected bool checkCharacters; // 0x80
	protected XmlStandalone standalone; // 0x84
	protected XmlOutputMethod outputMethod; // 0x88
	protected bool autoXmlDeclaration; // 0x8C
	protected bool mergeCDataSections; // 0x8D

	// Properties
	internal override bool SupportsNamespaceDeclarationInChunks { get; }

	// Methods

	// RVA: 0x18C5A38 Offset: 0x18C5A38 VA: 0x18C5A38
	protected void .ctor(XmlWriterSettings settings) { }

	// RVA: 0x18C5EC0 Offset: 0x18C5EC0 VA: 0x18C5EC0
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x18C6014 Offset: 0x18C6014 VA: 0x18C6014 Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x18C6174 Offset: 0x18C6174 VA: 0x18C6174 Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x18C6200 Offset: 0x18C6200 VA: 0x18C6200 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x18C63DC Offset: 0x18C63DC VA: 0x18C63DC Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x18C648C Offset: 0x18C648C VA: 0x18C648C Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x18C64E0 Offset: 0x18C64E0 VA: 0x18C64E0 Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x18C6644 Offset: 0x18C6644 VA: 0x18C6644 Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x18C6744 Offset: 0x18C6744 VA: 0x18C6744 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x18C685C Offset: 0x18C685C VA: 0x18C685C Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x18C68B4 Offset: 0x18C68B4 VA: 0x18C68B4 Slot: 42
	internal override void WriteNamespaceDeclaration(string prefix, string namespaceName) { }

	// RVA: 0x18C690C Offset: 0x18C690C VA: 0x18C690C Slot: 43
	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	// RVA: 0x18C6914 Offset: 0x18C6914 VA: 0x18C6914 Slot: 44
	internal override void WriteStartNamespaceDeclaration(string prefix) { }

	// RVA: 0x18C6A14 Offset: 0x18C6A14 VA: 0x18C6A14 Slot: 45
	internal override void WriteEndNamespaceDeclaration() { }

	// RVA: 0x18C6A6C Offset: 0x18C6A6C VA: 0x18C6A6C Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x18C7018 Offset: 0x18C7018 VA: 0x18C7018 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x18C74C4 Offset: 0x18C74C4 VA: 0x18C74C4 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x18C75F8 Offset: 0x18C75F8 VA: 0x18C75F8 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x18C76AC Offset: 0x18C76AC VA: 0x18C76AC Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x18C788C Offset: 0x18C788C VA: 0x18C788C Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x18C7EAC Offset: 0x18C7EAC VA: 0x18C7EAC Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x18C7F00 Offset: 0x18C7F00 VA: 0x18C7F00 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x18C8064 Offset: 0x18C8064 VA: 0x18C8064 Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x18C80B0 Offset: 0x18C80B0 VA: 0x18C80B0 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x18C835C Offset: 0x18C835C VA: 0x18C835C Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x18C83A8 Offset: 0x18C83A8 VA: 0x18C83A8 Slot: 28
	public override void Close() { }

	// RVA: 0x18C8484 Offset: 0x18C8484 VA: 0x18C8484 Slot: 29
	public override void Flush() { }

	// RVA: 0x18C84D0 Offset: 0x18C84D0 VA: 0x18C84D0 Slot: 48
	protected virtual void FlushBuffer() { }

	// RVA: 0x18C8480 Offset: 0x18C8480 VA: 0x18C8480
	private void FlushEncoder() { }

	// RVA: 0x18C78E0 Offset: 0x18C78E0 VA: 0x18C78E0
	protected void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x18C7BE0 Offset: 0x18C7BE0 VA: 0x18C7BE0
	protected void WriteElementTextBlock(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x18C6134 Offset: 0x18C6134 VA: 0x18C6134
	protected void RawText(string s) { }

	// RVA: 0x18C8B3C Offset: 0x18C8B3C VA: 0x18C8B3C
	protected void RawText(char* pSrcBegin, char* pSrcEnd) { }

	// RVA: 0x18C8104 Offset: 0x18C8104 VA: 0x18C8104
	protected void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd) { }

	// RVA: 0x18C7184 Offset: 0x18C7184 VA: 0x18C7184
	protected void WriteCommentOrPi(string text, int stopChar) { }

	// RVA: 0x18C6CF0 Offset: 0x18C6CF0 VA: 0x18C6CF0
	protected void WriteCDataSection(string text) { }

	// RVA: 0x18C8718 Offset: 0x18C8718 VA: 0x18C8718
	private static bool IsSurrogateByte(byte b) { }

	// RVA: 0x18C87E8 Offset: 0x18C87E8 VA: 0x18C87E8
	private static byte* EncodeSurrogate(char* pSrc, char* pSrcEnd, byte* pDst) { }

	// RVA: 0x18C8990 Offset: 0x18C8990 VA: 0x18C8990
	private byte* InvalidXmlChar(int ch, byte* pDst, bool entitize) { }

	// RVA: 0x18C8DC4 Offset: 0x18C8DC4 VA: 0x18C8DC4
	internal void EncodeChar(ref char* pSrc, char* pSrcEnd, ref byte* pDst) { }

	// RVA: 0x18C8AA4 Offset: 0x18C8AA4 VA: 0x18C8AA4
	internal static byte* EncodeMultibyteUTF8(int ch, byte* pDst) { }

	// RVA: 0x18C8EB0 Offset: 0x18C8EB0 VA: 0x18C8EB0
	internal static void CharToUTF8(ref char* pSrc, char* pSrcEnd, ref byte* pDst) { }

	// RVA: 0x18C8AE4 Offset: 0x18C8AE4 VA: 0x18C8AE4
	protected byte* WriteNewLine(byte* pDst) { }

	// RVA: 0x18C8748 Offset: 0x18C8748 VA: 0x18C8748
	protected static byte* LtEntity(byte* pDst) { }

	// RVA: 0x18C8758 Offset: 0x18C8758 VA: 0x18C8758
	protected static byte* GtEntity(byte* pDst) { }

	// RVA: 0x18C8728 Offset: 0x18C8728 VA: 0x18C8728
	protected static byte* AmpEntity(byte* pDst) { }

	// RVA: 0x18C8768 Offset: 0x18C8768 VA: 0x18C8768
	protected static byte* QuoteEntity(byte* pDst) { }

	// RVA: 0x18C8788 Offset: 0x18C8788 VA: 0x18C8788
	protected static byte* TabEntity(byte* pDst) { }

	// RVA: 0x18C87C8 Offset: 0x18C87C8 VA: 0x18C87C8
	protected static byte* LineFeedEntity(byte* pDst) { }

	// RVA: 0x18C87A8 Offset: 0x18C87A8 VA: 0x18C87A8
	protected static byte* CarriageReturnEntity(byte* pDst) { }

	// RVA: 0x18C8D10 Offset: 0x18C8D10 VA: 0x18C8D10
	private static byte* CharEntity(byte* pDst, char ch) { }

	// RVA: 0x18C8CE8 Offset: 0x18C8CE8 VA: 0x18C8CE8
	protected static byte* RawStartCData(byte* pDst) { }

	// RVA: 0x18C8CCC Offset: 0x18C8CCC VA: 0x18C8CCC
	protected static byte* RawEndCData(byte* pDst) { }

	// RVA: 0x18C5B28 Offset: 0x18C5B28 VA: 0x18C5B28
	protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace) { }
}

// Namespace: System.Xml
