// namespace: System.Threading
// kind: class
// source: dump.cs lines 77843-77867

internal static class NativeEventCalls // TypeDefIndex: 842
{
	// Methods

	// RVA: 0x213DC30 Offset: 0x213DC30 VA: 0x213DC30
	public static IntPtr CreateEvent_internal(bool manual, bool initial, string name, out int errorCode) { }

	// RVA: 0x213DD68 Offset: 0x213DD68 VA: 0x213DD68
	public static bool SetEvent(SafeWaitHandle handle) { }

	// RVA: 0x2140EAC Offset: 0x2140EAC VA: 0x2140EAC
	private static bool SetEvent_internal(IntPtr handle) { }

	// RVA: 0x213DCC4 Offset: 0x213DCC4 VA: 0x213DCC4
	public static bool ResetEvent(SafeWaitHandle handle) { }

	// RVA: 0x2140EB0 Offset: 0x2140EB0 VA: 0x2140EB0
	private static bool ResetEvent_internal(IntPtr handle) { }

	// RVA: 0x2140EB4 Offset: 0x2140EB4 VA: 0x2140EB4
	public static void CloseEvent_internal(IntPtr handle) { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD908BC Offset: 0xD908BC VA: 0xD908BC
