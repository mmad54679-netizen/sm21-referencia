// namespace: System.Xml
// kind: class
// source: dump.cs lines 176617-177059

internal sealed class XmlSqlBinaryReader : XmlReader, IXmlNamespaceResolver // TypeDefIndex: 1794
{
	// Fields
	internal static readonly Type TypeOfObject; // 0x0
	internal static readonly Type TypeOfString; // 0x8
	private static Type[] TokenTypeMap; // 0x10
	private static byte[] XsdKatmaiTimeScaleToValueLengthMap; // 0x18
	private static ReadState[] ScanState2ReadState; // 0x20
	private Stream inStrm; // 0x10
	private byte[] data; // 0x18
	private int pos; // 0x20
	private int mark; // 0x24
	private int end; // 0x28
	private long offset; // 0x30
	private bool eof; // 0x38
	private bool sniffed; // 0x39
	private bool isEmpty; // 0x3A
	private int docState; // 0x3C
	private XmlSqlBinaryReader.SymbolTables symbolTables; // 0x40
	private XmlNameTable xnt; // 0x60
	private bool xntFromSettings; // 0x68
	private string xml; // 0x70
	private string xmlns; // 0x78
	private string nsxmlns; // 0x80
	private string baseUri; // 0x88
	private XmlSqlBinaryReader.ScanState state; // 0x90
	private XmlNodeType nodetype; // 0x94
	private BinXmlToken token; // 0x98
	private int attrIndex; // 0x9C
	private XmlSqlBinaryReader.QName qnameOther; // 0xA0
	private XmlSqlBinaryReader.QName qnameElement; // 0xB8
	private XmlNodeType parentNodeType; // 0xD0
	private XmlSqlBinaryReader.ElemInfo[] elementStack; // 0xD8
	private int elemDepth; // 0xE0
	private XmlSqlBinaryReader.AttrInfo[] attributes; // 0xE8
	private int[] attrHashTbl; // 0xF0
	private int attrCount; // 0xF8
	private int posAfterAttrs; // 0xFC
	private bool xmlspacePreserve; // 0x100
	private int tokLen; // 0x104
	private int tokDataPos; // 0x108
	private bool hasTypedValue; // 0x10C
	private Type valueType; // 0x110
	private string stringValue; // 0x118
	private Dictionary<string, XmlSqlBinaryReader.NamespaceDecl> namespaces; // 0x120
	private XmlSqlBinaryReader.NestedBinXml prevNameInfo; // 0x128
	private XmlReader textXmlReader; // 0x130
	private bool closeInput; // 0x138
	private bool checkCharacters; // 0x139
	private bool ignoreWhitespace; // 0x13A
	private bool ignorePIs; // 0x13B
	private bool ignoreComments; // 0x13C
	private DtdProcessing dtdProcessing; // 0x140
	private SecureStringHasher hasher; // 0x148
	private XmlCharType xmlCharType; // 0x150
	private Encoding unicode; // 0x158
	private byte version; // 0x160

