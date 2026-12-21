// namespace: System.Xml
// kind: class
// source: dump.cs lines 180571-181527

internal class XmlTextReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver // TypeDefIndex: 1864
{
	// Fields
	private readonly bool useAsync; // 0x10
	private XmlTextReaderImpl.LaterInitParam laterInitParam; // 0x18
	private XmlCharType xmlCharType; // 0x20
	private XmlTextReaderImpl.ParsingState ps; // 0x28
	private XmlTextReaderImpl.ParsingFunction parsingFunction; // 0xA0
	private XmlTextReaderImpl.ParsingFunction nextParsingFunction; // 0xA4
	private XmlTextReaderImpl.ParsingFunction nextNextParsingFunction; // 0xA8
	private XmlTextReaderImpl.NodeData[] nodes; // 0xB0
	private XmlTextReaderImpl.NodeData curNode; // 0xB8
	private int index; // 0xC0
	private int curAttrIndex; // 0xC4
	private int attrCount; // 0xC8
	private int attrHashtable; // 0xCC
	private int attrDuplWalkCount; // 0xD0
	private bool attrNeedNamespaceLookup; // 0xD4
	private bool fullAttrCleanup; // 0xD5
	private XmlTextReaderImpl.NodeData[] attrDuplSortingArray; // 0xD8
	private XmlNameTable nameTable; // 0xE0
	private bool nameTableFromSettings; // 0xE8
	private XmlResolver xmlResolver; // 0xF0
	private string url; // 0xF8
	private bool normalize; // 0x100
	private bool supportNamespaces; // 0x101
	private WhitespaceHandling whitespaceHandling; // 0x104
	private DtdProcessing dtdProcessing; // 0x108
	private EntityHandling entityHandling; // 0x10C
	private bool ignorePIs; // 0x110
	private bool ignoreComments; // 0x111
	private bool checkCharacters; // 0x112
	private int lineNumberOffset; // 0x114
	private int linePositionOffset; // 0x118
	private bool closeInput; // 0x11C
	private long maxCharactersInDocument; // 0x120
	private long maxCharactersFromEntities; // 0x128
	private bool v1Compat; // 0x130
	private XmlNamespaceManager namespaceManager; // 0x138
	private string lastPrefix; // 0x140
	private XmlTextReaderImpl.XmlContext xmlContext; // 0x148
	private XmlTextReaderImpl.ParsingState[] parsingStatesStack; // 0x150
	private int parsingStatesStackTop; // 0x158
	private string reportedBaseUri; // 0x160
	private Encoding reportedEncoding; // 0x168
	private IDtdInfo dtdInfo; // 0x170
	private XmlNodeType fragmentType; // 0x178
	private XmlParserContext fragmentParserContext; // 0x180
	private bool fragment; // 0x188
	private IncrementalReadDecoder incReadDecoder; // 0x190
	private XmlTextReaderImpl.IncrementalReadState incReadState; // 0x198
	private LineInfo incReadLineInfo; // 0x19C
	private int incReadDepth; // 0x1A4
	private int incReadLeftStartPos; // 0x1A8
	private int incReadLeftEndPos; // 0x1AC
	private int attributeValueBaseEntityId; // 0x1B0
	private bool emptyEntityInAttributeResolved; // 0x1B4
	private IValidationEventHandling validationEventHandling; // 0x1B8
	private XmlTextReaderImpl.OnDefaultAttributeUseDelegate onDefaultAttributeUse; // 0x1C0
	private bool validatingReaderCompatFlag; // 0x1C8
	private bool addDefaultAttributesAndNormalize; // 0x1C9
	private StringBuilder stringBuilder; // 0x1D0
	private bool rootElementParsed; // 0x1D8
	private bool standalone; // 0x1D9
	private int nextEntityId; // 0x1DC
	private XmlTextReaderImpl.ParsingMode parsingMode; // 0x1E0
	private ReadState readState; // 0x1E4
	private IDtdEntityInfo lastEntity; // 0x1E8
	private bool afterResetState; // 0x1F0
	private int documentStartBytePos; // 0x1F4
	private int readValueOffset; // 0x1F8
	private long charactersInDocument; // 0x200
	private long charactersFromEntities; // 0x208
	private Dictionary<IDtdEntityInfo, IDtdEntityInfo> currentEntities; // 0x210
	private bool disableUndeclaredEntityCheck; // 0x218
	private XmlReader outerReader; // 0x220
	private bool xmlResolverIsSet; // 0x228
	private string Xml; // 0x230
	private string XmlNs; // 0x238
	private Task<Tuple<int, int, int, bool>> parseText_dummyTask; // 0x240

