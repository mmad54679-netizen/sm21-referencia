// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 420735-420872

public class DeflateStream : Stream // TypeDefIndex: 7779
{
	// Fields
	internal const int DefaultBufferSize = 8192;
	private Stream _stream; // 0x28
	private CompressionMode _mode; // 0x30
	private bool _leaveOpen; // 0x34
	private Inflater inflater; // 0x38
	private IDeflater deflater; // 0x40
	private byte[] buffer; // 0x48
	private int asyncOperations; // 0x50
	private readonly AsyncCallback m_CallBack; // 0x58
	private readonly DeflateStream.AsyncWriteDelegate m_AsyncWriterDelegate; // 0x60
	private IFileFormatWriter formatWriter; // 0x68
	private bool wroteHeader; // 0x70
	private bool wroteBytes; // 0x71

	// Properties
	public Stream BaseStream { get; }
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x2AEAC14 Offset: 0x2AEAC14 VA: 0x2AEAC14
	public void .ctor(Stream stream, CompressionMode mode) { }

	// RVA: 0x2AEAC1C Offset: 0x2AEAC1C VA: 0x2AEAC1C
	public void .ctor(Stream stream, CompressionMode mode, bool leaveOpen) { }

	// RVA: 0x2AEAF74 Offset: 0x2AEAF74 VA: 0x2AEAF74
	private static IDeflater CreateDeflater() { }

	[SecuritySafeCriticalAttribute] // RVA: 0xE34B20 Offset: 0xE34B20 VA: 0xE34B20
	// RVA: 0x2AEAFDC Offset: 0x2AEAFDC VA: 0x2AEAFDC
	private static DeflateStream.WorkerType GetDeflaterType() { }

	// RVA: 0x2AEB0B0 Offset: 0x2AEB0B0 VA: 0x2AEB0B0
	internal void SetFileFormatReader(IFileFormatReader reader) { }

	// RVA: 0x2AEB0F0 Offset: 0x2AEB0F0 VA: 0x2AEB0F0
	internal void SetFileFormatWriter(IFileFormatWriter writer) { }

	// RVA: 0x2AEB0FC Offset: 0x2AEB0FC VA: 0x2AEB0FC
	public Stream get_BaseStream() { }

	// RVA: 0x2AEB104 Offset: 0x2AEB104 VA: 0x2AEB104 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x2AEB12C Offset: 0x2AEB12C VA: 0x2AEB12C Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x2AEB158 Offset: 0x2AEB158 VA: 0x2AEB158 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x2AEB160 Offset: 0x2AEB160 VA: 0x2AEB160 Slot: 10
	public override long get_Length() { }

	// RVA: 0x2AEB1D0 Offset: 0x2AEB1D0 VA: 0x2AEB1D0 Slot: 11
	public override long get_Position() { }

	// RVA: 0x2AEB240 Offset: 0x2AEB240 VA: 0x2AEB240 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x2AEB2B0 Offset: 0x2AEB2B0 VA: 0x2AEB2B0 Slot: 18
	public override void Flush() { }

	// RVA: 0x2AEB340 Offset: 0x2AEB340 VA: 0x2AEB340 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x2AEB3B0 Offset: 0x2AEB3B0 VA: 0x2AEB3B0 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x2AEB420 Offset: 0x2AEB420 VA: 0x2AEB420 Slot: 28
	public override int Read(byte[] array, int offset, int count) { }

	// RVA: 0x2AEB598 Offset: 0x2AEB598 VA: 0x2AEB598
	private void ValidateParameters(byte[] array, int offset, int count) { }

	// RVA: 0x2AEB2B4 Offset: 0x2AEB2B4 VA: 0x2AEB2B4
	private void EnsureNotDisposed() { }

	// RVA: 0x2AEB510 Offset: 0x2AEB510 VA: 0x2AEB510
	private void EnsureDecompressionMode() { }

	// RVA: 0x2AEB8D0 Offset: 0x2AEB8D0 VA: 0x2AEB8D0
	private void EnsureCompressionMode() { }

	// RVA: 0x2AEB95C Offset: 0x2AEB95C VA: 0x2AEB95C Slot: 20
	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x2AEBCAC Offset: 0x2AEBCAC VA: 0x2AEBCAC
	private void ReadCallback(IAsyncResult baseStreamResult) { }

	// RVA: 0x2AEBFF0 Offset: 0x2AEBFF0 VA: 0x2AEBFF0 Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x2AEC2F4 Offset: 0x2AEC2F4 VA: 0x2AEC2F4 Slot: 30
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x2AEC354 Offset: 0x2AEC354 VA: 0x2AEC354
	internal void InternalWrite(byte[] array, int offset, int count, bool isAsync) { }

	// RVA: 0x2AEC608 Offset: 0x2AEC608 VA: 0x2AEC608
	private void WriteDeflaterOutput(bool isAsync) { }

	// RVA: 0x2AEC774 Offset: 0x2AEC774 VA: 0x2AEC774
	private void DoWrite(byte[] array, int offset, int count, bool isAsync) { }

	// RVA: 0x2AEC460 Offset: 0x2AEC460 VA: 0x2AEC460
	private void DoMaintenance(byte[] array, int offset, int count) { }

	// RVA: 0x2AEC7E8 Offset: 0x2AEC7E8 VA: 0x2AEC7E8
	private void PurgeBuffers(bool disposing) { }

	// RVA: 0x2AEC9DC Offset: 0x2AEC9DC VA: 0x2AEC9DC Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x2AECB3C Offset: 0x2AECB3C VA: 0x2AECB3C Slot: 23
	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x2AECE04 Offset: 0x2AECE04 VA: 0x2AECE04
	private void WriteCallback(IAsyncResult asyncResult) { }

	// RVA: 0x2AED02C Offset: 0x2AED02C VA: 0x2AED02C Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x2AEC124 Offset: 0x2AEC124 VA: 0x2AEC124
	private void CheckEndXxxxLegalStateAndParams(IAsyncResult asyncResult) { }

	// RVA: 0x2AEC238 Offset: 0x2AEC238 VA: 0x2AEC238
	private void AwaitAsyncResultCompletion(DeflateStreamAsyncResult asyncResult) { }
}

// Namespace: 
