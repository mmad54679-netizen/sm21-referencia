// namespace: (global)
// kind: class
// source: dump.cs lines 81195-81212

internal sealed class TaskFactory.CompleteOnInvokePromise : Task<Task>, ITaskCompletionAction // TypeDefIndex: 898
{
	// Fields
	private IList<Task> _tasks; // 0x58
	private int m_firstTaskAlreadyCompleted; // 0x60

	// Methods

	// RVA: 0x19B6110 Offset: 0x19B6110 VA: 0x19B6110
	public void .ctor(IList<Task> tasks) { }

	// RVA: 0x19B61EC Offset: 0x19B61EC VA: 0x19B61EC Slot: 20
	public void Invoke(Task completingTask) { }
}

// Namespace: System.Threading.Tasks
[DebuggerTypeProxyAttribute] // RVA: 0xD90B20 Offset: 0xD90B20 VA: 0xD90B20
[DebuggerDisplayAttribute] // RVA: 0xD90B20 Offset: 0xD90B20 VA: 0xD90B20
