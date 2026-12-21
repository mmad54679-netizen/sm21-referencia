// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 335240-335265

public sealed class HttpContentHeaders : HttpHeaders // TypeDefIndex: 5560
{
	// Fields
	private readonly HttpContent content; // 0x20

	// Properties
	public Nullable<long> ContentLength { get; }
	public MediaTypeHeaderValue ContentType { get; set; }

	// Methods

	// RVA: 0x1C0F8C8 Offset: 0x1C0F8C8 VA: 0x1C0F8C8
	internal void .ctor(HttpContent content) { }

	// RVA: 0x1C0F970 Offset: 0x1C0F970 VA: 0x1C0F970
	public Nullable<long> get_ContentLength() { }

	// RVA: 0x1C0FAEC Offset: 0x1C0FAEC VA: 0x1C0FAEC
	public MediaTypeHeaderValue get_ContentType() { }

	// RVA: 0x1C0B7C0 Offset: 0x1C0B7C0 VA: 0x1C0B7C0
	public void set_ContentType(MediaTypeHeaderValue value) { }
}

// Namespace: System.Net.Http.Headers
[FlagsAttribute] // RVA: 0xDFA980 Offset: 0xDFA980 VA: 0xDFA980
