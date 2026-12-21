// namespace: System
// kind: class
// source: dump.cs lines 210335-210784

public class Uri : ISerializable // TypeDefIndex: 2557
{
	// Fields
	public static readonly string UriSchemeFile; // 0x0
	public static readonly string UriSchemeFtp; // 0x8
	public static readonly string UriSchemeGopher; // 0x10
	public static readonly string UriSchemeHttp; // 0x18
	public static readonly string UriSchemeHttps; // 0x20
	internal static readonly string UriSchemeWs; // 0x28
	internal static readonly string UriSchemeWss; // 0x30
	public static readonly string UriSchemeMailto; // 0x38
	public static readonly string UriSchemeNews; // 0x40
	public static readonly string UriSchemeNntp; // 0x48
	public static readonly string UriSchemeNetTcp; // 0x50
	public static readonly string UriSchemeNetPipe; // 0x58
	public static readonly string SchemeDelimiter; // 0x60
	private const int c_Max16BitUtf8SequenceLength = 12;
	internal const int c_MaxUriBufferSize = 65520;
	private const int c_MaxUriSchemeName = 1024;
	private string m_String; // 0x10
	private string m_originalUnicodeString; // 0x18
	private UriParser m_Syntax; // 0x20
	private string m_DnsSafeHost; // 0x28
	private Uri.Flags m_Flags; // 0x30
	private Uri.UriInfo m_Info; // 0x38
	private bool m_iriParsing; // 0x40
	private static bool s_ConfigInitialized; // 0x68
	private static bool s_ConfigInitializing; // 0x69
	private static UriIdnScope s_IdnScope; // 0x6C
	private static bool s_IriParsing; // 0x70
	private static bool useDotNetRelativeOrAbsolute; // 0x71
	private const UriKind DotNetRelativeOrAbsolute = 300;
	internal static readonly bool IsWindowsFileSystem; // 0x72
	private static object s_initLock; // 0x78
	private const UriFormat V1ToStringUnescape = 32767;
	internal const char c_DummyChar = '\xffff';
	internal const char c_EOL = '\xfffe';
	internal static readonly char[] HexLowerChars; // 0x80
	private static readonly char[] _WSchars; // 0x88

	// Properties
	private bool IsImplicitFile { get; }
	private bool IsUncOrDosPath { get; }
	private bool IsDosPath { get; }
	private bool IsUncPath { get; }
	private Uri.Flags HostType { get; }
	private UriParser Syntax { get; }
	private bool IsNotAbsoluteUri { get; }
	private bool AllowIdn { get; }
	internal bool UserDrivenParsing { get; }
	private ushort SecuredPathIndex { get; }
	public string AbsolutePath { get; }
	private string PrivateAbsolutePath { get; }
	public string AbsoluteUri { get; }
	public string LocalPath { get; }
	public string Authority { get; }
	public UriHostNameType HostNameType { get; }
	public bool IsDefaultPort { get; }
	public bool IsFile { get; }
	public bool IsLoopback { get; }
	public string PathAndQuery { get; }
	public bool IsUnc { get; }
	public string Host { get; }
	private static object InitializeLock { get; }
	public int Port { get; }
	public string Query { get; }
	public string Fragment { get; }
	public string Scheme { get; }
	private bool OriginalStringSwitched { get; }
	public string OriginalString { get; }
	public string DnsSafeHost { get; }
	public bool IsAbsoluteUri { get; }
	public bool UserEscaped { get; }
	public string UserInfo { get; }
	internal bool HasAuthority { get; }

	// Methods

	// RVA: 0x261FBE0 Offset: 0x261FBE0 VA: 0x261FBE0
	private bool get_IsImplicitFile() { }

	// RVA: 0x261FBEC Offset: 0x261FBEC VA: 0x261FBEC
	private bool get_IsUncOrDosPath() { }

	// RVA: 0x261FBFC Offset: 0x261FBFC VA: 0x261FBFC
	private bool get_IsDosPath() { }

	// RVA: 0x261FC08 Offset: 0x261FC08 VA: 0x261FC08
	private bool get_IsUncPath() { }

	// RVA: 0x261FC14 Offset: 0x261FC14 VA: 0x261FC14
	private Uri.Flags get_HostType() { }

	// RVA: 0x261FC20 Offset: 0x261FC20 VA: 0x261FC20
	private UriParser get_Syntax() { }

	// RVA: 0x261FC28 Offset: 0x261FC28 VA: 0x261FC28
	private bool get_IsNotAbsoluteUri() { }

