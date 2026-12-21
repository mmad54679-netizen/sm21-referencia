// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 79518-80123

public class Task : IThreadPoolWorkItem, IAsyncResult, IDisposable // TypeDefIndex: 866
{
	// Fields
	[ThreadStaticAttribute] // RVA: 0xD96CF8 Offset: 0xD96CF8 VA: 0xD96CF8
	internal static Task t_currentTask; // 0x80000000
	[ThreadStaticAttribute] // RVA: 0xD96D08 Offset: 0xD96D08 VA: 0xD96D08
	private static StackGuard t_stackGuard; // 0x80000008
	internal static int s_taskIdCounter; // 0x0
	private static readonly TaskFactory s_factory; // 0x8
	private int m_taskId; // 0x10
	internal object m_action; // 0x18
	internal object m_stateObject; // 0x20
	internal TaskScheduler m_taskScheduler; // 0x28
	internal readonly Task m_parent; // 0x30
	internal int m_stateFlags; // 0x38
	private const int OptionsMask = 65535;
	internal const int TASK_STATE_STARTED = 65536;
	internal const int TASK_STATE_DELEGATE_INVOKED = 131072;
	internal const int TASK_STATE_DISPOSED = 262144;
	internal const int TASK_STATE_EXCEPTIONOBSERVEDBYPARENT = 524288;
	internal const int TASK_STATE_CANCELLATIONACKNOWLEDGED = 1048576;
	internal const int TASK_STATE_FAULTED = 2097152;
	internal const int TASK_STATE_CANCELED = 4194304;
	internal const int TASK_STATE_WAITING_ON_CHILDREN = 8388608;
	internal const int TASK_STATE_RAN_TO_COMPLETION = 16777216;
	internal const int TASK_STATE_WAITINGFORACTIVATION = 33554432;
	internal const int TASK_STATE_COMPLETION_RESERVED = 67108864;
	internal const int TASK_STATE_THREAD_WAS_ABORTED = 134217728;
	internal const int TASK_STATE_WAIT_COMPLETION_NOTIFICATION = 268435456;
	internal const int TASK_STATE_EXECUTIONCONTEXT_IS_NULL = 536870912;
	internal const int TASK_STATE_TASKSCHEDULED_WAS_FIRED = 1073741824;
	private const int TASK_STATE_COMPLETED_MASK = 23068672;
	private const int CANCELLATION_REQUESTED = 1;
	private object m_continuationObject; // 0x40
	private static readonly object s_taskCompletionSentinel; // 0x10
	[FriendAccessAllowedAttribute] // RVA: 0xD96D18 Offset: 0xD96D18 VA: 0xD96D18
	internal static bool s_asyncDebuggingEnabled; // 0x18
	private static readonly Dictionary<int, Task> s_currentActiveTasks; // 0x20
	private static readonly object s_activeTasksLock; // 0x28
	internal Task.ContingentProperties m_contingentProperties; // 0x48
	private static readonly Action<object> s_taskCancelCallback; // 0x30
	private static readonly Func<Task.ContingentProperties> s_createContingentProperties; // 0x38
	private static Task s_completedTask; // 0x40
	private static readonly Predicate<Task> s_IsExceptionObservedByParentPredicate; // 0x48
	private static ContextCallback s_ecCallback; // 0x50
	private static readonly Predicate<object> s_IsTaskContinuationNullPredicate; // 0x58

