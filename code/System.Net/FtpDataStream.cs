// namespace: System.Net
// kind: class
// source: dump.cs lines 221276-221364

internal class FtpDataStream : Stream, IDisposable // TypeDefIndex: 2904
{
	// Fields
	private FtpWebRequest request; // 0x28
	private Stream networkStream; // 0x30
	private bool disposed; // 0x38
	private bool isRead; // 0x39
	private int totalRead; // 0x3C

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1A1AE3C Offset: 0x1A1AE3C VA: 0x1A1AE3C
	internal void .ctor(FtpWebRequest request, Stream stream, bool isRead) { }

	// RVA: 0x1A1AF10 Offset: 0x1A1AF10 VA: 0x1A1AF10 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1A1AF18 Offset: 0x1A1AF18 VA: 0x1A1AF18 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1A1AF28 Offset: 0x1A1AF28 VA: 0x1A1AF28 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1A1AF30 Offset: 0x1A1AF30 VA: 0x1A1AF30 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1A1AF90 Offset: 0x1A1AF90 VA: 0x1A1AF90 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1A1AFF0 Offset: 0x1A1AFF0 VA: 0x1A1AFF0 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1A1B050 Offset: 0x1A1B050 VA: 0x1A1B050 Slot: 16
	public override void Close() { }

	// RVA: 0x1A1B064 Offset: 0x1A1B064 VA: 0x1A1B064 Slot: 18
	public override void Flush() { }

	// RVA: 0x1A1B068 Offset: 0x1A1B068 VA: 0x1A1B068 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1A1B0C8 Offset: 0x1A1B0C8 VA: 0x1A1B0C8 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1A1B128 Offset: 0x1A1B128 VA: 0x1A1B128
	private int ReadInternal(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A1B3F0 Offset: 0x1A1B3F0 VA: 0x1A1B3F0 Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback cb, object state) { }

	// RVA: 0x1A1B6E4 Offset: 0x1A1B6E4 VA: 0x1A1B6E4 Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1A1B82C Offset: 0x1A1B82C VA: 0x1A1B82C Slot: 28
	public override int Read(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A1BA10 Offset: 0x1A1BA10 VA: 0x1A1BA10
	private void WriteInternal(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A1BB40 Offset: 0x1A1BB40 VA: 0x1A1BB40 Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback cb, object state) { }

	// RVA: 0x1A1BD88 Offset: 0x1A1BD88 VA: 0x1A1BD88 Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x1A1BEB4 Offset: 0x1A1BEB4 VA: 0x1A1BEB4 Slot: 30
	public override void Write(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A1C098 Offset: 0x1A1C098 VA: 0x1A1C098 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1A1C110 Offset: 0x1A1C110 VA: 0x1A1C110 Slot: 6
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A1C190 Offset: 0x1A1C190 VA: 0x1A1C190 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1A1B574 Offset: 0x1A1B574 VA: 0x1A1B574
	private void CheckDisposed() { }
}

// Namespace: 
