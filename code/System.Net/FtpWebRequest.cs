// namespace: System.Net
// kind: class
// source: dump.cs lines 221436-221696

public sealed class FtpWebRequest : WebRequest // TypeDefIndex: 2909
{
	// Fields
	private Uri requestUri; // 0x38
	private string file_name; // 0x40
	private ServicePoint servicePoint; // 0x48
	private Stream origDataStream; // 0x50
	private Stream dataStream; // 0x58
	private Stream controlStream; // 0x60
	private StreamReader controlReader; // 0x68
	private NetworkCredential credentials; // 0x70
	private IPHostEntry hostEntry; // 0x78
	private IPEndPoint localEndPoint; // 0x80
	private IPEndPoint remoteEndPoint; // 0x88
	private IWebProxy proxy; // 0x90
	private int timeout; // 0x98
	private int rwTimeout; // 0x9C
	private long offset; // 0xA0
	private bool binary; // 0xA8
	private bool enableSsl; // 0xA9
	private bool usePassive; // 0xAA
	private bool keepAlive; // 0xAB
	private string method; // 0xB0
	private string renameTo; // 0xB8
	private object locker; // 0xC0
	private FtpWebRequest.RequestState requestState; // 0xC8
	private FtpAsyncResult asyncResult; // 0xD0
	private FtpWebResponse ftpResponse; // 0xD8
	private Stream requestStream; // 0xE0
	private string initial_path; // 0xE8
	private static readonly string[] supportedCommands; // 0x0
	private Encoding dataEncoding; // 0xF0

	// Properties
	[MonoTODOAttribute] // RVA: 0xDA4FCC Offset: 0xDA4FCC VA: 0xDA4FCC
	public override string ConnectionGroupName { set; }
	public override long ContentLength { get; set; }
	public override ICredentials Credentials { get; set; }
	public bool EnableSsl { get; }
	[MonoTODOAttribute] // RVA: 0xDA4FDC Offset: 0xDA4FDC VA: 0xDA4FDC
	public override WebHeaderCollection Headers { get; }
	public override string Method { get; set; }
	public override bool PreAuthenticate { set; }
	public override IWebProxy Proxy { get; set; }
	public int ReadWriteTimeout { get; }
	public override Uri RequestUri { get; }
	public ServicePoint ServicePoint { get; }
	[MonoTODOAttribute] // RVA: 0xDA4FEC Offset: 0xDA4FEC VA: 0xDA4FEC
	public override bool UseDefaultCredentials { get; set; }
	public override int Timeout { get; }
	private string DataType { get; }
	private FtpWebRequest.RequestState State { get; set; }

	// Methods

	// RVA: 0x1A1CAD0 Offset: 0x1A1CAD0 VA: 0x1A1CAD0
	internal void .ctor(Uri uri) { }

	// RVA: 0x1A1CCB4 Offset: 0x1A1CCB4 VA: 0x1A1CCB4
	private static Exception GetMustImplement() { }

	// RVA: 0x1A1CD10 Offset: 0x1A1CD10 VA: 0x1A1CD10 Slot: 12
	public override void set_ConnectionGroupName(string value) { }

	// RVA: 0x1A1CD74 Offset: 0x1A1CD74 VA: 0x1A1CD74 Slot: 14
	public override long get_ContentLength() { }

	// RVA: 0x1A1CD7C Offset: 0x1A1CD7C VA: 0x1A1CD7C Slot: 15
	public override void set_ContentLength(long value) { }

	// RVA: 0x1A1CD80 Offset: 0x1A1CD80 VA: 0x1A1CD80 Slot: 16
	public override ICredentials get_Credentials() { }

	// RVA: 0x1A1CD88 Offset: 0x1A1CD88 VA: 0x1A1CD88 Slot: 17
	public override void set_Credentials(ICredentials value) { }

	// RVA: 0x1A1CEF0 Offset: 0x1A1CEF0 VA: 0x1A1CEF0
	public bool get_EnableSsl() { }

	// RVA: 0x1A1CEF8 Offset: 0x1A1CEF8 VA: 0x1A1CEF8 Slot: 13
	public override WebHeaderCollection get_Headers() { }

	// RVA: 0x1A1CF5C Offset: 0x1A1CF5C VA: 0x1A1CF5C Slot: 9
	public override string get_Method() { }

	// RVA: 0x1A1CF64 Offset: 0x1A1CF64 VA: 0x1A1CF64 Slot: 10
	public override void set_Method(string value) { }

