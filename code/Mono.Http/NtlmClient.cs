// namespace: Mono.Http
// kind: class
// source: dump.cs lines 210179-210207

internal class NtlmClient : IAuthenticationModule // TypeDefIndex: 2552
{
	// Fields
	private static readonly ConditionalWeakTable<HttpWebRequest, NtlmSession> cache; // 0x0

	// Properties
	public string AuthenticationType { get; }

	// Methods

	// RVA: 0x1CF0824 Offset: 0x1CF0824 VA: 0x1CF0824 Slot: 4
	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1CF0F7C Offset: 0x1CF0F7C VA: 0x1CF0F7C Slot: 5
	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1CF0F84 Offset: 0x1CF0F84 VA: 0x1CF0F84 Slot: 6
	public string get_AuthenticationType() { }

	// RVA: 0x1CF0FCC Offset: 0x1CF0FCC VA: 0x1CF0FCC
	public void .ctor() { }

	// RVA: 0x1CF0FD4 Offset: 0x1CF0FD4 VA: 0x1CF0FD4
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA2D7C Offset: 0xDA2D7C VA: 0xDA2D7C
[Serializable]
