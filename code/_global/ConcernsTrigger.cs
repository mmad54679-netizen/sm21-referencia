// namespace: (global)
// kind: class
// source: dump.cs lines 487682-487727

public abstract class ConcernsTrigger : IPlayerConcernDebug // TypeDefIndex: 9506
{
	// Fields
	public DateTime dateLastTriggered; // 0x10
	public int queueDailyProcessNum; // 0x18
	public List<short> clubIdQueue; // 0x20
	public List<ConcernsQueueJob> clubIdPriorityQueue; // 0x28

	// Methods

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract bool IsTriggerPoint();

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract void ProcessTriggerPoint();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void RunConcernChecks(short clubID);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract ConcernType GetConcernType();

	// RVA: 0x11F7EAC Offset: 0x11F7EAC VA: 0x11F7EAC
	public void IfTriggerPointThenProcess() { }

	// RVA: 0x11F7F4C Offset: 0x11F7F4C VA: 0x11F7F4C
	public void ForceConcernsCheck() { }

	// RVA: 0x11F81A4 Offset: 0x11F81A4 VA: 0x11F81A4
	public void AddToPriorityQueue(short clubID, DateTime runDate) { }

	// RVA: 0x11F8308 Offset: 0x11F8308 VA: 0x11F8308
	public void ProcessPriorityQueue() { }

	// RVA: 0x11F851C Offset: 0x11F851C VA: 0x11F851C
	protected void AddToQueue(List<short> clubIDs, int daysToProcess, bool shuffle = True) { }

	// RVA: 0x11F7FEC Offset: 0x11F7FEC VA: 0x11F7FEC
	public void ProcessQueue() { }

	// RVA: 0x11F8704 Offset: 0x11F8704 VA: 0x11F8704
	protected void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A008 Offset: 0xE3A008 VA: 0xE3A008
