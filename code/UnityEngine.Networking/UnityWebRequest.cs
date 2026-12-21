// namespace: UnityEngine.Networking
// kind: class
// source: dump.cs lines 291708-291972

public class UnityWebRequest : IDisposable // TypeDefIndex: 4581
{
	// Fields
	internal IntPtr m_Ptr; // 0x10
	internal DownloadHandler m_DownloadHandler; // 0x18
	internal UploadHandler m_UploadHandler; // 0x20
	internal CertificateHandler m_CertificateHandler; // 0x28
	internal Uri m_Uri; // 0x30
	[DebuggerBrowsableAttribute] // RVA: 0xDD6188 Offset: 0xDD6188 VA: 0xDD6188
	[CompilerGeneratedAttribute] // RVA: 0xDD6188 Offset: 0xDD6188 VA: 0xDD6188
	private bool <disposeCertificateHandlerOnDispose>k__BackingField; // 0x38
	[DebuggerBrowsableAttribute] // RVA: 0xDD61C4 Offset: 0xDD61C4 VA: 0xDD61C4
	[CompilerGeneratedAttribute] // RVA: 0xDD61C4 Offset: 0xDD61C4 VA: 0xDD61C4
	private bool <disposeDownloadHandlerOnDispose>k__BackingField; // 0x39
	[DebuggerBrowsableAttribute] // RVA: 0xDD6200 Offset: 0xDD6200 VA: 0xDD6200
	[CompilerGeneratedAttribute] // RVA: 0xDD6200 Offset: 0xDD6200 VA: 0xDD6200
	private bool <disposeUploadHandlerOnDispose>k__BackingField; // 0x3A

	// Properties
	public bool disposeCertificateHandlerOnDispose { get; set; }
	public bool disposeDownloadHandlerOnDispose { get; set; }
	public bool disposeUploadHandlerOnDispose { get; set; }
	public string method { set; }
	public string error { get; }
	public string url { get; set; }
	public long responseCode { get; }
	public float uploadProgress { get; }
	public bool isModifiable { get; }
	public bool isDone { get; }
	public bool isNetworkError { get; }
	public bool isHttpError { get; }
	public float downloadProgress { get; }
	[ObsoleteAttribute] // RVA: 0xDD66B0 Offset: 0xDD66B0 VA: 0xDD66B0
	public bool chunkedTransfer { set; }
	public UploadHandler uploadHandler { get; set; }
	public DownloadHandler downloadHandler { get; set; }
	public CertificateHandler certificateHandler { get; }
	public int timeout { set; }

	// Methods

	[NativeConditionalAttribute] // RVA: 0xDD627C Offset: 0xDD627C VA: 0xDD627C
	[NativeMethodAttribute] // RVA: 0xDD627C Offset: 0xDD627C VA: 0xDD627C
	// RVA: 0x2B6F84C Offset: 0x2B6F84C VA: 0x2B6F84C
	private static string GetWebErrorString(UnityWebRequest.UnityWebRequestError err) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDD62D8 Offset: 0xDD62D8 VA: 0xDD62D8
	// RVA: 0x2B6F88C Offset: 0x2B6F88C VA: 0x2B6F88C
	internal static string GetHTTPStatusString(long responseCode) { }

	[CompilerGeneratedAttribute] // RVA: 0xDD62E8 Offset: 0xDD62E8 VA: 0xDD62E8
	// RVA: 0x2B6F8CC Offset: 0x2B6F8CC VA: 0x2B6F8CC
	public bool get_disposeCertificateHandlerOnDispose() { }

