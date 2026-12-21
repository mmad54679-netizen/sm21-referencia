// namespace: System.Net
// kind: class
// source: dump.cs lines 220926-220951

public class AuthenticationManager // TypeDefIndex: 2894
{
	// Fields
	private static ArrayList modules; // 0x0
	private static object locker; // 0x8
	private static ICredentialPolicy credential_policy; // 0x10

	// Methods

	// RVA: 0x1A0A800 Offset: 0x1A0A800 VA: 0x1A0A800
	private static void EnsureModules() { }

	// RVA: 0x1A0AA34 Offset: 0x1A0AA34 VA: 0x1A0AA34
	public static Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials) { }

	// RVA: 0x1A0AB30 Offset: 0x1A0AB30 VA: 0x1A0AB30
	private static Authorization DoAuthenticate(string challenge, WebRequest request, ICredentials credentials) { }

	// RVA: 0x1A0AF88 Offset: 0x1A0AF88 VA: 0x1A0AF88
	public static Authorization PreAuthenticate(WebRequest request, ICredentials credentials) { }

	// RVA: 0x1A0B41C Offset: 0x1A0B41C VA: 0x1A0B41C
	private static void .cctor() { }
}

// Namespace: System.Net
