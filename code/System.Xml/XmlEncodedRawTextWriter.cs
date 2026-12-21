// namespace: System.Xml
// kind: class
// source: dump.cs lines 179154-179364

internal class XmlEncodedRawTextWriter : XmlRawWriter // TypeDefIndex: 1852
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
	protected int bufBytesUsed; // 0x6C
	protected char[] bufChars; // 0x70
	protected Encoder encoder; // 0x78
	protected TextWriter writer; // 0x80
	protected bool trackTextContent; // 0x88
	protected bool inTextContent; // 0x89
	private int lastMarkPos; // 0x8C
	private int[] textContentMarks; // 0x90
	private CharEntityEncoderFallback charEntityFallback; // 0x98
	protected NewLineHandling newLineHandling; // 0xA0
	protected bool closeOutput; // 0xA4
	protected bool omitXmlDeclaration; // 0xA5
	protected string newLineChars; // 0xA8
	protected bool checkCharacters; // 0xB0
	protected XmlStandalone standalone; // 0xB4
	protected XmlOutputMethod outputMethod; // 0xB8
	protected bool autoXmlDeclaration; // 0xBC
	protected bool mergeCDataSections; // 0xBD

	// Properties
	internal override bool SupportsNamespaceDeclarationInChunks { get; }

	// Methods

	// RVA: 0x1C3DAD8 Offset: 0x1C3DAD8 VA: 0x1C3DAD8
	protected void .ctor(XmlWriterSettings settings) { }

	// RVA: 0x1C3DF5C Offset: 0x1C3DF5C VA: 0x1C3DF5C
	public void .ctor(TextWriter writer, XmlWriterSettings settings) { }

	// RVA: 0x1C3E03C Offset: 0x1C3E03C VA: 0x1C3E03C
	public void .ctor(Stream stream, XmlWriterSettings settings) { }

	// RVA: 0x1C3E284 Offset: 0x1C3E284 VA: 0x1C3E284 Slot: 36
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	// RVA: 0x1C3E488 Offset: 0x1C3E488 VA: 0x1C3E488 Slot: 37
	internal override void WriteXmlDeclaration(string xmldecl) { }

	// RVA: 0x1C3E514 Offset: 0x1C3E514 VA: 0x1C3E514 Slot: 8
	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	// RVA: 0x1C3E70C Offset: 0x1C3E70C VA: 0x1C3E70C Slot: 9
	public override void WriteStartElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C3E7E8 Offset: 0x1C3E7E8 VA: 0x1C3E7E8 Slot: 38
	internal override void StartElementContent() { }

	// RVA: 0x1C3E83C Offset: 0x1C3E83C VA: 0x1C3E83C Slot: 40
	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C3E9CC Offset: 0x1C3E9CC VA: 0x1C3E9CC Slot: 41
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	// RVA: 0x1C3EAF8 Offset: 0x1C3EAF8 VA: 0x1C3EAF8 Slot: 12
	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	// RVA: 0x1C3EC3C Offset: 0x1C3EC3C VA: 0x1C3EC3C Slot: 13
	public override void WriteEndAttribute() { }

	// RVA: 0x1C3ECBC Offset: 0x1C3ECBC VA: 0x1C3ECBC Slot: 42
	internal override void WriteNamespaceDeclaration(string prefix, string namespaceName) { }

	// RVA: 0x1C3ED14 Offset: 0x1C3ED14 VA: 0x1C3ED14 Slot: 43
	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	// RVA: 0x1C3ED1C Offset: 0x1C3ED1C VA: 0x1C3ED1C Slot: 44
	internal override void WriteStartNamespaceDeclaration(string prefix) { }

	// RVA: 0x1C3EE60 Offset: 0x1C3EE60 VA: 0x1C3EE60 Slot: 45
	internal override void WriteEndNamespaceDeclaration() { }

	// RVA: 0x1C3EEE0 Offset: 0x1C3EEE0 VA: 0x1C3EEE0 Slot: 14
	public override void WriteCData(string text) { }

	// RVA: 0x1C3F4A4 Offset: 0x1C3F4A4 VA: 0x1C3F4A4 Slot: 15
	public override void WriteComment(string text) { }

	// RVA: 0x1C3F954 Offset: 0x1C3F954 VA: 0x1C3F954 Slot: 16
	public override void WriteProcessingInstruction(string name, string text) { }

	// RVA: 0x1C3FAB4 Offset: 0x1C3FAB4 VA: 0x1C3FAB4 Slot: 17
	public override void WriteEntityRef(string name) { }

	// RVA: 0x1C3FB90 Offset: 0x1C3FB90 VA: 0x1C3FB90 Slot: 18
	public override void WriteCharEntity(char ch) { }

	// RVA: 0x1C3FD8C Offset: 0x1C3FD8C VA: 0x1C3FD8C Slot: 19
	public override void WriteWhitespace(string ws) { }

	// RVA: 0x1C403B8 Offset: 0x1C403B8 VA: 0x1C403B8 Slot: 20
	public override void WriteString(string text) { }

	// RVA: 0x1C40428 Offset: 0x1C40428 VA: 0x1C40428 Slot: 21
	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	// RVA: 0x1C405AC Offset: 0x1C405AC VA: 0x1C405AC Slot: 22
	public override void WriteChars(char[] buffer, int index, int count) { }

	// RVA: 0x1C40640 Offset: 0x1C40640 VA: 0x1C40640 Slot: 23
	public override void WriteRaw(char[] buffer, int index, int count) { }

	// RVA: 0x1C408F8 Offset: 0x1C408F8 VA: 0x1C408F8 Slot: 24
	public override void WriteRaw(string data) { }

	// RVA: 0x1C40960 Offset: 0x1C40960 VA: 0x1C40960 Slot: 28
	public override void Close() { }

	// RVA: 0x1C40C00 Offset: 0x1C40C00 VA: 0x1C40C00 Slot: 29
	public override void Flush() { }

	// RVA: 0x1C40C68 Offset: 0x1C40C68 VA: 0x1C40C68 Slot: 48
	protected virtual void FlushBuffer() { }

	// RVA: 0x1C40EA8 Offset: 0x1C40EA8 VA: 0x1C40EA8
	private void EncodeChars(int startOffset, int endOffset, bool writeAllToStream) { }

	// RVA: 0x1C40B58 Offset: 0x1C40B58 VA: 0x1C40B58
	private void FlushEncoder() { }

	// RVA: 0x1C3FDFC Offset: 0x1C3FDFC VA: 0x1C3FDFC
	protected void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1C400FC Offset: 0x1C400FC VA: 0x1C400FC
	protected void WriteElementTextBlock(char* pSrc, char* pSrcEnd) { }

	// RVA: 0x1C3E448 Offset: 0x1C3E448 VA: 0x1C3E448
	protected void RawText(string s) { }

	// RVA: 0x1C4137C Offset: 0x1C4137C VA: 0x1C4137C
	protected void RawText(char* pSrcBegin, char* pSrcEnd) { }

	// RVA: 0x1C406C8 Offset: 0x1C406C8 VA: 0x1C406C8
	protected void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd) { }

	// RVA: 0x1C3F634 Offset: 0x1C3F634 VA: 0x1C3F634
	protected void WriteCommentOrPi(string text, int stopChar) { }

	// RVA: 0x1C3F188 Offset: 0x1C3F188 VA: 0x1C3F188
	protected void WriteCDataSection(string text) { }

	// RVA: 0x1C410E0 Offset: 0x1C410E0 VA: 0x1C410E0
	private static char* EncodeSurrogate(char* pSrc, char* pSrcEnd, char* pDst) { }

	// RVA: 0x1C41250 Offset: 0x1C41250 VA: 0x1C41250
	private char* InvalidXmlChar(int ch, char* pDst, bool entitize) { }

	// RVA: 0x1C41604 Offset: 0x1C41604 VA: 0x1C41604
	internal void EncodeChar(ref char* pSrc, char* pSrcEnd, ref char* pDst) { }

	// RVA: 0x1C3E3C0 Offset: 0x1C3E3C0 VA: 0x1C3E3C0
	protected void ChangeTextContentMark(bool value) { }

	// RVA: 0x1C416C0 Offset: 0x1C416C0 VA: 0x1C416C0
	private void GrowTextContentMarks() { }

	// RVA: 0x1C4131C Offset: 0x1C4131C VA: 0x1C4131C
	protected char* WriteNewLine(char* pDst) { }

	// RVA: 0x1C4100C Offset: 0x1C4100C VA: 0x1C4100C
	protected static char* LtEntity(char* pDst) { }

	// RVA: 0x1C41024 Offset: 0x1C41024 VA: 0x1C41024
	protected static char* GtEntity(char* pDst) { }

	// RVA: 0x1C40FE4 Offset: 0x1C40FE4 VA: 0x1C40FE4
	protected static char* AmpEntity(char* pDst) { }

	// RVA: 0x1C4103C Offset: 0x1C4103C VA: 0x1C4103C
	protected static char* QuoteEntity(char* pDst) { }

	// RVA: 0x1C41068 Offset: 0x1C41068 VA: 0x1C41068
	protected static char* TabEntity(char* pDst) { }

	// RVA: 0x1C410B8 Offset: 0x1C410B8 VA: 0x1C410B8
	protected static char* LineFeedEntity(char* pDst) { }

	// RVA: 0x1C41090 Offset: 0x1C41090 VA: 0x1C41090
	protected static char* CarriageReturnEntity(char* pDst) { }

	// RVA: 0x1C4154C Offset: 0x1C4154C VA: 0x1C4154C
	private static char* CharEntity(char* pDst, char ch) { }

	// RVA: 0x1C41514 Offset: 0x1C41514 VA: 0x1C41514
	protected static char* RawStartCData(char* pDst) { }

	// RVA: 0x1C414F4 Offset: 0x1C414F4 VA: 0x1C414F4
	protected static char* RawEndCData(char* pDst) { }

	// RVA: 0x1C3DBC8 Offset: 0x1C3DBC8 VA: 0x1C3DBC8
	protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace) { }
}

// Namespace: System.Xml
