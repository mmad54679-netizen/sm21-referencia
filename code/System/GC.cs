// namespace: System
// kind: class
// source: dump.cs lines 48084-48147

public static class GC // TypeDefIndex: 224
{
	// Fields
	internal static readonly object EPHEMERON_TOMBSTONE; // 0x0

	// Properties
	public static int MaxGeneration { get; }

	// Methods

	// RVA: 0x2127C9C Offset: 0x2127C9C VA: 0x2127C9C
	private static int GetCollectionCount(int generation) { }

	// RVA: 0x2127CA0 Offset: 0x2127CA0 VA: 0x2127CA0
	private static int GetMaxGeneration() { }

	// RVA: 0x2127CA4 Offset: 0x2127CA4 VA: 0x2127CA4
	private static void InternalCollect(int generation) { }

	// RVA: 0x2127CA8 Offset: 0x2127CA8 VA: 0x2127CA8
	internal static void register_ephemeron_array(Ephemeron[] array) { }

	// RVA: 0x2127CAC Offset: 0x2127CAC VA: 0x2127CAC
	private static object get_ephemeron_tombstone() { }

	// RVA: 0x2127CB0 Offset: 0x2127CB0 VA: 0x2127CB0
	public static void Collect() { }

	[ReliabilityContractAttribute] // RVA: 0xD97EF8 Offset: 0xD97EF8 VA: 0xD97EF8
	// RVA: 0x2127D6C Offset: 0x2127D6C VA: 0x2127D6C
	public static int CollectionCount(int generation) { }

	[ReliabilityContractAttribute] // RVA: 0xD97F10 Offset: 0xD97F10 VA: 0xD97F10
	// RVA: 0x2127E20 Offset: 0x2127E20 VA: 0x2127E20
	public static void KeepAlive(object obj) { }

	// RVA: 0x2127D10 Offset: 0x2127D10 VA: 0x2127D10
	public static int get_MaxGeneration() { }

	// RVA: 0x2127E24 Offset: 0x2127E24 VA: 0x2127E24
	public static void WaitForPendingFinalizers() { }

	[ReliabilityContractAttribute] // RVA: 0xD97F28 Offset: 0xD97F28 VA: 0xD97F28
	// RVA: 0x2127E28 Offset: 0x2127E28 VA: 0x2127E28
	private static void _SuppressFinalize(object o) { }

	[ReliabilityContractAttribute] // RVA: 0xD97F40 Offset: 0xD97F40 VA: 0xD97F40
	// RVA: 0x2127E2C Offset: 0x2127E2C VA: 0x2127E2C
	public static void SuppressFinalize(object obj) { }

	// RVA: 0x2127ED0 Offset: 0x2127ED0 VA: 0x2127ED0
	private static void _ReRegisterForFinalize(object o) { }

	// RVA: 0x2127ED4 Offset: 0x2127ED4 VA: 0x2127ED4
	public static void ReRegisterForFinalize(object obj) { }

	// RVA: 0x2127F78 Offset: 0x2127F78 VA: 0x2127F78
	public static long GetTotalMemory(bool forceFullCollection) { }

	// RVA: 0x2127F80 Offset: 0x2127F80 VA: 0x2127F80
	private static void .cctor() { }
}

// Namespace: System
