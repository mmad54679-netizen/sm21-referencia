// namespace: (global)
// kind: struct
// source: dump.cs lines 181650-181694

private struct XmlTextReaderImpl.ParsingState // TypeDefIndex: 1872
{
	// Fields
	internal char[] chars; // 0x0
	internal int charPos; // 0x8
	internal int charsUsed; // 0xC
	internal Encoding encoding; // 0x10
	internal bool appendMode; // 0x18
	internal Stream stream; // 0x20
	internal Decoder decoder; // 0x28
	internal byte[] bytes; // 0x30
	internal int bytePos; // 0x38
	internal int bytesUsed; // 0x3C
	internal TextReader textReader; // 0x40
	internal int lineNo; // 0x48
	internal int lineStartPos; // 0x4C
	internal string baseUriStr; // 0x50
	internal Uri baseUri; // 0x58
	internal bool isEof; // 0x60
	internal bool isStreamEof; // 0x61
	internal IDtdEntityInfo entity; // 0x68
	internal int entityId; // 0x70
	internal bool eolNormalized; // 0x74
	internal bool entityResolvedManually; // 0x75

	// Properties
	internal int LineNo { get; }
	internal int LinePos { get; }

	// Methods

	// RVA: 0xF371BC Offset: 0xF371BC VA: 0xF371BC
	internal void Clear() { }

	// RVA: 0xF371C4 Offset: 0xF371C4 VA: 0xF371C4
	internal void Close(bool closeInput) { }

	// RVA: 0xF371D0 Offset: 0xF371D0 VA: 0xF371D0
	internal int get_LineNo() { }

	// RVA: 0xF371D8 Offset: 0xF371D8 VA: 0xF371D8
	internal int get_LinePos() { }
}

// Namespace: 