	// RVA: 0x261FC38 Offset: 0x261FC38 VA: 0x261FC38
	internal static bool IriParsingStatic(UriParser syntax) { }

	// RVA: 0x261FCEC Offset: 0x261FCEC VA: 0x261FCEC
	private bool get_AllowIdn() { }

	// RVA: 0x261FDD8 Offset: 0x261FDD8 VA: 0x261FDD8
	private bool AllowIdnStatic(UriParser syntax, Uri.Flags flags) { }

	// RVA: 0x261FED4 Offset: 0x261FED4 VA: 0x261FED4
	private bool IsIntranet(string schemeHost) { }

	// RVA: 0x261FEDC Offset: 0x261FEDC VA: 0x261FEDC
	internal bool get_UserDrivenParsing() { }

	// RVA: 0x261FEE8 Offset: 0x261FEE8 VA: 0x261FEE8
	private void SetUserDrivenParsing() { }

	// RVA: 0x261FEFC Offset: 0x261FEFC VA: 0x261FEFC
	private ushort get_SecuredPathIndex() { }

	// RVA: 0x261FDC8 Offset: 0x261FDC8 VA: 0x261FDC8
	private bool NotAny(Uri.Flags flags) { }

	// RVA: 0x261FF5C Offset: 0x261FF5C VA: 0x261FF5C
	private bool InFact(Uri.Flags flags) { }

	// RVA: 0x261FEC8 Offset: 0x261FEC8 VA: 0x261FEC8
	private static bool StaticNotAny(Uri.Flags allFlags, Uri.Flags checkFlags) { }

	// RVA: 0x261FF6C Offset: 0x261FF6C VA: 0x261FF6C
	private static bool StaticInFact(Uri.Flags allFlags, Uri.Flags checkFlags) { }

	// RVA: 0x261FF78 Offset: 0x261FF78 VA: 0x261FF78
	private Uri.UriInfo EnsureUriInfo() { }

	// RVA: 0x2620518 Offset: 0x2620518 VA: 0x2620518
	private void EnsureParseRemaining() { }

	// RVA: 0x26210B8 Offset: 0x26210B8 VA: 0x26210B8
	private void EnsureHostString(bool allowDnsOptimization) { }

	// RVA: 0x26214F8 Offset: 0x26214F8 VA: 0x26214F8
	public void .ctor(string uriString) { }

	// RVA: 0x262175C Offset: 0x262175C VA: 0x262175C
	public void .ctor(string uriString, UriKind uriKind) { }

	// RVA: 0x2621808 Offset: 0x2621808 VA: 0x2621808
	public void .ctor(Uri baseUri, string relativeUri) { }

	// RVA: 0x26218F8 Offset: 0x26218F8 VA: 0x26218F8
	private void CreateUri(Uri baseUri, string relativeUri, bool dontEscape) { }

	// RVA: 0x26220A0 Offset: 0x26220A0 VA: 0x26220A0
	public void .ctor(Uri baseUri, Uri relativeUri) { }

	// RVA: 0x2622298 Offset: 0x2622298 VA: 0x2622298
	private static ParsingError GetCombinedString(Uri baseUri, string relativeStr, bool dontEscape, ref string result) { }

	// RVA: 0x2623044 Offset: 0x2623044 VA: 0x2623044
	private static UriFormatException GetException(ParsingError err) { }

	// RVA: 0x2623168 Offset: 0x2623168 VA: 0x2623168
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x2623260 Offset: 0x2623260 VA: 0x2623260 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x2623264 Offset: 0x2623264 VA: 0x2623264
	protected void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x2623338 Offset: 0x2623338 VA: 0x2623338
	public string get_AbsolutePath() { }

	// RVA: 0x2623424 Offset: 0x2623424 VA: 0x2623424
	private string get_PrivateAbsolutePath() { }

	// RVA: 0x26234E4 Offset: 0x26234E4 VA: 0x26234E4
	public string get_AbsoluteUri() { }

	// RVA: 0x26235F0 Offset: 0x26235F0 VA: 0x26235F0
	public string get_LocalPath() { }

	// RVA: 0x2623C90 Offset: 0x2623C90 VA: 0x2623C90
	public string get_Authority() { }

	// RVA: 0x2623D34 Offset: 0x2623D34 VA: 0x2623D34
	public UriHostNameType get_HostNameType() { }

	// RVA: 0x2623E58 Offset: 0x2623E58 VA: 0x2623E58
	public bool get_IsDefaultPort() { }

	// RVA: 0x2623F2C Offset: 0x2623F2C VA: 0x2623F2C
	public bool get_IsFile() { }

