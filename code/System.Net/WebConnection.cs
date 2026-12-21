// namespace: System.Net
// kind: class
// source: dump.cs lines 222954-223100

internal class WebConnection // TypeDefIndex: 2934
{
	// Fields
	private ServicePoint sPoint; // 0x10
	private Stream nstream; // 0x18
	internal Socket socket; // 0x20
	private object socketLock; // 0x28
	private IWebConnectionState state; // 0x30
	private WebExceptionStatus status; // 0x38
	private bool keepAlive; // 0x3C
	private byte[] buffer; // 0x40
	private EventHandler abortHandler; // 0x48
	private WebConnection.AbortHelper abortHelper; // 0x50
	internal WebConnectionData Data; // 0x58
	private bool chunkedRead; // 0x60
	private MonoChunkStream chunkStream; // 0x68
	private Queue queue; // 0x70
	private bool reused; // 0x78
	private int position; // 0x7C
	private HttpWebRequest priority_request; // 0x80
	private NetworkCredential ntlm_credentials; // 0x88
	private bool ntlm_authenticated; // 0x90
	private bool unsafe_sharing; // 0x91
	private WebConnection.NtlmAuthState connect_ntlm_auth_state; // 0x94
	private HttpWebRequest connect_request; // 0x98
	private Exception connect_exception; // 0xA0
	private MonoTlsStream tlsStream; // 0xA8

	// Properties
	internal HttpWebRequest PriorityRequest { set; }
	internal bool NtlmAuthenticated { get; set; }
	internal NetworkCredential NtlmCredential { get; set; }
	internal bool UnsafeAuthenticatedConnectionSharing { get; set; }

	// Methods

	// RVA: 0x1A91370 Offset: 0x1A91370 VA: 0x1A91370
	public void .ctor(IWebConnectionState wcs, ServicePoint sPoint) { }

	// RVA: 0x1A91538 Offset: 0x1A91538 VA: 0x1A91538
	private bool CanReuse() { }

	// RVA: 0x1A9156C Offset: 0x1A9156C VA: 0x1A9156C
	private void Connect(HttpWebRequest request) { }

	// RVA: 0x1A91BEC Offset: 0x1A91BEC VA: 0x1A91BEC
	private bool CreateTunnel(HttpWebRequest request, Uri connectUri, Stream stream, out byte[] buffer) { }

	// RVA: 0x1A924EC Offset: 0x1A924EC VA: 0x1A924EC
	private WebHeaderCollection ReadHeaders(Stream stream, out byte[] retBuffer, out int status) { }

	// RVA: 0x1A92C38 Offset: 0x1A92C38 VA: 0x1A92C38
	private void FlushContents(Stream stream, int contentLength) { }

	// RVA: 0x1A931A4 Offset: 0x1A931A4 VA: 0x1A931A4
	private bool CreateStream(HttpWebRequest request) { }

	// RVA: 0x1A92990 Offset: 0x1A92990 VA: 0x1A92990
	private void HandleError(WebExceptionStatus st, Exception e, string where) { }

	// RVA: 0x1A9379C Offset: 0x1A9379C VA: 0x1A9379C
	private void ReadDone(IAsyncResult result) { }

	// RVA: 0x1A94AF4 Offset: 0x1A94AF4 VA: 0x1A94AF4
	private static bool ExpectContent(int statusCode, string method) { }

	// RVA: 0x1A946A0 Offset: 0x1A946A0 VA: 0x1A946A0
	internal void InitRead() { }

	// RVA: 0x1A93DA8 Offset: 0x1A93DA8 VA: 0x1A93DA8
	private static int GetResponse(WebConnectionData data, ServicePoint sPoint, byte[] buffer, int max) { }

	// RVA: 0x1A94F3C Offset: 0x1A94F3C VA: 0x1A94F3C
	private void InitConnection(HttpWebRequest request) { }

