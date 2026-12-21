// namespace: System.Net
// kind: class
// source: dump.cs lines 221800-222194

public class HttpWebRequest : WebRequest, ISerializable // TypeDefIndex: 2913
{
	// Fields
	private Uri requestUri; // 0x38
	private Uri actualUri; // 0x40
	private bool hostChanged; // 0x48
	private bool allowAutoRedirect; // 0x49
	private bool allowBuffering; // 0x4A
	private X509CertificateCollection certificates; // 0x50
	private string connectionGroup; // 0x58
	private bool haveContentLength; // 0x60
	private long contentLength; // 0x68
	private HttpContinueDelegate continueDelegate; // 0x70
	private CookieContainer cookieContainer; // 0x78
	private ICredentials credentials; // 0x80
	private bool haveResponse; // 0x88
	private bool haveRequest; // 0x89
	private bool requestSent; // 0x8A
	private WebHeaderCollection webHeaders; // 0x90
	private bool keepAlive; // 0x98
	private int maxAutoRedirect; // 0x9C
	private string mediaType; // 0xA0
	private string method; // 0xA8
	private string initialMethod; // 0xB0
	private bool pipelined; // 0xB8
	private bool preAuthenticate; // 0xB9
	private bool usedPreAuth; // 0xBA
	private Version version; // 0xC0
	private bool force_version; // 0xC8
	private Version actualVersion; // 0xD0
	private IWebProxy proxy; // 0xD8
	private bool sendChunked; // 0xE0
	private ServicePoint servicePoint; // 0xE8
	private int timeout; // 0xF0
	private WebConnectionStream writeStream; // 0xF8
	private HttpWebResponse webResponse; // 0x100
	private WebAsyncResult asyncWrite; // 0x108
	private WebAsyncResult asyncRead; // 0x110
	private EventHandler abortHandler; // 0x118
	private int aborted; // 0x120
	private bool gotRequestStream; // 0x124
	private int redirects; // 0x128
	private bool expectContinue; // 0x12C
	private byte[] bodyBuffer; // 0x130
	private int bodyBufferLength; // 0x138
	private bool getResponseCalled; // 0x13C
	private Exception saved_exc; // 0x140
	private object locker; // 0x148
	private bool finished_reading; // 0x150
	internal WebConnection WebConnection; // 0x158
	private DecompressionMethods auto_decomp; // 0x160
	private static int defaultMaxResponseHeadersLength; // 0x0
	private int readWriteTimeout; // 0x164
	private MonoTlsProvider tlsProvider; // 0x168
	private MonoTlsSettings tlsSettings; // 0x170
	private ServerCertValidationCallback certValidationCallback; // 0x178
	private HttpWebRequest.AuthorizationState auth_state; // 0x180
	private HttpWebRequest.AuthorizationState proxy_auth_state; // 0x190
	private string host; // 0x1A0
	internal Action<Stream> ResendContentFactory; // 0x1A8
	[CompilerGeneratedAttribute] // RVA: 0xDA4374 Offset: 0xDA4374 VA: 0xDA4374
	private bool <ThrowOnError>k__BackingField; // 0x1B0
	private bool unsafe_auth_blah; // 0x1B1
	[CompilerGeneratedAttribute] // RVA: 0xDA4384 Offset: 0xDA4384 VA: 0xDA4384
	private bool <ReuseConnection>k__BackingField; // 0x1B2
	internal WebConnection StoredConnection; // 0x1B8