	// RVA: 0x2623FFC Offset: 0x2623FFC VA: 0x2623FFC
	public bool get_IsLoopback() { }

	// RVA: 0x26240A8 Offset: 0x26240A8 VA: 0x26240A8
	public string get_PathAndQuery() { }

	// RVA: 0x262419C Offset: 0x262419C VA: 0x262419C
	public bool get_IsUnc() { }

	// RVA: 0x262423C Offset: 0x262423C VA: 0x262423C
	public string get_Host() { }

	// RVA: 0x26242E0 Offset: 0x26242E0 VA: 0x26242E0
	private static bool StaticIsFile(UriParser syntax) { }

	// RVA: 0x26242FC Offset: 0x26242FC VA: 0x26242FC
	private static object get_InitializeLock() { }

	// RVA: 0x26243DC Offset: 0x26243DC VA: 0x26243DC
	private static void InitializeUriConfig() { }

	// RVA: 0x262368C Offset: 0x262368C VA: 0x262368C
	private string GetLocalPath() { }

	// RVA: 0x2624BC4 Offset: 0x2624BC4 VA: 0x2624BC4
	public int get_Port() { }

	// RVA: 0x2624CB4 Offset: 0x2624CB4 VA: 0x2624CB4
	public string get_Query() { }

	// RVA: 0x2624DC4 Offset: 0x2624DC4 VA: 0x2624DC4
	public string get_Fragment() { }

	// RVA: 0x2624ED4 Offset: 0x2624ED4 VA: 0x2624ED4
	public string get_Scheme() { }

	// RVA: 0x2624F70 Offset: 0x2624F70 VA: 0x2624F70
	private bool get_OriginalStringSwitched() { }

	// RVA: 0x2622638 Offset: 0x2622638 VA: 0x2622638
	public string get_OriginalString() { }

	// RVA: 0x2624FC4 Offset: 0x2624FC4 VA: 0x2624FC4
	public string get_DnsSafeHost() { }

	// RVA: 0x26218E8 Offset: 0x26218E8 VA: 0x26218E8
	public bool get_IsAbsoluteUri() { }

	// RVA: 0x262520C Offset: 0x262520C VA: 0x262520C
	public bool get_UserEscaped() { }

	// RVA: 0x2625218 Offset: 0x2625218 VA: 0x2625218
	public string get_UserInfo() { }

	// RVA: 0x26252BC Offset: 0x26252BC VA: 0x26252BC
	internal static bool IsGenDelim(char ch) { }

	// RVA: 0x2625308 Offset: 0x2625308 VA: 0x2625308
	public static bool CheckSchemeName(string schemeName) { }

	// RVA: 0x2625518 Offset: 0x2625518 VA: 0x2625518
	public static bool IsHexDigit(char character) { }

	// RVA: 0x2625554 Offset: 0x2625554 VA: 0x2625554
	public static int FromHex(char digit) { }

	// RVA: 0x262562C Offset: 0x262562C VA: 0x262562C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x262583C Offset: 0x262583C VA: 0x262583C Slot: 3
	public override string ToString() { }

	// RVA: 0x2625B0C Offset: 0x2625B0C VA: 0x2625B0C
	public static bool op_Equality(Uri uri1, Uri uri2) { }

	// RVA: 0x2621F1C Offset: 0x2621F1C VA: 0x2621F1C
	public static bool op_Inequality(Uri uri1, Uri uri2) { }

	// RVA: 0x2625B44 Offset: 0x2625B44 VA: 0x2625B44 Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x262617C Offset: 0x262617C VA: 0x262617C
	private static bool CheckForColonInFirstPathSegment(string uriString) { }

	// RVA: 0x2626228 Offset: 0x2626228 VA: 0x2626228
	internal static string InternalEscapeString(string rawString) { }

	// RVA: 0x262687C Offset: 0x262687C VA: 0x262687C
	private static ParsingError ParseScheme(string uriString, ref Uri.Flags flags, ref UriParser syntax) { }

	// RVA: 0x2626EB0 Offset: 0x2626EB0 VA: 0x2626EB0
	internal UriFormatException ParseMinimal() { }

	// RVA: 0x2626F40 Offset: 0x2626F40 VA: 0x2626F40
	private ParsingError PrivateParseMinimal() { }

	// RVA: 0x26283B8 Offset: 0x26283B8 VA: 0x26283B8
	private void PrivateParseMinimalIri(string newHost, ushort idx) { }

	// RVA: 0x261FFA8 Offset: 0x261FFA8 VA: 0x261FFA8
	private void CreateUriInfo(Uri.Flags cF) { }

