// namespace: (global)
// kind: class
// source: dump.cs lines 67137-67221

private sealed class Stream.NullStream : Stream // TypeDefIndex: 638
{
	// Fields
	private static Task<int> s_nullReadTask; // 0x0

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1F9A9CC Offset: 0x1F9A9CC VA: 0x1F9A9CC
	internal void .ctor() { }

	// RVA: 0x1F9B1E0 Offset: 0x1F9B1E0 VA: 0x1F9B1E0 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1F9B1E8 Offset: 0x1F9B1E8 VA: 0x1F9B1E8 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1F9B1F0 Offset: 0x1F9B1F0 VA: 0x1F9B1F0 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1F9B1F8 Offset: 0x1F9B1F8 VA: 0x1F9B1F8 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1F9B200 Offset: 0x1F9B200 VA: 0x1F9B200 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1F9B208 Offset: 0x1F9B208 VA: 0x1F9B208 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1F9B20C Offset: 0x1F9B20C VA: 0x1F9B20C Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1F9B210 Offset: 0x1F9B210 VA: 0x1F9B210 Slot: 18
	public override void Flush() { }

	[ComVisibleAttribute] // RVA: 0xD99990 Offset: 0xD99990 VA: 0xD99990
	// RVA: 0x1F9B214 Offset: 0x1F9B214 VA: 0x1F9B214 Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x1F9B2B8 Offset: 0x1F9B2B8 VA: 0x1F9B2B8 Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1F9B328 Offset: 0x1F9B328 VA: 0x1F9B328 Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1F9B3CC Offset: 0x1F9B3CC VA: 0x1F9B3CC Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1F9B43C Offset: 0x1F9B43C VA: 0x1F9B43C Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x1F9B4E0 Offset: 0x1F9B4E0 VA: 0x1F9B4E0 Slot: 28
	public override int Read([In] [Out] byte[] buffer, int offset, int count) { }

	[ComVisibleAttribute] // RVA: 0xD999A4 Offset: 0xD999A4 VA: 0xD999A4
	// RVA: 0x1F9B4E8 Offset: 0x1F9B4E8 VA: 0x1F9B4E8 Slot: 22
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1F9B5B8 Offset: 0x1F9B5B8 VA: 0x1F9B5B8 Slot: 29
	public override int ReadByte() { }

	// RVA: 0x1F9B5C0 Offset: 0x1F9B5C0 VA: 0x1F9B5C0 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	[ComVisibleAttribute] // RVA: 0xD999B8 Offset: 0xD999B8 VA: 0xD999B8
	// RVA: 0x1F9B5C4 Offset: 0x1F9B5C4 VA: 0x1F9B5C4 Slot: 25
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1F9B668 Offset: 0x1F9B668 VA: 0x1F9B668 Slot: 31
	public override void WriteByte(byte value) { }

	// RVA: 0x1F9B66C Offset: 0x1F9B66C VA: 0x1F9B66C Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1F9B674 Offset: 0x1F9B674 VA: 0x1F9B674 Slot: 27
	public override void SetLength(long length) { }
}

// Namespace: 
