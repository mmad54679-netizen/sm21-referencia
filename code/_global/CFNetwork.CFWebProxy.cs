// namespace: (global)
// kind: class
// source: dump.cs lines 209194-209231

private class CFNetwork.CFWebProxy : IWebProxy // TypeDefIndex: 2520
{
	// Fields
	private ICredentials credentials; // 0x10
	private bool userSpecified; // 0x18

	// Properties
	public ICredentials Credentials { get; }

	// Methods

	// RVA: 0x1CF2EF0 Offset: 0x1CF2EF0 VA: 0x1CF2EF0
	public void .ctor() { }

	// RVA: 0x1CF3464 Offset: 0x1CF3464 VA: 0x1CF3464 Slot: 6
	public ICredentials get_Credentials() { }

	// RVA: 0x1CF346C Offset: 0x1CF346C VA: 0x1CF346C
	private static Uri GetProxyUri(CFProxy proxy, out NetworkCredential credentials) { }

	// RVA: 0x1CF39D8 Offset: 0x1CF39D8 VA: 0x1CF39D8
	private static Uri GetProxyUriFromScript(IntPtr script, Uri targetUri, out NetworkCredential credentials) { }

	// RVA: 0x1CF3B24 Offset: 0x1CF3B24 VA: 0x1CF3B24
	private static Uri ExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, Uri targetUri, out NetworkCredential credentials) { }

	// RVA: 0x1CF3A5C Offset: 0x1CF3A5C VA: 0x1CF3A5C
	private static Uri SelectProxy(CFProxy[] proxies, Uri targetUri, out NetworkCredential credentials) { }

	// RVA: 0x1CF3BA8 Offset: 0x1CF3BA8 VA: 0x1CF3BA8 Slot: 4
	public Uri GetProxy(Uri targetUri) { }

	// RVA: 0x1CF406C Offset: 0x1CF406C VA: 0x1CF406C Slot: 5
	public bool IsBypassed(Uri targetUri) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA2CCC Offset: 0xDA2CCC VA: 0xDA2CCC
