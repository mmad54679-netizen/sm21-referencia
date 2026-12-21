// namespace: System.Threading
// kind: class
// source: dump.cs lines 76608-76672

public static class Monitor // TypeDefIndex: 804
{
	// Methods

	// RVA: 0x213F600 Offset: 0x213F600 VA: 0x213F600
	public static void Enter(object obj) { }

	// RVA: 0x213F5D4 Offset: 0x213F5D4 VA: 0x213F5D4
	public static void Enter(object obj, ref bool lockTaken) { }

	// RVA: 0x2140A90 Offset: 0x2140A90 VA: 0x2140A90
	private static void ThrowLockTakenException() { }

	[ReliabilityContractAttribute] // RVA: 0xD9A0A4 Offset: 0xD9A0A4 VA: 0xD9A0A4
	// RVA: 0x213F5F4 Offset: 0x213F5F4 VA: 0x213F5F4
	public static void Exit(object obj) { }

	// RVA: 0x2140B28 Offset: 0x2140B28 VA: 0x2140B28
	public static void TryEnter(object obj, ref bool lockTaken) { }

	// RVA: 0x2140C18 Offset: 0x2140C18 VA: 0x2140C18
	public static bool Wait(object obj, int millisecondsTimeout, bool exitContext) { }

	// RVA: 0x213F5F8 Offset: 0x213F5F8 VA: 0x213F5F8
	public static bool Wait(object obj, int millisecondsTimeout) { }

	// RVA: 0x213F700 Offset: 0x213F700 VA: 0x213F700
	public static void Pulse(object obj) { }

	// RVA: 0x2140298 Offset: 0x2140298 VA: 0x2140298
	public static void PulseAll(object obj) { }

	// RVA: 0x2140E98 Offset: 0x2140E98 VA: 0x2140E98
	private static bool Monitor_test_synchronised(object obj) { }

	// RVA: 0x2140E9C Offset: 0x2140E9C VA: 0x2140E9C
	private static void Monitor_pulse(object obj) { }

	// RVA: 0x2140D80 Offset: 0x2140D80 VA: 0x2140D80
	private static void ObjPulse(object obj) { }

	// RVA: 0x2140EA0 Offset: 0x2140EA0 VA: 0x2140EA0
	private static void Monitor_pulse_all(object obj) { }

	// RVA: 0x2140E0C Offset: 0x2140E0C VA: 0x2140E0C
	private static void ObjPulseAll(object obj) { }

	// RVA: 0x2140EA4 Offset: 0x2140EA4 VA: 0x2140EA4
	private static bool Monitor_wait(object obj, int ms) { }

	// RVA: 0x2140CB0 Offset: 0x2140CB0 VA: 0x2140CB0
	private static bool ObjWait(bool exitContext, int millisecondsTimeout, object obj) { }

	// RVA: 0x2140EA8 Offset: 0x2140EA8 VA: 0x2140EA8
	private static void try_enter_with_atomic_var(object obj, int millisecondsTimeout, ref bool lockTaken) { }

	// RVA: 0x2140B48 Offset: 0x2140B48 VA: 0x2140B48
	private static void ReliableEnterTimeout(object obj, int timeout, ref bool lockTaken) { }

	// RVA: 0x2140B1C Offset: 0x2140B1C VA: 0x2140B1C
	private static void ReliableEnter(object obj, ref bool lockTaken) { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD90680 Offset: 0xD90680 VA: 0xD90680
