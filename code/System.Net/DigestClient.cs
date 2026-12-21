// namespace: System.Net
// kind: class
// source: dump.cs lines 221133-221166

internal class DigestClient : IAuthenticationModule // TypeDefIndex: 2901
{
	// Fields
	private static readonly Hashtable cache; // 0x0

	// Properties
	private static Hashtable Cache { get; }
	public string AuthenticationType { get; }

	// Methods

	// RVA: 0x1A14924 Offset: 0x1A14924 VA: 0x1A14924
	private static Hashtable get_Cache() { }

	// RVA: 0x1A14A74 Offset: 0x1A14A74 VA: 0x1A14A74
	private static void CheckExpired(int count) { }

	// RVA: 0x1A1522C Offset: 0x1A1522C VA: 0x1A1522C Slot: 4
	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1A15AF4 Offset: 0x1A15AF4 VA: 0x1A15AF4 Slot: 5
	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1A15C74 Offset: 0x1A15C74 VA: 0x1A15C74 Slot: 6
	public string get_AuthenticationType() { }

	// RVA: 0x1A0AA24 Offset: 0x1A0AA24 VA: 0x1A0AA24
	public void .ctor() { }

	// RVA: 0x1A15CBC Offset: 0x1A15CBC VA: 0x1A15CBC
	private static void .cctor() { }
}

// Namespace: System.Net
