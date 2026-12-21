// namespace: System.Net
// kind: class
// source: dump.cs lines 220738-220828

public class WebProxy : IWebProxy, ISerializable // TypeDefIndex: 2885
{
	// Fields
	private bool _UseRegistry; // 0x10
	private bool _BypassOnLocal; // 0x11
	private bool m_EnableAutoproxy; // 0x12
	private Uri _ProxyAddress; // 0x18
	private ArrayList _BypassList; // 0x20
	private ICredentials _Credentials; // 0x28
	private Regex[] _RegExBypassList; // 0x30
	private Hashtable _ProxyHostAddresses; // 0x38
	private AutoWebProxyScriptEngine m_ScriptEngine; // 0x40

	// Properties
	public ICredentials Credentials { get; }
	public bool UseDefaultCredentials { get; set; }
	internal AutoWebProxyScriptEngine ScriptEngine { get; }

	// Methods

	// RVA: 0x1A9E3D0 Offset: 0x1A9E3D0 VA: 0x1A9E3D0
	public void .ctor() { }

	// RVA: 0x1A9E3E4 Offset: 0x1A9E3E4 VA: 0x1A9E3E4
	public void .ctor(Uri Address, bool BypassOnLocal, string[] BypassList, ICredentials Credentials) { }

	// RVA: 0x1A9E6D4 Offset: 0x1A9E6D4 VA: 0x1A9E6D4 Slot: 6
	public ICredentials get_Credentials() { }

	// RVA: 0x1A9E6DC Offset: 0x1A9E6DC VA: 0x1A9E6DC
	public bool get_UseDefaultCredentials() { }

	// RVA: 0x1A9E760 Offset: 0x1A9E760 VA: 0x1A9E760
	public void set_UseDefaultCredentials(bool value) { }

	// RVA: 0x1A9E7E8 Offset: 0x1A9E7E8 VA: 0x1A9E7E8 Slot: 4
	public Uri GetProxy(Uri destination) { }

	// RVA: 0x1A9E49C Offset: 0x1A9E49C VA: 0x1A9E49C
	private void UpdateRegExList(bool canThrow) { }

	// RVA: 0x1A9EC08 Offset: 0x1A9EC08 VA: 0x1A9EC08
	private bool IsMatchInBypassList(Uri input) { }

	// RVA: 0x1A9EDA0 Offset: 0x1A9EDA0 VA: 0x1A9EDA0
	private bool IsLocal(Uri host) { }

	// RVA: 0x1A9EF10 Offset: 0x1A9EF10 VA: 0x1A9EF10
	private bool IsLocalInProxyHash(Uri host) { }

	// RVA: 0x1A9F018 Offset: 0x1A9F018 VA: 0x1A9F018 Slot: 5
	public bool IsBypassed(Uri host) { }

	// RVA: 0x1A9EB24 Offset: 0x1A9EB24 VA: 0x1A9EB24
	private bool IsBypassedManual(Uri host) { }

	// RVA: 0x1A9F22C Offset: 0x1A9F22C VA: 0x1A9F22C
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9F4F0 Offset: 0x1A9F4F0 VA: 0x1A9F4F0 Slot: 7
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9F4FC Offset: 0x1A9F4FC VA: 0x1A9F4FC Slot: 8
	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9F5F8 Offset: 0x1A9F5F8 VA: 0x1A9F5F8
	internal AutoWebProxyScriptEngine get_ScriptEngine() { }

	// RVA: 0x1A9F600 Offset: 0x1A9F600 VA: 0x1A9F600
	public static IWebProxy CreateDefaultProxy() { }

	// RVA: 0x1A9F668 Offset: 0x1A9F668 VA: 0x1A9F668
	internal void .ctor(bool enableAutoproxy) { }

	// RVA: 0x1A9F4E4 Offset: 0x1A9F4E4 VA: 0x1A9F4E4
	internal void UnsafeUpdateFromRegistry() { }

	// RVA: 0x1A9E988 Offset: 0x1A9E988 VA: 0x1A9E988
	private bool GetProxyAuto(Uri destination, out Uri proxyUri) { }

	// RVA: 0x1A9F10C Offset: 0x1A9F10C VA: 0x1A9F10C
	private bool IsBypassedAuto(Uri destination, out bool isBypassed) { }

	// RVA: 0x1A9F6A0 Offset: 0x1A9F6A0 VA: 0x1A9F6A0
	private static bool AreAllBypassed(IEnumerable<string> proxies, bool checkFirstOnly) { }

	// RVA: 0x1A9F90C Offset: 0x1A9F90C VA: 0x1A9F90C
	private static Uri ProxyUri(string proxyName) { }
}

// Namespace: System.Net
