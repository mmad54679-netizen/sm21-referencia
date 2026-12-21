// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80888-80902

internal abstract class TaskContinuation // TypeDefIndex: 888
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	internal abstract void Run(Task completedTask, bool bCanInlineContinuationTask);

	// RVA: 0x19AD5FC Offset: 0x19AD5FC VA: 0x19AD5FC
	protected static void InlineIfPossibleOrElseQueue(Task task, bool needsProtection) { }

	// RVA: 0x19ABE68 Offset: 0x19ABE68 VA: 0x19ABE68
	protected void .ctor() { }
}

// Namespace: System.Threading.Tasks