	// RVA: 0x1A1D080 Offset: 0x1A1D080 VA: 0x1A1D080 Slot: 22
	public override void set_PreAuthenticate(bool value) { }

	// RVA: 0x1A1D0E0 Offset: 0x1A1D0E0 VA: 0x1A1D0E0 Slot: 20
	public override IWebProxy get_Proxy() { }

	// RVA: 0x1A1D0E8 Offset: 0x1A1D0E8 VA: 0x1A1D0E8 Slot: 21
	public override void set_Proxy(IWebProxy value) { }

	// RVA: 0x1A1D110 Offset: 0x1A1D110 VA: 0x1A1D110
	public int get_ReadWriteTimeout() { }

	// RVA: 0x1A1D118 Offset: 0x1A1D118 VA: 0x1A1D118 Slot: 11
	public override Uri get_RequestUri() { }

	// RVA: 0x1A1D120 Offset: 0x1A1D120 VA: 0x1A1D120
	public ServicePoint get_ServicePoint() { }

	// RVA: 0x1A1D1B0 Offset: 0x1A1D1B0 VA: 0x1A1D1B0 Slot: 18
	public override bool get_UseDefaultCredentials() { }

	// RVA: 0x1A1D214 Offset: 0x1A1D214 VA: 0x1A1D214 Slot: 19
	public override void set_UseDefaultCredentials(bool value) { }

	// RVA: 0x1A1D278 Offset: 0x1A1D278 VA: 0x1A1D278 Slot: 23
	public override int get_Timeout() { }

	// RVA: 0x1A1D280 Offset: 0x1A1D280 VA: 0x1A1D280
	private string get_DataType() { }

	// RVA: 0x1A1D2E0 Offset: 0x1A1D2E0 VA: 0x1A1D2E0
	private FtpWebRequest.RequestState get_State() { }

	// RVA: 0x1A1D36C Offset: 0x1A1D36C VA: 0x1A1D36C
	private void set_State(FtpWebRequest.RequestState value) { }

	// RVA: 0x1A1D494 Offset: 0x1A1D494 VA: 0x1A1D494 Slot: 31
	public override void Abort() { }

	// RVA: 0x1A1D988 Offset: 0x1A1D988 VA: 0x1A1D988 Slot: 25
	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	// RVA: 0x1A1DB90 Offset: 0x1A1DB90 VA: 0x1A1DB90 Slot: 26
	public override WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	// RVA: 0x1A1DD04 Offset: 0x1A1DD04 VA: 0x1A1DD04 Slot: 24
	public override WebResponse GetResponse() { }

	// RVA: 0x1A1DD4C Offset: 0x1A1DD4C VA: 0x1A1DD4C Slot: 27
	public override IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	// RVA: 0x1A1DF88 Offset: 0x1A1DF88 VA: 0x1A1DF88 Slot: 28
	public override Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	// RVA: 0x1A1D124 Offset: 0x1A1D124 VA: 0x1A1D124
	private ServicePoint GetServicePoint() { }

	// RVA: 0x1A1E180 Offset: 0x1A1E180 VA: 0x1A1E180
	private void ResolveHost() { }

	// RVA: 0x1A1E2B8 Offset: 0x1A1E2B8 VA: 0x1A1E2B8
	private void ProcessRequest() { }

	// RVA: 0x1A1ECDC Offset: 0x1A1ECDC VA: 0x1A1ECDC
	private void SetType() { }

	// RVA: 0x1A1EF04 Offset: 0x1A1EF04 VA: 0x1A1EF04
	private string GetRemoteFolderPath(Uri uri) { }

	// RVA: 0x1A1F0D8 Offset: 0x1A1F0D8 VA: 0x1A1F0D8
	private void CWDAndSetFileName(Uri uri) { }

	// RVA: 0x1A1E564 Offset: 0x1A1E564 VA: 0x1A1E564
	private void ProcessMethod() { }

	// RVA: 0x1A1FDAC Offset: 0x1A1FDAC VA: 0x1A1FDAC
	private void CloseControlConnection() { }

	// RVA: 0x1A1B348 Offset: 0x1A1B348 VA: 0x1A1B348
	internal void CloseDataConnection() { }

	// RVA: 0x1A1FEC0 Offset: 0x1A1FEC0 VA: 0x1A1FEC0
	private void CloseConnection() { }

