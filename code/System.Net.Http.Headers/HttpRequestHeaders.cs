// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 335588-335634

public sealed class HttpRequestHeaders : HttpHeaders // TypeDefIndex: 5566
{
	// Fields
	private Nullable<bool> expectContinue; // 0x20

	// Properties
	public HttpHeaderValueCollection<string> Connection { get; }
	public Nullable<bool> ConnectionClose { get; }
	internal bool ConnectionKeepAlive { get; }
	public Nullable<bool> ExpectContinue { get; }
	public string Host { get; }
	public HttpHeaderValueCollection<TransferCodingHeaderValue> TransferEncoding { get; }
	public Nullable<bool> TransferEncodingChunked { get; }

	// Methods

	// RVA: 0x1C12F4C Offset: 0x1C12F4C VA: 0x1C12F4C
	internal void .ctor() { }

	// RVA: 0x1C12FBC Offset: 0x1C12FBC VA: 0x1C12FBC
	public HttpHeaderValueCollection<string> get_Connection() { }

	// RVA: 0x1C13018 Offset: 0x1C13018 VA: 0x1C13018
	public Nullable<bool> get_ConnectionClose() { }

	// RVA: 0x1C13170 Offset: 0x1C13170 VA: 0x1C13170
	internal bool get_ConnectionKeepAlive() { }

	// RVA: 0x1C13284 Offset: 0x1C13284 VA: 0x1C13284
	public Nullable<bool> get_ExpectContinue() { }

	// RVA: 0x1C1342C Offset: 0x1C1342C VA: 0x1C1342C
	public string get_Host() { }

	// RVA: 0x1C133D0 Offset: 0x1C133D0 VA: 0x1C133D0
	public HttpHeaderValueCollection<TransferCodingHeaderValue> get_TransferEncoding() { }

	// RVA: 0x1C13488 Offset: 0x1C13488 VA: 0x1C13488
	public Nullable<bool> get_TransferEncodingChunked() { }

	// RVA: 0x1C135D4 Offset: 0x1C135D4 VA: 0x1C135D4
	internal void AddHeaders(HttpRequestHeaders headers) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFA9A0 Offset: 0xDFA9A0 VA: 0xDFA9A0
[Serializable]
