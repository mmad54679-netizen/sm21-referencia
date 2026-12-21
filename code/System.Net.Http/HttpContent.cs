// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 333903-333967

public abstract class HttpContent : IDisposable // TypeDefIndex: 5535
{
	// Fields
	private HttpContent.FixedMemoryStream buffer; // 0x10
	private bool disposed; // 0x18
	private HttpContentHeaders headers; // 0x20

	// Properties
	public HttpContentHeaders Headers { get; }
	internal Nullable<long> LoadedBufferLength { get; }

	// Methods

	// RVA: 0x1C0B724 Offset: 0x1C0B724 VA: 0x1C0B724
	public HttpContentHeaders get_Headers() { }

	// RVA: 0x1C0FA68 Offset: 0x1C0FA68 VA: 0x1C0FA68
	internal Nullable<long> get_LoadedBufferLength() { }

	// RVA: 0x1C1D930 Offset: 0x1C1D930 VA: 0x1C1D930
	internal void CopyTo(Stream stream) { }

	// RVA: 0x1C1D848 Offset: 0x1C1D848 VA: 0x1C1D848
	public Task CopyToAsync(Stream stream) { }

	// RVA: 0x1C1D954 Offset: 0x1C1D954 VA: 0x1C1D954
	public Task CopyToAsync(Stream stream, TransportContext context) { }

	// RVA: 0x1C1DA18 Offset: 0x1C1DA18 VA: 0x1C1DA18
	private static HttpContent.FixedMemoryStream CreateFixedMemoryStream(long maxBufferSize) { }

	// RVA: 0x1C1DAA8 Offset: 0x1C1DAA8 VA: 0x1C1DAA8 Slot: 4
	public void Dispose() { }

	// RVA: 0x1C1DAB8 Offset: 0x1C1DAB8 VA: 0x1C1DAB8 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1C1DAE4 Offset: 0x1C1DAE4 VA: 0x1C1DAE4
	public Task LoadIntoBufferAsync() { }

	[AsyncStateMachineAttribute] // RVA: 0xDFAE00 Offset: 0xDFAE00 VA: 0xDFAE00
	// RVA: 0x1C1B6E8 Offset: 0x1C1B6E8 VA: 0x1C1B6E8
	public Task LoadIntoBufferAsync(long maxBufferSize) { }

	[AsyncStateMachineAttribute] // RVA: 0xDFAE64 Offset: 0xDFAE64 VA: 0xDFAE64
	// RVA: 0x1C1DAEC Offset: 0x1C1DAEC VA: 0x1C1DAEC
	public Task<string> ReadAsStringAsync() { }

	// RVA: 0x1C1DC0C Offset: 0x1C1DC0C VA: 0x1C1DC0C
	private static Encoding GetEncodingFromBuffer(byte[] buffer, int length, ref int preambleLength) { }

	// RVA: 0x1C1DD9C Offset: 0x1C1DD9C VA: 0x1C1DD9C
	private static int StartsWith(byte[] array, int length, byte[] value) { }

	// RVA: -1 Offset: -1 Slot: 6
	protected internal abstract Task SerializeToStreamAsync(Stream stream, TransportContext context);

	// RVA: -1 Offset: -1 Slot: 7
	protected internal abstract bool TryComputeLength(out long length);

	// RVA: 0x1C0B2CC Offset: 0x1C0B2CC VA: 0x1C0B2CC
	protected void .ctor() { }
}

// Namespace: 
