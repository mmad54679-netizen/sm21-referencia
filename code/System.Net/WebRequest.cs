// namespace: System.Net
// kind: class
// source: dump.cs lines 219233-219400

public abstract class WebRequest : MarshalByRefObject, ISerializable // TypeDefIndex: 2841
{
	// Fields
	private static ArrayList s_PrefixList; // 0x0
	private static object s_InternalSyncObject; // 0x8
	private static TimerThread.Queue s_DefaultTimerQueue; // 0x10
	private AuthenticationLevel m_AuthenticationLevel; // 0x18
	private TokenImpersonationLevel m_ImpersonationLevel; // 0x1C
	private RequestCachePolicy m_CachePolicy; // 0x20
	private RequestCacheProtocol m_CacheProtocol; // 0x28
	private RequestCacheBinding m_CacheBinding; // 0x30
	private static WebRequest.DesignerWebRequestCreate webRequestCreate; // 0x18
	private static IWebProxy s_DefaultWebProxy; // 0x20
	private static bool s_DefaultWebProxyInitialized; // 0x28

	// Properties
	private static object InternalSyncObject { get; }
	internal static ArrayList PrefixList { get; }
	public virtual RequestCachePolicy CachePolicy { set; }
	public virtual string Method { get; set; }
	public virtual Uri RequestUri { get; }
	public virtual string ConnectionGroupName { set; }
	public virtual WebHeaderCollection Headers { get; }
	public virtual long ContentLength { get; set; }
	public virtual ICredentials Credentials { get; set; }
	public virtual bool UseDefaultCredentials { get; set; }
	public virtual IWebProxy Proxy { get; set; }
	public virtual bool PreAuthenticate { set; }
	public virtual int Timeout { get; }
	internal RequestCacheProtocol CacheProtocol { get; set; }
	internal static IWebProxy InternalDefaultWebProxy { get; }
	public static IWebProxy DefaultWebProxy { get; }

	// Methods

	// RVA: 0x1A9F9A4 Offset: 0x1A9F9A4 VA: 0x1A9F9A4
	private static object get_InternalSyncObject() { }

	// RVA: 0x1A9FA84 Offset: 0x1A9FA84 VA: 0x1A9FA84
	private static WebRequest Create(Uri requestUri, bool useUriBase) { }

	// RVA: 0x1A92424 Offset: 0x1A92424 VA: 0x1A92424
	public static WebRequest Create(string requestUriString) { }

	// RVA: 0x1AA000C Offset: 0x1AA000C VA: 0x1AA000C
	public static WebRequest Create(Uri requestUri) { }

	// RVA: 0x1A9FCDC Offset: 0x1A9FCDC VA: 0x1A9FCDC
	internal static ArrayList get_PrefixList() { }

	// RVA: 0x1AA00E4 Offset: 0x1AA00E4 VA: 0x1AA00E4
	private static ArrayList PopulatePrefixList() { }

	// RVA: 0x1AA02DC Offset: 0x1AA02DC VA: 0x1AA02DC
	protected void .ctor() { }

	// RVA: 0x1AA030C Offset: 0x1AA030C VA: 0x1AA030C
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1AA0314 Offset: 0x1AA0314 VA: 0x1AA0314 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1AA0320 Offset: 0x1AA0320 VA: 0x1AA0320 Slot: 7
	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1AA0324 Offset: 0x1AA0324 VA: 0x1AA0324 Slot: 8
	public virtual void set_CachePolicy(RequestCachePolicy value) { }

	// RVA: 0x1AA0328 Offset: 0x1AA0328 VA: 0x1AA0328
	private void InternalSetCachePolicy(RequestCachePolicy policy) { }

	// RVA: 0x1AA03E8 Offset: 0x1AA03E8 VA: 0x1AA03E8 Slot: 9
	public virtual string get_Method() { }

	// RVA: 0x1AA0430 Offset: 0x1AA0430 VA: 0x1AA0430 Slot: 10
	public virtual void set_Method(string value) { }

	// RVA: 0x1AA0478 Offset: 0x1AA0478 VA: 0x1AA0478 Slot: 11
	public virtual Uri get_RequestUri() { }

	// RVA: 0x1AA04C0 Offset: 0x1AA04C0 VA: 0x1AA04C0 Slot: 12
	public virtual void set_ConnectionGroupName(string value) { }

	// RVA: 0x1AA0508 Offset: 0x1AA0508 VA: 0x1AA0508 Slot: 13
	public virtual WebHeaderCollection get_Headers() { }

