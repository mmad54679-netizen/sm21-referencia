// namespace: System.Threading
// kind: class
// source: dump.cs lines 75625-75647

internal class CancellationCallbackInfo // TypeDefIndex: 774
{
	// Fields
	internal readonly Action<object> Callback; // 0x10
	internal readonly object StateForCallback; // 0x18
	internal readonly SynchronizationContext TargetSyncContext; // 0x20
	internal readonly ExecutionContext TargetExecutionContext; // 0x28
	internal readonly CancellationTokenSource CancellationTokenSource; // 0x30
	private static ContextCallback s_executionContextCallback; // 0x0

	// Methods

	// RVA: 0x213AF3C Offset: 0x213AF3C VA: 0x213AF3C
	internal void .ctor(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource) { }

	// RVA: 0x213AF90 Offset: 0x213AF90 VA: 0x213AF90
	internal void ExecuteCallback() { }

	// RVA: 0x213B174 Offset: 0x213B174 VA: 0x213B174
	private static void ExecutionContextCallback(object obj) { }
}

// Namespace: System.Threading