	// Properties
	public Uri Address { get; set; }
	public virtual bool AllowAutoRedirect { set; }
	public virtual bool AllowWriteStreamBuffering { get; set; }
	public DecompressionMethods AutomaticDecompression { get; set; }
	internal bool InternalAllowBuffering { get; }
	private bool MethodWithBuffer { get; }
	internal MonoTlsProvider TlsProvider { get; }
	internal MonoTlsSettings TlsSettings { get; }
	public X509CertificateCollection ClientCertificates { get; }
	public override string ConnectionGroupName { set; }
	public override long ContentLength { get; set; }
	internal long InternalContentLength { set; }
	internal bool ThrowOnError { get; set; }
	public virtual CookieContainer CookieContainer { set; }
	public override ICredentials Credentials { get; set; }
	public override WebHeaderCollection Headers { get; }
	public string Host { get; set; }
	public bool KeepAlive { get; set; }
	public int MaximumAutomaticRedirections { set; }
	public int ReadWriteTimeout { get; }
	public override string Method { get; set; }
	public override bool PreAuthenticate { set; }
	public Version ProtocolVersion { get; set; }
	public override IWebProxy Proxy { get; set; }
	public override Uri RequestUri { get; }
	public bool SendChunked { get; set; }
	public ServicePoint ServicePoint { get; }
	internal ServicePoint ServicePointNoLock { get; }
	public override int Timeout { get; }
	public string TransferEncoding { get; }
	public override bool UseDefaultCredentials { get; set; }
	public bool UnsafeAuthenticatedConnectionSharing { get; }
	internal bool ExpectContinue { get; set; }
	internal Uri AuthUri { get; }
	internal bool ProxyQuery { get; }
	internal ServerCertValidationCallback ServerCertValidationCallback { get; }
	internal bool FinishedReading { get; set; }
	internal bool Aborted { get; }
	internal bool ReuseConnection { get; set; }

	// Methods

	// RVA: 0x1A2456C Offset: 0x1A2456C VA: 0x1A2456C
	private static void .cctor() { }

	// RVA: 0x1A24034 Offset: 0x1A24034 VA: 0x1A24034
	public void .ctor(Uri uri) { }

	[ObsoleteAttribute] // RVA: 0xDA4C44 Offset: 0xDA4C44 VA: 0xDA4C44
	// RVA: 0x1A24624 Offset: 0x1A24624 VA: 0x1A24624
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A245C0 Offset: 0x1A245C0 VA: 0x1A245C0
	private void ResetAuthorization() { }

	// RVA: 0x1A24B70 Offset: 0x1A24B70 VA: 0x1A24B70
	public Uri get_Address() { }

	// RVA: 0x1A24B78 Offset: 0x1A24B78 VA: 0x1A24B78
	internal void set_Address(Uri value) { }

	// RVA: 0x1A24B80 Offset: 0x1A24B80 VA: 0x1A24B80 Slot: 32
	public virtual void set_AllowAutoRedirect(bool value) { }

	// RVA: 0x1A24B8C Offset: 0x1A24B8C VA: 0x1A24B8C Slot: 33
	public virtual bool get_AllowWriteStreamBuffering() { }

	// RVA: 0x1A24B94 Offset: 0x1A24B94 VA: 0x1A24B94 Slot: 34
	public virtual void set_AllowWriteStreamBuffering(bool value) { }

	// RVA: 0x1A24BA0 Offset: 0x1A24BA0 VA: 0x1A24BA0
	public DecompressionMethods get_AutomaticDecompression() { }

	// RVA: 0x1A24BA8 Offset: 0x1A24BA8 VA: 0x1A24BA8
	public void set_AutomaticDecompression(DecompressionMethods value) { }

	// RVA: 0x1A24C54 Offset: 0x1A24C54 VA: 0x1A24C54
	internal bool get_InternalAllowBuffering() { }

	// RVA: 0x1A24C68 Offset: 0x1A24C68 VA: 0x1A24C68
	private bool get_MethodWithBuffer() { }

	// RVA: 0x1A24D3C Offset: 0x1A24D3C VA: 0x1A24D3C
	internal MonoTlsProvider get_TlsProvider() { }

	// RVA: 0x1A24D44 Offset: 0x1A24D44 VA: 0x1A24D44
	internal MonoTlsSettings get_TlsSettings() { }

	// RVA: 0x1A24D4C Offset: 0x1A24D4C VA: 0x1A24D4C
	public X509CertificateCollection get_ClientCertificates() { }

	// RVA: 0x1A24DB8 Offset: 0x1A24DB8 VA: 0x1A24DB8 Slot: 12
	public override void set_ConnectionGroupName(string value) { }

