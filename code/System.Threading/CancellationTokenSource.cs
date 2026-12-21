// namespace: System.Threading
// kind: class
// source: dump.cs lines 75491-75611

public class CancellationTokenSource : IDisposable // TypeDefIndex: 772
{
	// Fields
	private static readonly CancellationTokenSource _staticSource_Set; // 0x0
	private static readonly CancellationTokenSource _staticSource_NotCancelable; // 0x8
	private static readonly int s_nLists; // 0x10
	private ManualResetEvent m_kernelEvent; // 0x10
	private SparselyPopulatedArray<CancellationCallbackInfo>[] m_registeredCallbacksLists; // 0x18
	private const int CANNOT_BE_CANCELED = 0;
	private const int NOT_CANCELED = 1;
	private const int NOTIFYING = 2;
	private const int NOTIFYINGCOMPLETE = 3;
	private int m_state; // 0x20
	private int m_threadIDExecutingCallbacks; // 0x24
	private bool m_disposed; // 0x28
	private CancellationTokenRegistration[] m_linkingRegistrations; // 0x30
	private static readonly Action<object> s_LinkedTokenCancelDelegate; // 0x18
	private CancellationCallbackInfo m_executingCallback; // 0x38
	private Timer m_timer; // 0x40
	private static readonly TimerCallback s_timerCallback; // 0x20

	// Properties
	public bool IsCancellationRequested { get; }
	internal bool IsCancellationCompleted { get; }
	internal bool IsDisposed { get; }
	internal int ThreadIDExecutingCallbacks { get; set; }
	public CancellationToken Token { get; }
	internal bool CanBeCanceled { get; }
	internal CancellationCallbackInfo ExecutingCallback { get; }

	// Methods

	// RVA: 0x213C22C Offset: 0x213C22C VA: 0x213C22C
	private static void LinkedTokenCancelDelegate(object source) { }

	// RVA: 0x213B248 Offset: 0x213B248 VA: 0x213B248
	public bool get_IsCancellationRequested() { }

	// RVA: 0x213BFD8 Offset: 0x213BFD8 VA: 0x213BFD8
	internal bool get_IsCancellationCompleted() { }

	// RVA: 0x213C2E0 Offset: 0x213C2E0 VA: 0x213C2E0
	internal bool get_IsDisposed() { }

	// RVA: 0x213C2E8 Offset: 0x213C2E8 VA: 0x213C2E8
	internal void set_ThreadIDExecutingCallbacks(int value) { }

	// RVA: 0x213C000 Offset: 0x213C000 VA: 0x213C000
	internal int get_ThreadIDExecutingCallbacks() { }

	// RVA: 0x213C310 Offset: 0x213C310 VA: 0x213C310
	public CancellationToken get_Token() { }

	// RVA: 0x213B2A8 Offset: 0x213B2A8 VA: 0x213B2A8
	internal bool get_CanBeCanceled() { }

	// RVA: 0x213C3A0 Offset: 0x213C3A0 VA: 0x213C3A0
	internal CancellationCallbackInfo get_ExecutingCallback() { }

	// RVA: 0x213C3C4 Offset: 0x213C3C4 VA: 0x213C3C4
	public void .ctor() { }

	// RVA: 0x213C404 Offset: 0x213C404 VA: 0x213C404
	private void .ctor(bool set) { }

	// RVA: 0x213C2B8 Offset: 0x213C2B8 VA: 0x213C2B8
	public void Cancel() { }

	// RVA: 0x213C458 Offset: 0x213C458 VA: 0x213C458
	public void Cancel(bool throwOnFirstException) { }

	// RVA: 0x213C5F4 Offset: 0x213C5F4 VA: 0x213C5F4
	public void CancelAfter(TimeSpan delay) { }

	// RVA: 0x213C6A4 Offset: 0x213C6A4 VA: 0x213C6A4
	public void CancelAfter(int millisecondsDelay) { }

	// RVA: 0x213C88C Offset: 0x213C88C VA: 0x213C88C
	private static void TimerCallbackLogic(object obj) { }

	// RVA: 0x213C9BC Offset: 0x213C9BC VA: 0x213C9BC Slot: 4
	public void Dispose() { }

	// RVA: 0x213CA38 Offset: 0x213CA38 VA: 0x213CA38 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x213C334 Offset: 0x213C334 VA: 0x213C334
	internal void ThrowIfDisposed() { }

	// RVA: 0x213CB18 Offset: 0x213CB18 VA: 0x213CB18
	private static void ThrowObjectDisposedException() { }

	// RVA: 0x213BA84 Offset: 0x213BA84 VA: 0x213BA84
	internal static CancellationTokenSource InternalGetStaticSource(bool set) { }

	// RVA: 0x213B708 Offset: 0x213B708 VA: 0x213B708
	internal CancellationTokenRegistration InternalRegister(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext executionContext) { }

	// RVA: 0x213C484 Offset: 0x213C484 VA: 0x213C484
	private void NotifyCancellation(bool throwOnFirstException) { }

	// RVA: 0x213CC28 Offset: 0x213CC28 VA: 0x213CC28
	private void ExecuteCallbackHandlers(bool throwOnFirstException) { }

	// RVA: 0x213D148 Offset: 0x213D148 VA: 0x213D148
	private void CancellationCallbackCoreWork_OnSyncContext(object obj) { }

	// RVA: 0x213D070 Offset: 0x213D070 VA: 0x213D070
	private void CancellationCallbackCoreWork(CancellationCallbackCoreWorkArguments args) { }

	// RVA: 0x213D1D0 Offset: 0x213D1D0 VA: 0x213D1D0
	public static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token1, CancellationToken token2) { }

	// RVA: 0x213C024 Offset: 0x213C024 VA: 0x213C024
	internal void WaitForCallbackToComplete(CancellationCallbackInfo callbackInfo) { }

	// RVA: 0x213D3D4 Offset: 0x213D3D4 VA: 0x213D3D4
	private static void .cctor() { }
}

// Namespace: System.Threading