	// RVA: 0x262111C Offset: 0x262111C VA: 0x262111C
	private void CreateHostString() { }

	// RVA: 0x2628900 Offset: 0x2628900 VA: 0x2628900
	private static string CreateHostStringHelper(string str, ushort idx, ushort end, ref Uri.Flags flags, ref string scopeId) { }

	// RVA: 0x26284A0 Offset: 0x26284A0 VA: 0x26284A0
	private void GetHostViaCustomSyntax() { }

	// RVA: 0x2623334 Offset: 0x2623334 VA: 0x2623334
	internal string GetParts(UriComponents uriParts, UriFormat formatAs) { }

	// RVA: 0x26290D0 Offset: 0x26290D0 VA: 0x26290D0
	private string GetEscapedParts(UriComponents uriParts) { }

	// RVA: 0x2624AF0 Offset: 0x2624AF0 VA: 0x2624AF0
	private string GetUnescapedParts(UriComponents uriParts, UriFormat formatAs) { }

	// RVA: 0x2629748 Offset: 0x2629748 VA: 0x2629748
	private string ReCreateParts(UriComponents parts, ushort nonCanonical, UriFormat formatAs) { }

	// RVA: 0x26291A8 Offset: 0x26291A8 VA: 0x26291A8
	private string GetUriPartsFromUserString(UriComponents uriParts) { }

	// RVA: 0x2620528 Offset: 0x2620528 VA: 0x2620528
	private void ParseRemaining() { }

	// RVA: 0x262696C Offset: 0x262696C VA: 0x262696C
	private static ushort ParseSchemeCheckImplicitFile(char* uriString, ushort length, ref ParsingError err, ref Uri.Flags flags, ref UriParser syntax) { }

	// RVA: 0x262AD30 Offset: 0x262AD30 VA: 0x262AD30
	private static bool CheckKnownSchemes(long* lptr, ushort nChars, ref UriParser syntax) { }

	// RVA: 0x26224F4 Offset: 0x26224F4 VA: 0x26224F4
	private static ParsingError CheckSchemeSyntax(char* ptr, ushort length, ref UriParser syntax) { }

	// RVA: 0x26275E0 Offset: 0x26275E0 VA: 0x26275E0
	private ushort CheckAuthorityHelper(char* pString, ushort idx, ushort length, ref ParsingError err, ref Uri.Flags flags, UriParser syntax, ref string newHost) { }

	// RVA: 0x262B5AC Offset: 0x262B5AC VA: 0x262B5AC
	private void CheckAuthorityHelperHandleDnsIri(char* pString, ushort start, int end, int startInput, bool iriParsing, bool hasUnicode, UriParser syntax, string userInfoString, ref Uri.Flags flags, ref bool justNormalized, ref string newHost, ref ParsingError err) { }

	// RVA: 0x262B934 Offset: 0x262B934 VA: 0x262B934
	private void CheckAuthorityHelperHandleAnyHostIri(char* pString, int startInput, int end, bool iriParsing, bool hasUnicode, UriParser syntax, ref Uri.Flags flags, ref string newHost, ref ParsingError err) { }

	// RVA: 0x262AC7C Offset: 0x262AC7C VA: 0x262AC7C
	private void FindEndOfComponent(string input, ref ushort idx, ushort end, char delim) { }

	// RVA: 0x262BD90 Offset: 0x262BD90 VA: 0x262BD90
	private void FindEndOfComponent(char* str, ref ushort idx, ushort end, char delim) { }

	// RVA: 0x2628AE4 Offset: 0x2628AE4 VA: 0x2628AE4
	private Uri.Check CheckCanonical(char* str, ref ushort idx, ushort end, char delim) { }

	// RVA: 0x262A5A0 Offset: 0x262A5A0 VA: 0x262A5A0
	private char[] GetCanonicalPath(char[] dest, ref int pos, UriFormat formatAs) { }

	// RVA: 0x262BEA8 Offset: 0x262BEA8 VA: 0x262BEA8
	private static void UnescapeOnly(char* pch, int start, ref int end, char ch1, char ch2, char ch3) { }

	// RVA: 0x262465C Offset: 0x262465C VA: 0x262465C
	private static char[] Compress(char[] dest, ushort start, ref int destLength, UriParser syntax) { }

	// RVA: 0x2625778 Offset: 0x2625778 VA: 0x2625778
	internal static int CalculateCaseInsensitiveHashCode(string text) { }

	// RVA: 0x262266C Offset: 0x262266C VA: 0x262266C
	private static string CombineUri(Uri basePart, string relativePart, UriFormat uriFormat) { }

