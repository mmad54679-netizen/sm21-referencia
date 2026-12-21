// namespace: System.Net
// kind: class
// source: dump.cs lines 218669-218695

internal static class NclUtilities // TypeDefIndex: 2823
{
	// Fields
	private static IPAddress[] _LocalAddresses; // 0x0
	private static object _LocalAddressesLock; // 0x8
	internal static string _LocalDomainName; // 0x10

	// Properties
	internal static IPAddress[] LocalAddresses { get; }
	private static object LocalAddressesLock { get; }

	// Methods

	// RVA: 0x1DE3FD4 Offset: 0x1DE3FD4 VA: 0x1DE3FD4
	internal static bool IsAddressLocal(IPAddress ipAddress) { }

	// RVA: 0x1DE44AC Offset: 0x1DE44AC VA: 0x1DE44AC
	private static IPHostEntry GetLocalHost() { }

	// RVA: 0x1DE4068 Offset: 0x1DE4068 VA: 0x1DE4068
	internal static IPAddress[] get_LocalAddresses() { }

	// RVA: 0x1DE44C8 Offset: 0x1DE44C8 VA: 0x1DE44C8
	private static object get_LocalAddressesLock() { }
}

// Namespace: System.Net
