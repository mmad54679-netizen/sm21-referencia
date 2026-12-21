// namespace: System.Net
// kind: class
// source: dump.cs lines 219886-220053

public sealed class Cookie // TypeDefIndex: 2866
{
	// Fields
	internal static readonly char[] PortSplitDelimiters; // 0x0
	internal static readonly char[] Reserved2Name; // 0x8
	internal static readonly char[] Reserved2Value; // 0x10
	private static Comparer staticComparer; // 0x18
	private string m_comment; // 0x10
	private Uri m_commentUri; // 0x18
	private CookieVariant m_cookieVariant; // 0x20
	private bool m_discard; // 0x24
	private string m_domain; // 0x28
	private bool m_domain_implicit; // 0x30
	private DateTime m_expires; // 0x38
	private string m_name; // 0x40
	private string m_path; // 0x48
	private bool m_path_implicit; // 0x50
	private string m_port; // 0x58
	private bool m_port_implicit; // 0x60
	private int[] m_port_list; // 0x68
	private bool m_secure; // 0x70
	[OptionalFieldAttribute] // RVA: 0xDA4354 Offset: 0xDA4354 VA: 0xDA4354
	private bool m_httpOnly; // 0x71
	private DateTime m_timeStamp; // 0x78
	private string m_value; // 0x80
	private int m_version; // 0x88
	private string m_domainKey; // 0x90
	internal bool IsQuotedVersion; // 0x98
	internal bool IsQuotedDomain; // 0x99

	// Properties
	public string Comment { get; set; }
	public Uri CommentUri { set; }
	public bool HttpOnly { set; }
	public bool Discard { set; }
	public string Domain { get; set; }
	private string _Domain { get; }
	public bool Expired { get; }
	public DateTime Expires { set; }
	public string Name { get; }
	public string Path { get; set; }
	private string _Path { get; }
	internal bool Plain { get; }
	public string Port { set; }
	internal int[] PortList { get; }
	private string _Port { get; }
	public bool Secure { get; set; }
	public string Value { get; set; }
	internal CookieVariant Variant { get; }
	internal string DomainKey { get; }
	public int Version { get; set; }
	private string _Version { get; }

	// Methods

	// RVA: 0x1A0D16C Offset: 0x1A0D16C VA: 0x1A0D16C
	public void .ctor() { }

	// RVA: 0x1A0D278 Offset: 0x1A0D278 VA: 0x1A0D278
	public string get_Comment() { }

	// RVA: 0x1A0D280 Offset: 0x1A0D280 VA: 0x1A0D280
	public void set_Comment(string value) { }

	// RVA: 0x1A0D2E8 Offset: 0x1A0D2E8 VA: 0x1A0D2E8
	public void set_CommentUri(Uri value) { }

	// RVA: 0x1A0D2F0 Offset: 0x1A0D2F0 VA: 0x1A0D2F0
	public void set_HttpOnly(bool value) { }

	// RVA: 0x1A0D2FC Offset: 0x1A0D2FC VA: 0x1A0D2FC
	public void set_Discard(bool value) { }

	// RVA: 0x1A0D308 Offset: 0x1A0D308 VA: 0x1A0D308
	public string get_Domain() { }

	// RVA: 0x1A0D310 Offset: 0x1A0D310 VA: 0x1A0D310
	public void set_Domain(string value) { }

	// RVA: 0x1A0D3A4 Offset: 0x1A0D3A4 VA: 0x1A0D3A4
	private string get__Domain() { }

	// RVA: 0x1A0D478 Offset: 0x1A0D478 VA: 0x1A0D478
	public bool get_Expired() { }

	// RVA: 0x1A0D554 Offset: 0x1A0D554 VA: 0x1A0D554
	public void set_Expires(DateTime value) { }

	// RVA: 0x1A0D55C Offset: 0x1A0D55C VA: 0x1A0D55C
	public string get_Name() { }

	// RVA: 0x1A0D564 Offset: 0x1A0D564 VA: 0x1A0D564
	internal bool InternalSetName(string value) { }

	// RVA: 0x1A0D66C Offset: 0x1A0D66C VA: 0x1A0D66C
	public string get_Path() { }

	// RVA: 0x1A0D674 Offset: 0x1A0D674 VA: 0x1A0D674
	public void set_Path(string value) { }

	// RVA: 0x1A0D6F0 Offset: 0x1A0D6F0 VA: 0x1A0D6F0
	private string get__Path() { }

	// RVA: 0x1A0D468 Offset: 0x1A0D468 VA: 0x1A0D468
	internal bool get_Plain() { }

	// RVA: 0x1A0D788 Offset: 0x1A0D788 VA: 0x1A0D788
	private static bool IsDomainEqualToHost(string domain, string host) { }

	// RVA: 0x1A0D7EC Offset: 0x1A0D7EC VA: 0x1A0D7EC
	internal bool VerifySetDefaults(CookieVariant variant, Uri uri, bool isLocalDomain, string localDomain, bool set_default, bool isThrow) { }

	// RVA: 0x1A0E1D0 Offset: 0x1A0E1D0 VA: 0x1A0E1D0
	private static bool DomainCharsTest(string name) { }

	// RVA: 0x1A0E33C Offset: 0x1A0E33C VA: 0x1A0E33C
	public void set_Port(string value) { }

	// RVA: 0x1A0E600 Offset: 0x1A0E600 VA: 0x1A0E600
	internal int[] get_PortList() { }

	// RVA: 0x1A0E608 Offset: 0x1A0E608 VA: 0x1A0E608
	private string get__Port() { }

	// RVA: 0x1A0E6C8 Offset: 0x1A0E6C8 VA: 0x1A0E6C8
	public bool get_Secure() { }

	// RVA: 0x1A0E6D0 Offset: 0x1A0E6D0 VA: 0x1A0E6D0
	public void set_Secure(bool value) { }

	// RVA: 0x1A0E6DC Offset: 0x1A0E6DC VA: 0x1A0E6DC
	public string get_Value() { }

	// RVA: 0x1A0E6E4 Offset: 0x1A0E6E4 VA: 0x1A0E6E4
	public void set_Value(string value) { }

	// RVA: 0x1A0E75C Offset: 0x1A0E75C VA: 0x1A0E75C
	internal CookieVariant get_Variant() { }

	// RVA: 0x1A0E764 Offset: 0x1A0E764 VA: 0x1A0E764
	internal string get_DomainKey() { }

	// RVA: 0x1A0E780 Offset: 0x1A0E780 VA: 0x1A0E780
	public int get_Version() { }

	// RVA: 0x1A0E788 Offset: 0x1A0E788 VA: 0x1A0E788
	public void set_Version(int value) { }

	// RVA: 0x1A0E830 Offset: 0x1A0E830 VA: 0x1A0E830
	private string get__Version() { }

	// RVA: 0x1A0E92C Offset: 0x1A0E92C VA: 0x1A0E92C
	internal static IComparer GetComparer() { }

	// RVA: 0x1A0E994 Offset: 0x1A0E994 VA: 0x1A0E994 Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x1A0EA74 Offset: 0x1A0EA74 VA: 0x1A0EA74 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1A0ECD4 Offset: 0x1A0ECD4 VA: 0x1A0ECD4 Slot: 3
	public override string ToString() { }

	// RVA: 0x1A0F000 Offset: 0x1A0F000 VA: 0x1A0F000
	private static void .cctor() { }
}

// Namespace: System.Net
