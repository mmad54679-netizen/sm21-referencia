// namespace: System.Threading
// kind: class
// source: dump.cs lines 77420-77441

internal sealed class ThreadPoolWorkQueueThreadLocals // TypeDefIndex: 829
{
	// Fields
	[ThreadStaticAttribute] // RVA: 0xD96CD4 Offset: 0xD96CD4 VA: 0xD96CD4
	public static ThreadPoolWorkQueueThreadLocals threadLocals; // 0x80000000
	public readonly ThreadPoolWorkQueue workQueue; // 0x10
	public readonly ThreadPoolWorkQueue.WorkStealingQueue workStealingQueue; // 0x18
	public readonly Random random; // 0x20

	// Methods

	// RVA: 0x19B9374 Offset: 0x19B9374 VA: 0x19B9374
	public void .ctor(ThreadPoolWorkQueue tpq) { }

	// RVA: 0x19BACA0 Offset: 0x19BACA0 VA: 0x19BACA0
	private void CleanUp() { }

	// RVA: 0x19BAD78 Offset: 0x19BAD78 VA: 0x19BAD78 Slot: 1
	protected override void Finalize() { }
}

// Namespace: System.Threading
