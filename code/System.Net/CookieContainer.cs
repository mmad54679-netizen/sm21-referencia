// namespace: System.Net
// kind: class
// source: dump.cs lines 220338-220393

public class CookieContainer // TypeDefIndex: 2876
{
	// Fields
	private static readonly HeaderVariantInfo[] HeaderInfo; // 0x0
	private Hashtable m_domainTable; // 0x10
	private int m_maxCookieSize; // 0x18
	private int m_maxCookies; // 0x1C
	private int m_maxCookiesPerDomain; // 0x20
	private int m_count; // 0x24
	private string m_fqdnMyDomain; // 0x28

	// Methods

	// RVA: 0x1A1017C Offset: 0x1A1017C VA: 0x1A1017C
	public void .ctor() { }

	// RVA: 0x1A1025C Offset: 0x1A1025C VA: 0x1A1025C
	private void AddRemoveDomain(string key, PathList value) { }

	// RVA: 0x1A10358 Offset: 0x1A10358 VA: 0x1A10358
	internal void Add(Cookie cookie, bool throwOnError) { }

	// RVA: 0x1A10AC8 Offset: 0x1A10AC8 VA: 0x1A10AC8
	private bool AgeCookies(string domain) { }

	// RVA: 0x1A11DE4 Offset: 0x1A11DE4 VA: 0x1A11DE4
	private int ExpireCollection(CookieCollection cc) { }

	// RVA: 0x1A11F1C Offset: 0x1A11F1C VA: 0x1A11F1C
	internal bool IsLocalDomain(string host) { }

	// RVA: 0x1A121E4 Offset: 0x1A121E4 VA: 0x1A121E4
	internal CookieCollection CookieCutter(Uri uri, string headerName, string setCookieHeader, bool isThrow) { }

	// RVA: 0x1A12E48 Offset: 0x1A12E48 VA: 0x1A12E48
	internal CookieCollection InternalGetCookies(Uri uri) { }

	// RVA: 0x1A13130 Offset: 0x1A13130 VA: 0x1A13130
	private void BuildCookieCollectionFromDomainMatches(Uri uri, bool isSecure, int port, CookieCollection cookies, List<string> domainAttribute, bool matchOnlyPlainCookie) { }

	// RVA: 0x1A13834 Offset: 0x1A13834 VA: 0x1A13834
	private void MergeUpdateCollections(CookieCollection destination, CookieCollection source, int port, bool isSecure, bool isPlainOnly) { }

	// RVA: 0x1A13A1C Offset: 0x1A13A1C VA: 0x1A13A1C
	public string GetCookieHeader(Uri uri) { }

	// RVA: 0x1A13AEC Offset: 0x1A13AEC VA: 0x1A13AEC
	internal string GetCookieHeader(Uri uri, out string optCookie2) { }

	// RVA: 0x1A13DDC Offset: 0x1A13DDC VA: 0x1A13DDC
	private static void .cctor() { }
}

// Namespace: System.Net
[DefaultMemberAttribute] // RVA: 0xDA3B70 Offset: 0xDA3B70 VA: 0xDA3B70
[Serializable]
