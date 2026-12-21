// namespace: (global)
// kind: struct
// source: dump.cs lines 222205-222243

private struct HttpWebRequest.AuthorizationState // TypeDefIndex: 2915
{
	// Fields
	private readonly HttpWebRequest request; // 0x0
	private readonly bool isProxy; // 0x8
	private bool isCompleted; // 0x9
	private HttpWebRequest.NtlmAuthState ntlm_auth_state; // 0xC

	// Properties
	public bool IsCompleted { get; }
	public HttpWebRequest.NtlmAuthState NtlmAuthState { get; }
	public bool IsNtlmAuthenticated { get; }

	// Methods

	// RVA: 0xF462A4 Offset: 0xF462A4 VA: 0xF462A4
	public bool get_IsCompleted() { }

	// RVA: 0xF462AC Offset: 0xF462AC VA: 0xF462AC
	public HttpWebRequest.NtlmAuthState get_NtlmAuthState() { }

	// RVA: 0xF462B4 Offset: 0xF462B4 VA: 0xF462B4
	public bool get_IsNtlmAuthenticated() { }

	// RVA: 0xF462D4 Offset: 0xF462D4 VA: 0xF462D4
	public void .ctor(HttpWebRequest request, bool isProxy) { }

	// RVA: 0xF462EC Offset: 0xF462EC VA: 0xF462EC
	public bool CheckAuthorization(WebResponse response, HttpStatusCode code) { }

	// RVA: 0xF462F4 Offset: 0xF462F4 VA: 0xF462F4
	public void Reset() { }

	// RVA: 0xF462FC Offset: 0xF462FC VA: 0xF462FC Slot: 3
	public override string ToString() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA3BB8 Offset: 0xDA3BB8 VA: 0xDA3BB8
