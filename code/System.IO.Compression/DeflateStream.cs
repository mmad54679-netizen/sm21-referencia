// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 217943-218034

public class DeflateStream : Stream // TypeDefIndex: 2798
{
	// Fields
	private Stream base_stream; // 0x28
	private CompressionMode mode; // 0x30
	private bool leaveOpen; // 0x34
	private bool disposed; // 0x35
	private DeflateStreamNative native; // 0x38

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x23A12F8 Offset: 0x23A12F8 VA: 0x23A12F8
	public void .ctor(Stream stream, CompressionMode mode) { }

	// RVA: 0x23A1458 Offset: 0x23A1458 VA: 0x23A1458
	public void .ctor(Stream stream, CompressionMode mode, bool leaveOpen) { }

	// RVA: 0x23A1464 Offset: 0x23A1464 VA: 0x23A1464
	internal void .ctor(Stream stream, CompressionMode mode, bool leaveOpen, int windowsBits) { }

	// RVA: 0x23A1304 Offset: 0x23A1304 VA: 0x23A1304
	internal void .ctor(Stream compressedStream, CompressionMode mode, bool leaveOpen, bool gzip) { }

	// RVA: 0x23A1590 Offset: 0x23A1590 VA: 0x23A1590
	public void .ctor(Stream stream, CompressionLevel compressionLevel, bool leaveOpen) { }

	// RVA: 0x23A15A0 Offset: 0x23A15A0 VA: 0x23A15A0
	internal void .ctor(Stream stream, CompressionLevel compressionLevel, bool leaveOpen, bool gzip) { }

	// RVA: 0x23A15B0 Offset: 0x23A15B0 VA: 0x23A15B0 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x23A1704 Offset: 0x23A1704 VA: 0x23A1704
	private int ReadInternal(byte[] array, int offset, int count) { }

	// RVA: 0x23A17C0 Offset: 0x23A17C0 VA: 0x23A17C0 Slot: 28
	public override int Read(byte[] array, int offset, int count) { }

	// RVA: 0x23A199C Offset: 0x23A199C VA: 0x23A199C
	private void WriteInternal(byte[] array, int offset, int count) { }

	// RVA: 0x23A1A48 Offset: 0x23A1A48 VA: 0x23A1A48 Slot: 30
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x23A1C2C Offset: 0x23A1C2C VA: 0x23A1C2C Slot: 18
	public override void Flush() { }

	// RVA: 0x23A1D58 Offset: 0x23A1D58 VA: 0x23A1D58 Slot: 20
	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x23A2050 Offset: 0x23A2050 VA: 0x23A2050 Slot: 23
	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x23A2348 Offset: 0x23A2348 VA: 0x23A2348 Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x23A2490 Offset: 0x23A2490 VA: 0x23A2490 Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x23A25BC Offset: 0x23A25BC VA: 0x23A25BC Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x23A261C Offset: 0x23A261C VA: 0x23A261C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x23A267C Offset: 0x23A267C VA: 0x23A267C Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x23A26B4 Offset: 0x23A26B4 VA: 0x23A26B4 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x23A26BC Offset: 0x23A26BC VA: 0x23A26BC Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x23A26F8 Offset: 0x23A26F8 VA: 0x23A26F8 Slot: 10
	public override long get_Length() { }

	// RVA: 0x23A2758 Offset: 0x23A2758 VA: 0x23A2758 Slot: 11
	public override long get_Position() { }

	// RVA: 0x23A27B8 Offset: 0x23A27B8 VA: 0x23A27B8 Slot: 12
	public override void set_Position(long value) { }
}

// Namespace: 
