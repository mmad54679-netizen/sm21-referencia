// namespace: System.Runtime.CompilerServices
// kind: struct
// source: dump.cs lines 95525-95555

internal struct AsyncMethodBuilderCore // TypeDefIndex: 1318
{
	// Fields
	internal IAsyncStateMachine m_stateMachine; // 0x0
	internal Action m_defaultContextAction; // 0x8

	// Methods

	// RVA: 0xF3BC30 Offset: 0xF3BC30 VA: 0xF3BC30
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	// RVA: 0xF3BC38 Offset: 0xF3BC38 VA: 0xF3BC38
	internal Action GetCompletionAction(Task taskForTracing, ref AsyncMethodBuilderCore.MoveNextRunner runnerToInitialize) { }

	// RVA: 0xF3BC40 Offset: 0xF3BC40 VA: 0xF3BC40
	private Action OutputAsyncCausalityEvents(Task innerTask, Action continuation) { }

	// RVA: 0xF3BC44 Offset: 0xF3BC44 VA: 0xF3BC44
	internal void PostBoxInitialization(IAsyncStateMachine stateMachine, AsyncMethodBuilderCore.MoveNextRunner runner, Task builtTask) { }

	// RVA: 0x19F2594 Offset: 0x19F2594 VA: 0x19F2594
	internal static void ThrowAsync(Exception exception, SynchronizationContext targetContext) { }

	// RVA: 0x19F2348 Offset: 0x19F2348 VA: 0x19F2348
	internal static Action CreateContinuationWrapper(Action continuation, Action invokeAction, Task innerTask) { }

	// RVA: 0x19F2978 Offset: 0x19F2978 VA: 0x19F2978
	internal static Task TryGetContinuationTask(Action action) { }
}

// Namespace: 
