// namespace: System.Net
// kind: class
// source: dump.cs lines 222643-222695

public class ServicePointManager // TypeDefIndex: 2926
{
	// Fields
	private static HybridDictionary servicePoints; // 0x0
	private static ICertificatePolicy policy; // 0x8
	private static int defaultConnectionLimit; // 0x10
	private static int maxServicePointIdleTime; // 0x14
	private static int maxServicePoints; // 0x18
	private static int dnsRefreshTimeout; // 0x1C
	private static bool _checkCRL; // 0x20
	private static SecurityProtocolType _securityProtocol; // 0x24
	private static bool expectContinue; // 0x28
	private static bool useNagle; // 0x29
	private static ServerCertValidationCallback server_cert_cb; // 0x30
	private static bool tcp_keepalive; // 0x38
	private static int tcp_keepalive_time; // 0x3C
	private static int tcp_keepalive_interval; // 0x40

	// Properties
	[MonoTODOAttribute] // RVA: 0xDA4FFC Offset: 0xDA4FFC VA: 0xDA4FFC
	public static bool CheckCertificateRevocationList { get; }
	public static int DnsRefreshTimeout { get; }
	public static SecurityProtocolType SecurityProtocol { get; }
	internal static ServerCertValidationCallback ServerCertValidationCallback { get; }

	// Methods

	// RVA: 0x1DE8F2C Offset: 0x1DE8F2C VA: 0x1DE8F2C
	private static void .cctor() { }

	// RVA: 0x1DE8FF0 Offset: 0x1DE8FF0 VA: 0x1DE8FF0
	internal static ICertificatePolicy GetLegacyCertificatePolicy() { }

	// RVA: 0x1DE9058 Offset: 0x1DE9058 VA: 0x1DE9058
	public static bool get_CheckCertificateRevocationList() { }

	// RVA: 0x1DE90C0 Offset: 0x1DE90C0 VA: 0x1DE90C0
	public static int get_DnsRefreshTimeout() { }

	// RVA: 0x1DE9128 Offset: 0x1DE9128 VA: 0x1DE9128
	public static SecurityProtocolType get_SecurityProtocol() { }

	// RVA: 0x1DE9190 Offset: 0x1DE9190 VA: 0x1DE9190
	internal static ServerCertValidationCallback get_ServerCertValidationCallback() { }

	// RVA: 0x1DE91F8 Offset: 0x1DE91F8 VA: 0x1DE91F8
	public static ServicePoint FindServicePoint(Uri address, IWebProxy proxy) { }

	// RVA: 0x1DE984C Offset: 0x1DE984C VA: 0x1DE984C
	internal static void CloseConnectionGroup(string connectionGroupName) { }
}

// Namespace: 