	// Properties
	public override XmlReaderSettings Settings { get; }
	public override XmlNodeType NodeType { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Prefix { get; }
	public override string Value { get; }
	public override int Depth { get; }
	public override string BaseURI { get; }
	public override bool IsEmptyElement { get; }
	public override XmlSpace XmlSpace { get; }
	public override string XmlLang { get; }
	public override Type ValueType { get; }
	public override int AttributeCount { get; }
	public override bool EOF { get; }
	public override XmlNameTable NameTable { get; }
	public override ReadState ReadState { get; }

	// Methods

	// RVA: 0x1E7C2BC Offset: 0x1E7C2BC VA: 0x1E7C2BC
	public void .ctor(Stream stream, byte[] data, int len, string baseUri, bool closeInput, XmlReaderSettings settings) { }

	// RVA: 0x1E7ED30 Offset: 0x1E7ED30 VA: 0x1E7ED30 Slot: 5
	public override XmlReaderSettings get_Settings() { }

	// RVA: 0x1E7EE44 Offset: 0x1E7EE44 VA: 0x1E7EE44 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1E7EE4C Offset: 0x1E7EE4C VA: 0x1E7EE4C Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x1E7EE54 Offset: 0x1E7EE54 VA: 0x1E7EE54 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x1E7EE5C Offset: 0x1E7EE5C VA: 0x1E7EE5C Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x1E7EE64 Offset: 0x1E7EE64 VA: 0x1E7EE64 Slot: 11
	public override string get_Value() { }

	// RVA: 0x1E7FB54 Offset: 0x1E7FB54 VA: 0x1E7FB54 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x1E7FC00 Offset: 0x1E7FC00 VA: 0x1E7FC00 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x1E7FC08 Offset: 0x1E7FC08 VA: 0x1E7FC08 Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x1E7FC2C Offset: 0x1E7FC2C VA: 0x1E7FC2C Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x1E7FCB8 Offset: 0x1E7FCB8 VA: 0x1E7FCB8 Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x1E7FD88 Offset: 0x1E7FD88 VA: 0x1E7FD88 Slot: 20
	public override Type get_ValueType() { }

	// RVA: 0x1E7FD90 Offset: 0x1E7FD90 VA: 0x1E7FD90 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x1E7FDE0 Offset: 0x1E7FDE0 VA: 0x1E7FDE0 Slot: 23
	public override string GetAttribute(string name, string ns) { }

	// RVA: 0x1E7FFA0 Offset: 0x1E7FFA0 VA: 0x1E7FFA0 Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x1E80118 Offset: 0x1E80118 VA: 0x1E80118 Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x1E801F0 Offset: 0x1E801F0 VA: 0x1E801F0 Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x1E80380 Offset: 0x1E80380 VA: 0x1E80380 Slot: 26
	public override void MoveToAttribute(int i) { }

	// RVA: 0x1E80460 Offset: 0x1E80460 VA: 0x1E80460 Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x1E804DC Offset: 0x1E804DC VA: 0x1E804DC Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x1E8056C Offset: 0x1E8056C VA: 0x1E8056C Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x1E80630 Offset: 0x1E80630 VA: 0x1E80630 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x1E80640 Offset: 0x1E80640 VA: 0x1E80640 Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x1E809D8 Offset: 0x1E809D8 VA: 0x1E809D8 Slot: 33
	public override void Close() { }

	// RVA: 0x1E80A50 Offset: 0x1E80A50 VA: 0x1E80A50 Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x1E80A58 Offset: 0x1E80A58 VA: 0x1E80A58 Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x1E80B14 Offset: 0x1E80B14 VA: 0x1E80B14 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x1E80B74 Offset: 0x1E80B74 VA: 0x1E80B74 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x1E80C0C Offset: 0x1E80C0C VA: 0x1E80C0C Slot: 31
	public override bool Read() { }

	// RVA: 0x1E81534 Offset: 0x1E81534 VA: 0x1E81534 Slot: 53
	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x1E81860 Offset: 0x1E81860 VA: 0x1E81860 Slot: 55
	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	// RVA: 0x1E81A14 Offset: 0x1E81A14 VA: 0x1E81A14
	private void VerifyVersion(int requiredVersion, BinXmlToken token) { }

	// RVA: 0x1E7E2D8 Offset: 0x1E7E2D8 VA: 0x1E7E2D8
	private void AddInitNamespace(string prefix, string uri) { }

	// RVA: 0x1E81B3C Offset: 0x1E81B3C VA: 0x1E81B3C
	private void AddName() { }

	// RVA: 0x1E81D20 Offset: 0x1E81D20 VA: 0x1E81D20
	private void AddQName() { }

	// RVA: 0x1E82038 Offset: 0x1E82038 VA: 0x1E82038
	private void NameFlush() { }

	// RVA: 0x1E82094 Offset: 0x1E82094 VA: 0x1E82094
	private void SkipExtn() { }

	// RVA: 0x1E82184 Offset: 0x1E82184 VA: 0x1E82184
	private int ReadQNameRef() { }

	// RVA: 0x1E81F80 Offset: 0x1E81F80 VA: 0x1E81F80
	private int ReadNameRef() { }

	// RVA: 0x1E82230 Offset: 0x1E82230 VA: 0x1E82230
	private bool FillAllowEOF() { }

	// RVA: 0x1E82470 Offset: 0x1E82470 VA: 0x1E82470
	private void Fill_(int require) { }

	// RVA: 0x1E82168 Offset: 0x1E82168 VA: 0x1E82168
	private void Fill(int require) { }

	// RVA: 0x1E82584 Offset: 0x1E82584 VA: 0x1E82584
	private byte ReadByte() { }

	// RVA: 0x1E825F4 Offset: 0x1E825F4 VA: 0x1E825F4
	private ushort ReadUShort() { }

	// RVA: 0x1E82128 Offset: 0x1E82128 VA: 0x1E82128
	private int ParseMB32() { }

	// RVA: 0x1E8267C Offset: 0x1E8267C VA: 0x1E8267C
	private int ParseMB32_(byte b) { }

	// RVA: 0x1E82748 Offset: 0x1E82748 VA: 0x1E82748
	private int ParseMB32(int pos) { }

	// RVA: 0x1E82864 Offset: 0x1E82864 VA: 0x1E82864
	private int ParseMB64() { }

	// RVA: 0x1E828A4 Offset: 0x1E828A4 VA: 0x1E828A4
	private BinXmlToken PeekToken() { }

	// RVA: 0x1E82920 Offset: 0x1E82920 VA: 0x1E82920
	private BinXmlToken ReadToken() { }

	// RVA: 0x1E829A4 Offset: 0x1E829A4 VA: 0x1E829A4
	private BinXmlToken NextToken2(BinXmlToken token) { }

	// RVA: 0x1E82A28 Offset: 0x1E82A28 VA: 0x1E82A28
	private BinXmlToken NextToken1() { }

	// RVA: 0x1E82AB8 Offset: 0x1E82AB8 VA: 0x1E82AB8
	private BinXmlToken NextToken() { }

	// RVA: 0x1E82B28 Offset: 0x1E82B28 VA: 0x1E82B28
	private BinXmlToken PeekNextToken() { }

	// RVA: 0x1E807E8 Offset: 0x1E807E8 VA: 0x1E807E8
	private BinXmlToken RescanNextToken() { }

	// RVA: 0x1E81C7C Offset: 0x1E81C7C VA: 0x1E81C7C
	private string ParseText() { }

	// RVA: 0x1E82B5C Offset: 0x1E82B5C VA: 0x1E82B5C
	private int ScanText(out int start) { }

	// RVA: 0x1E7EF78 Offset: 0x1E7EF78 VA: 0x1E7EF78
	private string GetString(int pos, int cch) { }

	// RVA: 0x1E82C38 Offset: 0x1E82C38 VA: 0x1E82C38
	private string GetStringAligned(byte[] data, int offset, int cch) { }

	// RVA: 0x1E7FA30 Offset: 0x1E7FA30 VA: 0x1E7FA30
	private string GetAttributeText(int i) { }

	// RVA: 0x1E7FF04 Offset: 0x1E7FF04 VA: 0x1E7FF04
	private int LocateAttribute(string name, string ns) { }

	// RVA: 0x1E80020 Offset: 0x1E80020 VA: 0x1E80020
	private int LocateAttribute(string name) { }

	// RVA: 0x1E802A0 Offset: 0x1E802A0 VA: 0x1E802A0
	private void PositionOnAttribute(int i) { }

	// RVA: 0x1E82D0C Offset: 0x1E82D0C VA: 0x1E82D0C
	private void GrowElements() { }

	// RVA: 0x1E82D9C Offset: 0x1E82D9C VA: 0x1E82D9C
	private void GrowAttributes() { }

	// RVA: 0x1E82E28 Offset: 0x1E82E28 VA: 0x1E82E28
	private void ClearAttributes() { }

	// RVA: 0x1E82E38 Offset: 0x1E82E38 VA: 0x1E82E38
	private void PushNamespace(string prefix, string ns, bool implied) { }

	// RVA: 0x1E83188 Offset: 0x1E83188 VA: 0x1E83188
	private void PopNamespaces(XmlSqlBinaryReader.NamespaceDecl firstInScopeChain) { }

	// RVA: 0x1E83228 Offset: 0x1E83228 VA: 0x1E83228
	private void GenerateImpliedXmlnsAttrs() { }

	// RVA: 0x1E80E04 Offset: 0x1E80E04 VA: 0x1E80E04
	private bool ReadInit(bool skipXmlDecl) { }

	// RVA: 0x1E83394 Offset: 0x1E83394 VA: 0x1E83394
	private void ScanAttributes() { }

	// RVA: 0x1E83B00 Offset: 0x1E83B00 VA: 0x1E83B00
	private void SimpleCheckForDuplicateAttributes() { }

	// RVA: 0x1E83C6C Offset: 0x1E83C6C VA: 0x1E83C6C
	private void HashCheckForDuplicateAttributes() { }

	// RVA: 0x1E7F1E8 Offset: 0x1E7F1E8 VA: 0x1E7F1E8
	private string XmlDeclValue() { }

	// RVA: 0x1E7F0D4 Offset: 0x1E7F0D4 VA: 0x1E7F0D4
	private string CDATAValue() { }

	// RVA: 0x1E83FB4 Offset: 0x1E83FB4 VA: 0x1E83FB4
	private void FinishCDATA() { }

	// RVA: 0x1E8407C Offset: 0x1E8407C VA: 0x1E8407C
	private void FinishEndElement() { }

	// RVA: 0x1E81188 Offset: 0x1E81188 VA: 0x1E81188
	private bool ReadDoc() { }

	// RVA: 0x1E84B30 Offset: 0x1E84B30 VA: 0x1E84B30
	private void ImplReadData(BinXmlToken tokenType) { }

	// RVA: 0x1E840F4 Offset: 0x1E840F4 VA: 0x1E840F4
	private void ImplReadElement() { }

	// RVA: 0x1E84348 Offset: 0x1E84348 VA: 0x1E84348
	private void ImplReadEndElement() { }

	// RVA: 0x1E84434 Offset: 0x1E84434 VA: 0x1E84434
	private void ImplReadDoctype() { }

	// RVA: 0x1E84688 Offset: 0x1E84688 VA: 0x1E84688
	private void ImplReadPI() { }

	// RVA: 0x1E846F8 Offset: 0x1E846F8 VA: 0x1E846F8
	private void ImplReadComment() { }

	// RVA: 0x1E84730 Offset: 0x1E84730 VA: 0x1E84730
	private void ImplReadCDATA() { }

	// RVA: 0x1E84770 Offset: 0x1E84770 VA: 0x1E84770
	private void ImplReadNest() { }

	// RVA: 0x1E84820 Offset: 0x1E84820 VA: 0x1E84820
	private void ImplReadEndNest() { }

	// RVA: 0x1E84850 Offset: 0x1E84850 VA: 0x1E84850
	private void ImplReadXmlText() { }

	// RVA: 0x1E84D94 Offset: 0x1E84D94 VA: 0x1E84D94
	private void UpdateFromTextReader() { }

	// RVA: 0x1E80278 Offset: 0x1E80278 VA: 0x1E80278
	private bool UpdateFromTextReader(bool needUpdate) { }

	// RVA: 0x1E84CA8 Offset: 0x1E84CA8 VA: 0x1E84CA8
	private void CheckAllowContent() { }

	// RVA: 0x1E7E3B8 Offset: 0x1E7E3B8 VA: 0x1E7E3B8
	private void GenerateTokenTypeMap() { }

	// RVA: 0x1E808E4 Offset: 0x1E808E4 VA: 0x1E808E4
	private Type GetValueType(BinXmlToken token) { }

	// RVA: 0x1E808D8 Offset: 0x1E808D8 VA: 0x1E808D8
	private void ReScanOverValue(BinXmlToken token) { }

	// RVA: 0x1E83930 Offset: 0x1E83930 VA: 0x1E83930
	private XmlNodeType ScanOverValue(BinXmlToken token, bool attr, bool checkChars) { }

	// RVA: 0x1E850F8 Offset: 0x1E850F8 VA: 0x1E850F8
	private XmlNodeType ScanOverAnyValue(BinXmlToken token, bool attr, bool checkChars) { }

	// RVA: 0x1E84E40 Offset: 0x1E84E40 VA: 0x1E84E40
	private XmlNodeType CheckText(bool attr) { }

	// RVA: 0x1E85050 Offset: 0x1E85050 VA: 0x1E85050
	private XmlNodeType CheckTextIsWS() { }

	// RVA: 0x1E8551C Offset: 0x1E8551C VA: 0x1E8551C
	private void CheckValueTokenBounds() { }

	// RVA: 0x1E853FC Offset: 0x1E853FC VA: 0x1E853FC
	private int GetXsdKatmaiTokenLength(BinXmlToken token) { }

	// RVA: 0x1E85598 Offset: 0x1E85598 VA: 0x1E85598
	private int XsdKatmaiTimeScaleToValueLength(byte scale) { }

	// RVA: 0x1E8567C Offset: 0x1E8567C VA: 0x1E8567C
	private long ValueAsLong() { }

	// RVA: 0x1E85E84 Offset: 0x1E85E84 VA: 0x1E85E84
	private ulong ValueAsULong() { }

	// RVA: 0x1E85CD4 Offset: 0x1E85CD4 VA: 0x1E85CD4
	private Decimal ValueAsDecimal() { }

	// RVA: 0x1E85BA0 Offset: 0x1E85BA0 VA: 0x1E85BA0
	private double ValueAsDouble() { }

	// RVA: 0x1E8605C Offset: 0x1E8605C VA: 0x1E8605C
	private string ValueAsDateTimeString() { }

	// RVA: 0x1E7F334 Offset: 0x1E7F334 VA: 0x1E7F334
	private string ValueAsString(BinXmlToken token) { }

	// RVA: 0x1E85848 Offset: 0x1E85848 VA: 0x1E85848
	private short GetInt16(int pos) { }

	// RVA: 0x1E859F4 Offset: 0x1E859F4 VA: 0x1E859F4
	private ushort GetUInt16(int pos) { }

	// RVA: 0x1E85898 Offset: 0x1E85898 VA: 0x1E85898
	private int GetInt32(int pos) { }

	// RVA: 0x1E85A44 Offset: 0x1E85A44 VA: 0x1E85A44
	private uint GetUInt32(int pos) { }

	// RVA: 0x1E85918 Offset: 0x1E85918 VA: 0x1E85918
	private long GetInt64(int pos) { }

	// RVA: 0x1E85AC4 Offset: 0x1E85AC4 VA: 0x1E85AC4
	private ulong GetUInt64(int pos) { }

	// RVA: 0x1E85EF8 Offset: 0x1E85EF8 VA: 0x1E85EF8
	private float GetSingle(int offset) { }

	// RVA: 0x1E85F7C Offset: 0x1E85F7C VA: 0x1E85F7C
	private double GetDouble(int offset) { }

	// RVA: 0x1E81A84 Offset: 0x1E81A84 VA: 0x1E81A84
	private Exception ThrowUnexpectedToken(BinXmlToken token) { }

	// RVA: 0x1E82508 Offset: 0x1E82508 VA: 0x1E82508
	private Exception ThrowXmlException(string res) { }

	// RVA: 0x1E83820 Offset: 0x1E83820 VA: 0x1E83820
	private Exception ThrowXmlException(string res, string arg1, string arg2) { }

	// RVA: 0x1E83A74 Offset: 0x1E83A74 VA: 0x1E83A74
	private Exception ThrowNotSupported(string res) { }

	// RVA: 0x1E8642C Offset: 0x1E8642C VA: 0x1E8642C
	private static void .cctor() { }
}

// Namespace: 