	// RVA: 0x1A24DC0 Offset: 0x1A24DC0 VA: 0x1A24DC0 Slot: 14
	public override long get_ContentLength() { }

	// RVA: 0x1A24DC8 Offset: 0x1A24DC8 VA: 0x1A24DC8 Slot: 15
	public override void set_ContentLength(long value) { }

	// RVA: 0x1A24E74 Offset: 0x1A24E74 VA: 0x1A24E74
	internal void set_InternalContentLength(long value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4C80 Offset: 0xDA4C80 VA: 0xDA4C80
	// RVA: 0x1A24E7C Offset: 0x1A24E7C VA: 0x1A24E7C
	internal bool get_ThrowOnError() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4C90 Offset: 0xDA4C90 VA: 0xDA4C90
	// RVA: 0x1A24E84 Offset: 0x1A24E84 VA: 0x1A24E84
	internal void set_ThrowOnError(bool value) { }

	// RVA: 0x1A24E90 Offset: 0x1A24E90 VA: 0x1A24E90 Slot: 35
	public virtual void set_CookieContainer(CookieContainer value) { }

	// RVA: 0x1A24E98 Offset: 0x1A24E98 VA: 0x1A24E98 Slot: 16
	public override ICredentials get_Credentials() { }

	// RVA: 0x1A24EA0 Offset: 0x1A24EA0 VA: 0x1A24EA0 Slot: 17
	public override void set_Credentials(ICredentials value) { }

	// RVA: 0x1A24EA8 Offset: 0x1A24EA8 VA: 0x1A24EA8 Slot: 13
	public override WebHeaderCollection get_Headers() { }

	// RVA: 0x1A24EB0 Offset: 0x1A24EB0 VA: 0x1A24EB0
	public string get_Host() { }

	// RVA: 0x1A24EDC Offset: 0x1A24EDC VA: 0x1A24EDC
	public void set_Host(string value) { }

	// RVA: 0x1A2500C Offset: 0x1A2500C VA: 0x1A2500C
	private static bool CheckValidHost(string scheme, string val) { }

	// RVA: 0x1A25148 Offset: 0x1A25148 VA: 0x1A25148
	public bool get_KeepAlive() { }

	// RVA: 0x1A25150 Offset: 0x1A25150 VA: 0x1A25150
	public void set_KeepAlive(bool value) { }

	// RVA: 0x1A2515C Offset: 0x1A2515C VA: 0x1A2515C
	public void set_MaximumAutomaticRedirections(int value) { }

	// RVA: 0x1A251FC Offset: 0x1A251FC VA: 0x1A251FC
	public int get_ReadWriteTimeout() { }

	// RVA: 0x1A25204 Offset: 0x1A25204 VA: 0x1A25204 Slot: 9
	public override string get_Method() { }

	// RVA: 0x1A2520C Offset: 0x1A2520C VA: 0x1A2520C Slot: 10
	public override void set_Method(string value) { }

	// RVA: 0x1A253AC Offset: 0x1A253AC VA: 0x1A253AC Slot: 22
	public override void set_PreAuthenticate(bool value) { }

	// RVA: 0x1A253B8 Offset: 0x1A253B8 VA: 0x1A253B8
	public Version get_ProtocolVersion() { }

	// RVA: 0x1A253C0 Offset: 0x1A253C0 VA: 0x1A253C0
	public void set_ProtocolVersion(Version value) { }

	// RVA: 0x1A25514 Offset: 0x1A25514 VA: 0x1A25514 Slot: 20
	public override IWebProxy get_Proxy() { }

	// RVA: 0x1A2551C Offset: 0x1A2551C VA: 0x1A2551C Slot: 21
	public override void set_Proxy(IWebProxy value) { }

	// RVA: 0x1A2565C Offset: 0x1A2565C VA: 0x1A2565C Slot: 11
	public override Uri get_RequestUri() { }

	// RVA: 0x1A25664 Offset: 0x1A25664 VA: 0x1A25664
	public bool get_SendChunked() { }

	// RVA: 0x1A2566C Offset: 0x1A2566C VA: 0x1A2566C
	public void set_SendChunked(bool value) { }

	// RVA: 0x1A25698 Offset: 0x1A25698 VA: 0x1A25698
	public ServicePoint get_ServicePoint() { }

	// RVA: 0x1A2569C Offset: 0x1A2569C VA: 0x1A2569C
	internal ServicePoint get_ServicePointNoLock() { }

	// RVA: 0x1A256A4 Offset: 0x1A256A4 VA: 0x1A256A4 Slot: 23
	public override int get_Timeout() { }

	// RVA: 0x1A256AC Offset: 0x1A256AC VA: 0x1A256AC
	public string get_TransferEncoding() { }

	// RVA: 0x1A25708 Offset: 0x1A25708 VA: 0x1A25708 Slot: 18
	public override bool get_UseDefaultCredentials() { }

	// RVA: 0x1A25790 Offset: 0x1A25790 VA: 0x1A25790 Slot: 19
	public override void set_UseDefaultCredentials(bool value) { }

	// RVA: 0x1A25824 Offset: 0x1A25824 VA: 0x1A25824
	public bool get_UnsafeAuthenticatedConnectionSharing() { }

	// RVA: 0x1A2582C Offset: 0x1A2582C VA: 0x1A2582C
	internal bool get_ExpectContinue() { }

	// RVA: 0x1A25834 Offset: 0x1A25834 VA: 0x1A25834
	internal void set_ExpectContinue(bool value) { }

	// RVA: 0x1A25840 Offset: 0x1A25840 VA: 0x1A25840
	internal Uri get_AuthUri() { }

	// RVA: 0x1A25848 Offset: 0x1A25848 VA: 0x1A25848
	internal bool get_ProxyQuery() { }

	// RVA: 0x1A2587C Offset: 0x1A2587C VA: 0x1A2587C
	internal ServerCertValidationCallback get_ServerCertValidationCallback() { }

	// RVA: 0x1A2554C Offset: 0x1A2554C VA: 0x1A2554C
	internal ServicePoint GetServicePoint() { }

	// RVA: 0x1A25884 Offset: 0x1A25884 VA: 0x1A25884 Slot: 27
	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	// RVA: 0x1A25CA0 Offset: 0x1A25CA0 VA: 0x1A25CA0 Slot: 28
	public override Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	// RVA: 0x1A25DB8 Offset: 0x1A25DB8 VA: 0x1A25DB8
	private bool CheckIfForceWrite(SimpleAsyncResult result) { }

	// RVA: 0x1A25EC8 Offset: 0x1A25EC8 VA: 0x1A25EC8 Slot: 25
	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	// RVA: 0x1A26138 Offset: 0x1A26138 VA: 0x1A26138 Slot: 26
	public override WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	// RVA: 0x1A262B4 Offset: 0x1A262B4 VA: 0x1A262B4 Slot: 24
	public override WebResponse GetResponse() { }

	// RVA: 0x1A26368 Offset: 0x1A26368 VA: 0x1A26368
	internal bool get_FinishedReading() { }

	// RVA: 0x1A26370 Offset: 0x1A26370 VA: 0x1A26370
	internal void set_FinishedReading(bool value) { }

	// RVA: 0x1A25C74 Offset: 0x1A25C74 VA: 0x1A25C74
	internal bool get_Aborted() { }

	// RVA: 0x1A2637C Offset: 0x1A2637C VA: 0x1A2637C Slot: 31
	public override void Abort() { }

	// RVA: 0x1A26780 Offset: 0x1A26780 VA: 0x1A26780 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A2678C Offset: 0x1A2678C VA: 0x1A2678C Slot: 7
	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A24BD0 Offset: 0x1A24BD0 VA: 0x1A24BD0
	private void CheckRequestStarted() { }

	// RVA: 0x1A26AD8 Offset: 0x1A26AD8 VA: 0x1A26AD8
	internal void DoContinueDelegate(int statusCode, WebHeaderCollection headers) { }

	// RVA: 0x1A26AE8 Offset: 0x1A26AE8 VA: 0x1A26AE8
	private void RewriteRedirectToGet() { }

	// RVA: 0x1A26B5C Offset: 0x1A26B5C VA: 0x1A26B5C
	private bool Redirect(WebAsyncResult result, HttpStatusCode code, WebResponse response) { }

	// RVA: 0x1A26FA0 Offset: 0x1A26FA0 VA: 0x1A26FA0
	private string GetHeaders() { }

	// RVA: 0x1A275CC Offset: 0x1A275CC VA: 0x1A275CC
	private void DoPreAuthenticate() { }

	// RVA: 0x1A277CC Offset: 0x1A277CC VA: 0x1A277CC
	internal void SetWriteStreamError(WebExceptionStatus status, Exception exc) { }

	// RVA: 0x1A2798C Offset: 0x1A2798C VA: 0x1A2798C
	internal byte[] GetRequestHeaders() { }

	// RVA: 0x1A27CD8 Offset: 0x1A27CD8 VA: 0x1A27CD8
	internal void SetWriteStream(WebConnectionStream stream) { }

	// RVA: 0x1A27DD4 Offset: 0x1A27DD4 VA: 0x1A27DD4
	private void SetWriteStreamInner(SimpleAsyncCallback callback) { }

	// RVA: 0x1A27E60 Offset: 0x1A27E60 VA: 0x1A27E60
	private void SetWriteStreamError(Exception exc) { }

	// RVA: 0x1A27EF8 Offset: 0x1A27EF8 VA: 0x1A27EF8
	internal void SetResponseError(WebExceptionStatus status, Exception e, string where) { }

	// RVA: 0x1A280FC Offset: 0x1A280FC VA: 0x1A280FC
	private void CheckSendError(WebConnectionData data) { }

	// RVA: 0x1A2820C Offset: 0x1A2820C VA: 0x1A2820C
	private bool HandleNtlmAuth(WebAsyncResult r) { }

	// RVA: 0x1A28444 Offset: 0x1A28444 VA: 0x1A28444
	internal void SetResponseData(WebConnectionData data) { }

	// RVA: 0x1A29274 Offset: 0x1A29274 VA: 0x1A29274
	private bool CheckAuthorization(WebResponse response, HttpStatusCode code) { }

	// RVA: 0x1A28C0C Offset: 0x1A28C0C VA: 0x1A28C0C
	private bool CheckFinalStatus(WebAsyncResult result) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4CA0 Offset: 0xDA4CA0 VA: 0xDA4CA0
	// RVA: 0x1A29294 Offset: 0x1A29294 VA: 0x1A29294
	internal bool get_ReuseConnection() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4CB0 Offset: 0xDA4CB0 VA: 0xDA4CB0
	// RVA: 0x1A2929C Offset: 0x1A2929C VA: 0x1A2929C
	internal void set_ReuseConnection(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4CC0 Offset: 0xDA4CC0 VA: 0xDA4CC0
	// RVA: 0x1A292A8 Offset: 0x1A292A8 VA: 0x1A292A8
	private void <SetWriteStream>b__258_0(SimpleAsyncResult result) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4CD0 Offset: 0xDA4CD0 VA: 0xDA4CD0
	// RVA: 0x1A29360 Offset: 0x1A29360 VA: 0x1A29360
	private void <SetWriteStream>b__258_1(SimpleAsyncResult inner) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4CE0 Offset: 0xDA4CE0 VA: 0xDA4CE0
	// RVA: 0x1A293D8 Offset: 0x1A293D8 VA: 0x1A293D8
	private bool <SetWriteStreamInner>b__259_0(SimpleAsyncResult result) { }

	[EditorBrowsableAttribute] // RVA: 0xDA4CF0 Offset: 0xDA4CF0 VA: 0xDA4CF0
	[ObsoleteAttribute] // RVA: 0xDA4CF0 Offset: 0xDA4CF0 VA: 0xDA4CF0
	// RVA: 0x1A2949C Offset: 0x1A2949C VA: 0x1A2949C
	public void .ctor() { }
}

// Namespace: 
