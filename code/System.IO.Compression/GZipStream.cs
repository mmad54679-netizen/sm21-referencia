// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 217852-217942

public class GZipStream : Stream // TypeDefIndex: 2797
{
	// Fields
	private DeflateStream _deflateStream; // 0x28

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x23A3C40 Offset: 0x23A3C40 VA: 0x23A3C40
	public void .ctor(Stream stream, CompressionMode mode) { }

	// RVA: 0x23A3C48 Offset: 0x23A3C48 VA: 0x23A3C48
	public void .ctor(Stream stream, CompressionMode mode, bool leaveOpen) { }

	// RVA: 0x23A3CFC Offset: 0x23A3CFC VA: 0x23A3CFC Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x23A3D14 Offset: 0x23A3D14 VA: 0x23A3D14 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x23A3D2C Offset: 0x23A3D2C VA: 0x23A3D2C Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x23A3D44 Offset: 0x23A3D44 VA: 0x23A3D44 Slot: 10
	public override long get_Length() { }

	// RVA: 0x23A3DB0 Offset: 0x23A3DB0 VA: 0x23A3DB0 Slot: 11
	public override long get_Position() { }

	// RVA: 0x23A3E1C Offset: 0x23A3E1C VA: 0x23A3E1C Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x23A3E88 Offset: 0x23A3E88 VA: 0x23A3E88 Slot: 18
	public override void Flush() { }

	// RVA: 0x23A3EC4 Offset: 0x23A3EC4 VA: 0x23A3EC4 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x23A3F30 Offset: 0x23A3F30 VA: 0x23A3F30 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x23A3F9C Offset: 0x23A3F9C VA: 0x23A3F9C Slot: 29
	public override int ReadByte() { }

	// RVA: 0x23A3FC0 Offset: 0x23A3FC0 VA: 0x23A3FC0 Slot: 20
	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x23A4084 Offset: 0x23A4084 VA: 0x23A4084 Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x23A40D4 Offset: 0x23A40D4 VA: 0x23A40D4 Slot: 28
	public override int Read(byte[] array, int offset, int count) { }

	// RVA: 0x23A40F8 Offset: 0x23A40F8 VA: 0x23A40F8 Slot: 23
	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x23A41BC Offset: 0x23A41BC VA: 0x23A41BC Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x23A41C8 Offset: 0x23A41C8 VA: 0x23A41C8 Slot: 30
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x23A41EC Offset: 0x23A41EC VA: 0x23A41EC Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x23A4274 Offset: 0x23A4274 VA: 0x23A4274 Slot: 22
	public override Task<int> ReadAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x23A4298 Offset: 0x23A4298 VA: 0x23A4298 Slot: 25
	public override Task WriteAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x23A42BC Offset: 0x23A42BC VA: 0x23A42BC Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x23A42E0 Offset: 0x23A42E0 VA: 0x23A42E0 Slot: 15
	public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken) { }

	// RVA: 0x23A3EAC Offset: 0x23A3EAC VA: 0x23A3EAC
	private void CheckDeflateStream() { }

	// RVA: 0x23A4304 Offset: 0x23A4304 VA: 0x23A4304
	private static void ThrowStreamClosedException() { }
}

// Namespace: System.IO.Compression
