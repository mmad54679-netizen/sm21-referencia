// namespace: System.Net
// kind: class
// source: dump.cs lines 221065-221132

internal class DigestSession // TypeDefIndex: 2900
{
	// Fields
	private static RandomNumberGenerator rng; // 0x0
	private DateTime lastUse; // 0x10
	private int _nc; // 0x18
	private HashAlgorithm hash; // 0x20
	private DigestHeaderParser parser; // 0x28
	private string _cnonce; // 0x30

	// Properties
	public string Algorithm { get; }
	public string Realm { get; }
	public string Nonce { get; }
	public string Opaque { get; }
	public string QOP { get; }
	public string CNonce { get; }
	public DateTime LastUse { get; }

	// Methods

	// RVA: 0x1A1652C Offset: 0x1A1652C VA: 0x1A1652C
	private static void .cctor() { }

	// RVA: 0x1A154BC Offset: 0x1A154BC VA: 0x1A154BC
	public void .ctor() { }

	// RVA: 0x1A16584 Offset: 0x1A16584 VA: 0x1A16584
	public string get_Algorithm() { }

	// RVA: 0x1A1659C Offset: 0x1A1659C VA: 0x1A1659C
	public string get_Realm() { }

	// RVA: 0x1A15618 Offset: 0x1A15618 VA: 0x1A15618
	public string get_Nonce() { }

	// RVA: 0x1A165B4 Offset: 0x1A165B4 VA: 0x1A165B4
	public string get_Opaque() { }

	// RVA: 0x1A165CC Offset: 0x1A165CC VA: 0x1A165CC
	public string get_QOP() { }

	// RVA: 0x1A165E4 Offset: 0x1A165E4 VA: 0x1A165E4
	public string get_CNonce() { }

	// RVA: 0x1A1553C Offset: 0x1A1553C VA: 0x1A1553C
	public bool Parse(string challenge) { }

	// RVA: 0x1A166E0 Offset: 0x1A166E0 VA: 0x1A166E0
	private string HashToHexString(string toBeHashed) { }

	// RVA: 0x1A16838 Offset: 0x1A16838 VA: 0x1A16838
	private string HA1(string username, string password) { }

	// RVA: 0x1A16958 Offset: 0x1A16958 VA: 0x1A16958
	private string HA2(HttpWebRequest webRequest) { }

	// RVA: 0x1A16A2C Offset: 0x1A16A2C VA: 0x1A16A2C
	private string Response(string username, string password, HttpWebRequest webRequest) { }

	// RVA: 0x1A15630 Offset: 0x1A15630 VA: 0x1A15630
	public Authorization Authenticate(WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1A16B7C Offset: 0x1A16B7C VA: 0x1A16B7C
	public DateTime get_LastUse() { }
}

// Namespace: System.Net
