// namespace: Mono.Net
// kind: class
// source: dump.cs lines 209098-209156

internal static class CFNetwork // TypeDefIndex: 2517
{
	// Fields
	private static object lock_obj; // 0x0
	private static Queue<CFNetwork.GetProxyData> get_proxy_queue; // 0x8
	private static AutoResetEvent proxy_event; // 0x10

	// Methods

	// RVA: 0x1CF1808 Offset: 0x1CF1808 VA: 0x1CF1808
	private static extern IntPtr CFNetworkCopyProxiesForAutoConfigurationScriptSequential(IntPtr proxyAutoConfigurationScript, IntPtr targetURL, out IntPtr error) { }

	// RVA: 0x1CF18A0 Offset: 0x1CF18A0 VA: 0x1CF18A0
	private static extern IntPtr CFNetworkExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, IntPtr targetURL, CFNetwork.CFProxyAutoConfigurationResultCallback cb, ref CFStreamClientContext clientContext) { }

	// RVA: 0x1CF1950 Offset: 0x1CF1950 VA: 0x1CF1950
	private static void CFNetworkCopyProxiesForAutoConfigurationScriptThread() { }

	// RVA: 0x1CF1BEC Offset: 0x1CF1BEC VA: 0x1CF1BEC
	private static IntPtr CFNetworkCopyProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, IntPtr targetURL, out IntPtr error) { }

	// RVA: 0x1CF2004 Offset: 0x1CF2004 VA: 0x1CF2004
	private static CFArray CopyProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, CFUrl targetURL) { }

	// RVA: 0x1CF20CC Offset: 0x1CF20CC VA: 0x1CF20CC
	public static CFProxy[] GetProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, CFUrl targetURL) { }

	// RVA: 0x1CF236C Offset: 0x1CF236C VA: 0x1CF236C
	public static CFProxy[] GetProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, Uri targetUri) { }

	// RVA: 0x1CF2578 Offset: 0x1CF2578 VA: 0x1CF2578
	public static CFProxy[] ExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, Uri targetURL) { }

	// RVA: 0x1CF28B0 Offset: 0x1CF28B0 VA: 0x1CF28B0
	private static extern IntPtr CFNetworkCopyProxiesForURL(IntPtr url, IntPtr proxySettings) { }

	// RVA: 0x1CF2940 Offset: 0x1CF2940 VA: 0x1CF2940
	private static CFArray CopyProxiesForURL(CFUrl url, CFDictionary proxySettings) { }

	// RVA: 0x1CF2A08 Offset: 0x1CF2A08 VA: 0x1CF2A08
	public static CFProxy[] GetProxiesForURL(CFUrl url, CFProxySettings proxySettings) { }

	// RVA: 0x1CF2CDC Offset: 0x1CF2CDC VA: 0x1CF2CDC
	public static CFProxy[] GetProxiesForUri(Uri uri, CFProxySettings proxySettings) { }

	// RVA: 0x1CF2DF4 Offset: 0x1CF2DF4 VA: 0x1CF2DF4
	private static extern IntPtr CFNetworkCopySystemProxySettings() { }

	// RVA: 0x1CF2C18 Offset: 0x1CF2C18 VA: 0x1CF2C18
	public static CFProxySettings GetSystemProxySettings() { }

	// RVA: 0x1CF2E94 Offset: 0x1CF2E94 VA: 0x1CF2E94
	public static IWebProxy GetDefaultProxy() { }

	// RVA: 0x1CF2EF8 Offset: 0x1CF2EF8 VA: 0x1CF2EF8
	private static void .cctor() { }
}

// Namespace: 