	// Properties
	internal TaskCreationOptions Options { get; }
	internal bool IsWaitNotificationEnabledOrNotRanToCompletion { get; }
	internal virtual bool ShouldNotifyDebuggerOfWaitCompletion { get; }
	internal bool IsWaitNotificationEnabled { get; }
	public int Id { get; }
	internal static Task InternalCurrent { get; }
	internal static StackGuard CurrentStackGuard { get; }
	public AggregateException Exception { get; }
	public TaskStatus Status { get; }
	public bool IsCanceled { get; }
	internal bool IsCancellationRequested { get; }
	internal CancellationToken CancellationToken { get; }
	internal bool IsCancellationAcknowledged { get; }
	public bool IsCompleted { get; }
	internal bool IsRanToCompletion { get; }
	public TaskCreationOptions CreationOptions { get; }
	private WaitHandle System.IAsyncResult.AsyncWaitHandle { get; }
	public object AsyncState { get; }
	private bool System.IAsyncResult.CompletedSynchronously { get; }
	internal TaskScheduler ExecutingTaskScheduler { get; }
	public static TaskFactory Factory { get; }
	public static Task CompletedTask { get; }
	internal ManualResetEventSlim CompletedEvent { get; }
	internal bool IsSelfReplicatingRoot { get; }
	internal bool IsChildReplica { get; }
	internal bool ExceptionRecorded { get; }
	public bool IsFaulted { get; }
	internal ExecutionContext CapturedContext { get; set; }
	internal bool IsExceptionObservedByParent { get; }
	internal bool IsDelegateInvoked { get; }
	internal virtual object SavedStateForNextReplica { get; }
	internal virtual object SavedStateFromPreviousReplica { set; }
	internal virtual Task HandedOverChildReplica { get; set; }

	// Methods

	[FriendAccessAllowedAttribute] // RVA: 0xD9A52C Offset: 0xD9A52C VA: 0xD9A52C
	// RVA: 0x19AD2D8 Offset: 0x19AD2D8 VA: 0x19AD2D8
	internal static bool AddToActiveTasks(Task task) { }

	[FriendAccessAllowedAttribute] // RVA: 0xD9A53C Offset: 0xD9A53C VA: 0xD9A53C
	// RVA: 0x19AE108 Offset: 0x19AE108 VA: 0x19AE108
	internal static void RemoveFromActiveTasks(int taskId) { }

	// RVA: 0x19AE21C Offset: 0x19AE21C VA: 0x19AE21C
	internal void .ctor(bool canceled, TaskCreationOptions creationOptions, CancellationToken ct) { }

	// RVA: 0x19AE31C Offset: 0x19AE31C VA: 0x19AE31C
	internal void .ctor() { }

	// RVA: 0x19AE350 Offset: 0x19AE350 VA: 0x19AE350
	internal void .ctor(object state, TaskCreationOptions creationOptions, bool promiseStyle) { }

