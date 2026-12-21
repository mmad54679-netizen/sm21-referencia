// namespace: System.Net
// kind: class
// source: dump.cs lines 222514-222642

public class ServicePoint // TypeDefIndex: 2925
{
	// Fields
	private readonly Uri uri; // 0x10
	private int connectionLimit; // 0x18
	private int maxIdleTime; // 0x1C
	private int currentConnections; // 0x20
	private DateTime idleSince; // 0x28
	private DateTime lastDnsResolve; // 0x30
	private Version protocolVersion; // 0x38
	private IPHostEntry host; // 0x40
	private bool usesProxy; // 0x48
	private Dictionary<string, WebConnectionGroup> groups; // 0x50
	private bool sendContinue; // 0x58
	private bool useConnect; // 0x59
	private object hostE; // 0x60
	private bool useNagle; // 0x68
	private BindIPEndPoint endPointCallback; // 0x70
	private bool tcp_keepalive; // 0x78
	private int tcp_keepalive_time; // 0x7C
	private int tcp_keepalive_interval; // 0x80
	private Timer idleTimer; // 0x88
	private object m_ServerCertificateOrBytes; // 0x90
	private object m_ClientCertificateOrBytes; // 0x98

	// Properties
	public Uri Address { get; }
	public int ConnectionLimit { get; }
	public virtual Version ProtocolVersion { get; }
	public bool Expect100Continue { set; }
	public bool UseNagleAlgorithm { get; set; }
	internal bool SendContinue { get; set; }
	internal bool UsesProxy { get; set; }
	internal bool UseConnect { get; set; }
	private bool HasTimedOut { get; }
	internal IPHostEntry HostEntry { get; }

	// Methods

	// RVA: 0x1DE78EC Offset: 0x1DE78EC VA: 0x1DE78EC
	internal void .ctor(Uri uri, int connectionLimit, int maxIdleTime) { }

	// RVA: 0x1DE79B4 Offset: 0x1DE79B4 VA: 0x1DE79B4
	public Uri get_Address() { }

	// RVA: 0x1DE79BC Offset: 0x1DE79BC VA: 0x1DE79BC
	public int get_ConnectionLimit() { }

	// RVA: 0x1DE79C4 Offset: 0x1DE79C4 VA: 0x1DE79C4 Slot: 4
	public virtual Version get_ProtocolVersion() { }

	// RVA: 0x1DE79CC Offset: 0x1DE79CC VA: 0x1DE79CC
	public void set_Expect100Continue(bool value) { }

	// RVA: 0x1DE79D8 Offset: 0x1DE79D8 VA: 0x1DE79D8
	public bool get_UseNagleAlgorithm() { }

	// RVA: 0x1DE79E0 Offset: 0x1DE79E0 VA: 0x1DE79E0
	public void set_UseNagleAlgorithm(bool value) { }

	// RVA: 0x1DE79EC Offset: 0x1DE79EC VA: 0x1DE79EC
	internal bool get_SendContinue() { }

	// RVA: 0x1DE7AE8 Offset: 0x1DE7AE8 VA: 0x1DE7AE8
	internal void set_SendContinue(bool value) { }

	// RVA: 0x1DE7AF4 Offset: 0x1DE7AF4 VA: 0x1DE7AF4
	public void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval) { }

	// RVA: 0x1DE7BD4 Offset: 0x1DE7BD4 VA: 0x1DE7BD4
	internal void KeepAliveSetup(Socket socket) { }

	// RVA: 0x1DE7C98 Offset: 0x1DE7C98 VA: 0x1DE7C98
	private static void PutBytes(byte[] bytes, uint v, int offset) { }

	// RVA: 0x1DE7DF8 Offset: 0x1DE7DF8 VA: 0x1DE7DF8
	internal bool get_UsesProxy() { }

	// RVA: 0x1DE7E00 Offset: 0x1DE7E00 VA: 0x1DE7E00
	internal void set_UsesProxy(bool value) { }

	// RVA: 0x1DE7E0C Offset: 0x1DE7E0C VA: 0x1DE7E0C
	internal bool get_UseConnect() { }

	// RVA: 0x1DE7E14 Offset: 0x1DE7E14 VA: 0x1DE7E14
	internal void set_UseConnect(bool value) { }

	// RVA: 0x1DE7E20 Offset: 0x1DE7E20 VA: 0x1DE7E20
	private WebConnectionGroup GetConnectionGroup(string name) { }

	// RVA: 0x1DE7F70 Offset: 0x1DE7F70 VA: 0x1DE7F70
	private void RemoveConnectionGroup(WebConnectionGroup group) { }

	// RVA: 0x1DE8028 Offset: 0x1DE8028 VA: 0x1DE8028
	private bool CheckAvailableForRecycling(out DateTime outIdleSince) { }

	// RVA: 0x1DE85C0 Offset: 0x1DE85C0 VA: 0x1DE85C0
	private void IdleTimerCallback(object obj) { }

	// RVA: 0x1DE85E4 Offset: 0x1DE85E4 VA: 0x1DE85E4
	private bool get_HasTimedOut() { }

	// RVA: 0x1DE8730 Offset: 0x1DE8730 VA: 0x1DE8730
	internal IPHostEntry get_HostEntry() { }

	// RVA: 0x1DE8AB0 Offset: 0x1DE8AB0 VA: 0x1DE8AB0
	internal void SetVersion(Version version) { }

	// RVA: 0x1DDEADC Offset: 0x1DDEADC VA: 0x1DDEADC
	internal EventHandler SendRequest(HttpWebRequest request, string groupName) { }

	// RVA: 0x1DE8AB8 Offset: 0x1DE8AB8 VA: 0x1DE8AB8
	public bool CloseConnectionGroup(string connectionGroupName) { }

	// RVA: 0x1DE8B7C Offset: 0x1DE8B7C VA: 0x1DE8B7C
	internal void UpdateServerCertificate(X509Certificate certificate) { }

	// RVA: 0x1DE8BBC Offset: 0x1DE8BBC VA: 0x1DE8BBC
	internal void UpdateClientCertificate(X509Certificate certificate) { }

	// RVA: 0x1DE8BFC Offset: 0x1DE8BFC VA: 0x1DE8BFC
	internal bool CallEndPointDelegate(Socket sock, IPEndPoint remote) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4DD4 Offset: 0xDA4DD4 VA: 0xDA4DD4
	// RVA: 0x1DE8F1C Offset: 0x1DE8F1C VA: 0x1DE8F1C
	private void <GetConnectionGroup>b__66_0(object s, EventArgs e) { }
}

// Namespace: System.Net
