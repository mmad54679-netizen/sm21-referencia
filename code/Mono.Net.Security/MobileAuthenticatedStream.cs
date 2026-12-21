// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 209614-209796

internal abstract class MobileAuthenticatedStream : AuthenticatedStream, IMonoSslStream, IDisposable // TypeDefIndex: 2536
{
	// Fields
	private MobileTlsContext xobileTlsContext; // 0x38
	private ExceptionDispatchInfo lastException; // 0x40
	private AsyncProtocolRequest asyncHandshakeRequest; // 0x48
	private AsyncProtocolRequest asyncReadRequest; // 0x50
	private AsyncProtocolRequest asyncWriteRequest; // 0x58
	private BufferOffsetSize2 readBuffer; // 0x60
	private BufferOffsetSize2 writeBuffer; // 0x68
	private object ioLock; // 0x70
	private int closeRequested; // 0x78
	private bool shutdown; // 0x7C
	private static int uniqueNameInteger; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDA423C Offset: 0xDA423C VA: 0xDA423C
	private readonly SslStream <SslStream>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xDA424C Offset: 0xDA424C VA: 0xDA424C
	private readonly MonoTlsSettings <Settings>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xDA425C Offset: 0xDA425C VA: 0xDA425C
	private readonly MonoTlsProvider <Provider>k__BackingField; // 0x90
	private static int nextId; // 0x4
	internal readonly int ID; // 0x98

	// Properties
	public MonoTlsSettings Settings { get; }
	public MonoTlsProvider Provider { get; }
	public AuthenticatedStream AuthenticatedStream { get; }
	public override bool IsAuthenticated { get; }
	public X509Certificate InternalLocalCertificate { get; }
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	public override int ReadTimeout { get; }
	public override int WriteTimeout { get; }

	// Methods

	// RVA: 0x1CF8308 Offset: 0x1CF8308 VA: 0x1CF8308
	public void .ctor(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MonoTlsProvider provider) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA47C0 Offset: 0xDA47C0 VA: 0xDA47C0
	// RVA: 0x1CF8420 Offset: 0x1CF8420 VA: 0x1CF8420
	public MonoTlsSettings get_Settings() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA47D0 Offset: 0xDA47D0 VA: 0xDA47D0
	// RVA: 0x1CF8428 Offset: 0x1CF8428 VA: 0x1CF8428 Slot: 50
	public MonoTlsProvider get_Provider() { }

	// RVA: 0x1CF8430 Offset: 0x1CF8430 VA: 0x1CF8430
	internal void CheckThrow(bool authSuccessCheck, bool shutdownCheck = False) { }

	// RVA: 0x1CF66BC Offset: 0x1CF66BC VA: 0x1CF66BC
	internal static Exception GetSSPIException(Exception e) { }

	// RVA: 0x1CF8510 Offset: 0x1CF8510 VA: 0x1CF8510
	internal static Exception GetIOException(Exception e, string message) { }

	// RVA: 0x1CF67F0 Offset: 0x1CF67F0 VA: 0x1CF67F0
	internal ExceptionDispatchInfo SetException(Exception e) { }

	// RVA: 0x1CF8648 Offset: 0x1CF8648 VA: 0x1CF8648 Slot: 33
	public void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	// RVA: 0x1CF87E0 Offset: 0x1CF87E0 VA: 0x1CF87E0 Slot: 46
	public AuthenticatedStream get_AuthenticatedStream() { }

	[AsyncStateMachineAttribute] // RVA: 0xDA47E0 Offset: 0xDA47E0 VA: 0xDA47E0
	// RVA: 0x1CF868C Offset: 0x1CF868C VA: 0x1CF868C
	private Task ProcessAuthentication(bool runSynchronously, bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool clientCertRequired) { }

	// RVA: -1 Offset: -1 Slot: 51
	protected abstract MobileTlsContext CreateContext(bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert);

	// RVA: 0x1CF87E4 Offset: 0x1CF87E4 VA: 0x1CF87E4 Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x1CF89EC Offset: 0x1CF89EC VA: 0x1CF89EC Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1CF8A3C Offset: 0x1CF8A3C VA: 0x1CF8A3C Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x1CF8B1C Offset: 0x1CF8B1C VA: 0x1CF8B1C Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x1CF8B28 Offset: 0x1CF8B28 VA: 0x1CF8B28 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CF8C00 Offset: 0x1CF8C00 VA: 0x1CF8C00 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1CF8CD0 Offset: 0x1CF8CD0 VA: 0x1CF8CD0 Slot: 22
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1CF8D6C Offset: 0x1CF8D6C VA: 0x1CF8D6C Slot: 25
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xDA4844 Offset: 0xDA4844 VA: 0xDA4844
	// RVA: 0x1CF88C4 Offset: 0x1CF88C4 VA: 0x1CF88C4
	private Task<int> StartOperation(MobileAuthenticatedStream.OperationType type, AsyncProtocolRequest asyncRequest, CancellationToken cancellationToken) { }

