// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 334133-334202

public class HttpRequestMessage : IDisposable // TypeDefIndex: 5543
{
	// Fields
	private HttpRequestHeaders headers; // 0x10
	private HttpMethod method; // 0x18
	private Version version; // 0x20
	private Uri uri; // 0x28
	private bool is_used; // 0x30
	private bool disposed; // 0x31
	[CompilerGeneratedAttribute] // RVA: 0xDFA9F0 Offset: 0xDFA9F0 VA: 0xDFA9F0
	private HttpContent <Content>k__BackingField; // 0x38

	// Properties
	public HttpContent Content { get; set; }
	public HttpRequestHeaders Headers { get; }
	public HttpMethod Method { get; set; }
	public Uri RequestUri { get; set; }
	public Version Version { get; }

	// Methods

	// RVA: 0x1C1AAE8 Offset: 0x1C1AAE8 VA: 0x1C1AAE8
	public void .ctor(HttpMethod method, string requestUri) { }

	// RVA: 0x1C1E9FC Offset: 0x1C1E9FC VA: 0x1C1E9FC
	public void .ctor(HttpMethod method, Uri requestUri) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAEE8 Offset: 0xDFAEE8 VA: 0xDFAEE8
	// RVA: 0x1C1EAF4 Offset: 0x1C1EAF4 VA: 0x1C1EAF4
	public HttpContent get_Content() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAEF8 Offset: 0xDFAEF8 VA: 0xDFAEF8
	// RVA: 0x1C1EAFC Offset: 0x1C1EAFC VA: 0x1C1EAFC
	public void set_Content(HttpContent value) { }

	// RVA: 0x1C1AF9C Offset: 0x1C1AF9C VA: 0x1C1AF9C
	public HttpRequestHeaders get_Headers() { }

	// RVA: 0x1C1EB04 Offset: 0x1C1EB04 VA: 0x1C1EB04
	public HttpMethod get_Method() { }

	// RVA: 0x1C1EA44 Offset: 0x1C1EA44 VA: 0x1C1EA44
	public void set_Method(HttpMethod value) { }

	// RVA: 0x1C1EB0C Offset: 0x1C1EB0C VA: 0x1C1EB0C
	public Uri get_RequestUri() { }

	// RVA: 0x1C1AEB8 Offset: 0x1C1AEB8 VA: 0x1C1AEB8
	public void set_RequestUri(Uri value) { }

	// RVA: 0x1C1EB14 Offset: 0x1C1EB14 VA: 0x1C1EB14
	private static bool IsAllowedAbsoluteUri(Uri uri) { }

	// RVA: 0x1C1BFB4 Offset: 0x1C1BFB4 VA: 0x1C1BFB4
	public Version get_Version() { }

	// RVA: 0x1C1EC7C Offset: 0x1C1EC7C VA: 0x1C1EC7C Slot: 4
	public void Dispose() { }

	// RVA: 0x1C1EC8C Offset: 0x1C1EC8C VA: 0x1C1EC8C Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1C1AE98 Offset: 0x1C1AE98 VA: 0x1C1AE98
	internal bool SetIsUsed() { }

	// RVA: 0x1C1ECC0 Offset: 0x1C1ECC0 VA: 0x1C1ECC0 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http