	// RVA: 0x1A95344 Offset: 0x1A95344 VA: 0x1A95344
	internal EventHandler SendRequest(HttpWebRequest request) { }

	// RVA: 0x1A9556C Offset: 0x1A9556C VA: 0x1A9556C
	private void SendNext() { }

	// RVA: 0x1A956AC Offset: 0x1A956AC VA: 0x1A956AC
	internal void NextRead() { }

	// RVA: 0x1A92F9C Offset: 0x1A92F9C VA: 0x1A92F9C
	private static bool ReadLine(byte[] buffer, ref int start, int max, ref string output) { }

	// RVA: 0x1A95A90 Offset: 0x1A95A90 VA: 0x1A95A90
	internal IAsyncResult BeginRead(HttpWebRequest request, byte[] buffer, int offset, int size, AsyncCallback cb, object state) { }

	// RVA: 0x1A95DE8 Offset: 0x1A95DE8 VA: 0x1A95DE8
	internal int EndRead(HttpWebRequest request, IAsyncResult result) { }

	// RVA: 0x1A963CC Offset: 0x1A963CC VA: 0x1A963CC
	private int EnsureRead(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A91B50 Offset: 0x1A91B50 VA: 0x1A91B50
	private bool CompleteChunkedRead() { }

	// RVA: 0x1A96514 Offset: 0x1A96514 VA: 0x1A96514
	internal IAsyncResult BeginWrite(HttpWebRequest request, byte[] buffer, int offset, int size, AsyncCallback cb, object state) { }

	// RVA: 0x1A96904 Offset: 0x1A96904 VA: 0x1A96904
	internal bool EndWrite(HttpWebRequest request, bool throwOnError, IAsyncResult result) { }

	// RVA: 0x1A96C54 Offset: 0x1A96C54 VA: 0x1A96C54
	internal int Read(HttpWebRequest request, byte[] buffer, int offset, int size) { }

	// RVA: 0x1A970C4 Offset: 0x1A970C4 VA: 0x1A970C4
	internal bool Write(HttpWebRequest request, byte[] buffer, int offset, int size, ref string err_msg) { }

	// RVA: 0x1A933F0 Offset: 0x1A933F0 VA: 0x1A933F0
	internal void Close(bool sendNext) { }

	// RVA: 0x1A97390 Offset: 0x1A97390 VA: 0x1A97390
	private void Abort(object sender, EventArgs args) { }

	// RVA: 0x1A97384 Offset: 0x1A97384 VA: 0x1A97384
	internal void ResetNtlm() { }

	// RVA: 0x1A97790 Offset: 0x1A97790 VA: 0x1A97790
	internal void set_PriorityRequest(HttpWebRequest value) { }

	// RVA: 0x1A97798 Offset: 0x1A97798 VA: 0x1A97798
	internal bool get_NtlmAuthenticated() { }

	// RVA: 0x1A977A0 Offset: 0x1A977A0 VA: 0x1A977A0
	internal void set_NtlmAuthenticated(bool value) { }

	// RVA: 0x1A977AC Offset: 0x1A977AC VA: 0x1A977AC
	internal NetworkCredential get_NtlmCredential() { }

	// RVA: 0x1A977B4 Offset: 0x1A977B4 VA: 0x1A977B4
	internal void set_NtlmCredential(NetworkCredential value) { }

	// RVA: 0x1A977BC Offset: 0x1A977BC VA: 0x1A977BC
	internal bool get_UnsafeAuthenticatedConnectionSharing() { }

	// RVA: 0x1A977C4 Offset: 0x1A977C4 VA: 0x1A977C4
	internal void set_UnsafeAuthenticatedConnectionSharing(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4DE4 Offset: 0xDA4DE4 VA: 0xDA4DE4
	// RVA: 0x1A977D0 Offset: 0x1A977D0 VA: 0x1A977D0
	private void <SendRequest>b__41_0(object o) { }
}

// Namespace: 