	// RVA: 0x19ABFB0 Offset: 0x19ABFB0 VA: 0x19ABFB0
	internal void .ctor(Delegate action, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	// RVA: 0x19AE488 Offset: 0x19AE488 VA: 0x19AE488
	internal void TaskConstructorCore(object action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	// RVA: 0x19AE6BC Offset: 0x19AE6BC VA: 0x19AE6BC
	private void AssignCancellationToken(CancellationToken cancellationToken, Task antecedent, TaskContinuation continuation) { }

	// RVA: 0x19AEA88 Offset: 0x19AEA88 VA: 0x19AEA88
	private static void TaskCancelCallback(object o) { }

	// RVA: 0x19ACF88 Offset: 0x19ACF88 VA: 0x19ACF88
	internal void PossiblyCaptureContext(ref StackCrawlMark stackMark) { }

	// RVA: 0x19AE9CC Offset: 0x19AE9CC VA: 0x19AE9CC
	internal TaskCreationOptions get_Options() { }

	// RVA: 0x19AED78 Offset: 0x19AED78 VA: 0x19AED78
	internal static TaskCreationOptions OptionsMethod(int flags) { }

	// RVA: 0x19AED80 Offset: 0x19AED80 VA: 0x19AED80
	internal bool AtomicStateUpdate(int newBits, int illegalBits) { }

	// RVA: 0x19AEE10 Offset: 0x19AEE10 VA: 0x19AEE10
	internal bool AtomicStateUpdate(int newBits, int illegalBits, ref int oldFlags) { }

	// RVA: 0x19AEEB0 Offset: 0x19AEEB0 VA: 0x19AEEB0
	internal void SetNotificationForWaitCompletion(bool enabled) { }

	// RVA: 0x19AD0DC Offset: 0x19AD0DC VA: 0x19AD0DC
	internal bool NotifyDebuggerOfWaitCompletionIfNecessary() { }

	// RVA: 0x19AEF80 Offset: 0x19AEF80 VA: 0x19AEF80
	internal bool get_IsWaitNotificationEnabledOrNotRanToCompletion() { }

	// RVA: 0x19AEFB4 Offset: 0x19AEFB4 VA: 0x19AEFB4 Slot: 11
	internal virtual bool get_ShouldNotifyDebuggerOfWaitCompletion() { }

	// RVA: 0x19AEF30 Offset: 0x19AEF30 VA: 0x19AEF30
	internal bool get_IsWaitNotificationEnabled() { }

	// RVA: 0x19AEF54 Offset: 0x19AEF54 VA: 0x19AEF54
	private void NotifyDebuggerOfWaitCompletion() { }

	// RVA: 0x19AEFD8 Offset: 0x19AEFD8 VA: 0x19AEFD8
	internal bool MarkStarted() { }

	// RVA: 0x19AEFE4 Offset: 0x19AEFE4 VA: 0x19AEFE4
	internal bool FireTaskScheduledIfNeeded(TaskScheduler ts) { }

	// RVA: 0x19AE61C Offset: 0x19AE61C VA: 0x19AE61C
	internal void AddNewChild() { }

	// RVA: 0x19AEA38 Offset: 0x19AEA38 VA: 0x19AEA38
	internal void DisregardChild() { }

	// RVA: 0x19AF010 Offset: 0x19AF010 VA: 0x19AF010
	internal static Task InternalStartNew(Task creatingTask, Delegate action, object state, CancellationToken cancellationToken, TaskScheduler scheduler, TaskCreationOptions options, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark) { }

	// RVA: 0x19AF12C Offset: 0x19AF12C VA: 0x19AF12C
	internal static int NewId() { }

	// RVA: 0x19AD240 Offset: 0x19AD240 VA: 0x19AD240
	public int get_Id() { }

	// RVA: 0x19AF19C Offset: 0x19AF19C VA: 0x19AF19C
	internal static Task get_InternalCurrent() { }

	// RVA: 0x19ACED4 Offset: 0x19ACED4 VA: 0x19ACED4
	internal static Task InternalCurrentIfAttached(TaskCreationOptions creationOptions) { }

	// RVA: 0x19AF204 Offset: 0x19AF204 VA: 0x19AF204
	internal static StackGuard get_CurrentStackGuard() { }

	// RVA: 0x19AF2B4 Offset: 0x19AF2B4 VA: 0x19AF2B4
	public AggregateException get_Exception() { }

	// RVA: 0x19AF460 Offset: 0x19AF460 VA: 0x19AF460
	public TaskStatus get_Status() { }

	// RVA: 0x19AD5D0 Offset: 0x19AD5D0 VA: 0x19AD5D0
	public bool get_IsCanceled() { }

	// RVA: 0x19AF4CC Offset: 0x19AF4CC VA: 0x19AF4CC
	internal bool get_IsCancellationRequested() { }

	// RVA: 0x19AE97C Offset: 0x19AE97C VA: 0x19AE97C
	internal Task.ContingentProperties EnsureContingentPropertiesInitialized(bool needsProtection) { }

	// RVA: 0x19AF520 Offset: 0x19AF520 VA: 0x19AF520
	private Task.ContingentProperties EnsureContingentPropertiesInitializedCore(bool needsProtection) { }

	// RVA: 0x19AF5F8 Offset: 0x19AF5F8 VA: 0x19AF5F8
	internal CancellationToken get_CancellationToken() { }

	// RVA: 0x19AF628 Offset: 0x19AF628 VA: 0x19AF628
	internal bool get_IsCancellationAcknowledged() { }

	// RVA: 0x19AF64C Offset: 0x19AF64C VA: 0x19AF64C Slot: 6
	public bool get_IsCompleted() { }

	// RVA: 0x19AF6C0 Offset: 0x19AF6C0 VA: 0x19AF6C0
	private static bool IsCompletedMethod(int flags) { }

	// RVA: 0x19AD59C Offset: 0x19AD59C VA: 0x19AD59C
	internal bool get_IsRanToCompletion() { }

	// RVA: 0x19AE604 Offset: 0x19AE604 VA: 0x19AE604
	public TaskCreationOptions get_CreationOptions() { }

	// RVA: 0x19AF6D0 Offset: 0x19AF6D0 VA: 0x19AF6D0 Slot: 7
	private WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }

	// RVA: 0x19AF884 Offset: 0x19AF884 VA: 0x19AF884 Slot: 8
	public object get_AsyncState() { }

	// RVA: 0x19AF88C Offset: 0x19AF88C VA: 0x19AF88C Slot: 9
	private bool System.IAsyncResult.get_CompletedSynchronously() { }

	// RVA: 0x19AF894 Offset: 0x19AF894 VA: 0x19AF894
	internal TaskScheduler get_ExecutingTaskScheduler() { }

	// RVA: 0x19AF89C Offset: 0x19AF89C VA: 0x19AF89C
	public static TaskFactory get_Factory() { }

	// RVA: 0x19AF904 Offset: 0x19AF904 VA: 0x19AF904
	public static Task get_CompletedTask() { }

	// RVA: 0x19AF784 Offset: 0x19AF784 VA: 0x19AF784
	internal ManualResetEventSlim get_CompletedEvent() { }

	// RVA: 0x19AEFEC Offset: 0x19AEFEC VA: 0x19AEFEC
	internal bool get_IsSelfReplicatingRoot() { }

	// RVA: 0x19AF9B0 Offset: 0x19AF9B0 VA: 0x19AF9B0
	internal bool get_IsChildReplica() { }

	// RVA: 0x19AF9C8 Offset: 0x19AF9C8 VA: 0x19AF9C8
	internal bool get_ExceptionRecorded() { }

	// RVA: 0x19AF2F4 Offset: 0x19AF2F4 VA: 0x19AF2F4
	public bool get_IsFaulted() { }

	// RVA: 0x19AFA48 Offset: 0x19AFA48 VA: 0x19AFA48
	internal ExecutionContext get_CapturedContext() { }

	// RVA: 0x19AC0A8 Offset: 0x19AC0A8 VA: 0x19AC0A8
	internal void set_CapturedContext(ExecutionContext value) { }

	// RVA: 0x19AFB18 Offset: 0x19AFB18 VA: 0x19AFB18
	private static ExecutionContext CopyExecutionContext(ExecutionContext capturedContext) { }

	// RVA: 0x19AFBF0 Offset: 0x19AFBF0 VA: 0x19AFBF0 Slot: 10
	public void Dispose() { }

	// RVA: 0x19AFC6C Offset: 0x19AFC6C VA: 0x19AFC6C Slot: 12
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x19AD798 Offset: 0x19AD798 VA: 0x19AD798
	internal void ScheduleAndStart(bool needsProtection) { }

	// RVA: 0x19AFD9C Offset: 0x19AFD9C VA: 0x19AFD9C
	internal void AddException(object exceptionObject) { }

	// RVA: 0x19B00CC Offset: 0x19B00CC VA: 0x19B00CC
	internal void AddException(object exceptionObject, bool representsCancellation) { }

	// RVA: 0x19AF318 Offset: 0x19AF318 VA: 0x19AF318
	private AggregateException GetExceptions(bool includeTaskCanceledExceptions) { }

	// RVA: 0x19B0500 Offset: 0x19B0500 VA: 0x19B0500
	internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos() { }

	// RVA: 0x19B064C Offset: 0x19B064C VA: 0x19B064C
	internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo() { }

	// RVA: 0x19B0688 Offset: 0x19B0688 VA: 0x19B0688
	internal void ThrowIfExceptional(bool includeTaskCanceledExceptions) { }

	// RVA: 0x19B0704 Offset: 0x19B0704 VA: 0x19B0704
	internal void UpdateExceptionObservedStatus() { }

	// RVA: 0x19B07FC Offset: 0x19B07FC VA: 0x19B07FC
	internal bool get_IsExceptionObservedByParent() { }

	// RVA: 0x19B0820 Offset: 0x19B0820 VA: 0x19B0820
	internal bool get_IsDelegateInvoked() { }

	// RVA: 0x19AFEBC Offset: 0x19AFEBC VA: 0x19AFEBC
	internal void Finish(bool bUserDelegateExecuted) { }

	// RVA: 0x19B0844 Offset: 0x19B0844 VA: 0x19B0844
	internal void FinishStageTwo() { }

	// RVA: 0x19B0D2C Offset: 0x19B0D2C VA: 0x19B0D2C
	internal void FinishStageThree() { }

	// RVA: 0x19B0D80 Offset: 0x19B0D80 VA: 0x19B0D80
	internal void ProcessChildCompletion(Task childTask) { }

	// RVA: 0x19B0A3C Offset: 0x19B0A3C VA: 0x19B0A3C
	internal void AddExceptionsFromChildren() { }

	// RVA: 0x19AFDA4 Offset: 0x19AFDA4 VA: 0x19AFDA4
	internal void FinishThreadAbortedTask(bool bTAEAddedToExceptionHolder, bool delegateRan) { }

	// RVA: 0x19B1440 Offset: 0x19B1440 VA: 0x19B1440
	private void Execute() { }

	// RVA: 0x19B17A8 Offset: 0x19B17A8 VA: 0x19B17A8 Slot: 13
	internal virtual bool ShouldReplicate() { }

	// RVA: 0x19B17B0 Offset: 0x19B17B0 VA: 0x19B17B0 Slot: 14
	internal virtual Task CreateReplicaTask(Action<object> taskReplicaDelegate, object stateObject, Task parentTask, TaskScheduler taskScheduler, TaskCreationOptions creationOptionsForReplica, InternalTaskOptions internalOptionsForReplica) { }

	// RVA: 0x19B1864 Offset: 0x19B1864 VA: 0x19B1864 Slot: 15
	internal virtual object get_SavedStateForNextReplica() { }

	// RVA: 0x19B186C Offset: 0x19B186C VA: 0x19B186C Slot: 16
	internal virtual void set_SavedStateFromPreviousReplica(object value) { }

	// RVA: 0x19B1870 Offset: 0x19B1870 VA: 0x19B1870 Slot: 17
	internal virtual Task get_HandedOverChildReplica() { }

	// RVA: 0x19B1878 Offset: 0x19B1878 VA: 0x19B1878 Slot: 18
	internal virtual void set_HandedOverChildReplica(Task value) { }

	// RVA: 0x19B15C0 Offset: 0x19B15C0 VA: 0x19B15C0
	private static void ExecuteSelfReplicating(Task root) { }

	// RVA: 0x19B1884 Offset: 0x19B1884 VA: 0x19B1884 Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x19B19CC Offset: 0x19B19CC VA: 0x19B19CC Slot: 5
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	// RVA: 0x19B188C Offset: 0x19B188C VA: 0x19B188C
	internal bool ExecuteEntry(bool bPreventDoubleExecution) { }

	// RVA: 0x19B1A18 Offset: 0x19B1A18 VA: 0x19B1A18
	private void ExecuteWithThreadLocal(ref Task currentTaskSlot) { }

	// RVA: 0x19B1CF4 Offset: 0x19B1CF4 VA: 0x19B1CF4
	private static void ExecutionContextCallback(object obj) { }

	// RVA: 0x19B1D74 Offset: 0x19B1D74 VA: 0x19B1D74 Slot: 19
	internal virtual void InnerInvoke() { }

	// RVA: 0x19B1E20 Offset: 0x19B1E20 VA: 0x19B1E20
	internal void InnerInvokeWithArg(Task childTask) { }

	// RVA: 0x19B169C Offset: 0x19B169C VA: 0x19B169C
	private void HandleException(Exception unhandledException) { }

	// RVA: 0x19B1E80 Offset: 0x19B1E80 VA: 0x19B1E80
	public TaskAwaiter GetAwaiter() { }

	// RVA: 0x19B1E84 Offset: 0x19B1E84 VA: 0x19B1E84
	public ConfiguredTaskAwaitable ConfigureAwait(bool continueOnCapturedContext) { }

	// RVA: 0x19B1EBC Offset: 0x19B1EBC VA: 0x19B1EBC
	internal void SetContinuationForAwait(Action continuationAction, bool continueOnCapturedContext, bool flowExecutionContext, ref StackCrawlMark stackMark) { }

	// RVA: 0x19B21D4 Offset: 0x19B21D4 VA: 0x19B21D4
	public void Wait() { }

	// RVA: 0x19B21E0 Offset: 0x19B21E0 VA: 0x19B21E0
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x19B2598 Offset: 0x19B2598 VA: 0x19B2598
	private bool WrappedTryRunInline() { }

	// RVA: 0x19B2318 Offset: 0x19B2318 VA: 0x19B2318
	internal bool InternalWait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x19B287C Offset: 0x19B287C VA: 0x19B287C
	private bool SpinThenBlockingWait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x19B29FC Offset: 0x19B29FC VA: 0x19B29FC
	private bool SpinWait(int millisecondsTimeout) { }

	// RVA: 0x19AD9B4 Offset: 0x19AD9B4 VA: 0x19AD9B4
	internal bool InternalCancel(bool bCancelNonExecutingOnly) { }

	// RVA: 0x19B2C2C Offset: 0x19B2C2C VA: 0x19B2C2C
	internal void RecordInternalCancellationRequest() { }

	// RVA: 0x19B2C78 Offset: 0x19B2C78 VA: 0x19B2C78
	internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord) { }

