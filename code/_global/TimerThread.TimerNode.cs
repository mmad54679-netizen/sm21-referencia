// namespace: (global)
// kind: class
// source: dump.cs lines 219801-219836

private class TimerThread.TimerNode : TimerThread.Timer // TypeDefIndex: 2862
{
	// Fields
	private TimerThread.TimerNode.TimerState m_TimerState; // 0x18
	private TimerThread.Callback m_Callback; // 0x20
	private object m_Context; // 0x28
	private object m_QueueLock; // 0x30
	private TimerThread.TimerNode next; // 0x38
	private TimerThread.TimerNode prev; // 0x40

	// Properties
	internal TimerThread.TimerNode Next { get; set; }
	internal TimerThread.TimerNode Prev { get; set; }

	// Methods

	// RVA: 0x1A8FDC0 Offset: 0x1A8FDC0 VA: 0x1A8FDC0
	internal void .ctor() { }

	// RVA: 0x1A8FDFC Offset: 0x1A8FDFC VA: 0x1A8FDFC
	internal TimerThread.TimerNode get_Next() { }

	// RVA: 0x1A8FE04 Offset: 0x1A8FE04 VA: 0x1A8FE04
	internal void set_Next(TimerThread.TimerNode value) { }

	// RVA: 0x1A8FE0C Offset: 0x1A8FE0C VA: 0x1A8FE0C
	internal TimerThread.TimerNode get_Prev() { }

	// RVA: 0x1A8FE14 Offset: 0x1A8FE14 VA: 0x1A8FE14
	internal void set_Prev(TimerThread.TimerNode value) { }

	// RVA: 0x1A8FE1C Offset: 0x1A8FE1C VA: 0x1A8FE1C Slot: 5
	internal override bool Cancel() { }
}

// Namespace: 