	// RVA: 0x262CAB0 Offset: 0x262CAB0 VA: 0x262CAB0
	internal bool get_HasAuthority() { }

	// RVA: 0x2627590 Offset: 0x2627590 VA: 0x2627590
	private static bool IsLWS(char ch) { }

	// RVA: 0x2625460 Offset: 0x2625460 VA: 0x2625460
	private static bool IsAsciiLetter(char character) { }

	// RVA: 0x262548C Offset: 0x262548C VA: 0x262548C
	internal static bool IsAsciiLetterOrDigit(char character) { }

	// RVA: 0x262CABC Offset: 0x262CABC VA: 0x262CABC
	internal static bool IsBidiControlCharacter(char ch) { }

	// RVA: 0x262BC08 Offset: 0x262BC08 VA: 0x262BC08
	internal static string StripBidiControlCharacter(char* strToClean, int start, int length) { }

	// RVA: 0x26215A0 Offset: 0x26215A0 VA: 0x26215A0
	private void CreateThis(string uri, bool dontEscape, UriKind uriKind) { }

	// RVA: 0x262CB04 Offset: 0x262CB04 VA: 0x262CB04
	private void InitializeUri(ParsingError err, UriKind uriKind, out UriFormatException e) { }

	// RVA: 0x262D028 Offset: 0x262D028 VA: 0x262D028
	private bool CheckForConfigLoad(string data) { }

	// RVA: 0x262D0DC Offset: 0x262D0DC VA: 0x262D0DC
	private bool CheckForUnicode(string data) { }

	// RVA: 0x262D204 Offset: 0x262D204 VA: 0x262D204
	private bool CheckForEscapedUnreserved(string data) { }

	// RVA: 0x26260A4 Offset: 0x26260A4 VA: 0x26260A4
	public static bool TryCreate(string uriString, UriKind uriKind, out Uri result) { }

	// RVA: 0x2628EE8 Offset: 0x2628EE8 VA: 0x2628EE8
	public string GetComponents(UriComponents components, UriFormat format) { }

	// RVA: 0x262D958 Offset: 0x262D958 VA: 0x262D958
	public bool IsWellFormedOriginalString() { }

	// RVA: 0x262DE24 Offset: 0x262DE24 VA: 0x262DE24
	public static bool IsWellFormedUriString(string uriString, UriKind uriKind) { }

	// RVA: 0x262D980 Offset: 0x262D980 VA: 0x262D980
	internal bool InternalIsWellFormedOriginalString() { }

	// RVA: 0x262DED0 Offset: 0x262DED0 VA: 0x262DED0
	public static string UnescapeDataString(string stringToUnescape) { }

	// RVA: 0x262E064 Offset: 0x262E064 VA: 0x262E064
	public static string EscapeUriString(string stringToEscape) { }

	// RVA: 0x262E184 Offset: 0x262E184 VA: 0x262E184
	public static string EscapeDataString(string stringToEscape) { }

	// RVA: 0x262ACDC Offset: 0x262ACDC VA: 0x262ACDC
	internal string EscapeUnescapeIri(string input, int start, int end, UriComponents component) { }

	// RVA: 0x262E2A4 Offset: 0x262E2A4 VA: 0x262E2A4
	private void .ctor(Uri.Flags flags, UriParser uriParser, string uri) { }

	// RVA: 0x262D4C4 Offset: 0x262D4C4 VA: 0x262D4C4
	internal static Uri CreateHelper(string uriString, bool dontEscape, UriKind uriKind, ref UriFormatException e) { }

	// RVA: 0x2621A84 Offset: 0x2621A84 VA: 0x2621A84
	internal static Uri ResolveHelper(Uri baseUri, Uri relativeUri, ref string newUriString, ref bool userEscaped, out UriFormatException e) { }

	// RVA: 0x262D74C Offset: 0x262D74C VA: 0x262D74C
	private string GetRelativeSerializationString(UriFormat format) { }

	// RVA: 0x2625900 Offset: 0x2625900 VA: 0x2625900
	internal string GetComponentsHelper(UriComponents uriComponents, UriFormat uriFormat) { }

	// RVA: 0x2621F68 Offset: 0x2621F68 VA: 0x2621F68
	private void CreateThisFromUri(Uri otherUri) { }

	// RVA: 0x262E2E8 Offset: 0x262E2E8 VA: 0x262E2E8
	private static void .cctor() { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xDA2DF0 Offset: 0xDA2DF0 VA: 0xDA2DF0
