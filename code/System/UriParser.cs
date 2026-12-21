// namespace: System
// kind: class
// source: dump.cs lines 211079-211204

public abstract class UriParser // TypeDefIndex: 2572
{
	// Fields
	private const UriSyntaxFlags SchemeOnlyFlags = 16;
	private static readonly Dictionary<string, UriParser> m_Table; // 0x0
	private static Dictionary<string, UriParser> m_TempTable; // 0x8
	private UriSyntaxFlags m_Flags; // 0x10
	private UriSyntaxFlags m_UpdatableFlags; // 0x14
	private bool m_UpdatableFlagsUsed; // 0x18
	private const UriSyntaxFlags c_UpdatableFlags = 33554432;
	private int m_Port; // 0x1C
	private string m_Scheme; // 0x20
	internal const int NoDefaultPort = -1;
	private const int c_InitialTableSize = 25;
	internal static UriParser HttpUri; // 0x10
	internal static UriParser HttpsUri; // 0x18
	internal static UriParser WsUri; // 0x20
	internal static UriParser WssUri; // 0x28
	internal static UriParser FtpUri; // 0x30
	internal static UriParser FileUri; // 0x38
	internal static UriParser GopherUri; // 0x40
	internal static UriParser NntpUri; // 0x48
	internal static UriParser NewsUri; // 0x50
	internal static UriParser MailToUri; // 0x58
	internal static UriParser UuidUri; // 0x60
	internal static UriParser TelnetUri; // 0x68
	internal static UriParser LdapUri; // 0x70
	internal static UriParser NetTcpUri; // 0x78
	internal static UriParser NetPipeUri; // 0x80
	internal static UriParser VsMacrosUri; // 0x88
	private static readonly UriParser.UriQuirksVersion s_QuirksVersion; // 0x90
	private const int c_MaxCapacity = 512;
	private const UriSyntaxFlags UnknownV1SyntaxFlags = 351342590;
	private static readonly UriSyntaxFlags HttpSyntaxFlags; // 0x94
	private const UriSyntaxFlags FtpSyntaxFlags = 367005533;
	private static readonly UriSyntaxFlags FileSyntaxFlags; // 0x98
	private const UriSyntaxFlags VsmacrosSyntaxFlags = 399519697;
	private const UriSyntaxFlags GopherSyntaxFlags = 337645405;
	private const UriSyntaxFlags NewsSyntaxFlags = 268435536;
	private const UriSyntaxFlags NntpSyntaxFlags = 337645405;
	private const UriSyntaxFlags TelnetSyntaxFlags = 337645405;
	private const UriSyntaxFlags LdapSyntaxFlags = 337645565;
	private const UriSyntaxFlags MailtoSyntaxFlags = 335564796;
	private const UriSyntaxFlags NetPipeSyntaxFlags = 400559729;
	private const UriSyntaxFlags NetTcpSyntaxFlags = 400559737;

	// Properties
	internal string SchemeName { get; }
	internal int DefaultPort { get; }
	internal static bool ShouldUseLegacyV2Quirks { get; }
	internal UriSyntaxFlags Flags { get; }
	internal bool IsSimple { get; }

	// Methods

	// RVA: 0x262FC24 Offset: 0x262FC24 VA: 0x262FC24
	internal string get_SchemeName() { }

	// RVA: 0x262FC2C Offset: 0x262FC2C VA: 0x262FC2C
	internal int get_DefaultPort() { }

	// RVA: 0x262FC34 Offset: 0x262FC34 VA: 0x262FC34 Slot: 4
	protected virtual UriParser OnNewUri() { }

	// RVA: 0x262FC38 Offset: 0x262FC38 VA: 0x262FC38 Slot: 5
	protected virtual void InitializeAndValidate(Uri uri, out UriFormatException parsingError) { }

	// RVA: 0x262FC68 Offset: 0x262FC68 VA: 0x262FC68 Slot: 6
	protected virtual string Resolve(Uri baseUri, Uri relativeUri, out UriFormatException parsingError) { }

	// RVA: 0x262FE58 Offset: 0x262FE58 VA: 0x262FE58 Slot: 7
	protected virtual string GetComponents(Uri uri, UriComponents components, UriFormat format) { }

	// RVA: 0x2630080 Offset: 0x2630080 VA: 0x2630080 Slot: 8
	protected virtual bool IsWellFormedOriginalString(Uri uri) { }

	// RVA: 0x262AC0C Offset: 0x262AC0C VA: 0x262AC0C
	internal static bool get_ShouldUseLegacyV2Quirks() { }

	// RVA: 0x2630098 Offset: 0x2630098 VA: 0x2630098
	private static void .cctor() { }

	// RVA: 0x26307B0 Offset: 0x26307B0 VA: 0x26307B0
	internal UriSyntaxFlags get_Flags() { }

	// RVA: 0x26275D8 Offset: 0x26275D8 VA: 0x26275D8
	internal bool NotAny(UriSyntaxFlags flags) { }

	// RVA: 0x261FCCC Offset: 0x261FCCC VA: 0x261FCCC
	internal bool InFact(UriSyntaxFlags flags) { }

	// RVA: 0x26275D0 Offset: 0x26275D0 VA: 0x26275D0
	internal bool IsAllSet(UriSyntaxFlags flags) { }

	// RVA: 0x26307B8 Offset: 0x26307B8 VA: 0x26307B8
	private bool IsFullMatch(UriSyntaxFlags flags, UriSyntaxFlags expected) { }

	// RVA: 0x2630818 Offset: 0x2630818 VA: 0x2630818
	internal void .ctor(UriSyntaxFlags flags) { }

	// RVA: 0x262B320 Offset: 0x262B320 VA: 0x262B320
	internal static UriParser FindOrFetchAsUnknownV1Syntax(string lwrCaseScheme) { }

	// RVA: 0x262F0E4 Offset: 0x262F0E4 VA: 0x262F0E4
	internal static UriParser GetSyntax(string lwrCaseScheme) { }

	// RVA: 0x2621A78 Offset: 0x2621A78 VA: 0x2621A78
	internal bool get_IsSimple() { }

	// RVA: 0x262D3CC Offset: 0x262D3CC VA: 0x262D3CC
	internal UriParser InternalOnNewUri() { }

	// RVA: 0x262D41C Offset: 0x262D41C VA: 0x262D41C
	internal void InternalValidate(Uri thisUri, out UriFormatException parsingError) { }

	// RVA: 0x2622094 Offset: 0x2622094 VA: 0x2622094
	internal string InternalResolve(Uri thisBaseUri, Uri uriLink, out UriFormatException parsingError) { }

	// RVA: 0x2628EDC Offset: 0x2628EDC VA: 0x2628EDC
	internal string InternalGetComponents(Uri thisUri, UriComponents uriComponents, UriFormat uriFormat) { }

	// RVA: 0x262DE18 Offset: 0x262DE18 VA: 0x262DE18
	internal bool InternalIsWellFormedOriginalString(Uri thisUri) { }
}

// Namespace: 
