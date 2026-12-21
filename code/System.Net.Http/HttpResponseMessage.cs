// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 334203-334269

public class HttpResponseMessage : IDisposable // TypeDefIndex: 5544
{
	// Fields
	private HttpResponseHeaders headers; // 0x10
	private string reasonPhrase; // 0x18
	private HttpStatusCode statusCode; // 0x20
	private Version version; // 0x28
	private bool disposed; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xDFAA00 Offset: 0xDFAA00 VA: 0xDFAA00
	private HttpContent <Content>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDFAA10 Offset: 0xDFAA10 VA: 0xDFAA10
	private HttpRequestMessage <RequestMessage>k__BackingField; // 0x40

	// Properties
	public HttpContent Content { get; set; }
	public HttpResponseHeaders Headers { get; }
	public string ReasonPhrase { get; set; }
	public HttpRequestMessage RequestMessage { set; }
	public HttpStatusCode StatusCode { get; set; }
	public Version Version { get; }

	// Methods

	// RVA: 0x1C1C248 Offset: 0x1C1C248 VA: 0x1C1C248
	public void .ctor(HttpStatusCode statusCode) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF08 Offset: 0xDFAF08 VA: 0xDFAF08
	// RVA: 0x1C1EF78 Offset: 0x1C1EF78 VA: 0x1C1EF78
	public HttpContent get_Content() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF18 Offset: 0xDFAF18 VA: 0xDFAF18
	// RVA: 0x1C1EF80 Offset: 0x1C1EF80 VA: 0x1C1EF80
	public void set_Content(HttpContent value) { }

	// RVA: 0x1C1C2A4 Offset: 0x1C1C2A4 VA: 0x1C1C2A4
	public HttpResponseHeaders get_Headers() { }

	// RVA: 0x1C1EF88 Offset: 0x1C1EF88 VA: 0x1C1EF88
	public string get_ReasonPhrase() { }

	// RVA: 0x1C1EFA4 Offset: 0x1C1EFA4 VA: 0x1C1EFA4
	public void set_ReasonPhrase(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF28 Offset: 0xDFAF28 VA: 0xDFAF28
	// RVA: 0x1C1EFAC Offset: 0x1C1EFAC VA: 0x1C1EFAC
	public void set_RequestMessage(HttpRequestMessage value) { }

	// RVA: 0x1C1EFB4 Offset: 0x1C1EFB4 VA: 0x1C1EFB4
	public HttpStatusCode get_StatusCode() { }

	// RVA: 0x1C1EEF4 Offset: 0x1C1EEF4 VA: 0x1C1EEF4
	public void set_StatusCode(HttpStatusCode value) { }

	// RVA: 0x1C1EFBC Offset: 0x1C1EFBC VA: 0x1C1EFBC
	public Version get_Version() { }

	// RVA: 0x1C1F030 Offset: 0x1C1F030 VA: 0x1C1F030 Slot: 4
	public void Dispose() { }

	// RVA: 0x1C1F040 Offset: 0x1C1F040 VA: 0x1C1F040 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1C1F074 Offset: 0x1C1F074 VA: 0x1C1F074 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http
