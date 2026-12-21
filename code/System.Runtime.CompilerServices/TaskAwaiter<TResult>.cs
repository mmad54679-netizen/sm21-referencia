// namespace: System.Runtime.CompilerServices
// kind: struct
// source: dump.cs lines 95806-95953

public struct TaskAwaiter<TResult> : ICriticalNotifyCompletion, INotifyCompletion // TypeDefIndex: 1333
{
	// Fields
	private readonly Task<TResult> m_task; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Task<TResult> task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5AF24 Offset: 0xF5AF24 VA: 0xF5AF24
	|-TaskAwaiter<bool>..ctor
	|
	|-RVA: 0xF5AF78 Offset: 0xF5AF78 VA: 0xF5AF78
	|-TaskAwaiter<int>..ctor
	|
	|-RVA: 0xF5AFCC Offset: 0xF5AFCC VA: 0xF5AFCC
	|-TaskAwaiter<Int32Enum>..ctor
	|
	|-RVA: 0xF5B020 Offset: 0xF5B020 VA: 0xF5B020
	|-TaskAwaiter<Nullable<int>>..ctor
	|
	|-RVA: 0xF5B074 Offset: 0xF5B074 VA: 0xF5B074
	|-TaskAwaiter<object>..ctor
	|
	|-RVA: 0xF5B0C8 Offset: 0xF5B0C8 VA: 0xF5B0C8
	|-TaskAwaiter<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0xF5B130 Offset: 0xF5B130 VA: 0xF5B130
	|-TaskAwaiter<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool get_IsCompleted() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5AFD4 Offset: 0xF5AFD4 VA: 0xF5AFD4
	|-TaskAwaiter<DependencyStatus>.get_IsCompleted
	|-TaskAwaiter<Int32Enum>.get_IsCompleted
	|
	|-RVA: 0xF5AF2C Offset: 0xF5AF2C VA: 0xF5AF2C
	|-TaskAwaiter<bool>.get_IsCompleted
	|
	|-RVA: 0xF5AF80 Offset: 0xF5AF80 VA: 0xF5AF80
	|-TaskAwaiter<int>.get_IsCompleted
	|
	|-RVA: 0xF5B07C Offset: 0xF5B07C VA: 0xF5B07C
	|-TaskAwaiter<HttpResponseMessage>.get_IsCompleted
	|-TaskAwaiter<object>.get_IsCompleted
	|-TaskAwaiter<string>.get_IsCompleted
	|
	|-RVA: 0xF5B028 Offset: 0xF5B028 VA: 0xF5B028
	|-TaskAwaiter<Nullable<int>>.get_IsCompleted
	|
	|-RVA: 0xF5B0D0 Offset: 0xF5B0D0 VA: 0xF5B0D0
	|-TaskAwaiter<TaskExtensions.VoidResult>.get_IsCompleted
	|
	|-RVA: 0xF5B138 Offset: 0xF5B138 VA: 0xF5B138
	|-TaskAwaiter<VoidTaskResult>.get_IsCompleted
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void OnCompleted(Action continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5AF48 Offset: 0xF5AF48 VA: 0xF5AF48
	|-TaskAwaiter<bool>.OnCompleted
	|
	|-RVA: 0xF5AF9C Offset: 0xF5AF9C VA: 0xF5AF9C
	|-TaskAwaiter<int>.OnCompleted
	|
	|-RVA: 0xF5AFF0 Offset: 0xF5AFF0 VA: 0xF5AFF0
	|-TaskAwaiter<Int32Enum>.OnCompleted
	|
	|-RVA: 0xF5B044 Offset: 0xF5B044 VA: 0xF5B044
	|-TaskAwaiter<Nullable<int>>.OnCompleted
	|
	|-RVA: 0xF5B098 Offset: 0xF5B098 VA: 0xF5B098
	|-TaskAwaiter<object>.OnCompleted
	|
	|-RVA: 0xF5B0EC Offset: 0xF5B0EC VA: 0xF5B0EC
	|-TaskAwaiter<TaskExtensions.VoidResult>.OnCompleted
	|
	|-RVA: 0xF5B154 Offset: 0xF5B154 VA: 0xF5B154
	|-TaskAwaiter<VoidTaskResult>.OnCompleted
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5AF5C Offset: 0xF5AF5C VA: 0xF5AF5C
	|-TaskAwaiter<bool>.UnsafeOnCompleted
	|
	|-RVA: 0xF5AFB0 Offset: 0xF5AFB0 VA: 0xF5AFB0
	|-TaskAwaiter<int>.UnsafeOnCompleted
	|
	|-RVA: 0xF5B004 Offset: 0xF5B004 VA: 0xF5B004
	|-TaskAwaiter<Int32Enum>.UnsafeOnCompleted
	|
	|-RVA: 0xF5B058 Offset: 0xF5B058 VA: 0xF5B058
	|-TaskAwaiter<Nullable<int>>.UnsafeOnCompleted
	|
	|-RVA: 0xF5B0AC Offset: 0xF5B0AC VA: 0xF5B0AC
	|-TaskAwaiter<object>.UnsafeOnCompleted
	|
	|-RVA: 0xF5B100 Offset: 0xF5B100 VA: 0xF5B100
	|-TaskAwaiter<TaskExtensions.VoidResult>.UnsafeOnCompleted
	|
	|-RVA: 0xF5B168 Offset: 0xF5B168 VA: 0xF5B168
	|-TaskAwaiter<VoidTaskResult>.UnsafeOnCompleted
	*/

	// RVA: -1 Offset: -1
	public TResult GetResult() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B018 Offset: 0xF5B018 VA: 0xF5B018
	|-TaskAwaiter<DependencyStatus>.GetResult
	|-TaskAwaiter<Int32Enum>.GetResult
	|
	|-RVA: 0xF5B0C0 Offset: 0xF5B0C0 VA: 0xF5B0C0
	|-TaskAwaiter<HttpResponseMessage>.GetResult
	|-TaskAwaiter<string>.GetResult
	|-TaskAwaiter<object>.GetResult
	|
	|-RVA: 0xF5AF70 Offset: 0xF5AF70 VA: 0xF5AF70
	|-TaskAwaiter<bool>.GetResult
	|
	|-RVA: 0xF5AFC4 Offset: 0xF5AFC4 VA: 0xF5AFC4
	|-TaskAwaiter<int>.GetResult
	|
	|-RVA: 0xF5B06C Offset: 0xF5B06C VA: 0xF5B06C
	|-TaskAwaiter<Nullable<int>>.GetResult
	|
	|-RVA: 0xF5B114 Offset: 0xF5B114 VA: 0xF5B114
	|-TaskAwaiter<TaskExtensions.VoidResult>.GetResult
	|
	|-RVA: 0xF5B17C Offset: 0xF5B17C VA: 0xF5B17C
	|-TaskAwaiter<VoidTaskResult>.GetResult
	*/
}

// Namespace: System.Runtime.CompilerServices
