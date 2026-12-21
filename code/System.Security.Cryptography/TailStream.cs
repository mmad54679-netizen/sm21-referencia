// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84158-84223

internal sealed class TailStream : Stream // TypeDefIndex: 997
{
	// Fields
	private byte[] _Buffer; // 0x28
	private int _BufferSize; // 0x30
	private int _BufferIndex; // 0x34
	private bool _BufferFull; // 0x38

	// Properties
	public byte[] Buffer { get; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x249E3A8 Offset: 0x249E3A8 VA: 0x249E3A8
	public void .ctor(int bufferSize) { }

	// RVA: 0x249E43C Offset: 0x249E43C VA: 0x249E43C
	public void Clear() { }

	// RVA: 0x249E44C Offset: 0x249E44C VA: 0x249E44C Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x249E4DC Offset: 0x249E4DC VA: 0x249E4DC
	public byte[] get_Buffer() { }

	// RVA: 0x249E55C Offset: 0x249E55C VA: 0x249E55C Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x249E564 Offset: 0x249E564 VA: 0x249E564 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x249E56C Offset: 0x249E56C VA: 0x249E56C Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x249E57C Offset: 0x249E57C VA: 0x249E57C Slot: 10
	public override long get_Length() { }

	// RVA: 0x249E5FC Offset: 0x249E5FC VA: 0x249E5FC Slot: 11
	public override long get_Position() { }

	// RVA: 0x249E67C Offset: 0x249E67C VA: 0x249E67C Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x249E6FC Offset: 0x249E6FC VA: 0x249E6FC Slot: 18
	public override void Flush() { }

	// RVA: 0x249E700 Offset: 0x249E700 VA: 0x249E700 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x249E780 Offset: 0x249E780 VA: 0x249E780 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x249E800 Offset: 0x249E800 VA: 0x249E800 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x249E880 Offset: 0x249E880 VA: 0x249E880 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91420 Offset: 0xD91420 VA: 0xD91420
