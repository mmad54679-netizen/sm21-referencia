// namespace: System.Net
// kind: class
// source: dump.cs lines 221167-221203

public static class Dns // TypeDefIndex: 2902
{
	// Methods

	// RVA: 0x1A16B84 Offset: 0x1A16B84 VA: 0x1A16B84
	private static bool GetHostByName_internal(string host, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint) { }

	// RVA: 0x1A16B88 Offset: 0x1A16B88 VA: 0x1A16B88
	private static bool GetHostByAddr_internal(string addr, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint) { }

	// RVA: 0x1A16B8C Offset: 0x1A16B8C VA: 0x1A16B8C
	private static bool GetHostName_internal(out string h_name) { }

	// RVA: 0x1A16B90 Offset: 0x1A16B90 VA: 0x1A16B90
	private static void Error_11001(string hostName) { }

	// RVA: 0x1A16C1C Offset: 0x1A16C1C VA: 0x1A16C1C
	private static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, string[] h_aliases, string[] h_addrlist) { }

	// RVA: 0x1A16F08 Offset: 0x1A16F08 VA: 0x1A16F08
	private static IPHostEntry GetHostByAddressFromString(string address, bool parse) { }

	// RVA: 0x1A17028 Offset: 0x1A17028 VA: 0x1A17028
	public static IPHostEntry GetHostEntry(string hostNameOrAddress) { }

	// RVA: 0x1A17178 Offset: 0x1A17178 VA: 0x1A17178
	public static IPHostEntry GetHostEntry(IPAddress address) { }

	[ObsoleteAttribute] // RVA: 0xDA4C0C Offset: 0xDA4C0C VA: 0xDA4C0C
	// RVA: 0x1A1720C Offset: 0x1A1720C VA: 0x1A1720C
	public static IPHostEntry GetHostByName(string hostName) { }

	// RVA: 0x1A172F8 Offset: 0x1A172F8 VA: 0x1A172F8
	public static string GetHostName() { }
}

// Namespace: System.Net
