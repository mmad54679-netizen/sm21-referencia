// namespace: System.Runtime.CompilerServices
// kind: struct
// source: dump.cs lines 95037-95487

public struct AsyncTaskMethodBuilder<TResult> // TypeDefIndex: 1316
{
	// Fields
	internal static readonly Task<TResult> s_defaultResultTask; // 0x0
	private AsyncMethodBuilderCore m_coreState; // 0x0
	private Task<TResult> m_task; // 0x0

	// Properties
	public Task<TResult> Task { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static AsyncTaskMethodBuilder<TResult> Create() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BC180 Offset: 0x24BC180 VA: 0x24BC180
	|-AsyncTaskMethodBuilder<AsyncProtocolResult>.Create
	|-AsyncTaskMethodBuilder<Stream>.Create
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.Create
	|-AsyncTaskMethodBuilder<string>.Create
	|-AsyncTaskMethodBuilder<object>.Create
	|
	|-RVA: 0x24BACDC Offset: 0x24BACDC VA: 0x24BACDC
	|-AsyncTaskMethodBuilder<Nullable<int>>.Create
	|
	|-RVA: 0x23D1D64 Offset: 0x23D1D64 VA: 0x23D1D64
	|-AsyncTaskMethodBuilder<bool>.Create
	|
	|-RVA: 0x23D3190 Offset: 0x23D3190 VA: 0x23D3190
	|-AsyncTaskMethodBuilder<int>.Create
	|
	|-RVA: 0x24BC8E4 Offset: 0x24BC8E4 VA: 0x24BC8E4
	|-AsyncTaskMethodBuilder<VoidTaskResult>.Create
	*/

	[DebuggerStepThroughAttribute] // RVA: 0xD9AB68 Offset: 0xD9AB68 VA: 0xD9AB68
	// RVA: -1 Offset: -1
	public void Start<TStateMachine>(ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4317C Offset: 0xF4317C VA: 0xF4317C
	|-AsyncTaskMethodBuilder<AsyncProtocolResult>.Start<AsyncProtocolRequest.<StartOperation>d__23>
	|-AsyncTaskMethodBuilder<object>.Start<AsyncProtocolRequest.<StartOperation>d__23>
	|
	|-RVA: 0xF4305C Offset: 0xF4305C VA: 0xF4305C
	|-AsyncTaskMethodBuilder<bool>.Start<SemaphoreSlim.<WaitUntilCountOrTimeoutAsync>d__31>
	|
	|-RVA: 0xF43060 Offset: 0xF43060 VA: 0xF43060
	|-AsyncTaskMethodBuilder<bool>.Start<UI.<FetchFireBaseCheckForChanges>d__268>
	|
	|-RVA: 0xF43194 Offset: 0xF43194 VA: 0xF43194
	|-AsyncTaskMethodBuilder<Stream>.Start<XmlDownloadManager.<GetNonFileStreamAsync>d__5>
	|-AsyncTaskMethodBuilder<object>.Start<XmlDownloadManager.<GetNonFileStreamAsync>d__5>
	|
	|-RVA: 0xF43094 Offset: 0xF43094 VA: 0xF43094
	|-AsyncTaskMethodBuilder<int>.Start<MobileAuthenticatedStream.<InnerRead>d__66>
	|
	|-RVA: 0xF43098 Offset: 0xF43098 VA: 0xF43098
	|-AsyncTaskMethodBuilder<int>.Start<MobileAuthenticatedStream.<StartOperation>d__58>
	|
	|-RVA: 0xF4309C Offset: 0xF4309C VA: 0xF4309C
	|-AsyncTaskMethodBuilder<int>.Start<DeflateManagedStream.<ReadAsyncCore>d__40>
	|
	|-RVA: 0xF430A0 Offset: 0xF430A0 VA: 0xF430A0
	|-AsyncTaskMethodBuilder<int>.Start<CryptoStream.<ReadAsyncInternal>d__34>
	|
	|-RVA: 0xF43184 Offset: 0xF43184 VA: 0xF43184
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.Start<HttpClient.<SendAsyncWorker>d__47>
	|-AsyncTaskMethodBuilder<object>.Start<HttpClient.<SendAsyncWorker>d__47>
	|
	|-RVA: 0xF43188 Offset: 0xF43188 VA: 0xF43188
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.Start<HttpClientHandler.<SendAsync>d__64>
	|-AsyncTaskMethodBuilder<object>.Start<HttpClientHandler.<SendAsync>d__64>
	|
	|-RVA: 0xF430AC Offset: 0xF430AC VA: 0xF430AC
	|-AsyncTaskMethodBuilder<Nullable<int>>.Start<AsyncProtocolRequest.<InnerRead>d__25>
	|
	|-RVA: 0xF43160 Offset: 0xF43160 VA: 0xF43160
	|-AsyncTaskMethodBuilder<object>.Start<AjaxRequest.<PostAsync>d__3>
	|-AsyncTaskMethodBuilder<string>.Start<AjaxRequest.<PostAsync>d__3>
	|
	|-RVA: 0xF43164 Offset: 0xF43164 VA: 0xF43164
	|-AsyncTaskMethodBuilder<object>.Start<AjaxRequestDupe.<PostAsync>d__3>
	|-AsyncTaskMethodBuilder<string>.Start<AjaxRequestDupe.<PostAsync>d__3>
	|
	|-RVA: 0xF43168 Offset: 0xF43168 VA: 0xF43168
	|-AsyncTaskMethodBuilder<object>.Start<CrashSubmitSilent.<PostAsync>d__10>
	|-AsyncTaskMethodBuilder<string>.Start<CrashSubmitSilent.<PostAsync>d__10>
	|
	|-RVA: 0xF4316C Offset: 0xF4316C VA: 0xF4316C
	|-AsyncTaskMethodBuilder<object>.Start<CustomerDataController.<GetAdvertisingID>d__25>
	|-AsyncTaskMethodBuilder<string>.Start<CustomerDataController.<GetAdvertisingID>d__25>
	|
	|-RVA: 0xF43170 Offset: 0xF43170 VA: 0xF43170
	|-AsyncTaskMethodBuilder<object>.Start<CustomerDataControllerDupe.<GetAdvertisingID>d__25>
	|-AsyncTaskMethodBuilder<string>.Start<CustomerDataControllerDupe.<GetAdvertisingID>d__25>
	|
	|-RVA: 0xF43174 Offset: 0xF43174 VA: 0xF43174
	|-AsyncTaskMethodBuilder<object>.Start<FirebaseControllerAuthentication.<GetFirebaseToken>d__7>
	|-AsyncTaskMethodBuilder<string>.Start<FirebaseControllerAuthentication.<GetFirebaseToken>d__7>
	|
	|-RVA: 0xF43178 Offset: 0xF43178 VA: 0xF43178
	|-AsyncTaskMethodBuilder<object>.Start<FirebaseControllerAuthenticationDupe.<GetFirebaseToken>d__7>
	|-AsyncTaskMethodBuilder<string>.Start<FirebaseControllerAuthenticationDupe.<GetFirebaseToken>d__7>
	|
	|-RVA: 0xF43180 Offset: 0xF43180 VA: 0xF43180
	|-AsyncTaskMethodBuilder<object>.Start<ShopPurchaseManager.<VerifyWithServerInAppProduct>d__15>
	|-AsyncTaskMethodBuilder<string>.Start<ShopPurchaseManager.<VerifyWithServerInAppProduct>d__15>
	|
	|-RVA: 0xF4318C Offset: 0xF4318C VA: 0xF4318C
	|-AsyncTaskMethodBuilder<object>.Start<HttpContent.<ReadAsStringAsync>d__20>
	|-AsyncTaskMethodBuilder<string>.Start<HttpContent.<ReadAsStringAsync>d__20>
	|
	|-RVA: 0xF43190 Offset: 0xF43190 VA: 0xF43190
	|-AsyncTaskMethodBuilder<object>.Start<object>
	|
	|-RVA: 0xF43198 Offset: 0xF43198 VA: 0xF43198
	|-AsyncTaskMethodBuilder<object>.Start<XmlUrlResolver.<GetEntityAsync>d__15>
	*/

	// RVA: -1 Offset: -1
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5A98C Offset: 0xF5A98C VA: 0xF5A98C
	|-AsyncTaskMethodBuilder<AsyncProtocolResult>.SetStateMachine
	|-AsyncTaskMethodBuilder<Stream>.SetStateMachine
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.SetStateMachine
	|-AsyncTaskMethodBuilder<object>.SetStateMachine
	|-AsyncTaskMethodBuilder<string>.SetStateMachine
	|
	|-RVA: 0xF59C64 Offset: 0xF59C64 VA: 0xF59C64
	|-AsyncTaskMethodBuilder<bool>.SetStateMachine
	|
	|-RVA: 0xF59C9C Offset: 0xF59C9C VA: 0xF59C9C
	|-AsyncTaskMethodBuilder<int>.SetStateMachine
	|
	|-RVA: 0xF5A95C Offset: 0xF5A95C VA: 0xF5A95C
	|-AsyncTaskMethodBuilder<Nullable<int>>.SetStateMachine
	|
	|-RVA: 0xF5A9BC Offset: 0xF5A9BC VA: 0xF5A9BC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.SetStateMachine
	*/

	// RVA: -1 Offset: -1
	public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF43064 Offset: 0xF43064 VA: 0xF43064
	|-AsyncTaskMethodBuilder<int>.AwaitOnCompleted<CryptoStream.HopToThreadPoolAwaitable, CryptoStream.<ReadAsyncInternal>d__34>
	|
	|-RVA: 0xF430B0 Offset: 0xF430B0 VA: 0xF430B0
	|-AsyncTaskMethodBuilder<object>.AwaitOnCompleted<object, object>
	|
	|-RVA: 0xF4319C Offset: 0xF4319C VA: 0xF4319C
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitOnCompleted<object, object>
	|
	|-RVA: 0xF431A4 Offset: 0xF431A4 VA: 0xF431A4
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitOnCompleted<CryptoStream.HopToThreadPoolAwaitable, CryptoStream.<WriteAsyncInternal>d__37>
	*/

	// RVA: -1 Offset: -1
	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF430C0 Offset: 0xF430C0 VA: 0xF430C0
	|-AsyncTaskMethodBuilder<AsyncProtocolResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, AsyncProtocolRequest.<StartOperation>d__23>
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, AsyncProtocolRequest.<StartOperation>d__23>
	|
	|-RVA: 0xF43044 Offset: 0xF43044 VA: 0xF43044
	|-AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>, SemaphoreSlim.<WaitUntilCountOrTimeoutAsync>d__31>
	|
	|-RVA: 0xF4304C Offset: 0xF4304C VA: 0xF4304C
	|-AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, SemaphoreSlim.<WaitUntilCountOrTimeoutAsync>d__31>
	|-AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Task>, SemaphoreSlim.<WaitUntilCountOrTimeoutAsync>d__31>
	|
	|-RVA: 0xF43054 Offset: 0xF43054 VA: 0xF43054
	|-AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter, UI.<FetchFireBaseCheckForChanges>d__268>
	|
	|-RVA: 0xF430F0 Offset: 0xF430F0 VA: 0xF430F0
	|-AsyncTaskMethodBuilder<Stream>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<WebResponse>, XmlDownloadManager.<GetNonFileStreamAsync>d__5>
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, XmlDownloadManager.<GetNonFileStreamAsync>d__5>
	|
	|-RVA: 0xF4306C Offset: 0xF4306C VA: 0xF4306C
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, CryptoStream.<ReadAsyncInternal>d__34>
	|
	|-RVA: 0xF4308C Offset: 0xF4308C VA: 0xF4308C
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<AsyncProtocolResult>, MobileAuthenticatedStream.<StartOperation>d__58>
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, MobileAuthenticatedStream.<StartOperation>d__58>
	|
	|-RVA: 0xF43074 Offset: 0xF43074 VA: 0xF43074
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, MobileAuthenticatedStream.<InnerRead>d__66>
	|
	|-RVA: 0xF4307C Offset: 0xF4307C VA: 0xF4307C
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, DeflateManagedStream.<ReadAsyncCore>d__40>
	|
	|-RVA: 0xF43084 Offset: 0xF43084 VA: 0xF43084
	|-AsyncTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, CryptoStream.<ReadAsyncInternal>d__34>
	|
	|-RVA: 0xF430C8 Offset: 0xF430C8 VA: 0xF430C8
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, HttpClient.<SendAsyncWorker>d__47>
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, HttpClient.<SendAsyncWorker>d__47>
	|
	|-RVA: 0xF430D0 Offset: 0xF430D0 VA: 0xF430D0
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, HttpClientHandler.<SendAsync>d__64>
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, HttpClientHandler.<SendAsync>d__64>
	|
	|-RVA: 0xF430E8 Offset: 0xF430E8 VA: 0xF430E8
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Stream>, HttpClientHandler.<SendAsync>d__64>
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<WebResponse>, HttpClientHandler.<SendAsync>d__64>
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, HttpClientHandler.<SendAsync>d__64>
	|
	|-RVA: 0xF430E0 Offset: 0xF430E0 VA: 0xF430E0
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<HttpResponseMessage>, HttpClient.<SendAsyncWorker>d__47>
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, HttpClient.<SendAsyncWorker>d__47>
	|
	|-RVA: 0xF43158 Offset: 0xF43158 VA: 0xF43158
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.AwaitUnsafeOnCompleted<TaskAwaiter<HttpResponseMessage>, HttpClientHandler.<SendAsync>d__64>
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<object>, HttpClientHandler.<SendAsync>d__64>
	|
	|-RVA: 0xF430A4 Offset: 0xF430A4 VA: 0xF430A4
	|-AsyncTaskMethodBuilder<Nullable<int>>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, AsyncProtocolRequest.<InnerRead>d__25>
	|
	|-RVA: 0xF430B8 Offset: 0xF430B8 VA: 0xF430B8
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<object, object>
	|
	|-RVA: 0xF430D8 Offset: 0xF430D8 VA: 0xF430D8
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, HttpContent.<ReadAsStringAsync>d__20>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, HttpContent.<ReadAsStringAsync>d__20>
	|
	|-RVA: 0xF430F8 Offset: 0xF430F8 VA: 0xF430F8
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Stream>, XmlUrlResolver.<GetEntityAsync>d__15>
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, XmlUrlResolver.<GetEntityAsync>d__15>
	|
	|-RVA: 0xF43100 Offset: 0xF43100 VA: 0xF43100
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter, AjaxRequest.<PostAsync>d__3>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter, AjaxRequest.<PostAsync>d__3>
	|
	|-RVA: 0xF43108 Offset: 0xF43108 VA: 0xF43108
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter, AjaxRequestDupe.<PostAsync>d__3>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter, AjaxRequestDupe.<PostAsync>d__3>
	|
	|-RVA: 0xF43110 Offset: 0xF43110 VA: 0xF43110
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter, CrashSubmitSilent.<PostAsync>d__10>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter, CrashSubmitSilent.<PostAsync>d__10>
	|
	|-RVA: 0xF43118 Offset: 0xF43118 VA: 0xF43118
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter, CustomerDataController.<GetAdvertisingID>d__25>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter, CustomerDataController.<GetAdvertisingID>d__25>
	|
	|-RVA: 0xF43120 Offset: 0xF43120 VA: 0xF43120
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter, CustomerDataControllerDupe.<GetAdvertisingID>d__25>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter, CustomerDataControllerDupe.<GetAdvertisingID>d__25>
	|
	|-RVA: 0xF43128 Offset: 0xF43128 VA: 0xF43128
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseControllerAuthentication.<GetFirebaseToken>d__7>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseControllerAuthentication.<GetFirebaseToken>d__7>
	|
	|-RVA: 0xF43130 Offset: 0xF43130 VA: 0xF43130
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseControllerAuthenticationDupe.<GetFirebaseToken>d__7>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseControllerAuthenticationDupe.<GetFirebaseToken>d__7>
	|
	|-RVA: 0xF43138 Offset: 0xF43138 VA: 0xF43138
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<object>, AjaxRequest.<PostAsync>d__3>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter<string>, AjaxRequest.<PostAsync>d__3>
	|
	|-RVA: 0xF43140 Offset: 0xF43140 VA: 0xF43140
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<object>, AjaxRequestDupe.<PostAsync>d__3>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter<string>, AjaxRequestDupe.<PostAsync>d__3>
	|
	|-RVA: 0xF43148 Offset: 0xF43148 VA: 0xF43148
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<object>, CrashSubmitSilent.<PostAsync>d__10>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter<string>, CrashSubmitSilent.<PostAsync>d__10>
	|
	|-RVA: 0xF43150 Offset: 0xF43150 VA: 0xF43150
	|-AsyncTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<TaskAwaiter<object>, ShopPurchaseManager.<VerifyWithServerInAppProduct>d__15>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter<HttpResponseMessage>, ShopPurchaseManager.<VerifyWithServerInAppProduct>d__15>
	|-AsyncTaskMethodBuilder<string>.AwaitUnsafeOnCompleted<TaskAwaiter<string>, ShopPurchaseManager.<VerifyWithServerInAppProduct>d__15>
	|
	|-RVA: 0xF431AC Offset: 0xF431AC VA: 0xF431AC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<object, object>
	|
	|-RVA: 0xF431B4 Offset: 0xF431B4 VA: 0xF431B4
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, AsyncProtocolRequest.<ProcessOperation>d__24>
	|
	|-RVA: 0xF431BC Offset: 0xF431BC VA: 0xF431BC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, MobileAuthenticatedStream.<InnerWrite>d__67>
	|
	|-RVA: 0xF431C4 Offset: 0xF431C4 VA: 0xF431C4
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, DeflateManagedStream.<WriteAsyncCore>d__47>
	|
	|-RVA: 0xF431CC Offset: 0xF431CC VA: 0xF431CC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, Stream.<CopyToAsyncInternal>d__27>
	|
	|-RVA: 0xF431D4 Offset: 0xF431D4 VA: 0xF431D4
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, HttpContent.<LoadIntoBufferAsync>d__17>
	|
	|-RVA: 0xF431DC Offset: 0xF431DC VA: 0xF431DC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter, CryptoStream.<WriteAsyncInternal>d__37>
	|
	|-RVA: 0xF431E4 Offset: 0xF431E4 VA: 0xF431E4
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, Stream.<CopyToAsyncInternal>d__27>
	|
	|-RVA: 0xF431EC Offset: 0xF431EC VA: 0xF431EC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Nullable<int>>, AsyncProtocolRequest.<ProcessOperation>d__24>
	|
	|-RVA: 0xF431F4 Offset: 0xF431F4 VA: 0xF431F4
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>, MobileAuthenticatedStream.<ProcessAuthentication>d__47>
	|
	|-RVA: 0xF431FC Offset: 0xF431FC VA: 0xF431FC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseController.<ReFetchFireBaseValues>d__56>
	|
	|-RVA: 0xF43204 Offset: 0xF43204 VA: 0xF43204
	|-AsyncTaskMethodBuilder<VoidTaskResult>.AwaitUnsafeOnCompleted<TaskAwaiter, FirebaseControllerDupe.<ReFetchFireBaseValues>d__54>
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> get_Task() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5A998 Offset: 0xF5A998 VA: 0xF5A998
	|-AsyncTaskMethodBuilder<AsyncProtocolResult>.get_Task
	|-AsyncTaskMethodBuilder<Stream>.get_Task
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.get_Task
	|-AsyncTaskMethodBuilder<string>.get_Task
	|-AsyncTaskMethodBuilder<object>.get_Task
	|
	|-RVA: 0xF5A968 Offset: 0xF5A968 VA: 0xF5A968
	|-AsyncTaskMethodBuilder<Nullable<int>>.get_Task
	|
	|-RVA: 0xF59C70 Offset: 0xF59C70 VA: 0xF59C70
	|-AsyncTaskMethodBuilder<bool>.get_Task
	|
	|-RVA: 0xF59CA8 Offset: 0xF59CA8 VA: 0xF59CA8
	|-AsyncTaskMethodBuilder<int>.get_Task
	|
	|-RVA: 0xF5A9C8 Offset: 0xF5A9C8 VA: 0xF5A9C8
	|-AsyncTaskMethodBuilder<VoidTaskResult>.get_Task
	*/

	// RVA: -1 Offset: -1
	public void SetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5A9A0 Offset: 0xF5A9A0 VA: 0xF5A9A0
	|-AsyncTaskMethodBuilder<AsyncProtocolResult>.SetResult
	|-AsyncTaskMethodBuilder<Stream>.SetResult
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.SetResult
	|-AsyncTaskMethodBuilder<object>.SetResult
	|-AsyncTaskMethodBuilder<string>.SetResult
	|
	|-RVA: 0xF59C78 Offset: 0xF59C78 VA: 0xF59C78
	|-AsyncTaskMethodBuilder<bool>.SetResult
	|
	|-RVA: 0xF59CB0 Offset: 0xF59CB0 VA: 0xF59CB0
	|-AsyncTaskMethodBuilder<int>.SetResult
	|
	|-RVA: 0xF5A970 Offset: 0xF5A970 VA: 0xF5A970
	|-AsyncTaskMethodBuilder<Nullable<int>>.SetResult
	|
	|-RVA: 0xF5A9D0 Offset: 0xF5A9D0 VA: 0xF5A9D0
	|-AsyncTaskMethodBuilder<VoidTaskResult>.SetResult
	*/

	// RVA: -1 Offset: -1
	internal void SetResult(Task<TResult> completedTask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF59C84 Offset: 0xF59C84 VA: 0xF59C84
	|-AsyncTaskMethodBuilder<bool>.SetResult
	|
	|-RVA: 0xF59CB8 Offset: 0xF59CB8 VA: 0xF59CB8
	|-AsyncTaskMethodBuilder<int>.SetResult
	|
	|-RVA: 0xF5A978 Offset: 0xF5A978 VA: 0xF5A978
	|-AsyncTaskMethodBuilder<Nullable<int>>.SetResult
	|
	|-RVA: 0xF5A9A8 Offset: 0xF5A9A8 VA: 0xF5A9A8
	|-AsyncTaskMethodBuilder<object>.SetResult
	|
	|-RVA: 0xF5A9DC Offset: 0xF5A9DC VA: 0xF5A9DC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.SetResult
	*/

	// RVA: -1 Offset: -1
	public void SetException(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5A9B0 Offset: 0xF5A9B0 VA: 0xF5A9B0
	|-AsyncTaskMethodBuilder<AsyncProtocolResult>.SetException
	|-AsyncTaskMethodBuilder<Stream>.SetException
	|-AsyncTaskMethodBuilder<HttpResponseMessage>.SetException
	|-AsyncTaskMethodBuilder<object>.SetException
	|-AsyncTaskMethodBuilder<string>.SetException
	|
	|-RVA: 0xF59C8C Offset: 0xF59C8C VA: 0xF59C8C
	|-AsyncTaskMethodBuilder<bool>.SetException
	|
	|-RVA: 0xF59CC0 Offset: 0xF59CC0 VA: 0xF59CC0
	|-AsyncTaskMethodBuilder<int>.SetException
	|
	|-RVA: 0xF5A980 Offset: 0xF5A980 VA: 0xF5A980
	|-AsyncTaskMethodBuilder<Nullable<int>>.SetException
	|
	|-RVA: 0xF5A9E4 Offset: 0xF5A9E4 VA: 0xF5A9E4
	|-AsyncTaskMethodBuilder<VoidTaskResult>.SetException
	*/

	// RVA: -1 Offset: -1
	private Task<TResult> GetTaskForResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF59C94 Offset: 0xF59C94 VA: 0xF59C94
	|-AsyncTaskMethodBuilder<bool>.GetTaskForResult
	|
	|-RVA: 0xF59CC8 Offset: 0xF59CC8 VA: 0xF59CC8
	|-AsyncTaskMethodBuilder<int>.GetTaskForResult
	|
	|-RVA: 0xF5A988 Offset: 0xF5A988 VA: 0xF5A988
	|-AsyncTaskMethodBuilder<Nullable<int>>.GetTaskForResult
	|
	|-RVA: 0xF5A9B8 Offset: 0xF5A9B8 VA: 0xF5A9B8
	|-AsyncTaskMethodBuilder<object>.GetTaskForResult
	|
	|-RVA: 0xF5A9EC Offset: 0xF5A9EC VA: 0xF5A9EC
	|-AsyncTaskMethodBuilder<VoidTaskResult>.GetTaskForResult
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23D30A8 Offset: 0x23D30A8 VA: 0x23D30A8
	|-AsyncTaskMethodBuilder<bool>..cctor
	|
	|-RVA: 0x23D44C8 Offset: 0x23D44C8 VA: 0x23D44C8
	|-AsyncTaskMethodBuilder<int>..cctor
	|
	|-RVA: 0x24BC098 Offset: 0x24BC098 VA: 0x24BC098
	|-AsyncTaskMethodBuilder<Nullable<int>>..cctor
	|
	|-RVA: 0x24BC7FC Offset: 0x24BC7FC VA: 0x24BC7FC
	|-AsyncTaskMethodBuilder<object>..cctor
	|
	|-RVA: 0x24BDC24 Offset: 0x24BDC24 VA: 0x24BDC24
	|-AsyncTaskMethodBuilder<VoidTaskResult>..cctor
	*/
}

// Namespace: System.Runtime.CompilerServices