	// RVA: 0x1A1F840 Offset: 0x1A1F840 VA: 0x1A1F840
	private void ProcessSimpleMethod() { }

	// RVA: 0x1A1F79C Offset: 0x1A1F79C VA: 0x1A1F79C
	private void UploadData() { }

	// RVA: 0x1A1F6FC Offset: 0x1A1F6FC VA: 0x1A1F6FC
	private void DownloadData() { }

	// RVA: 0x1A1CE68 Offset: 0x1A1CE68 VA: 0x1A1CE68
	private void CheckRequestStarted() { }

	// RVA: 0x1A1F258 Offset: 0x1A1F258 VA: 0x1A1F258
	private void OpenControlConnection() { }

	// RVA: 0x1A20704 Offset: 0x1A20704 VA: 0x1A20704
	private static string GetInitialPath(FtpStatus status) { }

	// RVA: 0x1A2088C Offset: 0x1A2088C VA: 0x1A2088C
	private Socket SetupPassiveConnection(string statusDescription, bool ipv6) { }

	// RVA: 0x1A20A5C Offset: 0x1A20A5C VA: 0x1A20A5C
	private int GetPortV4(string responseString) { }

	// RVA: 0x1A20C98 Offset: 0x1A20C98 VA: 0x1A20C98
	private int GetPortV6(string responseString) { }

	// RVA: 0x1A20E68 Offset: 0x1A20E68 VA: 0x1A20E68
	private string FormatAddress(IPAddress address, int Port) { }

	// RVA: 0x1A20FAC Offset: 0x1A20FAC VA: 0x1A20FAC
	private string FormatAddressV6(IPAddress address, int port) { }

	// RVA: 0x1A1EE28 Offset: 0x1A1EE28 VA: 0x1A1EE28
	private Exception CreateExceptionFromResponse(FtpStatus status) { }

	// RVA: 0x1A1B380 Offset: 0x1A1B380 VA: 0x1A1B380
	internal void SetTransferCompleted() { }

	// RVA: 0x1A210D8 Offset: 0x1A210D8 VA: 0x1A210D8
	internal void OperationCompleted() { }

	// RVA: 0x1A1E9F4 Offset: 0x1A1E9F4 VA: 0x1A1E9F4
	private void SetCompleteWithError(Exception exc) { }

	// RVA: 0x1A210E8 Offset: 0x1A210E8 VA: 0x1A210E8
	private Socket InitDataConnection() { }

	// RVA: 0x1A1FEFC Offset: 0x1A1FEFC VA: 0x1A1FEFC
	private void OpenDataConnection() { }

	// RVA: 0x1A20314 Offset: 0x1A20314 VA: 0x1A20314
	private void Authenticate() { }

	// RVA: 0x1A1EE18 Offset: 0x1A1EE18 VA: 0x1A1EE18
	private FtpStatus SendCommand(string command, string[] parameters) { }

	// RVA: 0x1A1D668 Offset: 0x1A1D668 VA: 0x1A1D668
	private FtpStatus SendCommand(bool waitResponse, string command, string[] parameters) { }

	// RVA: 0x1A217DC Offset: 0x1A217DC VA: 0x1A217DC
	internal static FtpStatus ServiceNotAvailable() { }

	// RVA: 0x1A1EA4C Offset: 0x1A1EA4C VA: 0x1A1EA4C
	internal FtpStatus GetResponseStatus() { }

	// RVA: 0x1A216DC Offset: 0x1A216DC VA: 0x1A216DC
	private void InitiateSecureConnection(ref Stream stream) { }

	// RVA: 0x1A214FC Offset: 0x1A214FC VA: 0x1A214FC
	internal bool ChangeToSSLSocket(ref Stream stream) { }

	// RVA: 0x1A1D848 Offset: 0x1A1D848 VA: 0x1A1D848
	private bool InFinalState() { }

	// RVA: 0x1A1EA10 Offset: 0x1A1EA10 VA: 0x1A1EA10
	private bool InProgress() { }

	// RVA: 0x1A1B2B8 Offset: 0x1A1B2B8 VA: 0x1A1B2B8
	internal void CheckIfAborted() { }

	// RVA: 0x1A1D40C Offset: 0x1A1D40C VA: 0x1A1D40C
	private void CheckFinalState() { }

	// RVA: 0x1A21860 Offset: 0x1A21860 VA: 0x1A21860
	private static void .cctor() { }
}

// Namespace: 
