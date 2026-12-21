// namespace: System.Threading
// kind: class
// source: dump.cs lines 77880-77916

public sealed class ReaderWriterLock : CriticalFinalizerObject // TypeDefIndex: 844
{
	// Fields
	private int seq_num; // 0x10
	private int state; // 0x14
	private int readers; // 0x18
	private int writer_lock_owner; // 0x1C
	private LockQueue writer_queue; // 0x20
	private Hashtable reader_locks; // 0x28

	// Methods

	// RVA: 0x2142230 Offset: 0x2142230 VA: 0x2142230
	public void .ctor() { }

	// RVA: 0x21422F0 Offset: 0x21422F0 VA: 0x21422F0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x21422F8 Offset: 0x21422F8 VA: 0x21422F8
	public void AcquireWriterLock(int millisecondsTimeout) { }

	// RVA: 0x2142300 Offset: 0x2142300 VA: 0x2142300
	private void AcquireWriterLock(int millisecondsTimeout, int initialLockCount) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A454 Offset: 0xD9A454 VA: 0xD9A454
	// RVA: 0x21424C8 Offset: 0x21424C8 VA: 0x21424C8
	public void ReleaseWriterLock() { }

	// RVA: 0x21425D0 Offset: 0x21425D0 VA: 0x21425D0
	private void ReleaseWriterLock(int releaseCount) { }

	// RVA: 0x2142488 Offset: 0x2142488 VA: 0x2142488
	private bool HasWriterLock() { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD908E4 Offset: 0xD908E4 VA: 0xD908E4
