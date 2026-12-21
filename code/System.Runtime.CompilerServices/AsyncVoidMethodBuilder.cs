// namespace: System.Runtime.CompilerServices
// kind: struct
// source: dump.cs lines 94754-94916

public struct AsyncVoidMethodBuilder // TypeDefIndex: 1314
{
	// Fields
	private SynchronizationContext m_synchronizationContext; // 0x0
	private AsyncMethodBuilderCore m_coreState; // 0x8
	private Task m_task; // 0x18

	// Properties
	private Task Task { get; }

	// Methods

	// RVA: 0x19F32C4 Offset: 0x19F32C4 VA: 0x19F32C4
	public static AsyncVoidMethodBuilder Create() { }

	[DebuggerStepThroughAttribute] // RVA: 0xD9AB48 Offset: 0xD9AB48 VA: 0xD9AB48
	// RVA: -1 Offset: -1
	public void Start<TStateMachine>(ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4329C Offset: 0xF4329C VA: 0xF4329C
	|-AsyncVoidMethodBuilder.Start<CustomerDataController.<ConsumeItem>d__34>
	|
	|-RVA: 0xF432A0 Offset: 0xF432A0 VA: 0xF432A0
	|-AsyncVoidMethodBuilder.Start<CustomerDataController.<GetCustomerData>d__14>
	|
	|-RVA: 0xF432A4 Offset: 0xF432A4 VA: 0xF432A4
	|-AsyncVoidMethodBuilder.Start<CustomerDataController.<SaveUserManagerProfile>d__24>
	|
	|-RVA: 0xF432A8 Offset: 0xF432A8 VA: 0xF432A8
	|-AsyncVoidMethodBuilder.Start<CustomerDataController.<SaveUserManagerprofileLoadingScreen>d__23>
	|
	|-RVA: 0xF432AC Offset: 0xF432AC VA: 0xF432AC
	|-AsyncVoidMethodBuilder.Start<CustomerDataControllerDupe.<ConsumeItem>d__34>
	|
	|-RVA: 0xF432B0 Offset: 0xF432B0 VA: 0xF432B0
	|-AsyncVoidMethodBuilder.Start<CustomerDataControllerDupe.<GetCustomerData>d__14>
	|
	|-RVA: 0xF432B4 Offset: 0xF432B4 VA: 0xF432B4
	|-AsyncVoidMethodBuilder.Start<CustomerDataControllerDupe.<SaveUserManagerProfile>d__24>
	|
	|-RVA: 0xF432B8 Offset: 0xF432B8 VA: 0xF432B8
	|-AsyncVoidMethodBuilder.Start<CustomerDataControllerDupe.<SaveUserManagerprofileLoadingScreen>d__23>
	|
	|-RVA: 0xF432BC Offset: 0xF432BC VA: 0xF432BC
	|-AsyncVoidMethodBuilder.Start<FirebaseController.<AuthWithFirebaseUserAnonymous>d__31>
	|
	|-RVA: 0xF432C0 Offset: 0xF432C0 VA: 0xF432C0
	|-AsyncVoidMethodBuilder.Start<FirebaseController.<GenerateNewAnon>d__33>
	|
	|-RVA: 0xF432C4 Offset: 0xF432C4 VA: 0xF432C4
	|-AsyncVoidMethodBuilder.Start<FirebaseController.<Initialise>d__23>
	|
	|-RVA: 0xF432C8 Offset: 0xF432C8 VA: 0xF432C8
	|-AsyncVoidMethodBuilder.Start<FirebaseControllerAuthentication.<ValidateFirebaseUser>d__5>
	|
	|-RVA: 0xF432CC Offset: 0xF432CC VA: 0xF432CC
	|-AsyncVoidMethodBuilder.Start<FirebaseControllerAuthenticationDupe.<ValidateFirebaseUser>d__5>
	|
	|-RVA: 0xF432D0 Offset: 0xF432D0 VA: 0xF432D0
	|-AsyncVoidMethodBuilder.Start<FirebaseControllerDupe.<AuthWithFirebaseUserAnonymous>d__29>
	|
	|-RVA: 0xF432D4 Offset: 0xF432D4 VA: 0xF432D4
	|-AsyncVoidMethodBuilder.Start<FirebaseControllerDupe.<GenerateNewAnon>d__31>
	|
	|-RVA: 0xF432D8 Offset: 0xF432D8 VA: 0xF432D8
	|-AsyncVoidMethodBuilder.Start<FirebaseControllerDupe.<Initialise>d__21>
	|
	|-RVA: 0xF432DC Offset: 0xF432DC VA: 0xF432DC
	|-AsyncVoidMethodBuilder.Start<object>
	|
	|-RVA: 0xF432E0 Offset: 0xF432E0 VA: 0xF432E0
	|-AsyncVoidMethodBuilder.Start<UI.<ReFetchFireBaseData>d__270>
	*/

	// RVA: 0xF3BCE4 Offset: 0xF3BCE4 VA: 0xF3BCE4
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	// RVA: -1 Offset: -1
	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4320C Offset: 0xF4320C VA: 0xF4320C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<object, object>
	|
	|-RVA: 0xF43214 Offset: 0xF43214 VA: 0xF43214
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseController.<AuthWithFirebaseUserAnonymous>d__31>
	|
	|-RVA: 0xF4321C Offset: 0xF4321C VA: 0xF4321C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseController.<GenerateNewAnon>d__33>
	|
	|-RVA: 0xF43224 Offset: 0xF43224 VA: 0xF43224
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseControllerDupe.<AuthWithFirebaseUserAnonymous>d__29>
	|
	|-RVA: 0xF4322C Offset: 0xF4322C VA: 0xF4322C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseControllerDupe.<GenerateNewAnon>d__31>
	|
	|-RVA: 0xF43234 Offset: 0xF43234 VA: 0xF43234
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter, UI.<ReFetchFireBaseData>d__270>
	|
	|-RVA: 0xF4323C Offset: 0xF4323C VA: 0xF4323C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<DependencyStatus>, FirebaseController.<Initialise>d__23>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<Int32Enum>, FirebaseController.<Initialise>d__23>
	|
	|-RVA: 0xF43244 Offset: 0xF43244 VA: 0xF43244
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<DependencyStatus>, FirebaseControllerDupe.<Initialise>d__21>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<Int32Enum>, FirebaseControllerDupe.<Initialise>d__21>
	|
	|-RVA: 0xF4324C Offset: 0xF4324C VA: 0xF4324C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CustomerDataController.<ConsumeItem>d__34>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CustomerDataController.<ConsumeItem>d__34>
	|
	|-RVA: 0xF43254 Offset: 0xF43254 VA: 0xF43254
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CustomerDataController.<GetCustomerData>d__14>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CustomerDataController.<GetCustomerData>d__14>
	|
	|-RVA: 0xF4325C Offset: 0xF4325C VA: 0xF4325C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CustomerDataController.<SaveUserManagerProfile>d__24>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CustomerDataController.<SaveUserManagerProfile>d__24>
	|
	|-RVA: 0xF43264 Offset: 0xF43264 VA: 0xF43264
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CustomerDataController.<SaveUserManagerprofileLoadingScreen>d__23>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CustomerDataController.<SaveUserManagerprofileLoadingScreen>d__23>
	|
	|-RVA: 0xF4326C Offset: 0xF4326C VA: 0xF4326C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CustomerDataControllerDupe.<ConsumeItem>d__34>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CustomerDataControllerDupe.<ConsumeItem>d__34>
	|
	|-RVA: 0xF43274 Offset: 0xF43274 VA: 0xF43274
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CustomerDataControllerDupe.<GetCustomerData>d__14>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CustomerDataControllerDupe.<GetCustomerData>d__14>
	|
	|-RVA: 0xF4327C Offset: 0xF4327C VA: 0xF4327C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CustomerDataControllerDupe.<SaveUserManagerProfile>d__24>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CustomerDataControllerDupe.<SaveUserManagerProfile>d__24>
	|
	|-RVA: 0xF43284 Offset: 0xF43284 VA: 0xF43284
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CustomerDataControllerDupe.<SaveUserManagerprofileLoadingScreen>d__23>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CustomerDataControllerDupe.<SaveUserManagerprofileLoadingScreen>d__23>
	|
	|-RVA: 0xF4328C Offset: 0xF4328C VA: 0xF4328C
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, FirebaseControllerAuthentication.<ValidateFirebaseUser>d__5>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, FirebaseControllerAuthentication.<ValidateFirebaseUser>d__5>
	|
	|-RVA: 0xF43294 Offset: 0xF43294 VA: 0xF43294
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>, FirebaseControllerAuthenticationDupe.<ValidateFirebaseUser>d__5>
	|-AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<string>, FirebaseControllerAuthenticationDupe.<ValidateFirebaseUser>d__5>
	*/

	// RVA: 0xF3BCEC Offset: 0xF3BCEC VA: 0xF3BCEC
	public void SetResult() { }

	// RVA: 0xF3BCF4 Offset: 0xF3BCF4 VA: 0xF3BCF4
	public void SetException(Exception exception) { }

	// RVA: 0xF3BCFC Offset: 0xF3BCFC VA: 0xF3BCFC
	private void NotifySynchronizationContextOfCompletion() { }

	// RVA: 0xF3BD04 Offset: 0xF3BD04 VA: 0xF3BD04
	private Task get_Task() { }
}

// Namespace: System.Runtime.CompilerServices
