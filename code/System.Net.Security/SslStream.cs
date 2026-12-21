// namespace: System.Net.Security
// kind: class
// source: dump.cs lines 224826-224918

public class SslStream : AuthenticatedStream // TypeDefIndex: 2975
{
	// Fields
	private MonoTlsProvider provider; // 0x38
	private IMonoSslStream impl; // 0x40

	// Properties
	internal IMonoSslStream Impl { get; }
	public override bool IsAuthenticated { get; }
	public override bool CanSeek { get; }
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override int ReadTimeout { get; }
	public override int WriteTimeout { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1DE66BC Offset: 0x1DE66BC VA: 0x1DE66BC
	internal IMonoSslStream get_Impl() { }

	// RVA: 0x1DE6764 Offset: 0x1DE6764 VA: 0x1DE6764
	internal void .ctor(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings) { }

	// RVA: 0x1DE67D8 Offset: 0x1DE67D8 VA: 0x1DE67D8
	internal static IMonoSslStream CreateMonoSslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings) { }

	// RVA: 0x1DE6870 Offset: 0x1DE6870 VA: 0x1DE6870 Slot: 32
	public override bool get_IsAuthenticated() { }

	// RVA: 0x1DE692C Offset: 0x1DE692C VA: 0x1DE692C Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1DE6934 Offset: 0x1DE6934 VA: 0x1DE6934 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1DE69F4 Offset: 0x1DE69F4 VA: 0x1DE69F4 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1DE6AB4 Offset: 0x1DE6AB4 VA: 0x1DE6AB4 Slot: 13
	public override int get_ReadTimeout() { }

	// RVA: 0x1DE6B70 Offset: 0x1DE6B70 VA: 0x1DE6B70 Slot: 14
	public override int get_WriteTimeout() { }

	// RVA: 0x1DE6C2C Offset: 0x1DE6C2C VA: 0x1DE6C2C Slot: 10
	public override long get_Length() { }

	// RVA: 0x1DE6CE8 Offset: 0x1DE6CE8 VA: 0x1DE6CE8 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1DE6DA4 Offset: 0x1DE6DA4 VA: 0x1DE6DA4 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1DE6E24 Offset: 0x1DE6E24 VA: 0x1DE6E24 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1DE6EF0 Offset: 0x1DE6EF0 VA: 0x1DE6EF0 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1DE6F70 Offset: 0x1DE6F70 VA: 0x1DE6F70 Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x1DE6F94 Offset: 0x1DE6F94 VA: 0x1DE6F94 Slot: 18
	public override void Flush() { }

	// RVA: 0x1DE66E0 Offset: 0x1DE66E0 VA: 0x1DE66E0
	private void CheckDisposed() { }

	// RVA: 0x1DE6FB8 Offset: 0x1DE6FB8 VA: 0x1DE6FB8 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1DE70C8 Offset: 0x1DE70C8 VA: 0x1DE70C8 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x1DE71AC Offset: 0x1DE71AC VA: 0x1DE71AC Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1DE7290 Offset: 0x1DE7290 VA: 0x1DE7290 Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x1DE738C Offset: 0x1DE738C VA: 0x1DE738C Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1DE7458 Offset: 0x1DE7458 VA: 0x1DE7458 Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x1DE7554 Offset: 0x1DE7554 VA: 0x1DE7554 Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }
}

// Namespace: System.Net.NetworkInformation
