// namespace: System.Threading
// kind: class
// source: dump.cs lines 77813-77838

internal class LockQueue // TypeDefIndex: 840
{
	// Fields
	private ReaderWriterLock rwlock; // 0x10
	private int lockCount; // 0x18

	// Properties
	public bool IsEmpty { get; }

	// Methods

	// RVA: 0x213F470 Offset: 0x213F470 VA: 0x213F470
	public void .ctor(ReaderWriterLock rwlock) { }

	// RVA: 0x213F49C Offset: 0x213F49C VA: 0x213F49C
	public bool Wait(int timeout) { }

	// RVA: 0x213F604 Offset: 0x213F604 VA: 0x213F604
	public bool get_IsEmpty() { }

	// RVA: 0x213F688 Offset: 0x213F688 VA: 0x213F688
	public void Pulse() { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD908A8 Offset: 0xD908A8 VA: 0xD908A8