	// RVA: 0x1CF8E08 Offset: 0x1CF8E08 VA: 0x1CF8E08
	internal int InternalRead(byte[] buffer, int offset, int size, out bool outWantMore) { }

	// RVA: 0x1CF8F58 Offset: 0x1CF8F58 VA: 0x1CF8F58
	private ValueTuple<int, bool> InternalRead(AsyncProtocolRequest asyncRequest, BufferOffsetSize internalBuffer, byte[] buffer, int offset, int size) { }

	// RVA: 0x1CF90D8 Offset: 0x1CF90D8 VA: 0x1CF90D8
	internal bool InternalWrite(byte[] buffer, int offset, int size) { }

	// RVA: 0x1CF921C Offset: 0x1CF921C VA: 0x1CF921C
	private bool InternalWrite(AsyncProtocolRequest asyncRequest, BufferOffsetSize2 internalBuffer, byte[] buffer, int offset, int size) { }

	[AsyncStateMachineAttribute] // RVA: 0xDA48A8 Offset: 0xDA48A8 VA: 0xDA48A8
	// RVA: 0x1CF5D10 Offset: 0x1CF5D10 VA: 0x1CF5D10
	internal Task<int> InnerRead(bool sync, int requestedSize, CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xDA490C Offset: 0xDA490C VA: 0xDA490C
	// RVA: 0x1CF6234 Offset: 0x1CF6234 VA: 0x1CF6234
	internal Task InnerWrite(bool sync, CancellationToken cancellationToken) { }

	// RVA: 0x1CF53F4 Offset: 0x1CF53F4 VA: 0x1CF53F4
	internal AsyncOperationStatus ProcessHandshake(AsyncOperationStatus status) { }

	// RVA: 0x1CF6B98 Offset: 0x1CF6B98 VA: 0x1CF6B98
	internal ValueTuple<int, bool> ProcessRead(BufferOffsetSize userBuffer) { }

	// RVA: 0x1CF6D20 Offset: 0x1CF6D20 VA: 0x1CF6D20
	internal ValueTuple<int, bool> ProcessWrite(BufferOffsetSize userBuffer) { }

	// RVA: 0x1CF9348 Offset: 0x1CF9348 VA: 0x1CF9348 Slot: 32
	public override bool get_IsAuthenticated() { }

	// RVA: 0x1CF93FC Offset: 0x1CF93FC VA: 0x1CF93FC Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1CF95D8 Offset: 0x1CF95D8 VA: 0x1CF95D8 Slot: 18
	public override void Flush() { }

	// RVA: 0x1CF95FC Offset: 0x1CF95FC VA: 0x1CF95FC Slot: 49
	public X509Certificate get_InternalLocalCertificate() { }

	// RVA: 0x1CF96C8 Offset: 0x1CF96C8 VA: 0x1CF96C8 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1CF9728 Offset: 0x1CF9728 VA: 0x1CF9728 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1CF974C Offset: 0x1CF974C VA: 0x1CF974C Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1CF97A0 Offset: 0x1CF97A0 VA: 0x1CF97A0 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1CF9808 Offset: 0x1CF9808 VA: 0x1CF9808 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1CF9810 Offset: 0x1CF9810 VA: 0x1CF9810 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1CF9830 Offset: 0x1CF9830 VA: 0x1CF9830 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1CF9850 Offset: 0x1CF9850 VA: 0x1CF9850 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1CF98B0 Offset: 0x1CF98B0 VA: 0x1CF98B0 Slot: 13
	public override int get_ReadTimeout() { }

	// RVA: 0x1CF98D4 Offset: 0x1CF98D4 VA: 0x1CF98D4 Slot: 14
	public override int get_WriteTimeout() { }

	// RVA: 0x1CF98F8 Offset: 0x1CF98F8 VA: 0x1CF98F8
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4970 Offset: 0xDA4970 VA: 0xDA4970
	// RVA: 0x1CF994C Offset: 0x1CF994C VA: 0x1CF994C
	private void <InnerWrite>b__67_0() { }
}

// Namespace: 