	// Properties
	public override XmlReaderSettings Settings { get; }
	public override XmlNodeType NodeType { get; }
	public override string Name { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Prefix { get; }
	public override string Value { get; }
	public override int Depth { get; }
	public override string BaseURI { get; }
	public override bool IsEmptyElement { get; }
	public override bool IsDefault { get; }
	public override char QuoteChar { get; }
	public override XmlSpace XmlSpace { get; }
	public override string XmlLang { get; }
	public override ReadState ReadState { get; }
	public override bool EOF { get; }
	public override XmlNameTable NameTable { get; }
	public override bool CanResolveEntity { get; }
	public override int AttributeCount { get; }
	internal XmlReader OuterReader { set; }
	public override bool CanReadValueChunk { get; }
	public int LineNumber { get; }
	public int LinePosition { get; }
	internal bool Namespaces { get; set; }
	internal bool Normalization { get; set; }
	internal WhitespaceHandling WhitespaceHandling { set; }
	internal EntityHandling EntityHandling { set; }
	internal bool IsResolverSet { get; }
	internal XmlResolver XmlResolver { set; }
	internal XmlNameTable DtdParserProxy_NameTable { get; }
	internal IXmlNamespaceResolver DtdParserProxy_NamespaceResolver { get; }
	internal bool DtdParserProxy_DtdValidation { get; }
	internal bool DtdParserProxy_Normalization { get; }
	internal bool DtdParserProxy_Namespaces { get; }
	internal bool DtdParserProxy_V1CompatibilityMode { get; }
	internal Uri DtdParserProxy_BaseUri { get; }
	internal bool DtdParserProxy_IsEof { get; }
	internal char[] DtdParserProxy_ParsingBuffer { get; }
	internal int DtdParserProxy_ParsingBufferLength { get; }
	internal int DtdParserProxy_CurrentPosition { get; set; }
	internal int DtdParserProxy_EntityStackLength { get; }
	internal bool DtdParserProxy_IsEntityEolNormalized { get; }
	internal IValidationEventHandling DtdParserProxy_ValidationEventHandling { get; }
	internal int DtdParserProxy_LineNo { get; }
	internal int DtdParserProxy_LineStartPosition { get; }
	private bool IsResolverNull { get; }
	private bool InAttributeValueIterator { get; }
	private bool DtdValidation { get; }
	private bool InEntity { get; }
	internal override IDtdInfo DtdInfo { get; }
	internal IValidationEventHandling ValidationEventHandling { set; }
	internal XmlTextReaderImpl.OnDefaultAttributeUseDelegate OnDefaultAttributeUse { set; }
	internal bool XmlValidatingReaderCompatibilityMode { set; }
	internal XmlNodeType FragmentType { get; }
	internal object InternalSchemaType { set; }
	internal object InternalTypedValue { get; set; }
	internal bool StandAlone { get; }
	internal override XmlNamespaceManager NamespaceManager { get; }
	internal bool V1Compat { get; }
	internal bool DisableUndeclaredEntityCheck { set; }

	// Methods

	// RVA: 0x257DF88 Offset: 0x257DF88 VA: 0x257DF88
	internal void .ctor(XmlNameTable nt) { }

	// RVA: 0x257E2C0 Offset: 0x257E2C0 VA: 0x257E2C0
	private void .ctor(XmlResolver resolver, XmlReaderSettings settings, XmlParserContext context) { }

	// RVA: 0x257CF34 Offset: 0x257CF34 VA: 0x257CF34
	internal void .ctor(Stream input) { }

	// RVA: 0x257D07C Offset: 0x257D07C VA: 0x257D07C
	internal void .ctor(string url, Stream input, XmlNameTable nt) { }

	// RVA: 0x257D1F8 Offset: 0x257D1F8 VA: 0x257D1F8
	internal void .ctor(TextReader input) { }

	// RVA: 0x257D330 Offset: 0x257D330 VA: 0x257D330
	internal void .ctor(TextReader input, XmlNameTable nt) { }

	// RVA: 0x257E970 Offset: 0x257E970 VA: 0x257E970
	internal void .ctor(string url, TextReader input, XmlNameTable nt) { }

	// RVA: 0x257EA40 Offset: 0x257EA40 VA: 0x257EA40
	internal void .ctor(string xmlFragment, XmlNodeType fragType, XmlParserContext context) { }

	// RVA: 0x257EE44 Offset: 0x257EE44 VA: 0x257EE44
	internal void .ctor(string xmlFragment, XmlParserContext context) { }

	// RVA: 0x257EF50 Offset: 0x257EF50 VA: 0x257EF50
	private void FinishInitUriString() { }

	// RVA: 0x257F52C Offset: 0x257F52C VA: 0x257F52C
	internal void .ctor(Stream stream, byte[] bytes, int byteCount, XmlReaderSettings settings, Uri baseUri, string baseUriStr, XmlParserContext context, bool closeInput) { }

	// RVA: 0x257F83C Offset: 0x257F83C VA: 0x257F83C
	private void FinishInitStream() { }

	// RVA: 0x257F8C8 Offset: 0x257F8C8 VA: 0x257F8C8
	internal void .ctor(TextReader input, XmlReaderSettings settings, string baseUriStr, XmlParserContext context) { }

	// RVA: 0x257F9DC Offset: 0x257F9DC VA: 0x257F9DC
	private void FinishInitTextReader() { }

	// RVA: 0x257FA4C Offset: 0x257FA4C VA: 0x257FA4C
	internal void .ctor(string xmlFragment, XmlParserContext context, XmlReaderSettings settings) { }

	// RVA: 0x257FAF8 Offset: 0x257FAF8 VA: 0x257FAF8 Slot: 5
	public override XmlReaderSettings get_Settings() { }

	// RVA: 0x257FC78 Offset: 0x257FC78 VA: 0x257FC78 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x257FC94 Offset: 0x257FC94 VA: 0x257FC94 Slot: 7
	public override string get_Name() { }

	// RVA: 0x257FCD8 Offset: 0x257FCD8 VA: 0x257FCD8 Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x257FCF4 Offset: 0x257FCF4 VA: 0x257FCF4 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x257FD10 Offset: 0x257FD10 VA: 0x257FD10 Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x257FD2C Offset: 0x257FD2C VA: 0x257FD2C Slot: 11
	public override string get_Value() { }

	// RVA: 0x257FF84 Offset: 0x257FF84 VA: 0x257FF84 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x257FFA0 Offset: 0x257FFA0 VA: 0x257FFA0 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x257FFA8 Offset: 0x257FFA8 VA: 0x257FFA8 Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x2580004 Offset: 0x2580004 VA: 0x2580004 Slot: 15
	public override bool get_IsDefault() { }

	// RVA: 0x2580060 Offset: 0x2580060 VA: 0x2580060 Slot: 16
	public override char get_QuoteChar() { }

	// RVA: 0x2580090 Offset: 0x2580090 VA: 0x2580090 Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x25800AC Offset: 0x25800AC VA: 0x25800AC Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x25800C8 Offset: 0x25800C8 VA: 0x25800C8 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x25800D0 Offset: 0x25800D0 VA: 0x25800D0 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x25800E0 Offset: 0x25800E0 VA: 0x25800E0 Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x25800E8 Offset: 0x25800E8 VA: 0x25800E8 Slot: 38
	public override bool get_CanResolveEntity() { }

	// RVA: 0x25800F0 Offset: 0x25800F0 VA: 0x25800F0 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x25800F8 Offset: 0x25800F8 VA: 0x25800F8 Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x258035C Offset: 0x258035C VA: 0x258035C Slot: 23
	public override string GetAttribute(string localName, string namespaceURI) { }

	// RVA: 0x25804F8 Offset: 0x25804F8 VA: 0x25804F8 Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x25805CC Offset: 0x25805CC VA: 0x25805CC Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x258076C Offset: 0x258076C VA: 0x258076C Slot: 26
	public override void MoveToAttribute(int i) { }

	// RVA: 0x2580860 Offset: 0x2580860 VA: 0x2580860 Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x25808E8 Offset: 0x25808E8 VA: 0x25808E8 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x2580984 Offset: 0x2580984 VA: 0x2580984 Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x2580A20 Offset: 0x2580A20 VA: 0x2580A20
	private void FinishInit() { }

	// RVA: 0x2580A5C Offset: 0x2580A5C VA: 0x2580A5C Slot: 31
	public override bool Read() { }

	// RVA: 0x2582AEC Offset: 0x2582AEC VA: 0x2582AEC Slot: 33
	public override void Close() { }

	// RVA: 0x2582BB8 Offset: 0x2582BB8 VA: 0x2582BB8 Slot: 35
	public override void Skip() { }

	// RVA: 0x2582D48 Offset: 0x2582D48 VA: 0x2582D48 Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x2582D7C Offset: 0x2582D7C VA: 0x2582D7C Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x2583498 Offset: 0x2583498 VA: 0x2583498 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x2583B58 Offset: 0x2583B58 VA: 0x2583B58
	internal void set_OuterReader(XmlReader value) { }

	// RVA: 0x257D83C Offset: 0x257D83C VA: 0x257D83C
	internal void MoveOffEntityReference() { }

	// RVA: 0x2583B60 Offset: 0x2583B60 VA: 0x2583B60 Slot: 42
	public override string ReadString() { }

	// RVA: 0x2583B88 Offset: 0x2583B88 VA: 0x2583B88 Slot: 40
	public override bool get_CanReadValueChunk() { }

	// RVA: 0x2583B90 Offset: 0x2583B90 VA: 0x2583B90 Slot: 41
	public override int ReadValueChunk(char[] buffer, int index, int count) { }

	// RVA: 0x2584764 Offset: 0x2584764 VA: 0x2584764 Slot: 53
	public bool HasLineInfo() { }

	// RVA: 0x257D944 Offset: 0x257D944 VA: 0x257D944 Slot: 54
	public int get_LineNumber() { }

	// RVA: 0x257D988 Offset: 0x257D988 VA: 0x257D988 Slot: 55
	public int get_LinePosition() { }

	// RVA: 0x2584774 Offset: 0x2584774 VA: 0x2584774 Slot: 56
	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x2584798 Offset: 0x2584798 VA: 0x2584798 Slot: 57
	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	// RVA: 0x25847A8 Offset: 0x25847A8 VA: 0x25847A8 Slot: 58
	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	// RVA: 0x257D9D4 Offset: 0x257D9D4 VA: 0x257D9D4
	internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x257DA4C Offset: 0x257DA4C VA: 0x257DA4C
	internal string LookupPrefix(string namespaceName) { }

	// RVA: 0x25847CC Offset: 0x25847CC VA: 0x25847CC
	internal bool get_Namespaces() { }

	// RVA: 0x25847D4 Offset: 0x25847D4 VA: 0x25847D4
	internal void set_Namespaces(bool value) { }

	// RVA: 0x2584994 Offset: 0x2584994 VA: 0x2584994
	internal bool get_Normalization() { }

	// RVA: 0x257DAC4 Offset: 0x257DAC4 VA: 0x257DAC4
	internal void set_Normalization(bool value) { }

	// RVA: 0x257DC10 Offset: 0x257DC10 VA: 0x257DC10
	internal void set_WhitespaceHandling(WhitespaceHandling value) { }

	// RVA: 0x257DD20 Offset: 0x257DD20 VA: 0x257DD20
	internal void set_EntityHandling(EntityHandling value) { }

	// RVA: 0x258499C Offset: 0x258499C VA: 0x258499C
	internal bool get_IsResolverSet() { }

	// RVA: 0x257DDE8 Offset: 0x257DDE8 VA: 0x257DDE8
	internal void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x25849A4 Offset: 0x25849A4 VA: 0x25849A4
	internal XmlNameTable get_DtdParserProxy_NameTable() { }

	// RVA: 0x25849AC Offset: 0x25849AC VA: 0x25849AC
	internal IXmlNamespaceResolver get_DtdParserProxy_NamespaceResolver() { }

	// RVA: 0x25849B4 Offset: 0x25849B4 VA: 0x25849B4
	internal bool get_DtdParserProxy_DtdValidation() { }

	// RVA: 0x25849D4 Offset: 0x25849D4 VA: 0x25849D4
	internal bool get_DtdParserProxy_Normalization() { }

	// RVA: 0x25849DC Offset: 0x25849DC VA: 0x25849DC
	internal bool get_DtdParserProxy_Namespaces() { }

	// RVA: 0x25849E4 Offset: 0x25849E4 VA: 0x25849E4
	internal bool get_DtdParserProxy_V1CompatibilityMode() { }

	// RVA: 0x25849EC Offset: 0x25849EC VA: 0x25849EC
	internal Uri get_DtdParserProxy_BaseUri() { }

	// RVA: 0x2584AA0 Offset: 0x2584AA0 VA: 0x2584AA0
	internal bool get_DtdParserProxy_IsEof() { }

	// RVA: 0x2584AA8 Offset: 0x2584AA8 VA: 0x2584AA8
	internal char[] get_DtdParserProxy_ParsingBuffer() { }

	// RVA: 0x2584AB0 Offset: 0x2584AB0 VA: 0x2584AB0
	internal int get_DtdParserProxy_ParsingBufferLength() { }

	// RVA: 0x2584AB8 Offset: 0x2584AB8 VA: 0x2584AB8
	internal int get_DtdParserProxy_CurrentPosition() { }

	// RVA: 0x2584AC0 Offset: 0x2584AC0 VA: 0x2584AC0
	internal void set_DtdParserProxy_CurrentPosition(int value) { }

	// RVA: 0x2584AC8 Offset: 0x2584AC8 VA: 0x2584AC8
	internal int get_DtdParserProxy_EntityStackLength() { }

	// RVA: 0x2584AD4 Offset: 0x2584AD4 VA: 0x2584AD4
	internal bool get_DtdParserProxy_IsEntityEolNormalized() { }

	// RVA: 0x2584ADC Offset: 0x2584ADC VA: 0x2584ADC
	internal IValidationEventHandling get_DtdParserProxy_ValidationEventHandling() { }

	// RVA: 0x2584AE4 Offset: 0x2584AE4 VA: 0x2584AE4
	internal void DtdParserProxy_OnNewLine(int pos) { }

	// RVA: 0x2584B0C Offset: 0x2584B0C VA: 0x2584B0C
	internal int get_DtdParserProxy_LineNo() { }

	// RVA: 0x2584B14 Offset: 0x2584B14 VA: 0x2584B14
	internal int get_DtdParserProxy_LineStartPosition() { }

	// RVA: 0x2584B1C Offset: 0x2584B1C VA: 0x2584B1C
	internal int DtdParserProxy_ReadData() { }

	// RVA: 0x2584F60 Offset: 0x2584F60 VA: 0x2584F60
	internal int DtdParserProxy_ParseNumericCharRef(StringBuilder internalSubsetBuilder) { }

	// RVA: 0x2585040 Offset: 0x2585040 VA: 0x2585040
	internal int DtdParserProxy_ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder) { }