	// RVA: 0x1AA0550 Offset: 0x1AA0550 VA: 0x1AA0550 Slot: 14
	public virtual long get_ContentLength() { }

	// RVA: 0x1AA0598 Offset: 0x1AA0598 VA: 0x1AA0598 Slot: 15
	public virtual void set_ContentLength(long value) { }

	// RVA: 0x1AA05E0 Offset: 0x1AA05E0 VA: 0x1AA05E0 Slot: 16
	public virtual ICredentials get_Credentials() { }

	// RVA: 0x1AA0628 Offset: 0x1AA0628 VA: 0x1AA0628 Slot: 17
	public virtual void set_Credentials(ICredentials value) { }

	// RVA: 0x1AA0670 Offset: 0x1AA0670 VA: 0x1AA0670 Slot: 18
	public virtual bool get_UseDefaultCredentials() { }

	// RVA: 0x1AA06B8 Offset: 0x1AA06B8 VA: 0x1AA06B8 Slot: 19
	public virtual void set_UseDefaultCredentials(bool value) { }

	// RVA: 0x1AA0700 Offset: 0x1AA0700 VA: 0x1AA0700 Slot: 20
	public virtual IWebProxy get_Proxy() { }

	// RVA: 0x1AA0748 Offset: 0x1AA0748 VA: 0x1AA0748 Slot: 21
	public virtual void set_Proxy(IWebProxy value) { }

	// RVA: 0x1AA0790 Offset: 0x1AA0790 VA: 0x1AA0790 Slot: 22
	public virtual void set_PreAuthenticate(bool value) { }

	// RVA: 0x1AA07D8 Offset: 0x1AA07D8 VA: 0x1AA07D8 Slot: 23
	public virtual int get_Timeout() { }

	// RVA: 0x1AA0820 Offset: 0x1AA0820 VA: 0x1AA0820 Slot: 24
	public virtual WebResponse GetResponse() { }

	// RVA: 0x1AA0868 Offset: 0x1AA0868 VA: 0x1AA0868 Slot: 25
	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	// RVA: 0x1AA08B0 Offset: 0x1AA08B0 VA: 0x1AA08B0 Slot: 26
	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	// RVA: 0x1AA08F8 Offset: 0x1AA08F8 VA: 0x1AA08F8 Slot: 27
	public virtual IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state) { }

	// RVA: 0x1AA0940 Offset: 0x1AA0940 VA: 0x1AA0940 Slot: 28
	public virtual Stream EndGetRequestStream(IAsyncResult asyncResult) { }

	// RVA: 0x1AA0988 Offset: 0x1AA0988 VA: 0x1AA0988 Slot: 29
	public virtual Task<Stream> GetRequestStreamAsync() { }

	// RVA: 0x1AA0C54 Offset: 0x1AA0C54 VA: 0x1AA0C54 Slot: 30
	public virtual Task<WebResponse> GetResponseAsync() { }

	// RVA: 0x1AA0BF4 Offset: 0x1AA0BF4 VA: 0x1AA0BF4
	private WindowsIdentity SafeCaptureIdenity() { }

	// RVA: 0x1AA0EC0 Offset: 0x1AA0EC0 VA: 0x1AA0EC0 Slot: 31
	public virtual void Abort() { }

	// RVA: 0x1AA0F08 Offset: 0x1AA0F08 VA: 0x1AA0F08
	internal RequestCacheProtocol get_CacheProtocol() { }

	// RVA: 0x1AA0F10 Offset: 0x1AA0F10 VA: 0x1AA0F10
	internal void set_CacheProtocol(RequestCacheProtocol value) { }

	// RVA: 0x1AA0F18 Offset: 0x1AA0F18 VA: 0x1AA0F18
	internal static IWebProxy get_InternalDefaultWebProxy() { }

	// RVA: 0x1AA10E4 Offset: 0x1AA10E4 VA: 0x1AA10E4
	public static IWebProxy get_DefaultWebProxy() { }

	// RVA: 0x1AA1140 Offset: 0x1AA1140 VA: 0x1AA1140
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4B7C Offset: 0xDA4B7C VA: 0xDA4B7C
	// RVA: 0x1AA11EC Offset: 0x1AA11EC VA: 0x1AA11EC
	private Task<Stream> <GetRequestStreamAsync>b__78_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4B8C Offset: 0xDA4B8C VA: 0xDA4B8C
	// RVA: 0x1AA12F4 Offset: 0x1AA12F4 VA: 0x1AA12F4
	private Task<WebResponse> <GetResponseAsync>b__79_0() { }
}

// Namespace: 
