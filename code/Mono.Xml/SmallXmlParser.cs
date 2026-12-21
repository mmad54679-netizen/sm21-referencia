// namespace: Mono.Xml
// kind: class
// source: dump.cs lines 516-604

internal class SmallXmlParser // TypeDefIndex: 23
{
	// Fields
	private SmallXmlParser.IContentHandler handler; // 0x10
	private TextReader reader; // 0x18
	private Stack elementNames; // 0x20
	private Stack xmlSpaces; // 0x28
	private string xmlSpace; // 0x30
	private StringBuilder buffer; // 0x38
	private char[] nameBuffer; // 0x40
	private bool isWhitespace; // 0x48
	private SmallXmlParser.AttrListImpl attributes; // 0x50
	private int line; // 0x58
	private int column; // 0x5C
	private bool resetColumn; // 0x60

	// Methods

	// RVA: 0x1FEBF64 Offset: 0x1FEBF64 VA: 0x1FEBF64
	public void .ctor() { }

	// RVA: 0x1FEC710 Offset: 0x1FEC710 VA: 0x1FEC710
	private Exception Error(string msg) { }

	// RVA: 0x1FEC850 Offset: 0x1FEC850 VA: 0x1FEC850
	private Exception UnexpectedEndError() { }

	// RVA: 0x1FEC924 Offset: 0x1FEC924 VA: 0x1FEC924
	private bool IsNameChar(char c, bool start) { }

	// RVA: 0x1FECAF0 Offset: 0x1FECAF0 VA: 0x1FECAF0
	private bool IsWhitespace(int c) { }

	// RVA: 0x1FECB20 Offset: 0x1FECB20 VA: 0x1FECB20
	public void SkipWhitespaces() { }

	// RVA: 0x1FECBEC Offset: 0x1FECBEC VA: 0x1FECBEC
	private void HandleWhitespaces() { }

	// RVA: 0x1FECB28 Offset: 0x1FECB28 VA: 0x1FECB28
	public void SkipWhitespaces(bool expected) { }

	// RVA: 0x1FECD24 Offset: 0x1FECD24 VA: 0x1FECD24
	private int Peek() { }

	// RVA: 0x1FECCB0 Offset: 0x1FECCB0 VA: 0x1FECCB0
	private int Read() { }

	// RVA: 0x1FECD44 Offset: 0x1FECD44 VA: 0x1FECD44
	public void Expect(int c) { }

	// RVA: 0x1FECE28 Offset: 0x1FECE28 VA: 0x1FECE28
	private string ReadUntil(char until, bool handleReferences) { }

	// RVA: 0x1FED0B4 Offset: 0x1FED0B4 VA: 0x1FED0B4
	public string ReadName() { }

	// RVA: 0x1FEC0E0 Offset: 0x1FEC0E0 VA: 0x1FEC0E0
	public void Parse(TextReader input, SmallXmlParser.IContentHandler handler) { }

	// RVA: 0x1FEDB50 Offset: 0x1FEDB50 VA: 0x1FEDB50
	private void Cleanup() { }

	// RVA: 0x1FED330 Offset: 0x1FED330 VA: 0x1FED330
	public void ReadContent() { }

	// RVA: 0x1FEDA00 Offset: 0x1FEDA00 VA: 0x1FEDA00
	private void HandleBufferedContent() { }

	// RVA: 0x1FEDF5C Offset: 0x1FEDF5C VA: 0x1FEDF5C
	private void ReadCharacters() { }

	// RVA: 0x1FECF24 Offset: 0x1FECF24 VA: 0x1FECF24
	private void ReadReference() { }

	// RVA: 0x1FEDFE8 Offset: 0x1FEDFE8 VA: 0x1FEDFE8
	private int ReadCharacterReference() { }

	// RVA: 0x1FEDE00 Offset: 0x1FEDE00 VA: 0x1FEDE00
	private void ReadAttribute(SmallXmlParser.AttrListImpl a) { }

	// RVA: 0x1FEDC38 Offset: 0x1FEDC38 VA: 0x1FEDC38
	private void ReadCDATASection() { }

	// RVA: 0x1FEDD54 Offset: 0x1FEDD54 VA: 0x1FEDD54
	private void ReadComment() { }
}

// Namespace: 
