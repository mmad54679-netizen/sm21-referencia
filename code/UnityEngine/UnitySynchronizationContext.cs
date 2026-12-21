// namespace: UnityEngine
// kind: class
// source: dump.cs lines 274039-274089

internal sealed class UnitySynchronizationContext : SynchronizationContext // TypeDefIndex: 4006
{
	// Fields
	private readonly List<UnitySynchronizationContext.WorkRequest> m_AsyncWorkQueue; // 0x18
	private readonly List<UnitySynchronizationContext.WorkRequest> m_CurrentFrameWork; // 0x20
	private readonly int m_MainThreadID; // 0x28
	private int m_TrackedCount; // 0x2C

	// Methods

	// RVA: 0x2AFCA84 Offset: 0x2AFCA84 VA: 0x2AFCA84
	private void .ctor(int mainThreadID) { }

	// RVA: 0x2AFCB34 Offset: 0x2AFCB34 VA: 0x2AFCB34
	private void .ctor(List<UnitySynchronizationContext.WorkRequest> queue, int mainThreadID) { }

	// RVA: 0x2AFCBC8 Offset: 0x2AFCBC8 VA: 0x2AFCBC8 Slot: 4
	public override void Send(SendOrPostCallback callback, object state) { }

	// RVA: 0x2AFCE10 Offset: 0x2AFCE10 VA: 0x2AFCE10 Slot: 6
	public override void OperationStarted() { }

	// RVA: 0x2AFCE1C Offset: 0x2AFCE1C VA: 0x2AFCE1C Slot: 7
	public override void OperationCompleted() { }

	// RVA: 0x2AFCE28 Offset: 0x2AFCE28 VA: 0x2AFCE28 Slot: 5
	public override void Post(SendOrPostCallback callback, object state) { }

	// RVA: 0x2AFCEF8 Offset: 0x2AFCEF8 VA: 0x2AFCEF8 Slot: 8
	public override SynchronizationContext CreateCopy() { }

	// RVA: 0x2AFCF6C Offset: 0x2AFCF6C VA: 0x2AFCF6C
	private void Exec() { }

	// RVA: 0x2AFD1DC Offset: 0x2AFD1DC VA: 0x2AFD1DC
	private bool HasPendingTasks() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB9688 Offset: 0xDB9688 VA: 0xDB9688
	// RVA: 0x2AFD244 Offset: 0x2AFD244 VA: 0x2AFD244
	private static void InitializeSynchronizationContext() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB9698 Offset: 0xDB9698 VA: 0xDB9698
	// RVA: 0x2AFD2C4 Offset: 0x2AFD2C4 VA: 0x2AFD2C4
	private static void ExecuteTasks() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB96A8 Offset: 0xDB96A8 VA: 0xDB96A8
	// RVA: 0x2AFD33C Offset: 0x2AFD33C VA: 0x2AFD33C
	private static bool ExecutePendingTasks(long millisecondsTimeout) { }
}

// Namespace: 
