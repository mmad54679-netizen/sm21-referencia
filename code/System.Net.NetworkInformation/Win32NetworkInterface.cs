// namespace: System.Net.NetworkInformation
// kind: class
// source: dump.cs lines 225061-225079

internal class Win32NetworkInterface // TypeDefIndex: 2985
{
	// Fields
	private static Win32_FIXED_INFO fixedInfo; // 0x0
	private static bool initialized; // 0x58

	// Properties
	public static Win32_FIXED_INFO FixedInfo { get; }

	// Methods

	// RVA: 0x1DE5090 Offset: 0x1DE5090 VA: 0x1DE5090
	private static extern int GetNetworkParams(IntPtr ptr, ref int size) { }

	// RVA: 0x1DE4F8C Offset: 0x1DE4F8C VA: 0x1DE4F8C
	public static Win32_FIXED_INFO get_FixedInfo() { }
}

// Namespace: System.Net.NetworkInformation
