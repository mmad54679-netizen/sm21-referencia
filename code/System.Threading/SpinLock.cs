// namespace: System.Threading
// kind: struct
// source: dump.cs lines 76055-76104

public struct SpinLock // TypeDefIndex: 784
{
	// Fields
	private int m_owner; // 0x0
	private static int MAXIMUM_WAITERS; // 0x0

	// Properties
	public bool IsHeldByCurrentThread { get; }
	public bool IsThreadOwnerTrackingEnabled { get; }

	// Methods

	// RVA: 0xF39850 Offset: 0xF39850 VA: 0xF39850
	public void .ctor(bool enableThreadOwnerTracking) { }

	// RVA: 0xF3985C Offset: 0xF3985C VA: 0xF3985C
	public void Enter(ref bool lockTaken) { }

	// RVA: 0xF39864 Offset: 0xF39864 VA: 0xF39864
	public void TryEnter(int millisecondsTimeout, ref bool lockTaken) { }

	// RVA: 0xF3986C Offset: 0xF3986C VA: 0xF3986C
	private void ContinueTryEnter(int millisecondsTimeout, ref bool lockTaken) { }

	// RVA: 0xF39874 Offset: 0xF39874 VA: 0xF39874
	private void DecrementWaiters() { }

	// RVA: 0xF3987C Offset: 0xF3987C VA: 0xF3987C
	private void ContinueTryEnterWithThreadTracking(int millisecondsTimeout, uint startTime, ref bool lockTaken) { }

	[ReliabilityContractAttribute] // RVA: 0xD99EE4 Offset: 0xD99EE4 VA: 0xD99EE4
	// RVA: 0xF39884 Offset: 0xF39884 VA: 0xF39884
	public void Exit(bool useMemoryBarrier) { }

	// RVA: 0xF39890 Offset: 0xF39890 VA: 0xF39890
	private void ExitSlowPath(bool useMemoryBarrier) { }

	[ReliabilityContractAttribute] // RVA: 0xD99EFC Offset: 0xD99EFC VA: 0xD99EFC
	// RVA: 0xF3989C Offset: 0xF3989C VA: 0xF3989C
	public bool get_IsHeldByCurrentThread() { }

	[ReliabilityContractAttribute] // RVA: 0xD99F14 Offset: 0xD99F14 VA: 0xD99F14
	// RVA: 0xF398A4 Offset: 0xF398A4 VA: 0xF398A4
	public bool get_IsThreadOwnerTrackingEnabled() { }

	// RVA: 0x19AB9D0 Offset: 0x19AB9D0 VA: 0x19AB9D0
	private static void .cctor() { }
}

// Namespace: 
