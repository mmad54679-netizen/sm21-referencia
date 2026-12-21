// namespace: System.Net
// kind: class
// source: dump.cs lines 220952-220978

internal class BasicClient : IAuthenticationModule // TypeDefIndex: 2895
{
	// Properties
	public string AuthenticationType { get; }

	// Methods

	// RVA: 0x1A0B5DC Offset: 0x1A0B5DC VA: 0x1A0B5DC Slot: 4
	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1A0B9F0 Offset: 0x1A0B9F0 VA: 0x1A0B9F0
	private static byte[] GetBytes(string str) { }

	// RVA: 0x1A0B690 Offset: 0x1A0B690 VA: 0x1A0B690
	private static Authorization InternalAuthenticate(WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1A0BAA8 Offset: 0x1A0BAA8 VA: 0x1A0BAA8 Slot: 5
	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1A0BAB4 Offset: 0x1A0BAB4 VA: 0x1A0BAB4 Slot: 6
	public string get_AuthenticationType() { }

	// RVA: 0x1A0AA2C Offset: 0x1A0AA2C VA: 0x1A0AA2C
	public void .ctor() { }
}

// Namespace: System.Net
