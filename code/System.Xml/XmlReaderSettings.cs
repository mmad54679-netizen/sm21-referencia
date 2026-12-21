// namespace: System.Xml
// kind: class
// source: dump.cs lines 180085-180287

public sealed class XmlReaderSettings // TypeDefIndex: 1860
{
	// Fields
	private bool useAsync; // 0x10
	private XmlNameTable nameTable; // 0x18
	private XmlResolver xmlResolver; // 0x20
	private int lineNumberOffset; // 0x28
	private int linePositionOffset; // 0x2C
	private ConformanceLevel conformanceLevel; // 0x30
	private bool checkCharacters; // 0x34
	private long maxCharactersInDocument; // 0x38
	private long maxCharactersFromEntities; // 0x40
	private bool ignoreWhitespace; // 0x48
	private bool ignorePIs; // 0x49
	private bool ignoreComments; // 0x4A
	private DtdProcessing dtdProcessing; // 0x4C
	private ValidationType validationType; // 0x50
	private XmlSchemaValidationFlags validationFlags; // 0x54
	private XmlSchemaSet schemas; // 0x58
	private ValidationEventHandler valEventHandler; // 0x60
	private bool closeInput; // 0x68
	private bool isReadOnly; // 0x69
	[CompilerGeneratedAttribute] // RVA: 0xD9E130 Offset: 0xD9E130 VA: 0xD9E130
	private bool <IsXmlResolverSet>k__BackingField; // 0x6A
	private static Nullable<bool> s_enableLegacyXmlSettings; // 0x0

	// Properties
	public bool Async { get; set; }
	public XmlNameTable NameTable { get; set; }
	internal bool IsXmlResolverSet { get; set; }
	public XmlResolver XmlResolver { set; }
	public int LineNumberOffset { get; set; }
	public int LinePositionOffset { get; set; }
	public ConformanceLevel ConformanceLevel { get; set; }
	public bool CheckCharacters { get; set; }
	public long MaxCharactersInDocument { get; set; }
	public long MaxCharactersFromEntities { get; set; }
	public bool IgnoreWhitespace { get; set; }
	public bool IgnoreProcessingInstructions { get; set; }
	public bool IgnoreComments { get; set; }
	public DtdProcessing DtdProcessing { get; set; }
	public bool CloseInput { get; set; }
	public ValidationType ValidationType { get; set; }
	public XmlSchemaValidationFlags ValidationFlags { get; set; }
	public XmlSchemaSet Schemas { get; set; }
	internal bool ReadOnly { set; }

	// Methods

	// RVA: 0x1E7BBF8 Offset: 0x1E7BBF8 VA: 0x1E7BBF8
	public void .ctor() { }

	// RVA: 0x1E7C844 Offset: 0x1E7C844 VA: 0x1E7C844
	public bool get_Async() { }

	// RVA: 0x1E7C84C Offset: 0x1E7C84C VA: 0x1E7C84C
	public void set_Async(bool value) { }

	// RVA: 0x1E7C98C Offset: 0x1E7C98C VA: 0x1E7C98C
	public XmlNameTable get_NameTable() { }

