// namespace: System.Runtime.CompilerServices
// kind: struct
// source: dump.cs lines 95767-95805

public struct TaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion // TypeDefIndex: 1332
{
	// Fields
	private readonly Task m_task; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0xF3C010 Offset: 0xF3C010 VA: 0xF3C010
	internal void .ctor(Task task) { }

	// RVA: 0xF3C018 Offset: 0xF3C018 VA: 0xF3C018
	public bool get_IsCompleted() { }

	// RVA: 0xF3C034 Offset: 0xF3C034 VA: 0xF3C034 Slot: 5
	public void OnCompleted(Action continuation) { }

	// RVA: 0xF3C044 Offset: 0xF3C044 VA: 0xF3C044 Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }

	// RVA: 0xF3C054 Offset: 0xF3C054 VA: 0xF3C054
	public void GetResult() { }

	// RVA: 0x19F3790 Offset: 0x19F3790 VA: 0x19F3790
	internal static void ValidateEnd(Task task) { }

	// RVA: 0x19F3E10 Offset: 0x19F3E10 VA: 0x19F3E10
	private static void HandleNonSuccessAndDebuggerNotification(Task task) { }

	// RVA: 0x19F3E80 Offset: 0x19F3E80 VA: 0x19F3E80
	private static void ThrowForNonSuccess(Task task) { }

	// RVA: 0x19F36A8 Offset: 0x19F36A8 VA: 0x19F36A8
	internal static void OnCompletedInternal(Task task, Action continuation, bool continueOnCapturedContext, bool flowExecutionContext) { }
}

// Namespace: System.Runtime.CompilerServices
