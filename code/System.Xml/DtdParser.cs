// namespace: System.Xml
// kind: class
// source: dump.cs lines 187913-188276

internal class DtdParser : IDtdParser // TypeDefIndex: 1977
{
	// Fields
	private IDtdParserAdapter readerAdapter; // 0x10
	private IDtdParserAdapterWithValidation readerAdapterWithValidation; // 0x18
	private XmlNameTable nameTable; // 0x20
	private SchemaInfo schemaInfo; // 0x28
	private XmlCharType xmlCharType; // 0x30
	private string systemId; // 0x38
	private string publicId; // 0x40
	private bool normalize; // 0x48
	private bool validate; // 0x49
	private bool supportNamespaces; // 0x4A
	private bool v1Compat; // 0x4B
	private char[] chars; // 0x50
	private int charsUsed; // 0x58
	private int curPos; // 0x5C
	private DtdParser.ScanningFunction scanningFunction; // 0x60
	private DtdParser.ScanningFunction nextScaningFunction; // 0x64
	private DtdParser.ScanningFunction savedScanningFunction; // 0x68
	private bool whitespaceSeen; // 0x6C
	private int tokenStartPos; // 0x70
	private int colonPos; // 0x74
	private StringBuilder internalSubsetValueSb; // 0x78
	private int externalEntitiesDepth; // 0x80
	private int currentEntityId; // 0x84
	private bool freeFloatingDtd; // 0x88
	private bool hasFreeFloatingInternalSubset; // 0x89
	private StringBuilder stringBuilder; // 0x90
	private int condSectionDepth; // 0x98
	private LineInfo literalLineInfo; // 0x9C
	private char literalQuoteChar; // 0xA4
	private string documentBaseUri; // 0xA8
	private string externalDtdBaseUri; // 0xB0
	private Dictionary<string, DtdParser.UndeclaredNotation> undeclaredNotations; // 0xB8
	private int[] condSectionEntityIds; // 0xC0

	// Properties
	private bool ParsingInternalSubset { get; }
	private bool IgnoreEntityReferences { get; }
	private bool SaveInternalSubsetValue { get; }
	private bool ParsingTopLevelMarkup { get; }
	private bool SupportNamespaces { get; }
	private bool Normalize { get; }
	private int LineNo { get; }
	private int LinePos { get; }
	private string BaseUriStr { get; }

	// Methods

	// RVA: 0x1EFB8F8 Offset: 0x1EFB8F8 VA: 0x1EFB8F8
	private void .ctor() { }

	// RVA: 0x1EFB9CC Offset: 0x1EFB9CC VA: 0x1EFB9CC
	internal static IDtdParser Create() { }

	// RVA: 0x1EFBA24 Offset: 0x1EFBA24 VA: 0x1EFBA24
	private void Initialize(IDtdParserAdapter readerAdapter) { }

