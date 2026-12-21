// namespace: System.Net
// kind: class
// source: dump.cs lines 222490-222513

internal class NtlmClient : IAuthenticationModule // TypeDefIndex: 2924
{
	// Fields
	private IAuthenticationModule authObject; // 0x10

	// Properties
	public string AuthenticationType { get; }

	// Methods

	// RVA: 0x1DE5128 Offset: 0x1DE5128 VA: 0x1DE5128
	public void .ctor() { }

	// RVA: 0x1DE5194 Offset: 0x1DE5194 VA: 0x1DE5194 Slot: 4
	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1DE5280 Offset: 0x1DE5280 VA: 0x1DE5280 Slot: 5
	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

	// RVA: 0x1DE5288 Offset: 0x1DE5288 VA: 0x1DE5288 Slot: 6
	public string get_AuthenticationType() { }
}

// Namespace: System.Net
