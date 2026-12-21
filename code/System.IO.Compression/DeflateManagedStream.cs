// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 306509-306640

internal sealed class DeflateManagedStream : Stream // TypeDefIndex: 4938
{
	// Fields
	private Stream _stream; // 0x28
	private CompressionMode _mode; // 0x30
	private bool _leaveOpen; // 0x34
	private InflaterManaged _inflater; // 0x38
	private DeflaterManaged _deflater; // 0x40
	private byte[] _buffer; // 0x48
	private int _asyncOperations; // 0x50
	private IFileFormatWriter _formatWriter; // 0x58
	private bool _wroteHeader; // 0x60
	private bool _wroteBytes; // 0x61

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x26BF8B4 Offset: 0x26BF8B4 VA: 0x26BF8B4
	internal void .ctor(Stream stream, ZipArchiveEntry.CompressionMethodValues method) { }

	// RVA: 0x26BF9E8 Offset: 0x26BF9E8 VA: 0x26BF9E8
	internal void InitializeInflater(Stream stream, bool leaveOpen, IFileFormatReader reader, ZipArchiveEntry.CompressionMethodValues method = 8) { }

	// RVA: 0x26BFC14 Offset: 0x26BFC14 VA: 0x26BFC14 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x26BFC3C Offset: 0x26BFC3C VA: 0x26BFC3C Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x26BFC68 Offset: 0x26BFC68 VA: 0x26BFC68 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x26BFC70 Offset: 0x26BFC70 VA: 0x26BFC70 Slot: 10
	public override long get_Length() { }

	// RVA: 0x26BFCDC Offset: 0x26BFCDC VA: 0x26BFCDC Slot: 11
	public override long get_Position() { }

	// RVA: 0x26BFD48 Offset: 0x26BFD48 VA: 0x26BFD48 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x26BFDB4 Offset: 0x26BFDB4 VA: 0x26BFDB4 Slot: 18
	public override void Flush() { }

	// RVA: 0x26BFDE4 Offset: 0x26BFDE4 VA: 0x26BFDE4 Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x26BFEA0 Offset: 0x26BFEA0 VA: 0x26BFEA0 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x26BFF0C Offset: 0x26BFF0C VA: 0x26BFF0C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x26BFF78 Offset: 0x26BFF78 VA: 0x26BFF78 Slot: 28
	public override int Read(byte[] array, int offset, int count) { }

	// RVA: 0x26C0100 Offset: 0x26C0100 VA: 0x26C0100
	private void ValidateParameters(byte[] array, int offset, int count) { }

	// RVA: 0x26BFDCC Offset: 0x26BFDCC VA: 0x26BFDCC
	private void EnsureNotDisposed() { }

	// RVA: 0x26C0424 Offset: 0x26C0424 VA: 0x26C0424
	private static void ThrowStreamClosedException() { }

	// RVA: 0x26C00E8 Offset: 0x26C00E8 VA: 0x26C00E8
	private void EnsureDecompressionMode() { }

	// RVA: 0x26C0494 Offset: 0x26C0494 VA: 0x26C0494
	private static void ThrowCannotReadFromDeflateManagedStreamException() { }

	// RVA: 0x26C0500 Offset: 0x26C0500 VA: 0x26C0500
	private void EnsureCompressionMode() { }

	// RVA: 0x26C051C Offset: 0x26C051C VA: 0x26C051C
	private static void ThrowCannotWriteToDeflateManagedStreamException() { }

	// RVA: 0x26C0588 Offset: 0x26C0588 VA: 0x26C0588 Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x26C0744 Offset: 0x26C0744 VA: 0x26C0744 Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x26C0794 Offset: 0x26C0794 VA: 0x26C0794 Slot: 22
	public override Task<int> ReadAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xDF3684 Offset: 0xDF3684 VA: 0xDF3684
	// RVA: 0x26C0A88 Offset: 0x26C0A88 VA: 0x26C0A88
	private Task<int> ReadAsyncCore(Task<int> readTask, byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x26C0BC4 Offset: 0x26C0BC4 VA: 0x26C0BC4 Slot: 30
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x26C0DF8 Offset: 0x26C0DF8 VA: 0x26C0DF8
	private void WriteDeflaterOutput() { }

	// RVA: 0x26C0C50 Offset: 0x26C0C50 VA: 0x26C0C50
	private void DoMaintenance(byte[] array, int offset, int count) { }

	// RVA: 0x26C118C Offset: 0x26C118C VA: 0x26C118C
	private void PurgeBuffers(bool disposing) { }

	// RVA: 0x26C13A0 Offset: 0x26C13A0 VA: 0x26C13A0 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x26C1458 Offset: 0x26C1458 VA: 0x26C1458 Slot: 25
	public override Task WriteAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xDF36E8 Offset: 0xDF36E8 VA: 0xDF36E8
	// RVA: 0x26C158C Offset: 0x26C158C VA: 0x26C158C
	private Task WriteAsyncCore(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x26C16B0 Offset: 0x26C16B0 VA: 0x26C16B0 Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x26C1770 Offset: 0x26C1770 VA: 0x26C1770 Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	[DebuggerHiddenAttribute] // RVA: 0xDF374C Offset: 0xDF374C VA: 0xDF374C
	[CompilerGeneratedAttribute] // RVA: 0xDF374C Offset: 0xDF374C VA: 0xDF374C
	// RVA: 0x26C1868 Offset: 0x26C1868 VA: 0x26C1868
	private Task <>n__0(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF3524 Offset: 0xDF3524 VA: 0xDF3524
