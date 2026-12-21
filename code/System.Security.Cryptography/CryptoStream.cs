// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83390-83485

public class CryptoStream : Stream, IDisposable // TypeDefIndex: 975
{
	// Fields
	private Stream _stream; // 0x28
	private ICryptoTransform _Transform; // 0x30
	private byte[] _InputBuffer; // 0x38
	private int _InputBufferIndex; // 0x40
	private int _InputBlockSize; // 0x44
	private byte[] _OutputBuffer; // 0x48
	private int _OutputBufferIndex; // 0x50
	private int _OutputBlockSize; // 0x54
	private CryptoStreamMode _transformMode; // 0x58
	private bool _canRead; // 0x5C
	private bool _canWrite; // 0x5D
	private bool _finalBlockTransformed; // 0x5E

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	public bool HasFlushedFinalBlock { get; }

	// Methods

	// RVA: 0x22C9318 Offset: 0x22C9318 VA: 0x22C9318
	public void .ctor(Stream stream, ICryptoTransform transform, CryptoStreamMode mode) { }

	// RVA: 0x22C9630 Offset: 0x22C9630 VA: 0x22C9630 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x22C9638 Offset: 0x22C9638 VA: 0x22C9638 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x22C9640 Offset: 0x22C9640 VA: 0x22C9640 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x22C9648 Offset: 0x22C9648 VA: 0x22C9648 Slot: 10
	public override long get_Length() { }

	// RVA: 0x22C96C8 Offset: 0x22C96C8 VA: 0x22C96C8 Slot: 11
	public override long get_Position() { }

	// RVA: 0x22C9748 Offset: 0x22C9748 VA: 0x22C9748 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x22C97C8 Offset: 0x22C97C8 VA: 0x22C97C8
	public bool get_HasFlushedFinalBlock() { }

	// RVA: 0x22C97D0 Offset: 0x22C97D0 VA: 0x22C97D0
	public void FlushFinalBlock() { }

	// RVA: 0x22C9A04 Offset: 0x22C9A04 VA: 0x22C9A04 Slot: 18
	public override void Flush() { }

	// RVA: 0x22C9A08 Offset: 0x22C9A08 VA: 0x22C9A08 Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x22C9B44 Offset: 0x22C9B44 VA: 0x22C9B44 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x22C9BC4 Offset: 0x22C9BC4 VA: 0x22C9BC4 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x22C9C44 Offset: 0x22C9C44 VA: 0x22C9C44 Slot: 28
	public override int Read([In] [Out] byte[] buffer, int offset, int count) { }

	// RVA: 0x22CA300 Offset: 0x22CA300 VA: 0x22CA300 Slot: 22
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xD9A7D4 Offset: 0xD9A7D4 VA: 0xD9A7D4
	// RVA: 0x22CA5A8 Offset: 0x22CA5A8 VA: 0x22CA5A8
	private Task<int> ReadAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x22CA6E4 Offset: 0x22CA6E4 VA: 0x22CA6E4 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x22CAC3C Offset: 0x22CAC3C VA: 0x22CAC3C Slot: 25
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xD9A838 Offset: 0xD9A838 VA: 0xD9A838
	// RVA: 0x22CAEDC Offset: 0x22CAEDC VA: 0x22CAEDC
	private Task WriteAsyncInternal(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x22CB008 Offset: 0x22CB008 VA: 0x22CB008
	public void Clear() { }

	// RVA: 0x22CB018 Offset: 0x22CB018 VA: 0x22CB018 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x22C94D8 Offset: 0x22C94D8 VA: 0x22C94D8
	private void InitializeBuffer() { }
}

// Namespace: 