	// RVA: 0x1E7C994 Offset: 0x1E7C994 VA: 0x1E7C994
	public void set_NameTable(XmlNameTable value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9E510 Offset: 0xD9E510 VA: 0xD9E510
	// RVA: 0x1E7C9F8 Offset: 0x1E7C9F8 VA: 0x1E7C9F8
	internal bool get_IsXmlResolverSet() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9E520 Offset: 0xD9E520 VA: 0xD9E520
	// RVA: 0x1E7CA00 Offset: 0x1E7CA00 VA: 0x1E7CA00
	internal void set_IsXmlResolverSet(bool value) { }

	// RVA: 0x1E7CA0C Offset: 0x1E7CA0C VA: 0x1E7CA0C
	public void set_XmlResolver(XmlResolver value) { }

	// RVA: 0x1E7CA78 Offset: 0x1E7CA78 VA: 0x1E7CA78
	internal XmlResolver GetXmlResolver() { }

	// RVA: 0x1E7CA80 Offset: 0x1E7CA80 VA: 0x1E7CA80
	internal XmlResolver GetXmlResolver_CheckConfig() { }

	// RVA: 0x1E7CABC Offset: 0x1E7CABC VA: 0x1E7CABC
	public int get_LineNumberOffset() { }

	// RVA: 0x1E7CAC4 Offset: 0x1E7CAC4 VA: 0x1E7CAC4
	public void set_LineNumberOffset(int value) { }

	// RVA: 0x1E7CB28 Offset: 0x1E7CB28 VA: 0x1E7CB28
	public int get_LinePositionOffset() { }

	// RVA: 0x1E7CB30 Offset: 0x1E7CB30 VA: 0x1E7CB30
	public void set_LinePositionOffset(int value) { }

	// RVA: 0x1E7CB94 Offset: 0x1E7CB94 VA: 0x1E7CB94
	public ConformanceLevel get_ConformanceLevel() { }

	// RVA: 0x1E7CB9C Offset: 0x1E7CB9C VA: 0x1E7CB9C
	public void set_ConformanceLevel(ConformanceLevel value) { }

	// RVA: 0x1E7CC44 Offset: 0x1E7CC44 VA: 0x1E7CC44
	public bool get_CheckCharacters() { }

	// RVA: 0x1E7CC4C Offset: 0x1E7CC4C VA: 0x1E7CC4C
	public void set_CheckCharacters(bool value) { }

	// RVA: 0x1E7CCB4 Offset: 0x1E7CCB4 VA: 0x1E7CCB4
	public long get_MaxCharactersInDocument() { }

	// RVA: 0x1E7CCBC Offset: 0x1E7CCBC VA: 0x1E7CCBC
	public void set_MaxCharactersInDocument(long value) { }

	// RVA: 0x1E7CD60 Offset: 0x1E7CD60 VA: 0x1E7CD60
	public long get_MaxCharactersFromEntities() { }

	// RVA: 0x1E7CD68 Offset: 0x1E7CD68 VA: 0x1E7CD68
	public void set_MaxCharactersFromEntities(long value) { }

	// RVA: 0x1E7CE0C Offset: 0x1E7CE0C VA: 0x1E7CE0C
	public bool get_IgnoreWhitespace() { }

	// RVA: 0x1E7CE14 Offset: 0x1E7CE14 VA: 0x1E7CE14
	public void set_IgnoreWhitespace(bool value) { }

	// RVA: 0x1E7CE7C Offset: 0x1E7CE7C VA: 0x1E7CE7C
	public bool get_IgnoreProcessingInstructions() { }

	// RVA: 0x1E7CE84 Offset: 0x1E7CE84 VA: 0x1E7CE84
	public void set_IgnoreProcessingInstructions(bool value) { }

	// RVA: 0x1E7CEEC Offset: 0x1E7CEEC VA: 0x1E7CEEC
	public bool get_IgnoreComments() { }

	// RVA: 0x1E7CEF4 Offset: 0x1E7CEF4 VA: 0x1E7CEF4
	public void set_IgnoreComments(bool value) { }

	// RVA: 0x1E7CF5C Offset: 0x1E7CF5C VA: 0x1E7CF5C
	public DtdProcessing get_DtdProcessing() { }

	// RVA: 0x1E7CF64 Offset: 0x1E7CF64 VA: 0x1E7CF64
	public void set_DtdProcessing(DtdProcessing value) { }

	// RVA: 0x1E7D00C Offset: 0x1E7D00C VA: 0x1E7D00C
	public bool get_CloseInput() { }

	// RVA: 0x1E7D014 Offset: 0x1E7D014 VA: 0x1E7D014
	public void set_CloseInput(bool value) { }

	// RVA: 0x1E7D07C Offset: 0x1E7D07C VA: 0x1E7D07C
	public ValidationType get_ValidationType() { }

	// RVA: 0x1E7D084 Offset: 0x1E7D084 VA: 0x1E7D084
	public void set_ValidationType(ValidationType value) { }

	// RVA: 0x1E7D12C Offset: 0x1E7D12C VA: 0x1E7D12C
	public XmlSchemaValidationFlags get_ValidationFlags() { }

	// RVA: 0x1E7D134 Offset: 0x1E7D134 VA: 0x1E7D134
	public void set_ValidationFlags(XmlSchemaValidationFlags value) { }

	// RVA: 0x1E7D1DC Offset: 0x1E7D1DC VA: 0x1E7D1DC
	public XmlSchemaSet get_Schemas() { }

	// RVA: 0x1E7D248 Offset: 0x1E7D248 VA: 0x1E7D248
	public void set_Schemas(XmlSchemaSet value) { }

	// RVA: 0x1E7D2AC Offset: 0x1E7D2AC VA: 0x1E7D2AC
	public XmlReaderSettings Clone() { }

	// RVA: 0x1E7D31C Offset: 0x1E7D31C VA: 0x1E7D31C
	internal ValidationEventHandler GetEventHandler() { }

	// RVA: 0x1E7BC24 Offset: 0x1E7BC24 VA: 0x1E7BC24
	internal XmlReader CreateReader(Stream input, Uri baseUri, string baseUriString, XmlParserContext inputContext) { }

	// RVA: 0x1E7BE48 Offset: 0x1E7BE48 VA: 0x1E7BE48
	internal XmlReader CreateReader(TextReader input, string baseUriString, XmlParserContext inputContext) { }

	// RVA: 0x1E7D324 Offset: 0x1E7D324 VA: 0x1E7D324
	internal void set_ReadOnly(bool value) { }

	// RVA: 0x1E7C8B4 Offset: 0x1E7C8B4 VA: 0x1E7C8B4
	private void CheckReadOnly(string propertyName) { }

	// RVA: 0x1E7C83C Offset: 0x1E7C83C VA: 0x1E7C83C
	private void Initialize() { }

	// RVA: 0x1E7D330 Offset: 0x1E7D330 VA: 0x1E7D330
	private void Initialize(XmlResolver resolver) { }

	// RVA: 0x1E7D3A0 Offset: 0x1E7D3A0 VA: 0x1E7D3A0
	private static XmlResolver CreateDefaultResolver() { }

	// RVA: 0x1E7C6CC Offset: 0x1E7C6CC VA: 0x1E7C6CC
	internal XmlReader AddValidation(XmlReader reader) { }

	// RVA: 0x1E7D550 Offset: 0x1E7D550 VA: 0x1E7D550
	private XmlValidatingReaderImpl CreateDtdValidatingReader(XmlReader baseReader) { }

	// RVA: 0x1E7D3FC Offset: 0x1E7D3FC VA: 0x1E7D3FC
	internal static bool EnableLegacyXmlSettings() { }
}

// Namespace: System.Xml