	// RVA: 0x25850B8 Offset: 0x25850B8 VA: 0x25850B8
	internal void DtdParserProxy_ParsePI(StringBuilder sb) { }

	// RVA: 0x2585468 Offset: 0x2585468 VA: 0x2585468
	internal void DtdParserProxy_ParseComment(StringBuilder sb) { }

	// RVA: 0x25858B0 Offset: 0x25858B0 VA: 0x25858B0
	private bool get_IsResolverNull() { }

	// RVA: 0x25858FC Offset: 0x25858FC VA: 0x25858FC
	private XmlResolver GetTempResolver() { }

	// RVA: 0x2585964 Offset: 0x2585964 VA: 0x2585964
	internal bool DtdParserProxy_PushEntity(IDtdEntityInfo entity, out int entityId) { }

	// RVA: 0x25861A0 Offset: 0x25861A0 VA: 0x25861A0
	internal bool DtdParserProxy_PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId) { }

	// RVA: 0x2586248 Offset: 0x2586248 VA: 0x2586248
	internal bool DtdParserProxy_PushExternalSubset(string systemId, string publicId) { }

	// RVA: 0x2586980 Offset: 0x2586980 VA: 0x2586980
	internal void DtdParserProxy_PushInternalDtd(string baseUri, string internalDtd) { }

	// RVA: 0x2586C10 Offset: 0x2586C10 VA: 0x2586C10
	internal void DtdParserProxy_Throw(Exception e) { }

	// RVA: 0x2586CD8 Offset: 0x2586CD8 VA: 0x2586CD8
	internal void DtdParserProxy_OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo) { }

	// RVA: 0x2586DEC Offset: 0x2586DEC VA: 0x2586DEC
	internal void DtdParserProxy_OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo) { }

	// RVA: 0x2586E7C Offset: 0x2586E7C VA: 0x2586E7C
	private void Throw(int pos, string res, string arg) { }

	// RVA: 0x2586F34 Offset: 0x2586F34 VA: 0x2586F34
	private void Throw(int pos, string res, string[] args) { }

	// RVA: 0x2586FEC Offset: 0x2586FEC VA: 0x2586FEC
	private void Throw(int pos, string res) { }

	// RVA: 0x257F7D0 Offset: 0x257F7D0 VA: 0x257F7D0
	private void Throw(string res) { }

	// RVA: 0x2587050 Offset: 0x2587050 VA: 0x2587050
	private void Throw(string res, int lineNo, int linePos) { }

	// RVA: 0x2586E94 Offset: 0x2586E94 VA: 0x2586E94
	private void Throw(string res, string arg) { }

	// RVA: 0x25870F0 Offset: 0x25870F0 VA: 0x25870F0
	private void Throw(string res, string arg, int lineNo, int linePos) { }

	// RVA: 0x2586F4C Offset: 0x2586F4C VA: 0x2586F4C
	private void Throw(string res, string[] args) { }

	// RVA: 0x2587180 Offset: 0x2587180 VA: 0x2587180
	private void Throw(string res, string arg, Exception innerException) { }

	// RVA: 0x2587214 Offset: 0x2587214 VA: 0x2587214
	private void Throw(string res, string[] args, Exception innerException) { }

	// RVA: 0x2586C1C Offset: 0x2586C1C VA: 0x2586C1C
	private void Throw(Exception e) { }

	// RVA: 0x25872D0 Offset: 0x25872D0 VA: 0x25872D0
	private void ReThrow(Exception e, int lineNo, int linePos) { }

	// RVA: 0x25828B8 Offset: 0x25828B8 VA: 0x25828B8
	private void ThrowWithoutLineInfo(string res) { }

	// RVA: 0x2587378 Offset: 0x2587378 VA: 0x2587378
	private void ThrowWithoutLineInfo(string res, string arg) { }

	// RVA: 0x25873F4 Offset: 0x25873F4 VA: 0x25873F4
	private void ThrowWithoutLineInfo(string res, string[] args, Exception innerException) { }

	// RVA: 0x2587480 Offset: 0x2587480 VA: 0x2587480
	private void ThrowInvalidChar(char[] data, int length, int invCharPos) { }

	// RVA: 0x25872BC Offset: 0x25872BC VA: 0x25872BC
	private void SetErrorState() { }

	// RVA: 0x2585804 Offset: 0x2585804 VA: 0x2585804
	private void SendValidationEvent(XmlSeverityType severity, string code, string arg, int lineNo, int linePos) { }

	// RVA: 0x25874F8 Offset: 0x25874F8 VA: 0x25874F8
	private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException exception) { }

	// RVA: 0x2580698 Offset: 0x2580698 VA: 0x2580698
	private bool get_InAttributeValueIterator() { }

	// RVA: 0x25806BC Offset: 0x25806BC VA: 0x25806BC
	private void FinishAttributeValueIterator() { }

	// RVA: 0x25849C4 Offset: 0x25849C4 VA: 0x25849C4
	private bool get_DtdValidation() { }

	// RVA: 0x257E8D8 Offset: 0x257E8D8 VA: 0x257E8D8
	private void InitStreamInput(Stream stream, Encoding encoding) { }

	// RVA: 0x257E954 Offset: 0x257E954 VA: 0x257E954
	private void InitStreamInput(string baseUriStr, Stream stream, Encoding encoding) { }

	// RVA: 0x2587708 Offset: 0x2587708 VA: 0x2587708
	private void InitStreamInput(Uri baseUri, Stream stream, Encoding encoding) { }

	// RVA: 0x258776C Offset: 0x258776C VA: 0x258776C
	private void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, Encoding encoding) { }

	// RVA: 0x257F23C Offset: 0x257F23C VA: 0x257F23C
	private void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, byte[] bytes, int byteCount, Encoding encoding) { }

	// RVA: 0x257EA34 Offset: 0x257EA34 VA: 0x257EA34
	private void InitTextReaderInput(string baseUriStr, TextReader input) { }

	// RVA: 0x2587AC0 Offset: 0x2587AC0 VA: 0x2587AC0
	private void InitTextReaderInput(string baseUriStr, Uri baseUri, TextReader input) { }

	// RVA: 0x257EB54 Offset: 0x257EB54 VA: 0x257EB54
	private void InitStringInput(string baseUriStr, Encoding originalEncoding, string str) { }

	// RVA: 0x257EC38 Offset: 0x257EC38 VA: 0x257EC38
	private void InitFragmentReader(XmlNodeType fragmentType, XmlParserContext parserContext, bool allowXmlDeclFragment) { }

	// RVA: 0x257F4B8 Offset: 0x257F4B8 VA: 0x257F4B8
	private void ProcessDtdFromParserContext(XmlParserContext context) { }

	// RVA: 0x25815BC Offset: 0x25815BC VA: 0x25815BC
	private void OpenUrl() { }

	// RVA: 0x2587DAC Offset: 0x2587DAC VA: 0x2587DAC
	private void OpenUrlDelegate(object xmlResolver) { }

	// RVA: 0x258777C Offset: 0x258777C VA: 0x258777C
	private Encoding DetectEncoding() { }

	// RVA: 0x258799C Offset: 0x258799C VA: 0x258799C
	private void SetupEncoding(Encoding encoding) { }

	// RVA: 0x2587EA4 Offset: 0x2587EA4 VA: 0x2587EA4
	private void SwitchEncoding(Encoding newEncoding) { }

	// RVA: 0x2588054 Offset: 0x2588054 VA: 0x2588054
	private Encoding CheckEncoding(string newEncodingName) { }

	// RVA: 0x2587FA8 Offset: 0x2587FA8 VA: 0x2587FA8
	private void UnDecodeChars() { }

	// RVA: 0x2588338 Offset: 0x2588338 VA: 0x2588338
	private void SwitchEncodingToUTF8() { }

	// RVA: 0x2584B20 Offset: 0x2584B20 VA: 0x2584B20
	private int ReadData() { }

	// RVA: 0x25883FC Offset: 0x25883FC VA: 0x25883FC
	private int GetChars(int maxCharsCount) { }

	// RVA: 0x2588548 Offset: 0x2588548 VA: 0x2588548
	private void InvalidCharRecovery(ref int bytesCount, out int charsCount) { }

	// RVA: 0x2582AF4 Offset: 0x2582AF4 VA: 0x2582AF4
	internal void Close(bool closeInput) { }

	// RVA: 0x25887F0 Offset: 0x25887F0 VA: 0x25887F0
	private void ShiftBuffer(int sourcePos, int destPos, int count) { }

	// RVA: 0x258175C Offset: 0x258175C VA: 0x258175C
	private bool ParseXmlDeclaration(bool isTextDecl) { }

	// RVA: 0x2581120 Offset: 0x2581120 VA: 0x2581120
	private bool ParseDocumentContent() { }

	// RVA: 0x2580E18 Offset: 0x2580E18 VA: 0x2580E18
	private bool ParseElementContent() { }

	// RVA: 0x2589DD8 Offset: 0x2589DD8 VA: 0x2589DD8
	private void ThrowUnclosedElements() { }

	// RVA: 0x2588D08 Offset: 0x2588D08 VA: 0x2588D08
	private void ParseElement() { }

	// RVA: 0x258A608 Offset: 0x258A608 VA: 0x258A608
	private void AddDefaultAttributesAndNormalize() { }

	// RVA: 0x25899E0 Offset: 0x25899E0 VA: 0x25899E0
	private void ParseEndElement() { }

	// RVA: 0x258B744 Offset: 0x258B744 VA: 0x258B744
	private void ThrowTagMismatch(XmlTextReaderImpl.NodeData startTag) { }

	// RVA: 0x258A004 Offset: 0x258A004 VA: 0x258A004
	private void ParseAttributes() { }

	// RVA: 0x258AF30 Offset: 0x258AF30 VA: 0x258AF30
	private void ElementNamespaceLookup() { }

	// RVA: 0x258B68C Offset: 0x258B68C VA: 0x258B68C
	private void AttributeNamespaceLookup() { }

	// RVA: 0x258C870 Offset: 0x258C870 VA: 0x258C870
	private void AttributeDuplCheck() { }

	// RVA: 0x258C4DC Offset: 0x258C4DC VA: 0x258C4DC
	private void OnDefaultNamespaceDecl(XmlTextReaderImpl.NodeData attr) { }

	// RVA: 0x258C5DC Offset: 0x258C5DC VA: 0x258C5DC
	private void OnNamespaceDecl(XmlTextReaderImpl.NodeData attr) { }

	// RVA: 0x258C6BC Offset: 0x258C6BC VA: 0x258C6BC
	private void OnXmlReservedAttribute(XmlTextReaderImpl.NodeData attr) { }

	// RVA: 0x258BB74 Offset: 0x258BB74 VA: 0x258BB74
	private void ParseAttributeValueSlow(int curPos, char quoteChar, XmlTextReaderImpl.NodeData attr) { }

	// RVA: 0x258CF18 Offset: 0x258CF18 VA: 0x258CF18
	private void AddAttributeChunkToList(XmlTextReaderImpl.NodeData attr, XmlTextReaderImpl.NodeData chunk, ref XmlTextReaderImpl.NodeData lastChunk) { }

	// RVA: 0x2589430 Offset: 0x2589430 VA: 0x2589430
	private bool ParseText() { }

	// RVA: 0x2584048 Offset: 0x2584048 VA: 0x2584048
	private bool ParseText(out int startPos, out int endPos, ref int outOrChars) { }

	// RVA: 0x257FD7C Offset: 0x257FD7C VA: 0x257FD7C
	private void FinishPartialValue() { }

	// RVA: 0x257FE3C Offset: 0x257FE3C VA: 0x257FE3C
	private void FinishOtherValueIterator() { }

	// RVA: 0x2582944 Offset: 0x2582944 VA: 0x2582944
	private void SkipPartialTextValue() { }

	// RVA: 0x2582990 Offset: 0x2582990 VA: 0x2582990
	private void FinishReadValueChunk() { }

	// RVA: 0x25829B0 Offset: 0x25829B0 VA: 0x25829B0
	private void FinishReadContentAsBinary() { }

	// RVA: 0x2582A0C Offset: 0x2582A0C VA: 0x2582A0C
	private void FinishReadElementContentAsBinary() { }

	// RVA: 0x25897CC Offset: 0x25897CC VA: 0x25897CC
	private bool ParseRootLevelWhitespace() { }

	// RVA: 0x2582434 Offset: 0x2582434 VA: 0x2582434
	private void ParseEntityReference() { }

	// RVA: 0x2589180 Offset: 0x2589180 VA: 0x2589180
	private XmlTextReaderImpl.EntityType HandleEntityReference(bool isInAttributeValue, XmlTextReaderImpl.EntityExpandType expandType, out int charRefEndPos) { }

	// RVA: 0x25836D8 Offset: 0x25836D8 VA: 0x25836D8
	private XmlTextReaderImpl.EntityType HandleGeneralEntityReference(string name, bool isInAttributeValue, bool pushFakeEntityIfNullResolver, int entityStartLinePos) { }

	// RVA: 0x2588328 Offset: 0x2588328 VA: 0x2588328
	private bool get_InEntity() { }

	// RVA: 0x25875D0 Offset: 0x25875D0 VA: 0x25875D0
	private bool HandleEntityEnd(bool checkEntityNesting) { }

	// RVA: 0x25824B0 Offset: 0x25824B0 VA: 0x25824B0
	private void SetupEndEntityNodeInContent() { }

	// RVA: 0x258D314 Offset: 0x258D314 VA: 0x258D314
	private void SetupEndEntityNodeInAttribute() { }

	// RVA: 0x2588A30 Offset: 0x2588A30 VA: 0x2588A30
	private bool ParsePI() { }

	// RVA: 0x2585100 Offset: 0x2585100 VA: 0x2585100
	private bool ParsePI(StringBuilder piInDtdStringBuilder) { }

	// RVA: 0x258D390 Offset: 0x258D390 VA: 0x258D390
	private bool ParsePIValue(out int outStartPos, out int outEndPos) { }

	// RVA: 0x2588A38 Offset: 0x2588A38 VA: 0x2588A38
	private bool ParseComment() { }

	// RVA: 0x2588AA0 Offset: 0x2588AA0 VA: 0x2588AA0
	private void ParseCData() { }

	// RVA: 0x2585614 Offset: 0x2585614 VA: 0x2585614
	private void ParseCDataOrComment(XmlNodeType type) { }

	// RVA: 0x258D724 Offset: 0x258D724 VA: 0x258D724
	private bool ParseCDataOrComment(XmlNodeType type, out int outStartPos, out int outEndPos) { }

	// RVA: 0x2588AA8 Offset: 0x2588AA8 VA: 0x2588AA8
	private bool ParseDoctypeDecl() { }

	// RVA: 0x258DB48 Offset: 0x258DB48 VA: 0x258DB48
	private void ParseDtd() { }

	// RVA: 0x258DE70 Offset: 0x258DE70 VA: 0x258DE70
	private void SkipDtd() { }

	// RVA: 0x258E1CC Offset: 0x258E1CC VA: 0x258E1CC
	private void SkipPublicOrSystemIdLiteral() { }

	// RVA: 0x258E288 Offset: 0x258E288 VA: 0x258E288
	private void SkipUntil(char stopChar, bool recognizeLiterals) { }

	// RVA: 0x2586728 Offset: 0x2586728 VA: 0x2586728
	private int EatWhitespaces(StringBuilder sb) { }

	// RVA: 0x258D11C Offset: 0x258D11C VA: 0x258D11C
	private int ParseCharRefInline(int startPos, out int charCount, out XmlTextReaderImpl.EntityType entityType) { }

	// RVA: 0x2584F8C Offset: 0x2584F8C VA: 0x2584F8C
	private int ParseNumericCharRef(bool expand, StringBuilder internalSubsetBuilder, out XmlTextReaderImpl.EntityType entityType) { }

	// RVA: 0x258E6F8 Offset: 0x258E6F8 VA: 0x258E6F8
	private int ParseNumericCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder, out int charCount, out XmlTextReaderImpl.EntityType entityType) { }

	// RVA: 0x2585048 Offset: 0x2585048 VA: 0x2585048
	private int ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder) { }

	// RVA: 0x258ED3C Offset: 0x258ED3C VA: 0x258ED3C
	private int ParseNamedCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder) { }

	// RVA: 0x258888C Offset: 0x258888C VA: 0x258888C
	private int ParseName() { }

	// RVA: 0x2589F5C Offset: 0x2589F5C VA: 0x2589F5C
	private int ParseQName(out int colonPos) { }

	// RVA: 0x258F02C Offset: 0x258F02C VA: 0x258F02C
	private int ParseQName(bool isQName, int startOffset, out int colonPos) { }

	// RVA: 0x258F28C Offset: 0x258F28C VA: 0x258F28C
	private bool ReadDataInName(ref int pos) { }

	// RVA: 0x258CF48 Offset: 0x258CF48 VA: 0x258CF48
	private string ParseEntityName() { }

	// RVA: 0x2582390 Offset: 0x2582390 VA: 0x2582390
	private XmlTextReaderImpl.NodeData AddNode(int nodeIndex, int nodeDepth) { }

	// RVA: 0x258F2D8 Offset: 0x258F2D8 VA: 0x258F2D8
	private XmlTextReaderImpl.NodeData AllocNode(int nodeIndex, int nodeDepth) { }

	// RVA: 0x2586D68 Offset: 0x2586D68 VA: 0x2586D68
	private XmlTextReaderImpl.NodeData AddAttributeNoChecks(string name, int attrDepth) { }

	// RVA: 0x258B9C4 Offset: 0x258B9C4 VA: 0x258B9C4
	private XmlTextReaderImpl.NodeData AddAttribute(int endNamePos, int colonPos) { }

	// RVA: 0x258F430 Offset: 0x258F430 VA: 0x258F430
	private XmlTextReaderImpl.NodeData AddAttribute(string localName, string prefix, string nameWPrefix) { }

	// RVA: 0x25823E0 Offset: 0x25823E0 VA: 0x25823E0
	private void PopElementContext() { }

	// RVA: 0x2584AF8 Offset: 0x2584AF8 VA: 0x2584AF8
	private void OnNewLine(int pos) { }

	// RVA: 0x2582820 Offset: 0x2582820 VA: 0x2582820
	private void OnEof() { }

	// RVA: 0x258CBA8 Offset: 0x258CBA8 VA: 0x258CBA8
	private string LookupNamespace(XmlTextReaderImpl.NodeData node) { }

	// RVA: 0x258CCE0 Offset: 0x258CCE0 VA: 0x258CCE0
	private void AddNamespace(string prefix, string uri, XmlTextReaderImpl.NodeData attr) { }

	// RVA: 0x2582358 Offset: 0x2582358 VA: 0x2582358
	private void ResetAttributes() { }

	// RVA: 0x258F62C Offset: 0x258F62C VA: 0x258F62C
	private void FullAttributeCleanup() { }

	// RVA: 0x258CC5C Offset: 0x258CC5C VA: 0x258CC5C
	private void PushXmlContext() { }

	// RVA: 0x258F574 Offset: 0x258F574 VA: 0x258F574
	private void PopXmlContext() { }

	// RVA: 0x258D2CC Offset: 0x258D2CC VA: 0x258D2CC
	private XmlNodeType GetWhitespaceType() { }

	// RVA: 0x258D084 Offset: 0x258D084 VA: 0x258D084
	private XmlNodeType GetTextNodeType(int orChars) { }

	// RVA: 0x2586380 Offset: 0x2586380 VA: 0x2586380
	private void PushExternalEntityOrSubset(string publicId, string systemId, Uri baseUri, string entityName) { }

	// RVA: 0x258F6A8 Offset: 0x258F6A8 VA: 0x258F6A8
	private bool OpenAndPush(Uri uri) { }

	// RVA: 0x2585A80 Offset: 0x2585A80 VA: 0x2585A80
	private bool PushExternalEntity(IDtdEntityInfo entity) { }

	// RVA: 0x2585E4C Offset: 0x2585E4C VA: 0x2585E4C
	private void PushInternalEntity(IDtdEntityInfo entity) { }

	// RVA: 0x25861F0 Offset: 0x25861F0 VA: 0x25861F0
	private void PopEntity() { }

	// RVA: 0x258F8CC Offset: 0x258F8CC VA: 0x258F8CC
	private void RegisterEntity(IDtdEntityInfo entity) { }

	// RVA: 0x258FA7C Offset: 0x258FA7C VA: 0x258FA7C
	private void UnregisterEntity() { }

	// RVA: 0x25869F0 Offset: 0x25869F0 VA: 0x25869F0
	private void PushParsingState() { }

	// RVA: 0x25886D8 Offset: 0x25886D8 VA: 0x25886D8
	private void PopParsingState() { }

	// RVA: 0x258FAE8 Offset: 0x258FAE8 VA: 0x258FAE8
	private int IncrementalRead() { }

	// RVA: 0x2582638 Offset: 0x2582638 VA: 0x2582638
	private void FinishIncrementalRead() { }

	// RVA: 0x25826A4 Offset: 0x25826A4 VA: 0x25826A4
	private bool ParseFragmentAttribute() { }

	// RVA: 0x2582FE4 Offset: 0x2582FE4 VA: 0x2582FE4
	private bool ParseAttributeValueChunk() { }

	// RVA: 0x2582734 Offset: 0x2582734 VA: 0x2582734
	private void ParseXmlDeclarationFragment() { }

	// RVA: 0x2588A90 Offset: 0x2588A90 VA: 0x2588A90
	private void ThrowUnexpectedToken(int pos, string expectedToken) { }

	// RVA: 0x2588884 Offset: 0x2588884 VA: 0x2588884
	private void ThrowUnexpectedToken(string expectedToken1) { }

	// RVA: 0x2588CF8 Offset: 0x2588CF8 VA: 0x2588CF8
	private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2) { }

	// RVA: 0x25888B8 Offset: 0x25888B8 VA: 0x25888B8
	private void ThrowUnexpectedToken(string expectedToken1, string expectedToken2) { }

	// RVA: 0x2588CF0 Offset: 0x2588CF0 VA: 0x2588CF0
	private string ParseUnexpectedToken(int pos) { }

	// RVA: 0x2590420 Offset: 0x2590420 VA: 0x2590420
	private string ParseUnexpectedToken() { }

	// RVA: 0x258B944 Offset: 0x258B944 VA: 0x258B944
	private void ThrowExpectingWhitespace(int pos) { }

	// RVA: 0x2580194 Offset: 0x2580194 VA: 0x2580194
	private int GetIndexOfAttributeWithoutPrefix(string name) { }

	// RVA: 0x2580288 Offset: 0x2580288 VA: 0x2580288
	private int GetIndexOfAttributeWithPrefix(string name) { }

	// RVA: 0x258D194 Offset: 0x258D194 VA: 0x258D194
	private bool ZeroEndingStream(int pos) { }

	// RVA: 0x2587B80 Offset: 0x2587B80 VA: 0x2587B80
	private void ParseDtdFromParserContext() { }

	// RVA: 0x258D224 Offset: 0x258D224 VA: 0x258D224
	private bool MoveToNextContentNode(bool moveIfOnContentNode) { }

	// RVA: 0x257E6C0 Offset: 0x257E6C0 VA: 0x257E6C0
	private void SetupFromParserContext(XmlParserContext context, XmlReaderSettings settings) { }

	// RVA: 0x2590500 Offset: 0x2590500 VA: 0x2590500 Slot: 52
	internal override IDtdInfo get_DtdInfo() { }

	// RVA: 0x2590508 Offset: 0x2590508 VA: 0x2590508
	internal void SetDtdInfo(IDtdInfo newDtdInfo) { }

	// RVA: 0x259065C Offset: 0x259065C VA: 0x259065C
	internal void set_ValidationEventHandling(IValidationEventHandling value) { }

	// RVA: 0x2590664 Offset: 0x2590664 VA: 0x2590664
	internal void set_OnDefaultAttributeUse(XmlTextReaderImpl.OnDefaultAttributeUseDelegate value) { }

	// RVA: 0x257DE9C Offset: 0x257DE9C VA: 0x257DE9C
	internal void set_XmlValidatingReaderCompatibilityMode(bool value) { }

	// RVA: 0x259066C Offset: 0x259066C VA: 0x259066C
	internal XmlNodeType get_FragmentType() { }

	// RVA: 0x2590674 Offset: 0x2590674 VA: 0x2590674
	internal void ChangeCurrentNodeType(XmlNodeType newNodeType) { }

	// RVA: 0x2590690 Offset: 0x2590690 VA: 0x2590690
	internal XmlResolver GetResolver() { }

	// RVA: 0x25906D4 Offset: 0x25906D4 VA: 0x25906D4
	internal void set_InternalSchemaType(object value) { }

	// RVA: 0x25906F0 Offset: 0x25906F0 VA: 0x25906F0
	internal object get_InternalTypedValue() { }

	// RVA: 0x259070C Offset: 0x259070C VA: 0x259070C
	internal void set_InternalTypedValue(object value) { }

	// RVA: 0x2590728 Offset: 0x2590728 VA: 0x2590728
	internal bool get_StandAlone() { }

	// RVA: 0x2590730 Offset: 0x2590730 VA: 0x2590730 Slot: 51
	internal override XmlNamespaceManager get_NamespaceManager() { }

	// RVA: 0x2590738 Offset: 0x2590738 VA: 0x2590738
	internal bool get_V1Compat() { }

	// RVA: 0x258AFC8 Offset: 0x258AFC8 VA: 0x258AFC8
	private bool AddDefaultAttributeDtd(IDtdDefaultAttributeInfo defAttrInfo, bool definedInDtd, XmlTextReaderImpl.NodeData[] nameSortedNodeData) { }

	// RVA: 0x2590994 Offset: 0x2590994 VA: 0x2590994
	internal bool AddDefaultAttributeNonDtd(SchemaAttDef attrDef) { }

	// RVA: 0x2590740 Offset: 0x2590740 VA: 0x2590740
	private XmlTextReaderImpl.NodeData AddDefaultAttributeInternal(string localName, string ns, string prefix, string value, int lineNo, int linePos, int valueLineNo, int valueLinePos, bool isXmlAttribute) { }

	// RVA: 0x2590BAC Offset: 0x2590BAC VA: 0x2590BAC
	internal void set_DisableUndeclaredEntityCheck(bool value) { }

	// RVA: 0x257F6D0 Offset: 0x257F6D0 VA: 0x257F6D0
	private bool UriEqual(Uri uri1, string uri1Str, string uri2Str, XmlResolver resolver) { }

	// RVA: 0x2586B38 Offset: 0x2586B38 VA: 0x2586B38
	private void RegisterConsumedCharacters(long characters, bool inEntityReference) { }

	// RVA: 0x2590BB8 Offset: 0x2590BB8 VA: 0x2590BB8
	internal static string StripSpaces(string value) { }

	// RVA: 0x2590DC8 Offset: 0x2590DC8 VA: 0x2590DC8
	internal static void StripSpaces(char[] value, int index, ref int len) { }

	// RVA: 0x2584744 Offset: 0x2584744 VA: 0x2584744
	internal static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count) { }

	// RVA: 0x25883F4 Offset: 0x25883F4 VA: 0x25883F4
	internal static void BlockCopy(byte[] src, int srcOffset, byte[] dst, int dstOffset, int count) { }
}

// Namespace: 
