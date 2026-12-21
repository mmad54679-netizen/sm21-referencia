// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 307291-307372

internal sealed class PositionPreservingWriteOnlyStreamWrapper : Stream // TypeDefIndex: 4957
{
	// Fields
	private readonly Stream _stream; // 0x28
	private long _position; // 0x30

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Position { get; set; }
	public override int ReadTimeout { get; }
	public override int WriteTimeout { get; }
	public override long Length { get; }

	// Methods

	// RVA: 0x26C56A0 Offset: 0x26C56A0 VA: 0x26C56A0
	public void .ctor(Stream stream) { }

	// RVA: 0x26C571C Offset: 0x26C571C VA: 0x26C571C Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x26C5724 Offset: 0x26C5724 VA: 0x26C5724 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x26C572C Offset: 0x26C572C VA: 0x26C572C Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x26C5734 Offset: 0x26C5734 VA: 0x26C5734 Slot: 11
	public override long get_Position() { }

	// RVA: 0x26C573C Offset: 0x26C573C VA: 0x26C573C Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x26C57A8 Offset: 0x26C57A8 VA: 0x26C57A8 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x26C57D8 Offset: 0x26C57D8 VA: 0x26C57D8 Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x26C5808 Offset: 0x26C5808 VA: 0x26C5808 Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x26C582C Offset: 0x26C582C VA: 0x26C582C Slot: 31
	public override void WriteByte(byte value) { }

	// RVA: 0x26C585C Offset: 0x26C585C VA: 0x26C585C Slot: 25
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x26C588C Offset: 0x26C588C VA: 0x26C588C Slot: 13
	public override int get_ReadTimeout() { }

	// RVA: 0x26C58B0 Offset: 0x26C58B0 VA: 0x26C58B0 Slot: 14
	public override int get_WriteTimeout() { }

	// RVA: 0x26C58D4 Offset: 0x26C58D4 VA: 0x26C58D4 Slot: 18
	public override void Flush() { }

	// RVA: 0x26C58F8 Offset: 0x26C58F8 VA: 0x26C58F8 Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x26C591C Offset: 0x26C591C VA: 0x26C591C Slot: 16
	public override void Close() { }

	// RVA: 0x26C5940 Offset: 0x26C5940 VA: 0x26C5940 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x26C5964 Offset: 0x26C5964 VA: 0x26C5964 Slot: 10
	public override long get_Length() { }

	// RVA: 0x26C59D0 Offset: 0x26C59D0 VA: 0x26C59D0 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x26C5A3C Offset: 0x26C5A3C VA: 0x26C5A3C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x26C5AA8 Offset: 0x26C5AA8 VA: 0x26C5AA8 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }
}

// Namespace: System.IO.Compression