	// RVA: 0x19B2D14 Offset: 0x19B2D14 VA: 0x19B2D14
	internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord, object cancellationException) { }

	// RVA: 0x19B1BFC Offset: 0x19B1BFC VA: 0x19B1BFC
	internal void CancellationCleanupLogic() { }

	// RVA: 0x19B1E50 Offset: 0x19B1E50 VA: 0x19B1E50
	private void SetCancellationAcknowledged() { }

	// RVA: 0x19B0EF0 Offset: 0x19B0EF0 VA: 0x19B0EF0
	internal void FinishContinuations() { }

	// RVA: 0x19B2D84 Offset: 0x19B2D84 VA: 0x19B2D84
	private void LogFinishCompletionNotification() { }

	// RVA: 0x19B2D88 Offset: 0x19B2D88 VA: 0x19B2D88
	public Task ContinueWith(Action<Task> continuationAction) { }

	// RVA: 0x19B2EE0 Offset: 0x19B2EE0 VA: 0x19B2EE0
	private Task ContinueWith(Action<Task> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark) { }

	// RVA: 0x19B32A0 Offset: 0x19B32A0 VA: 0x19B32A0
	public Task ContinueWith(Action<Task, object> continuationAction, object state, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	// RVA: 0x19B32D8 Offset: 0x19B32D8 VA: 0x19B32D8
	private Task ContinueWith(Action<Task, object> continuationAction, object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark) { }

	// RVA: -1 Offset: -1
	public Task<TResult> ContinueWith<TResult>(Func<Task, TResult> continuationFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19225F8 Offset: 0x19225F8 VA: 0x19225F8
	|-Task.ContinueWith<Task<DependencyStatus>>
	|-Task.ContinueWith<Task<bool>>
	|-Task.ContinueWith<object>
	*/

	// RVA: -1 Offset: -1
	private Task<TResult> ContinueWith<TResult>(Func<Task, TResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19226B0 Offset: 0x19226B0 VA: 0x19226B0
	|-Task.ContinueWith<object>
	*/

	// RVA: 0x19B3038 Offset: 0x19B3038 VA: 0x19B3038
	internal static void CreationOptionsFromContinuationOptions(TaskContinuationOptions continuationOptions, out TaskCreationOptions creationOptions, out InternalTaskOptions internalOptions) { }

	// RVA: 0x19B3178 Offset: 0x19B3178 VA: 0x19B3178
	internal void ContinueWithCore(Task continuationTask, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions options) { }

	// RVA: 0x19B343C Offset: 0x19B343C VA: 0x19B343C
	internal void AddCompletionAction(ITaskCompletionAction action) { }

	// RVA: 0x19B2B48 Offset: 0x19B2B48 VA: 0x19B2B48
	private void AddCompletionAction(ITaskCompletionAction action, bool addBeforeOthers) { }

	// RVA: 0x19B3444 Offset: 0x19B3444 VA: 0x19B3444
	private bool AddTaskContinuationComplex(object tc, bool addBeforeOthers) { }

	// RVA: 0x19B2140 Offset: 0x19B2140 VA: 0x19B2140
	private bool AddTaskContinuation(object tc, bool addBeforeOthers) { }

	// RVA: 0x19AEB50 Offset: 0x19AEB50 VA: 0x19AEB50
	internal void RemoveContinuation(object continuationObject) { }

	// RVA: -1 Offset: -1
	public static Task<TResult> FromResult<TResult>(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19232F8 Offset: 0x19232F8 VA: 0x19232F8
	|-Task.FromResult<bool>
	|
	|-RVA: 0x19233C0 Offset: 0x19233C0 VA: 0x19233C0
	|-Task.FromResult<Tuple<int, int, int, bool>>
	|-Task.FromResult<object>
	|
	|-RVA: 0x192335C Offset: 0x192335C VA: 0x192335C
	|-Task.FromResult<int>
	*/

	// RVA: 0x19B3754 Offset: 0x19B3754 VA: 0x19B3754
	public static Task FromException(Exception exception) { }

	// RVA: -1 Offset: -1
	public static Task<TResult> FromException<TResult>(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192304C Offset: 0x192304C VA: 0x192304C
	|-Task.FromException<int>
	|
	|-RVA: 0x1923130 Offset: 0x1923130 VA: 0x1923130
	|-Task.FromException<object>
	|
	|-RVA: 0x1923214 Offset: 0x1923214 VA: 0x1923214
	|-Task.FromException<VoidTaskResult>
	*/

	[FriendAccessAllowedAttribute] // RVA: 0xD9A54C Offset: 0xD9A54C VA: 0xD9A54C
	// RVA: 0x19B37C4 Offset: 0x19B37C4 VA: 0x19B37C4
	internal static Task FromCancellation(CancellationToken cancellationToken) { }

	// RVA: 0x19B3884 Offset: 0x19B3884 VA: 0x19B3884
	public static Task FromCanceled(CancellationToken cancellationToken) { }

	[FriendAccessAllowedAttribute] // RVA: 0xD9A55C Offset: 0xD9A55C VA: 0xD9A55C
	// RVA: -1 Offset: -1
	internal static Task<TResult> FromCancellation<TResult>(CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1922AE8 Offset: 0x1922AE8 VA: 0x1922AE8
	|-Task.FromCancellation<bool>
	|
	|-RVA: 0x1922CB4 Offset: 0x1922CB4 VA: 0x1922CB4
	|-Task.FromCancellation<int>
	|
	|-RVA: 0x1922E80 Offset: 0x1922E80 VA: 0x1922E80
	|-Task.FromCancellation<object>
	*/

	// RVA: -1 Offset: -1
	public static Task<TResult> FromCanceled<TResult>(CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19229F0 Offset: 0x19229F0 VA: 0x19229F0
	|-Task.FromCanceled<int>
	|
	|-RVA: 0x1922A6C Offset: 0x1922A6C VA: 0x1922A6C
	|-Task.FromCanceled<object>
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> FromCancellation<TResult>(OperationCanceledException exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1922BCC Offset: 0x1922BCC VA: 0x1922BCC
	|-Task.FromCancellation<int>
	|
	|-RVA: 0x1922D98 Offset: 0x1922D98 VA: 0x1922D98
	|-Task.FromCancellation<object>
	|
	|-RVA: 0x1922F64 Offset: 0x1922F64 VA: 0x1922F64
	|-Task.FromCancellation<VoidTaskResult>
	*/

	// RVA: 0x19B38E8 Offset: 0x19B38E8 VA: 0x19B38E8
	public static Task Run(Action action) { }

	// RVA: -1 Offset: -1
	public static Task<TResult> Run<TResult>(Func<TResult> function) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1923574 Offset: 0x1923574 VA: 0x1923574
	|-Task.Run<DependencyStatus>
	|-Task.Run<Int32Enum>
	|
	|-RVA: 0x19239A8 Offset: 0x19239A8 VA: 0x19239A8
	|-Task.Run<Stream>
	|-Task.Run<object>
	|
	|-RVA: 0x1923424 Offset: 0x1923424 VA: 0x1923424
	|-Task.Run<int>
	*/

	// RVA: -1 Offset: -1
	public static Task<TResult> Run<TResult>(Func<Task<TResult>> function) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19236C4 Offset: 0x19236C4 VA: 0x19236C4
	|-Task.Run<Stream>
	|-Task.Run<WebResponse>
	|-Task.Run<object>
	*/

	// RVA: -1 Offset: -1
	public static Task<TResult> Run<TResult>(Func<Task<TResult>> function, CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1923744 Offset: 0x1923744 VA: 0x1923744
	|-Task.Run<object>
	*/

	// RVA: 0x19B39F0 Offset: 0x19B39F0 VA: 0x19B39F0
	public static Task Delay(int millisecondsDelay) { }

	// RVA: 0x19B3A58 Offset: 0x19B3A58 VA: 0x19B3A58
	public static Task Delay(int millisecondsDelay, CancellationToken cancellationToken) { }

	// RVA: 0x19B3E8C Offset: 0x19B3E8C VA: 0x19B3E8C
	public static Task<Task> WhenAny(Task[] tasks) { }

	[FriendAccessAllowedAttribute] // RVA: 0xD9A56C Offset: 0xD9A56C VA: 0xD9A56C
	// RVA: -1 Offset: -1
	internal static Task<TResult> CreateUnwrapPromise<TResult>(Task outerTask, bool lookForOce) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1922984 Offset: 0x1922984 VA: 0x1922984
	|-Task.CreateUnwrapPromise<TaskExtensions.VoidResult>
	|
	|-RVA: 0x1922840 Offset: 0x1922840 VA: 0x1922840
	|-Task.CreateUnwrapPromise<bool>
	|
	|-RVA: 0x19228AC Offset: 0x19228AC VA: 0x19228AC
	|-Task.CreateUnwrapPromise<Int32Enum>
	|
	|-RVA: 0x1922918 Offset: 0x1922918 VA: 0x1922918
	|-Task.CreateUnwrapPromise<object>
	*/

	// RVA: 0x19B4268 Offset: 0x19B4268 VA: 0x19B4268
	private static void .cctor() { }
}

// Namespace: 