	// RVA: 0x1EFBDE8 Offset: 0x1EFBDE8 VA: 0x1EFBDE8
	private void InitializeFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter) { }

	// RVA: 0x1EFC248 Offset: 0x1EFC248 VA: 0x1EFC248 Slot: 4
	private IDtdInfo System.Xml.IDtdParser.ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset) { }

	// RVA: 0x1EFC440 Offset: 0x1EFC440 VA: 0x1EFC440 Slot: 5
	private IDtdInfo System.Xml.IDtdParser.ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter) { }

	// RVA: 0x1EFC470 Offset: 0x1EFC470 VA: 0x1EFC470
	private bool get_ParsingInternalSubset() { }

	// RVA: 0x1EFC480 Offset: 0x1EFC480 VA: 0x1EFC480
	private bool get_IgnoreEntityReferences() { }

	// RVA: 0x1EFC490 Offset: 0x1EFC490 VA: 0x1EFC490
	private bool get_SaveInternalSubsetValue() { }

	// RVA: 0x1EFC560 Offset: 0x1EFC560 VA: 0x1EFC560
	private bool get_ParsingTopLevelMarkup() { }

	// RVA: 0x1EFC590 Offset: 0x1EFC590 VA: 0x1EFC590
	private bool get_SupportNamespaces() { }

	// RVA: 0x1EFC598 Offset: 0x1EFC598 VA: 0x1EFC598
	private bool get_Normalize() { }

	// RVA: 0x1EFC27C Offset: 0x1EFC27C VA: 0x1EFC27C
	private void Parse(bool saveInternalSubset) { }

	// RVA: 0x1EFC604 Offset: 0x1EFC604 VA: 0x1EFC604
	private void ParseInDocumentDtd(bool saveInternalSubset) { }

	// RVA: 0x1EFC5A0 Offset: 0x1EFC5A0 VA: 0x1EFC5A0
	private void ParseFreeFloatingDtd() { }

	// RVA: 0x1EFDB10 Offset: 0x1EFDB10 VA: 0x1EFDB10
	private void ParseInternalSubset() { }

	// RVA: 0x1EFDB14 Offset: 0x1EFDB14 VA: 0x1EFDB14
	private void ParseExternalSubset() { }

	// RVA: 0x1EFDCD8 Offset: 0x1EFDCD8 VA: 0x1EFDCD8
	private void ParseSubset() { }

	// RVA: 0x1EFDFE0 Offset: 0x1EFDFE0 VA: 0x1EFDFE0
	private void ParseAttlistDecl() { }

	// RVA: 0x1EFF9BC Offset: 0x1EFF9BC VA: 0x1EFF9BC
	private void ParseAttlistType(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors) { }

	// RVA: 0x1EFFEDC Offset: 0x1EFFEDC VA: 0x1EFFEDC
	private void ParseAttlistDefault(SchemaAttDef attrDef, bool ignoreErrors) { }

	// RVA: 0x1EFE538 Offset: 0x1EFE538 VA: 0x1EFE538
	private void ParseElementDecl() { }

	// RVA: 0x1F00630 Offset: 0x1F00630 VA: 0x1F00630
	private void ParseElementOnlyContent(ParticleContentValidator pcv, int startParenEntityId) { }

	// RVA: 0x1F00954 Offset: 0x1F00954 VA: 0x1F00954
	private void ParseHowMany(ParticleContentValidator pcv) { }

	// RVA: 0x1F003AC Offset: 0x1F003AC VA: 0x1F003AC
	private void ParseElementMixedContent(ParticleContentValidator pcv, int startParenEntityId) { }

	// RVA: 0x1EFE8A4 Offset: 0x1EFE8A4 VA: 0x1EFE8A4
	private void ParseEntityDecl() { }

	// RVA: 0x1EFEBB8 Offset: 0x1EFEBB8 VA: 0x1EFEBB8
	private void ParseNotationDecl() { }

	// RVA: 0x1F00178 Offset: 0x1F00178 VA: 0x1F00178
	private void AddUndeclaredNotation(string notationName) { }

	// RVA: 0x1EFED90 Offset: 0x1EFED90 VA: 0x1EFED90
	private void ParseComment() { }

	// RVA: 0x1EFEFE8 Offset: 0x1EFEFE8 VA: 0x1EFEFE8
	private void ParsePI() { }

	// RVA: 0x1EFF1D0 Offset: 0x1EFF1D0 VA: 0x1EFF1D0
	private void ParseCondSection() { }

	// RVA: 0x1EFD61C Offset: 0x1EFD61C VA: 0x1EFD61C
	private void ParseExternalId(DtdParser.Token idTokenType, DtdParser.Token declType, out string publicId, out string systemId) { }

	// RVA: 0x1EFCB7C Offset: 0x1EFCB7C VA: 0x1EFCB7C
	private DtdParser.Token GetToken(bool needWhiteSpace) { }

	// RVA: 0x1F011E8 Offset: 0x1F011E8 VA: 0x1F011E8
	private DtdParser.Token ScanSubsetContent() { }

	// RVA: 0x1F0115C Offset: 0x1F0115C VA: 0x1F0115C
	private DtdParser.Token ScanNameExpected() { }

	// RVA: 0x1F0118C Offset: 0x1F0118C VA: 0x1F0118C
	private DtdParser.Token ScanQNameExpected() { }

	// RVA: 0x1F011BC Offset: 0x1F011BC VA: 0x1F011BC
	private DtdParser.Token ScanNmtokenExpected() { }

	// RVA: 0x1F018FC Offset: 0x1F018FC VA: 0x1F018FC
	private DtdParser.Token ScanDoctype1() { }

	// RVA: 0x1F01A38 Offset: 0x1F01A38 VA: 0x1F01A38
	private DtdParser.Token ScanDoctype2() { }

	// RVA: 0x1F03DA0 Offset: 0x1F03DA0 VA: 0x1F03DA0
	private DtdParser.Token ScanClosingTag() { }

	// RVA: 0x1F01AF0 Offset: 0x1F01AF0 VA: 0x1F01AF0
	private DtdParser.Token ScanElement1() { }

	// RVA: 0x1F01CCC Offset: 0x1F01CCC VA: 0x1F01CCC
	private DtdParser.Token ScanElement2() { }

	// RVA: 0x1F01E74 Offset: 0x1F01E74 VA: 0x1F01E74
	private DtdParser.Token ScanElement3() { }

	// RVA: 0x1F01F08 Offset: 0x1F01F08 VA: 0x1F01F08
	private DtdParser.Token ScanElement4() { }

	// RVA: 0x1F01FE4 Offset: 0x1F01FE4 VA: 0x1F01FE4
	private DtdParser.Token ScanElement5() { }

	// RVA: 0x1F020E0 Offset: 0x1F020E0 VA: 0x1F020E0
	private DtdParser.Token ScanElement6() { }

	// RVA: 0x1F021B4 Offset: 0x1F021B4 VA: 0x1F021B4
	private DtdParser.Token ScanElement7() { }

	// RVA: 0x1F02220 Offset: 0x1F02220 VA: 0x1F02220
	private DtdParser.Token ScanAttlist1() { }

	// RVA: 0x1F022F4 Offset: 0x1F022F4 VA: 0x1F022F4
	private DtdParser.Token ScanAttlist2() { }

	// RVA: 0x1F02970 Offset: 0x1F02970 VA: 0x1F02970
	private DtdParser.Token ScanAttlist3() { }

	// RVA: 0x1F02A20 Offset: 0x1F02A20 VA: 0x1F02A20
	private DtdParser.Token ScanAttlist4() { }

	// RVA: 0x1F02AF4 Offset: 0x1F02AF4 VA: 0x1F02AF4
	private DtdParser.Token ScanAttlist5() { }

	// RVA: 0x1F02BC8 Offset: 0x1F02BC8 VA: 0x1F02BC8
	private DtdParser.Token ScanAttlist6() { }

	// RVA: 0x1F02F48 Offset: 0x1F02F48 VA: 0x1F02F48
	private DtdParser.Token ScanAttlist7() { }

	// RVA: 0x1F04438 Offset: 0x1F04438 VA: 0x1F04438
	private DtdParser.Token ScanLiteral(DtdParser.LiteralType literalType) { }

	// RVA: 0x1F04EEC Offset: 0x1F04EEC VA: 0x1F04EEC
	private XmlQualifiedName ScanEntityName() { }

	// RVA: 0x1F03008 Offset: 0x1F03008 VA: 0x1F03008
	private DtdParser.Token ScanNotation1() { }

	// RVA: 0x1F0310C Offset: 0x1F0310C VA: 0x1F0310C
	private DtdParser.Token ScanSystemId() { }

	// RVA: 0x1F032F8 Offset: 0x1F032F8 VA: 0x1F032F8
	private DtdParser.Token ScanEntity1() { }

	// RVA: 0x1F03380 Offset: 0x1F03380 VA: 0x1F03380
	private DtdParser.Token ScanEntity2() { }

	// RVA: 0x1F034B8 Offset: 0x1F034B8 VA: 0x1F034B8
	private DtdParser.Token ScanEntity3() { }

	// RVA: 0x1F031C4 Offset: 0x1F031C4 VA: 0x1F031C4
	private DtdParser.Token ScanPublicId1() { }

	// RVA: 0x1F0327C Offset: 0x1F0327C VA: 0x1F0327C
	private DtdParser.Token ScanPublicId2() { }

	// RVA: 0x1F035E0 Offset: 0x1F035E0 VA: 0x1F035E0
	private DtdParser.Token ScanCondSection1() { }

	// RVA: 0x1F03888 Offset: 0x1F03888 VA: 0x1F03888
	private DtdParser.Token ScanCondSection2() { }

	// RVA: 0x1F03930 Offset: 0x1F03930 VA: 0x1F03930
	private DtdParser.Token ScanCondSection3() { }

	// RVA: 0x1F040D4 Offset: 0x1F040D4 VA: 0x1F040D4
	private void ScanName() { }

	// RVA: 0x1F040DC Offset: 0x1F040DC VA: 0x1F040DC
	private void ScanQName() { }

	// RVA: 0x1F05238 Offset: 0x1F05238 VA: 0x1F05238
	private void ScanQName(bool isQName) { }

	// RVA: 0x1F054AC Offset: 0x1F054AC VA: 0x1F054AC
	private bool ReadDataInName() { }

	// RVA: 0x1F040E4 Offset: 0x1F040E4 VA: 0x1F040E4
	private void ScanNmtoken() { }

	// RVA: 0x1F04248 Offset: 0x1F04248 VA: 0x1F04248
	private bool EatPublicKeyword() { }

	// RVA: 0x1F04340 Offset: 0x1F04340 VA: 0x1F04340
	private bool EatSystemKeyword() { }

	// RVA: 0x1EFD4A8 Offset: 0x1EFD4A8 VA: 0x1EFD4A8
	private XmlQualifiedName GetNameQualified(bool canHavePrefix) { }

	// RVA: 0x1F0015C Offset: 0x1F0015C VA: 0x1F0015C
	private string GetNameString() { }

	// RVA: 0x1F002B8 Offset: 0x1F002B8 VA: 0x1F002B8
	private string GetNmtokenString() { }

	// RVA: 0x1F00340 Offset: 0x1F00340 VA: 0x1F00340
	private string GetValue() { }

	// RVA: 0x1F002D4 Offset: 0x1F002D4 VA: 0x1F002D4
	private string GetValueWithStrippedSpaces() { }

	// RVA: 0x1F03E44 Offset: 0x1F03E44 VA: 0x1F03E44
	private int ReadData() { }

	// RVA: 0x1EFC9D8 Offset: 0x1EFC9D8 VA: 0x1EFC9D8
	private void LoadParsingBuffer() { }

	// RVA: 0x1EFDB08 Offset: 0x1EFDB08 VA: 0x1EFDB08
	private void SaveParsingBuffer() { }

	// RVA: 0x1EFF500 Offset: 0x1EFF500 VA: 0x1EFF500
	private void SaveParsingBuffer(int internalSubsetValueEndPos) { }

	// RVA: 0x1F01040 Offset: 0x1F01040 VA: 0x1F01040
	private bool HandleEntityReference(bool paramEntity, bool inLiteral, bool inAttribute) { }

	// RVA: 0x1F05704 Offset: 0x1F05704 VA: 0x1F05704
	private bool HandleEntityReference(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute) { }

	// RVA: 0x1F03F18 Offset: 0x1F03F18 VA: 0x1F03F18
	private bool HandleEntityEnd(bool inLiteral) { }

	// RVA: 0x1F05048 Offset: 0x1F05048 VA: 0x1F05048
	private SchemaEntity VerifyEntityReference(XmlQualifiedName entityName, bool paramEntity, bool mustBeDeclared, bool inAttribute) { }

	// RVA: 0x1EFF424 Offset: 0x1EFF424 VA: 0x1EFF424
	private void SendValidationEvent(int pos, XmlSeverityType severity, string code, string arg) { }

	// RVA: 0x1F00094 Offset: 0x1F00094 VA: 0x1F00094
	private void SendValidationEvent(XmlSeverityType severity, string code, string arg) { }

	// RVA: 0x1EFC888 Offset: 0x1EFC888 VA: 0x1EFC888
	private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException e) { }

	// RVA: 0x1F00088 Offset: 0x1F00088 VA: 0x1F00088
	private bool IsAttributeValueType(DtdParser.Token token) { }

	// RVA: 0x1EFF674 Offset: 0x1EFF674 VA: 0x1EFF674
	private int get_LineNo() { }

	// RVA: 0x1EFF728 Offset: 0x1EFF728 VA: 0x1EFF728
	private int get_LinePos() { }

	// RVA: 0x1EFC764 Offset: 0x1EFC764 VA: 0x1EFC764
	private string get_BaseUriStr() { }

	// RVA: 0x1EFD454 Offset: 0x1EFD454 VA: 0x1EFD454
	private void OnUnexpectedError() { }

	// RVA: 0x1EFF160 Offset: 0x1EFF160 VA: 0x1EFF160
	private void Throw(int curPos, string res) { }

	// RVA: 0x1F009DC Offset: 0x1F009DC VA: 0x1F009DC
	private void Throw(int curPos, string res, string arg) { }

	// RVA: 0x1F00DC4 Offset: 0x1F00DC4 VA: 0x1F00DC4
	private void Throw(int curPos, string res, string[] args) { }

	// RVA: 0x1EFF7E8 Offset: 0x1EFF7E8 VA: 0x1EFF7E8
	private void Throw(string res, string arg, int lineNo, int linePos) { }

	// RVA: 0x1EFC1C4 Offset: 0x1EFC1C4 VA: 0x1EFC1C4
	private void ThrowInvalidChar(int pos, string data, int invCharPos) { }

	// RVA: 0x1F00FB8 Offset: 0x1F00FB8 VA: 0x1F00FB8
	private void ThrowInvalidChar(char[] data, int length, int invCharPos) { }

	// RVA: 0x1EFF66C Offset: 0x1EFF66C VA: 0x1EFF66C
	private void ThrowUnexpectedToken(int pos, string expectedToken) { }

	// RVA: 0x1F00C14 Offset: 0x1F00C14 VA: 0x1F00C14
	private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2) { }

	// RVA: 0x1F01094 Offset: 0x1F01094 VA: 0x1F01094
	private string ParseUnexpectedToken(int startPos) { }

	// RVA: 0x1F054F4 Offset: 0x1F054F4 VA: 0x1F054F4
	internal static string StripSpaces(string value) { }
}

// Namespace: 
