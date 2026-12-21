// namespace: System
// kind: class
// source: dump.cs lines 211449-211471

internal class IOSelectorJob : IThreadPoolWorkItem // TypeDefIndex: 2584
{
	// Fields
	private IOOperation operation; // 0x10
	private IOAsyncCallback callback; // 0x18
	private IOAsyncResult state; // 0x20

	// Methods

	// RVA: 0x23A4A14 Offset: 0x23A4A14 VA: 0x23A4A14
	public void .ctor(IOOperation operation, IOAsyncCallback callback, IOAsyncResult state) { }

	// RVA: 0x23A4A54 Offset: 0x23A4A54 VA: 0x23A4A54 Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x23A4A74 Offset: 0x23A4A74 VA: 0x23A4A74 Slot: 5
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	// RVA: 0x23A4A78 Offset: 0x23A4A78 VA: 0x23A4A78
	public void MarkDisposed() { }
}

// Namespace: System