	[CompilerGeneratedAttribute] // RVA: 0xDD62F8 Offset: 0xDD62F8 VA: 0xDD62F8
	// RVA: 0x2B6F8D4 Offset: 0x2B6F8D4 VA: 0x2B6F8D4
	public void set_disposeCertificateHandlerOnDispose(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDD6308 Offset: 0xDD6308 VA: 0xDD6308
	// RVA: 0x2B6F8E0 Offset: 0x2B6F8E0 VA: 0x2B6F8E0
	public bool get_disposeDownloadHandlerOnDispose() { }

	[CompilerGeneratedAttribute] // RVA: 0xDD6318 Offset: 0xDD6318 VA: 0xDD6318
	// RVA: 0x2B6F8E8 Offset: 0x2B6F8E8 VA: 0x2B6F8E8
	public void set_disposeDownloadHandlerOnDispose(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDD6328 Offset: 0xDD6328 VA: 0xDD6328
	// RVA: 0x2B6F8F4 Offset: 0x2B6F8F4 VA: 0x2B6F8F4
	public bool get_disposeUploadHandlerOnDispose() { }

	[CompilerGeneratedAttribute] // RVA: 0xDD6338 Offset: 0xDD6338 VA: 0xDD6338
	// RVA: 0x2B6F8FC Offset: 0x2B6F8FC VA: 0x2B6F8FC
	public void set_disposeUploadHandlerOnDispose(bool value) { }

	// RVA: 0x2B6F908 Offset: 0x2B6F908 VA: 0x2B6F908
	internal static IntPtr Create() { }

	[NativeMethodAttribute] // RVA: 0xDD6348 Offset: 0xDD6348 VA: 0xDD6348
	// RVA: 0x2B6F93C Offset: 0x2B6F93C VA: 0x2B6F93C
	private void Release() { }

	// RVA: 0x2B6F97C Offset: 0x2B6F97C VA: 0x2B6F97C
	internal void InternalDestroy() { }

	// RVA: 0x2B6FA64 Offset: 0x2B6FA64 VA: 0x2B6FA64
	private void InternalSetDefaults() { }

	// RVA: 0x2B6FA78 Offset: 0x2B6FA78 VA: 0x2B6FA78
	public void .ctor(string url) { }

	// RVA: 0x2B6FB74 Offset: 0x2B6FB74 VA: 0x2B6FB74
	public void .ctor(string url, string method) { }

	// RVA: 0x2B6FD58 Offset: 0x2B6FD58 VA: 0x2B6FD58
	public void .ctor(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler) { }

	// RVA: 0x2B70050 Offset: 0x2B70050 VA: 0x2B70050 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2B70120 Offset: 0x2B70120 VA: 0x2B70120 Slot: 4
	public void Dispose() { }

	// RVA: 0x2B700C0 Offset: 0x2B700C0 VA: 0x2B700C0
	private void DisposeHandlers() { }

	[NativeThrowsAttribute] // RVA: 0xDD637C Offset: 0xDD637C VA: 0xDD637C
	// RVA: 0x2B70230 Offset: 0x2B70230 VA: 0x2B70230
	internal UnityWebRequestAsyncOperation BeginWebRequest() { }

	[ObsoleteAttribute] // RVA: 0xDD638C Offset: 0xDD638C VA: 0xDD638C
	// RVA: 0x2B70270 Offset: 0x2B70270 VA: 0x2B70270
	public AsyncOperation Send() { }

	// RVA: 0x2B702BC Offset: 0x2B702BC VA: 0x2B702BC
	public UnityWebRequestAsyncOperation SendWebRequest() { }

	[NativeMethodAttribute] // RVA: 0xDD63C8 Offset: 0xDD63C8 VA: 0xDD63C8
	// RVA: 0x2B6FA24 Offset: 0x2B6FA24 VA: 0x2B6FA24
	public void Abort() { }

	// RVA: 0x2B70308 Offset: 0x2B70308 VA: 0x2B70308
	private UnityWebRequest.UnityWebRequestError SetMethod(UnityWebRequest.UnityWebRequestMethod methodType) { }

	// RVA: 0x2B70358 Offset: 0x2B70358 VA: 0x2B70358
	internal void InternalSetMethod(UnityWebRequest.UnityWebRequestMethod methodType) { }

	// RVA: 0x2B704BC Offset: 0x2B704BC VA: 0x2B704BC
	private UnityWebRequest.UnityWebRequestError SetCustomMethod(string customMethodName) { }

	// RVA: 0x2B7050C Offset: 0x2B7050C VA: 0x2B7050C
	internal void InternalSetCustomMethod(string customMethodName) { }

	// RVA: 0x2B6FBF4 Offset: 0x2B6FBF4 VA: 0x2B6FBF4
	public void set_method(string value) { }

	// RVA: 0x2B70630 Offset: 0x2B70630 VA: 0x2B70630
	private UnityWebRequest.UnityWebRequestError GetError() { }

	// RVA: 0x2B70670 Offset: 0x2B70670 VA: 0x2B70670
	public string get_error() { }

	// RVA: 0x2B70928 Offset: 0x2B70928 VA: 0x2B70928
	public string get_url() { }

	// RVA: 0x2B6FAE8 Offset: 0x2B6FAE8 VA: 0x2B6FAE8
	public void set_url(string value) { }

	// RVA: 0x2B70968 Offset: 0x2B70968 VA: 0x2B70968
	private string GetUrl() { }

	// RVA: 0x2B70E54 Offset: 0x2B70E54 VA: 0x2B70E54
	private UnityWebRequest.UnityWebRequestError SetUrl(string url) { }

	// RVA: 0x2B70D30 Offset: 0x2B70D30 VA: 0x2B70D30
	private void InternalSetUrl(string url) { }

	// RVA: 0x2B708E8 Offset: 0x2B708E8 VA: 0x2B708E8
	public long get_responseCode() { }

	// RVA: 0x2B70EA4 Offset: 0x2B70EA4 VA: 0x2B70EA4
	private float GetUploadProgress() { }

	// RVA: 0x2B70EE4 Offset: 0x2B70EE4 VA: 0x2B70EE4
	private bool IsExecuting() { }

	// RVA: 0x2B70F24 Offset: 0x2B70F24 VA: 0x2B70F24
	public float get_uploadProgress() { }

	[NativeMethodAttribute] // RVA: 0xDD63FC Offset: 0xDD63FC VA: 0xDD63FC
	// RVA: 0x2B7047C Offset: 0x2B7047C VA: 0x2B7047C
	public bool get_isModifiable() { }

	[NativeMethodAttribute] // RVA: 0xDD6434 Offset: 0xDD6434 VA: 0xDD6434
	// RVA: 0x2B70FCC Offset: 0x2B70FCC VA: 0x2B70FCC
	public bool get_isDone() { }

	[NativeMethodAttribute] // RVA: 0xDD646C Offset: 0xDD646C VA: 0xDD646C
	// RVA: 0x2B70868 Offset: 0x2B70868 VA: 0x2B70868
	public bool get_isNetworkError() { }

	[NativeMethodAttribute] // RVA: 0xDD64A4 Offset: 0xDD64A4 VA: 0xDD64A4
	// RVA: 0x2B708A8 Offset: 0x2B708A8 VA: 0x2B708A8
	public bool get_isHttpError() { }

	// RVA: 0x2B7100C Offset: 0x2B7100C VA: 0x2B7100C
	private float GetDownloadProgress() { }

	// RVA: 0x2B7104C Offset: 0x2B7104C VA: 0x2B7104C
	public float get_downloadProgress() { }

	// RVA: 0x2B710F4 Offset: 0x2B710F4 VA: 0x2B710F4
	private UnityWebRequest.UnityWebRequestError SetChunked(bool chunked) { }

	// RVA: 0x2B71144 Offset: 0x2B71144 VA: 0x2B71144
	public void set_chunkedTransfer(bool value) { }

	[NativeMethodAttribute] // RVA: 0xDD64DC Offset: 0xDD64DC VA: 0xDD64DC
	// RVA: 0x2B71268 Offset: 0x2B71268 VA: 0x2B71268
	internal UnityWebRequest.UnityWebRequestError InternalSetRequestHeader(string name, string value) { }

	// RVA: 0x2B712C0 Offset: 0x2B712C0 VA: 0x2B712C0
	public void SetRequestHeader(string name, string value) { }

	// RVA: 0x2B71448 Offset: 0x2B71448 VA: 0x2B71448
	public string GetResponseHeader(string name) { }

	// RVA: 0x2B71498 Offset: 0x2B71498 VA: 0x2B71498
	internal string[] GetResponseHeaderKeys() { }

	// RVA: 0x2B714D8 Offset: 0x2B714D8 VA: 0x2B714D8
	public Dictionary<string, string> GetResponseHeaders() { }

	// RVA: 0x2B716B0 Offset: 0x2B716B0 VA: 0x2B716B0
	private UnityWebRequest.UnityWebRequestError SetUploadHandler(UploadHandler uh) { }

	// RVA: 0x2B701A0 Offset: 0x2B701A0 VA: 0x2B701A0
	public UploadHandler get_uploadHandler() { }

	// RVA: 0x2B6FF28 Offset: 0x2B6FF28 VA: 0x2B6FF28
	public void set_uploadHandler(UploadHandler value) { }

	// RVA: 0x2B71700 Offset: 0x2B71700 VA: 0x2B71700
	private UnityWebRequest.UnityWebRequestError SetDownloadHandler(DownloadHandler dh) { }

	// RVA: 0x2B70198 Offset: 0x2B70198 VA: 0x2B70198
	public DownloadHandler get_downloadHandler() { }

	// RVA: 0x2B6FE00 Offset: 0x2B6FE00 VA: 0x2B6FE00
	public void set_downloadHandler(DownloadHandler value) { }

	// RVA: 0x2B70228 Offset: 0x2B70228 VA: 0x2B70228
	public CertificateHandler get_certificateHandler() { }

	// RVA: 0x2B71750 Offset: 0x2B71750 VA: 0x2B71750
	private UnityWebRequest.UnityWebRequestError SetTimeoutMsec(int timeout) { }

	// RVA: 0x2B717A0 Offset: 0x2B717A0 VA: 0x2B717A0
	public void set_timeout(int value) { }

	// RVA: 0x2B718FC Offset: 0x2B718FC VA: 0x2B718FC
	public static UnityWebRequest Get(string uri) { }

	// RVA: 0x2B71990 Offset: 0x2B71990 VA: 0x2B71990
	public static UnityWebRequest Put(string uri, byte[] bodyData) { }

	// RVA: 0x2B71B14 Offset: 0x2B71B14 VA: 0x2B71B14
	public static UnityWebRequest Post(string uri, string postData) { }

	// RVA: 0x2B71B98 Offset: 0x2B71B98 VA: 0x2B71B98
	private static void SetupPost(UnityWebRequest request, string postData) { }

	// RVA: 0x2B71DB4 Offset: 0x2B71DB4 VA: 0x2B71DB4
	public static UnityWebRequest Post(string uri, WWWForm formData) { }

	// RVA: 0x2B71E38 Offset: 0x2B71E38 VA: 0x2B71E38
	private static void SetupPost(UnityWebRequest request, WWWForm formData) { }

	// RVA: 0x2B7315C Offset: 0x2B7315C VA: 0x2B7315C
	public static string EscapeURL(string s) { }

	// RVA: 0x2B73188 Offset: 0x2B73188 VA: 0x2B73188
	public static string EscapeURL(string s, Encoding e) { }
}

// Namespace: 
