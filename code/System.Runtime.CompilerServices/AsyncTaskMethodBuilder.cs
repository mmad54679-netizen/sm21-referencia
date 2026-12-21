// namespace: System.Runtime.CompilerServices
// kind: struct
// source: dump.cs lines 94917-95036

public struct AsyncTaskMethodBuilder // TypeDefIndex: 1315
{
	// Fields
	private static readonly Task<VoidTaskResult> s_cachedCompleted; // 0x0
	private AsyncTaskMethodBuilder<VoidTaskResult> m_builder; // 0x0

	// Properties
	public Task Task { get; }

	// Methods

	// RVA: 0x19F30B0 Offset: 0x19F30B0 VA: 0x19F30B0
	public static AsyncTaskMethodBuilder Create() { }

	[DebuggerStepThroughAttribute] // RVA: 0xD9AB58 Offset: 0xD9AB58 VA: 0xD9AB58
	// RVA: -1 Offset: -1
	public void Start<TStateMachine>(ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4301C Offset: 0xF4301C VA: 0xF4301C
	|-AsyncTaskMethodBuilder.Start<FirebaseController.<ReFetchFireBaseValues>d__56>
	|
	|-RVA: 0xF43020 Offset: 0xF43020 VA: 0xF43020
	|-AsyncTaskMethodBuilder.Start<FirebaseControllerDupe.<ReFetchFireBaseValues>d__54>
	|
	|-RVA: 0xF43024 Offset: 0xF43024 VA: 0xF43024
	|-AsyncTaskMethodBuilder.Start<AsyncProtocolRequest.<ProcessOperation>d__24>
	|
	|-RVA: 0xF43028 Offset: 0xF43028 VA: 0xF43028
	|-AsyncTaskMethodBuilder.Start<MobileAuthenticatedStream.<InnerWrite>d__67>
	|
	|-RVA: 0xF4302C Offset: 0xF4302C VA: 0xF4302C
	|-AsyncTaskMethodBuilder.Start<MobileAuthenticatedStream.<ProcessAuthentication>d__47>
	|
	|-RVA: 0xF43030 Offset: 0xF43030 VA: 0xF43030
	|-AsyncTaskMethodBuilder.Start<DeflateManagedStream.<WriteAsyncCore>d__47>
	|
	|-RVA: 0xF43034 Offset: 0xF43034 VA: 0xF43034
	|-AsyncTaskMethodBuilder.Start<Stream.<CopyToAsyncInternal>d__27>
	|
	|-RVA: 0xF43038 Offset: 0xF43038 VA: 0xF43038
	|-AsyncTaskMethodBuilder.Start<HttpContent.<LoadIntoBufferAsync>d__17>
	|
	|-RVA: 0xF4303C Offset: 0xF4303C VA: 0xF4303C
	|-AsyncTaskMethodBuilder.Start<object>
	|
	|-RVA: 0xF43040 Offset: 0xF43040 VA: 0xF43040
	|-AsyncTaskMethodBuilder.Start<CryptoStream.<WriteAsyncInternal>d__37>
	*/

	// RVA: 0xF3BC88 Offset: 0xF3BC88 VA: 0xF3BC88
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	// RVA: -1 Offset: -1
	public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF42F3C Offset: 0xF42F3C VA: 0xF42F3C
	|-AsyncTaskMethodBuilder.AwaitOnCompleted<object, object>
	|
	|-RVA: 0xF42F4C Offset: 0xF42F4C VA: 0xF42F4C
	|-AsyncTaskMethodBuilder.AwaitOnCompleted<CryptoStream.HopToThreadPoolAwaitable, CryptoStream.<WriteAsyncInternal>d__37>
	*/

	// RVA: -1 Offset: -1
	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF42F5C Offset: 0xF42F5C VA: 0xF42F5C
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<object, object>
	|
	|-RVA: 0xF42F6C Offset: 0xF42F6C VA: 0xF42F6C
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, AsyncProtocolRequest.<ProcessOperation>d__24>
	|
	|-RVA: 0xF42F7C Offset: 0xF42F7C VA: 0xF42F7C
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, MobileAuthenticatedStream.<InnerWrite>d__67>
	|
	|-RVA: 0xF42F8C Offset: 0xF42F8C VA: 0xF42F8C
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, DeflateManagedStream.<WriteAsyncCore>d__47>
	|
	|-RVA: 0xF42F9C Offset: 0xF42F9C VA: 0xF42F9C
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, Stream.<CopyToAsyncInternal>d__27>
	|
	|-RVA: 0xF42FAC Offset: 0xF42FAC VA: 0xF42FAC
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, HttpContent.<LoadIntoBufferAsync>d__17>
	|
	|-RVA: 0xF42FBC Offset: 0xF42FBC VA: 0xF42FBC
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, CryptoStream.<WriteAsyncInternal>d__37>
	|
	|-RVA: 0xF42FEC Offset: 0xF42FEC VA: 0xF42FEC
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<AsyncProtocolResult>, MobileAuthenticatedStream.<ProcessAuthentication>d__47>
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, MobileAuthenticatedStream.<ProcessAuthentication>d__47>
	|
	|-RVA: 0xF42FCC Offset: 0xF42FCC VA: 0xF42FCC
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, Stream.<CopyToAsyncInternal>d__27>
	|
	|-RVA: 0xF42FDC Offset: 0xF42FDC VA: 0xF42FDC
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Nullable<int>>, AsyncProtocolRequest.<ProcessOperation>d__24>
	|
	|-RVA: 0xF42FFC Offset: 0xF42FFC VA: 0xF42FFC
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseController.<ReFetchFireBaseValues>d__56>
	|
	|-RVA: 0xF4300C Offset: 0xF4300C VA: 0xF4300C
	|-AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseControllerDupe.<ReFetchFireBaseValues>d__54>
	*/

	// RVA: 0xF3BC90 Offset: 0xF3BC90 VA: 0xF3BC90
	public Task get_Task() { }

	// RVA: 0xF3BC98 Offset: 0xF3BC98 VA: 0xF3BC98
	public void SetResult() { }

	// RVA: 0xF3BCA0 Offset: 0xF3BCA0 VA: 0xF3BCA0
	public void SetException(Exception exception) { }

	// RVA: 0x19F3248 Offset: 0x19F3248 VA: 0x19F3248
	private static void .cctor() { }
}

// Namespace: System.Runtime.CompilerServices
