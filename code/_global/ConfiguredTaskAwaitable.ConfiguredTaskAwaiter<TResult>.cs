// namespace: (global)
// kind: struct
// source: dump.cs lines 96063-96216

public struct ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TResult> : ICriticalNotifyCompletion, INotifyCompletion // TypeDefIndex: 1337
{
	// Fields
	private readonly Task<TResult> m_task; // 0x0
	private readonly bool m_continueOnCapturedContext; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Task<TResult> task, bool continueOnCapturedContext) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5A9F4 Offset: 0xF5A9F4 VA: 0xF5A9F4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>..ctor
	|
	|-RVA: 0xF5AA58 Offset: 0xF5AA58 VA: 0xF5AA58
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>..ctor
	|
	|-RVA: 0xF5AABC Offset: 0xF5AABC VA: 0xF5AABC
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>..ctor
	|
	|-RVA: 0xF5AB20 Offset: 0xF5AB20 VA: 0xF5AB20
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Nullable<int>>..ctor
	|
	|-RVA: 0xF5AB84 Offset: 0xF5AB84 VA: 0xF5AB84
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>..ctor
	|
	|-RVA: 0xF5ABE8 Offset: 0xF5ABE8 VA: 0xF5ABE8
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0xF5AC60 Offset: 0xF5AC60 VA: 0xF5AC60
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool get_IsCompleted() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5AB94 Offset: 0xF5AB94 VA: 0xF5AB94
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<AsyncProtocolResult>.get_IsCompleted
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Stream>.get_IsCompleted
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<HttpResponseMessage>.get_IsCompleted
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<WebResponse>.get_IsCompleted
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>.get_IsCompleted
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Task>.get_IsCompleted
	|
	|-RVA: 0xF5AA04 Offset: 0xF5AA04 VA: 0xF5AA04
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>.get_IsCompleted
	|
	|-RVA: 0xF5AA68 Offset: 0xF5AA68 VA: 0xF5AA68
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>.get_IsCompleted
	|
	|-RVA: 0xF5AACC Offset: 0xF5AACC VA: 0xF5AACC
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>.get_IsCompleted
	|
	|-RVA: 0xF5AB30 Offset: 0xF5AB30 VA: 0xF5AB30
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Nullable<int>>.get_IsCompleted
	|
	|-RVA: 0xF5ABF8 Offset: 0xF5ABF8 VA: 0xF5ABF8
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TaskExtensions.VoidResult>.get_IsCompleted
	|
	|-RVA: 0xF5AC70 Offset: 0xF5AC70 VA: 0xF5AC70
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>.get_IsCompleted
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void OnCompleted(Action continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5AA20 Offset: 0xF5AA20 VA: 0xF5AA20
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>.OnCompleted
	|
	|-RVA: 0xF5AA84 Offset: 0xF5AA84 VA: 0xF5AA84
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>.OnCompleted
	|
	|-RVA: 0xF5AAE8 Offset: 0xF5AAE8 VA: 0xF5AAE8
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>.OnCompleted
	|
	|-RVA: 0xF5AB4C Offset: 0xF5AB4C VA: 0xF5AB4C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Nullable<int>>.OnCompleted
	|
	|-RVA: 0xF5ABB0 Offset: 0xF5ABB0 VA: 0xF5ABB0
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>.OnCompleted
	|
	|-RVA: 0xF5AC14 Offset: 0xF5AC14 VA: 0xF5AC14
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TaskExtensions.VoidResult>.OnCompleted
	|
	|-RVA: 0xF5AC8C Offset: 0xF5AC8C VA: 0xF5AC8C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>.OnCompleted
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5AA38 Offset: 0xF5AA38 VA: 0xF5AA38
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>.UnsafeOnCompleted
	|
	|-RVA: 0xF5AA9C Offset: 0xF5AA9C VA: 0xF5AA9C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>.UnsafeOnCompleted
	|
	|-RVA: 0xF5AB00 Offset: 0xF5AB00 VA: 0xF5AB00
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>.UnsafeOnCompleted
	|
	|-RVA: 0xF5AB64 Offset: 0xF5AB64 VA: 0xF5AB64
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Nullable<int>>.UnsafeOnCompleted
	|
	|-RVA: 0xF5ABC8 Offset: 0xF5ABC8 VA: 0xF5ABC8
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>.UnsafeOnCompleted
	|
	|-RVA: 0xF5AC2C Offset: 0xF5AC2C VA: 0xF5AC2C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TaskExtensions.VoidResult>.UnsafeOnCompleted
	|
	|-RVA: 0xF5ACA4 Offset: 0xF5ACA4 VA: 0xF5ACA4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>.UnsafeOnCompleted
	*/

	// RVA: -1 Offset: -1
	public TResult GetResult() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5ABE0 Offset: 0xF5ABE0 VA: 0xF5ABE0
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<AsyncProtocolResult>.GetResult
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Stream>.GetResult
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<HttpResponseMessage>.GetResult
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<WebResponse>.GetResult
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>.GetResult
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Task>.GetResult
	|
	|-RVA: 0xF5AB7C Offset: 0xF5AB7C VA: 0xF5AB7C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Nullable<int>>.GetResult
	|
	|-RVA: 0xF5AA50 Offset: 0xF5AA50 VA: 0xF5AA50
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>.GetResult
	|
	|-RVA: 0xF5AAB4 Offset: 0xF5AAB4 VA: 0xF5AAB4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>.GetResult
	|
	|-RVA: 0xF5AB18 Offset: 0xF5AB18 VA: 0xF5AB18
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>.GetResult
	|
	|-RVA: 0xF5AC44 Offset: 0xF5AC44 VA: 0xF5AC44
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TaskExtensions.VoidResult>.GetResult
	|
	|-RVA: 0xF5ACBC Offset: 0xF5ACBC VA: 0xF5ACBC
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>.GetResult
	*/
}

// Namespace: System.Runtime.CompilerServices
[AttributeUsageAttribute] // RVA: 0xD925CC Offset: 0xD925CC VA: 0xD925CC
