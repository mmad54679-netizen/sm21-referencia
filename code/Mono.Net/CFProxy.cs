// namespace: Mono.Net
// kind: class
// source: dump.cs lines 209010-209070

internal class CFProxy // TypeDefIndex: 2515
{
	// Fields
	private static IntPtr kCFProxyAutoConfigurationJavaScriptKey; // 0x0
	private static IntPtr kCFProxyAutoConfigurationURLKey; // 0x8
	private static IntPtr kCFProxyHostNameKey; // 0x10
	private static IntPtr kCFProxyPasswordKey; // 0x18
	private static IntPtr kCFProxyPortNumberKey; // 0x20
	private static IntPtr kCFProxyTypeKey; // 0x28
	private static IntPtr kCFProxyUsernameKey; // 0x30
	private static IntPtr kCFProxyTypeAutoConfigurationURL; // 0x38
	private static IntPtr kCFProxyTypeAutoConfigurationJavaScript; // 0x40
	private static IntPtr kCFProxyTypeFTP; // 0x48
	private static IntPtr kCFProxyTypeHTTP; // 0x50
	private static IntPtr kCFProxyTypeHTTPS; // 0x58
	private static IntPtr kCFProxyTypeSOCKS; // 0x60
	private CFDictionary settings; // 0x10

	// Properties
	public IntPtr AutoConfigurationJavaScript { get; }
	public IntPtr AutoConfigurationUrl { get; }
	public string HostName { get; }
	public string Password { get; }
	public int Port { get; }
	public CFProxyType ProxyType { get; }
	public string Username { get; }

	// Methods

	// RVA: 0x1CF45EC Offset: 0x1CF45EC VA: 0x1CF45EC
	private static void .cctor() { }

	// RVA: 0x1CF22C4 Offset: 0x1CF22C4 VA: 0x1CF22C4
	internal void .ctor(CFDictionary settings) { }

	// RVA: 0x1CF47E8 Offset: 0x1CF47E8 VA: 0x1CF47E8
	private static CFProxyType CFProxyTypeToEnum(IntPtr type) { }

	// RVA: 0x1CF3EEC Offset: 0x1CF3EEC VA: 0x1CF3EEC
	public IntPtr get_AutoConfigurationJavaScript() { }

	// RVA: 0x1CF3FAC Offset: 0x1CF3FAC VA: 0x1CF3FAC
	public IntPtr get_AutoConfigurationUrl() { }

	// RVA: 0x1CF3850 Offset: 0x1CF3850 VA: 0x1CF3850
	public string get_HostName() { }

	// RVA: 0x1CF378C Offset: 0x1CF378C VA: 0x1CF378C
	public string get_Password() { }

	// RVA: 0x1CF3914 Offset: 0x1CF3914 VA: 0x1CF3914
	public int get_Port() { }

	// RVA: 0x1CF3604 Offset: 0x1CF3604 VA: 0x1CF3604
	public CFProxyType get_ProxyType() { }

	// RVA: 0x1CF36C8 Offset: 0x1CF36C8 VA: 0x1CF36C8
	public string get_Username() { }
}

// Namespace: Mono.Net
