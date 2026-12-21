// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 78240-79009

public class Task<TResult> : Task // TypeDefIndex: 857
{
	// Fields
	internal TResult m_result; // 0x0
	private static readonly TaskFactory<TResult> s_Factory; // 0x0
	internal static readonly Func<Task<Task>, Task<TResult>> TaskWhenAnyCast; // 0x0

	// Properties
	[DebuggerBrowsableAttribute] // RVA: 0xD9C8FC Offset: 0xD9C8FC VA: 0xD9C8FC
	public TResult Result { get; }
	internal TResult ResultOnSuccess { get; }
	public static TaskFactory<TResult> Factory { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FEC58 Offset: 0x25FEC58 VA: 0x25FEC58
	|-Task<bool>..ctor
	|
	|-RVA: 0x260028C Offset: 0x260028C VA: 0x260028C
	|-Task<int>..ctor
	|
	|-RVA: 0x26018A8 Offset: 0x26018A8 VA: 0x26018A8
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x2602EC4 Offset: 0x2602EC4 VA: 0x2602EC4
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x26044E0 Offset: 0x26044E0 VA: 0x26044E0
	|-Task<object>..ctor
	|-Task<Task>..ctor
	|
	|-RVA: 0x2605AFC Offset: 0x2605AFC VA: 0x2605AFC
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x2607118 Offset: 0x2607118 VA: 0x2607118
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(object state, TaskCreationOptions options) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FECC8 Offset: 0x25FECC8 VA: 0x25FECC8
	|-Task<bool>..ctor
	|
	|-RVA: 0x26002FC Offset: 0x26002FC VA: 0x26002FC
	|-Task<int>..ctor
	|
	|-RVA: 0x2601918 Offset: 0x2601918 VA: 0x2601918
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x2602F34 Offset: 0x2602F34 VA: 0x2602F34
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x2604550 Offset: 0x2604550 VA: 0x2604550
	|-Task<object>..ctor
	|
	|-RVA: 0x2605B6C Offset: 0x2605B6C VA: 0x2605B6C
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x2607188 Offset: 0x2607188 VA: 0x2607188
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FED54 Offset: 0x25FED54 VA: 0x25FED54
	|-Task<bool>..ctor
	|
	|-RVA: 0x2600388 Offset: 0x2600388 VA: 0x2600388
	|-Task<int>..ctor
	|
	|-RVA: 0x26019A4 Offset: 0x26019A4 VA: 0x26019A4
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x2602FC0 Offset: 0x2602FC0 VA: 0x2602FC0
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x26045DC Offset: 0x26045DC VA: 0x26045DC
	|-Task<object>..ctor
	|
	|-RVA: 0x2605BF8 Offset: 0x2605BF8 VA: 0x2605BF8
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x2607214 Offset: 0x2607214 VA: 0x2607214
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(bool canceled, TResult result, TaskCreationOptions creationOptions, CancellationToken ct) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FEDE8 Offset: 0x25FEDE8 VA: 0x25FEDE8
	|-Task<bool>..ctor
	|
	|-RVA: 0x2600418 Offset: 0x2600418 VA: 0x2600418
	|-Task<int>..ctor
	|
	|-RVA: 0x2601A34 Offset: 0x2601A34 VA: 0x2601A34
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x2603050 Offset: 0x2603050 VA: 0x2603050
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x260466C Offset: 0x260466C VA: 0x260466C
	|-Task<object>..ctor
	|
	|-RVA: 0x2605C88 Offset: 0x2605C88 VA: 0x2605C88
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x26072A4 Offset: 0x26072A4 VA: 0x26072A4
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FEE94 Offset: 0x25FEE94 VA: 0x25FEE94
	|-Task<bool>..ctor
	|
	|-RVA: 0x26004C0 Offset: 0x26004C0 VA: 0x26004C0
	|-Task<int>..ctor
	|
	|-RVA: 0x2601ADC Offset: 0x2601ADC VA: 0x2601ADC
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x26030F8 Offset: 0x26030F8 VA: 0x26030F8
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x2604714 Offset: 0x2604714 VA: 0x2604714
	|-Task<object>..ctor
	|
	|-RVA: 0x2605D30 Offset: 0x2605D30 VA: 0x2605D30
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x260734C Offset: 0x260734C VA: 0x260734C
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FEF90 Offset: 0x25FEF90 VA: 0x25FEF90
	|-Task<bool>..ctor
	|
	|-RVA: 0x26005BC Offset: 0x26005BC VA: 0x26005BC
	|-Task<int>..ctor
	|
	|-RVA: 0x2601BD8 Offset: 0x2601BD8 VA: 0x2601BD8
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x26031F4 Offset: 0x26031F4 VA: 0x26031F4
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x2604810 Offset: 0x2604810 VA: 0x2604810
	|-Task<object>..ctor
	|
	|-RVA: 0x2605E2C Offset: 0x2605E2C VA: 0x2605E2C
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x2607448 Offset: 0x2607448 VA: 0x2607448
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF074 Offset: 0x25FF074 VA: 0x25FF074
	|-Task<bool>..ctor
	|
	|-RVA: 0x26006A0 Offset: 0x26006A0 VA: 0x26006A0
	|-Task<int>..ctor
	|
	|-RVA: 0x2601CBC Offset: 0x2601CBC VA: 0x2601CBC
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x26032D8 Offset: 0x26032D8 VA: 0x26032D8
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x26048F4 Offset: 0x26048F4 VA: 0x26048F4
	|-Task<object>..ctor
	|
	|-RVA: 0x2605F10 Offset: 0x2605F10 VA: 0x2605F10
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x260752C Offset: 0x260752C VA: 0x260752C
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(Func<object, TResult> valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF19C Offset: 0x25FF19C VA: 0x25FF19C
	|-Task<bool>..ctor
	|
	|-RVA: 0x26007C8 Offset: 0x26007C8 VA: 0x26007C8
	|-Task<int>..ctor
	|
	|-RVA: 0x2601DE4 Offset: 0x2601DE4 VA: 0x2601DE4
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x2603400 Offset: 0x2603400 VA: 0x2603400
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x2604A1C Offset: 0x2604A1C VA: 0x2604A1C
	|-Task<object>..ctor
	|
	|-RVA: 0x2606038 Offset: 0x2606038 VA: 0x2606038
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x2607654 Offset: 0x2607654 VA: 0x2607654
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(Delegate valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF294 Offset: 0x25FF294 VA: 0x25FF294
	|-Task<bool>..ctor
	|
	|-RVA: 0x26008C0 Offset: 0x26008C0 VA: 0x26008C0
	|-Task<int>..ctor
	|
	|-RVA: 0x2601EDC Offset: 0x2601EDC VA: 0x2601EDC
	|-Task<Int32Enum>..ctor
	|
	|-RVA: 0x26034F8 Offset: 0x26034F8 VA: 0x26034F8
	|-Task<Nullable<int>>..ctor
	|
	|-RVA: 0x2604B14 Offset: 0x2604B14 VA: 0x2604B14
	|-Task<object>..ctor
	|
	|-RVA: 0x2606130 Offset: 0x2606130 VA: 0x2606130
	|-Task<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x260774C Offset: 0x260774C VA: 0x260774C
	|-Task<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> StartNew(Task parent, Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF3C8 Offset: 0x25FF3C8 VA: 0x25FF3C8
	|-Task<bool>.StartNew
	|
	|-RVA: 0x26009F4 Offset: 0x26009F4 VA: 0x26009F4
	|-Task<int>.StartNew
	|
	|-RVA: 0x2602010 Offset: 0x2602010 VA: 0x2602010
	|-Task<Int32Enum>.StartNew
	|
	|-RVA: 0x260362C Offset: 0x260362C VA: 0x260362C
	|-Task<Nullable<int>>.StartNew
	|
	|-RVA: 0x2604C48 Offset: 0x2604C48 VA: 0x2604C48
	|-Task<object>.StartNew
	|
	|-RVA: 0x2606264 Offset: 0x2606264 VA: 0x2606264
	|-Task<TaskExtensions.VoidResult>.StartNew
	|
	|-RVA: 0x2607880 Offset: 0x2607880 VA: 0x2607880
	|-Task<VoidTaskResult>.StartNew
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> StartNew(Task parent, Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF5D0 Offset: 0x25FF5D0 VA: 0x25FF5D0
	|-Task<bool>.StartNew
	|
	|-RVA: 0x2600BFC Offset: 0x2600BFC VA: 0x2600BFC
	|-Task<int>.StartNew
	|
	|-RVA: 0x2602218 Offset: 0x2602218 VA: 0x2602218
	|-Task<Int32Enum>.StartNew
	|
	|-RVA: 0x2603834 Offset: 0x2603834 VA: 0x2603834
	|-Task<Nullable<int>>.StartNew
	|
	|-RVA: 0x2604E50 Offset: 0x2604E50 VA: 0x2604E50
	|-Task<object>.StartNew
	|
	|-RVA: 0x260646C Offset: 0x260646C VA: 0x260646C
	|-Task<TaskExtensions.VoidResult>.StartNew
	|
	|-RVA: 0x2607A88 Offset: 0x2607A88 VA: 0x2607A88
	|-Task<VoidTaskResult>.StartNew
	*/

	// RVA: -1 Offset: -1
	internal bool TrySetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF7DC Offset: 0x25FF7DC VA: 0x25FF7DC
	|-Task<bool>.TrySetResult
	|
	|-RVA: 0x2600E08 Offset: 0x2600E08 VA: 0x2600E08
	|-Task<int>.TrySetResult
	|
	|-RVA: 0x2602424 Offset: 0x2602424 VA: 0x2602424
	|-Task<Int32Enum>.TrySetResult
	|
	|-RVA: 0x2603A40 Offset: 0x2603A40 VA: 0x2603A40
	|-Task<Nullable<int>>.TrySetResult
	|
	|-RVA: 0x260505C Offset: 0x260505C VA: 0x260505C
	|-Task<object>.TrySetResult
	|-Task<Task>.TrySetResult
	|
	|-RVA: 0x2606678 Offset: 0x2606678 VA: 0x2606678
	|-Task<TaskExtensions.VoidResult>.TrySetResult
	|
	|-RVA: 0x2607C94 Offset: 0x2607C94 VA: 0x2607C94
	|-Task<VoidTaskResult>.TrySetResult
	*/

	// RVA: -1 Offset: -1
	internal void DangerousSetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF888 Offset: 0x25FF888 VA: 0x25FF888
	|-Task<bool>.DangerousSetResult
	|
	|-RVA: 0x2600EB0 Offset: 0x2600EB0 VA: 0x2600EB0
	|-Task<int>.DangerousSetResult
	|
	|-RVA: 0x26024CC Offset: 0x26024CC VA: 0x26024CC
	|-Task<Int32Enum>.DangerousSetResult
	|
	|-RVA: 0x2603AE8 Offset: 0x2603AE8 VA: 0x2603AE8
	|-Task<Nullable<int>>.DangerousSetResult
	|
	|-RVA: 0x2605104 Offset: 0x2605104 VA: 0x2605104
	|-Task<object>.DangerousSetResult
	|
	|-RVA: 0x2606720 Offset: 0x2606720 VA: 0x2606720
	|-Task<TaskExtensions.VoidResult>.DangerousSetResult
	|
	|-RVA: 0x2607D3C Offset: 0x2607D3C VA: 0x2607D3C
	|-Task<VoidTaskResult>.DangerousSetResult
	*/

	// RVA: -1 Offset: -1
	public TResult get_Result() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2605160 Offset: 0x2605160 VA: 0x2605160
	|-Task<Credential>.get_Result
	|-Task<FetchProvidersResult>.get_Result
	|-Task<FirebaseUser>.get_Result
	|-Task<SignInResult>.get_Result
	|-Task<IEnumerable<string>>.get_Result
	|-Task<string>.get_Result
	|-Task<object>.get_Result
	|-Task<Task>.get_Result
	|
	|-RVA: 0x2602528 Offset: 0x2602528 VA: 0x2602528
	|-Task<DependencyStatus>.get_Result
	|-Task<Int32Enum>.get_Result
	|
	|-RVA: 0x25FF8EC Offset: 0x25FF8EC VA: 0x25FF8EC
	|-Task<bool>.get_Result
	|
	|-RVA: 0x2600F0C Offset: 0x2600F0C VA: 0x2600F0C
	|-Task<int>.get_Result
	|
	|-RVA: 0x2603B44 Offset: 0x2603B44 VA: 0x2603B44
	|-Task<Nullable<int>>.get_Result
	|
	|-RVA: 0x2606780 Offset: 0x2606780 VA: 0x2606780
	|-Task<TaskExtensions.VoidResult>.get_Result
	|
	|-RVA: 0x2607D9C Offset: 0x2607D9C VA: 0x2607D9C
	|-Task<VoidTaskResult>.get_Result
	*/

	// RVA: -1 Offset: -1
	internal TResult get_ResultOnSuccess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF964 Offset: 0x25FF964 VA: 0x25FF964
	|-Task<bool>.get_ResultOnSuccess
	|
	|-RVA: 0x2600F84 Offset: 0x2600F84 VA: 0x2600F84
	|-Task<int>.get_ResultOnSuccess
	|
	|-RVA: 0x26025A0 Offset: 0x26025A0 VA: 0x26025A0
	|-Task<Int32Enum>.get_ResultOnSuccess
	|
	|-RVA: 0x2603BBC Offset: 0x2603BBC VA: 0x2603BBC
	|-Task<Nullable<int>>.get_ResultOnSuccess
	|
	|-RVA: 0x26051D8 Offset: 0x26051D8 VA: 0x26051D8
	|-Task<object>.get_ResultOnSuccess
	|
	|-RVA: 0x26067F4 Offset: 0x26067F4 VA: 0x26067F4
	|-Task<TaskExtensions.VoidResult>.get_ResultOnSuccess
	|
	|-RVA: 0x2607E10 Offset: 0x2607E10 VA: 0x2607E10
	|-Task<VoidTaskResult>.get_ResultOnSuccess
	*/

	// RVA: -1 Offset: -1
	internal TResult GetResultCore(bool waitCompletionNotification) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF96C Offset: 0x25FF96C VA: 0x25FF96C
	|-Task<bool>.GetResultCore
	|
	|-RVA: 0x2600F8C Offset: 0x2600F8C VA: 0x2600F8C
	|-Task<int>.GetResultCore
	|
	|-RVA: 0x26025A8 Offset: 0x26025A8 VA: 0x26025A8
	|-Task<Int32Enum>.GetResultCore
	|
	|-RVA: 0x2603BC4 Offset: 0x2603BC4 VA: 0x2603BC4
	|-Task<Nullable<int>>.GetResultCore
	|
	|-RVA: 0x26051E0 Offset: 0x26051E0 VA: 0x26051E0
	|-Task<object>.GetResultCore
	|
	|-RVA: 0x26067FC Offset: 0x26067FC VA: 0x26067FC
	|-Task<TaskExtensions.VoidResult>.GetResultCore
	|
	|-RVA: 0x2607E18 Offset: 0x2607E18 VA: 0x2607E18
	|-Task<VoidTaskResult>.GetResultCore
	*/

	// RVA: -1 Offset: -1
	internal bool TrySetException(object exceptionObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FF9E8 Offset: 0x25FF9E8 VA: 0x25FF9E8
	|-Task<bool>.TrySetException
	|
	|-RVA: 0x2601008 Offset: 0x2601008 VA: 0x2601008
	|-Task<int>.TrySetException
	|
	|-RVA: 0x2602624 Offset: 0x2602624 VA: 0x2602624
	|-Task<Int32Enum>.TrySetException
	|
	|-RVA: 0x2603C40 Offset: 0x2603C40 VA: 0x2603C40
	|-Task<Nullable<int>>.TrySetException
	|
	|-RVA: 0x260525C Offset: 0x260525C VA: 0x260525C
	|-Task<object>.TrySetException
	|
	|-RVA: 0x2606878 Offset: 0x2606878 VA: 0x2606878
	|-Task<TaskExtensions.VoidResult>.TrySetException
	|
	|-RVA: 0x2607E94 Offset: 0x2607E94 VA: 0x2607E94
	|-Task<VoidTaskResult>.TrySetException
	*/

	// RVA: -1 Offset: -1
	internal bool TrySetCanceled(CancellationToken tokenToRecord) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FFA60 Offset: 0x25FFA60 VA: 0x25FFA60
	|-Task<bool>.TrySetCanceled
	|
	|-RVA: 0x2601080 Offset: 0x2601080 VA: 0x2601080
	|-Task<int>.TrySetCanceled
	|
	|-RVA: 0x260269C Offset: 0x260269C VA: 0x260269C
	|-Task<Int32Enum>.TrySetCanceled
	|
	|-RVA: 0x2603CB8 Offset: 0x2603CB8 VA: 0x2603CB8
	|-Task<Nullable<int>>.TrySetCanceled
	|
	|-RVA: 0x26052D4 Offset: 0x26052D4 VA: 0x26052D4
	|-Task<object>.TrySetCanceled
	|
	|-RVA: 0x26068F0 Offset: 0x26068F0 VA: 0x26068F0
	|-Task<TaskExtensions.VoidResult>.TrySetCanceled
	|
	|-RVA: 0x2607F0C Offset: 0x2607F0C VA: 0x2607F0C
	|-Task<VoidTaskResult>.TrySetCanceled
	*/

	// RVA: -1 Offset: -1
	internal bool TrySetCanceled(CancellationToken tokenToRecord, object cancellationException) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FFA88 Offset: 0x25FFA88 VA: 0x25FFA88
	|-Task<bool>.TrySetCanceled
	|
	|-RVA: 0x26010A8 Offset: 0x26010A8 VA: 0x26010A8
	|-Task<int>.TrySetCanceled
	|
	|-RVA: 0x26026C4 Offset: 0x26026C4 VA: 0x26026C4
	|-Task<Int32Enum>.TrySetCanceled
	|
	|-RVA: 0x2603CE0 Offset: 0x2603CE0 VA: 0x2603CE0
	|-Task<Nullable<int>>.TrySetCanceled
	|
	|-RVA: 0x26052FC Offset: 0x26052FC VA: 0x26052FC
	|-Task<object>.TrySetCanceled
	|
	|-RVA: 0x2606918 Offset: 0x2606918 VA: 0x2606918
	|-Task<TaskExtensions.VoidResult>.TrySetCanceled
	|
	|-RVA: 0x2607F34 Offset: 0x2607F34 VA: 0x2607F34
	|-Task<VoidTaskResult>.TrySetCanceled
	*/

	// RVA: -1 Offset: -1
	public static TaskFactory<TResult> get_Factory() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2605370 Offset: 0x2605370 VA: 0x2605370
	|-Task<Stream>.get_Factory
	|-Task<WebResponse>.get_Factory
	|-Task<object>.get_Factory
	|
	|-RVA: 0x25FFAFC Offset: 0x25FFAFC VA: 0x25FFAFC
	|-Task<bool>.get_Factory
	|
	|-RVA: 0x260111C Offset: 0x260111C VA: 0x260111C
	|-Task<int>.get_Factory
	|
	|-RVA: 0x2602738 Offset: 0x2602738 VA: 0x2602738
	|-Task<Int32Enum>.get_Factory
	|
	|-RVA: 0x2603D54 Offset: 0x2603D54 VA: 0x2603D54
	|-Task<Nullable<int>>.get_Factory
	|
	|-RVA: 0x260698C Offset: 0x260698C VA: 0x260698C
	|-Task<TaskExtensions.VoidResult>.get_Factory
	|
	|-RVA: 0x2607FA8 Offset: 0x2607FA8 VA: 0x2607FA8
	|-Task<VoidTaskResult>.get_Factory
	*/

	// RVA: -1 Offset: -1 Slot: 19
	internal override void InnerInvoke() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FFBE8 Offset: 0x25FFBE8 VA: 0x25FFBE8
	|-Task<bool>.InnerInvoke
	|
	|-RVA: 0x2601208 Offset: 0x2601208 VA: 0x2601208
	|-Task<int>.InnerInvoke
	|
	|-RVA: 0x2602824 Offset: 0x2602824 VA: 0x2602824
	|-Task<Int32Enum>.InnerInvoke
	|
	|-RVA: 0x2603E40 Offset: 0x2603E40 VA: 0x2603E40
	|-Task<Nullable<int>>.InnerInvoke
	|
	|-RVA: 0x260545C Offset: 0x260545C VA: 0x260545C
	|-Task<object>.InnerInvoke
	|-Task<Task>.InnerInvoke
	|
	|-RVA: 0x2606A78 Offset: 0x2606A78 VA: 0x2606A78
	|-Task<TaskExtensions.VoidResult>.InnerInvoke
	|
	|-RVA: 0x2608094 Offset: 0x2608094 VA: 0x2608094
	|-Task<VoidTaskResult>.InnerInvoke
	*/

	// RVA: -1 Offset: -1
	public TaskAwaiter<TResult> GetAwaiter() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26028E0 Offset: 0x26028E0 VA: 0x26028E0
	|-Task<DependencyStatus>.GetAwaiter
	|-Task<Int32Enum>.GetAwaiter
	|
	|-RVA: 0x2605518 Offset: 0x2605518 VA: 0x2605518
	|-Task<HttpResponseMessage>.GetAwaiter
	|-Task<string>.GetAwaiter
	|-Task<object>.GetAwaiter
	|
	|-RVA: 0x25FFCA8 Offset: 0x25FFCA8 VA: 0x25FFCA8
	|-Task<bool>.GetAwaiter
	|
	|-RVA: 0x26012C4 Offset: 0x26012C4 VA: 0x26012C4
	|-Task<int>.GetAwaiter
	|
	|-RVA: 0x2603EFC Offset: 0x2603EFC VA: 0x2603EFC
	|-Task<Nullable<int>>.GetAwaiter
	|
	|-RVA: 0x2606B34 Offset: 0x2606B34 VA: 0x2606B34
	|-Task<TaskExtensions.VoidResult>.GetAwaiter
	|
	|-RVA: 0x2608150 Offset: 0x2608150 VA: 0x2608150
	|-Task<VoidTaskResult>.GetAwaiter
	*/

	// RVA: -1 Offset: -1
	public ConfiguredTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260551C Offset: 0x260551C VA: 0x260551C
	|-Task<AsyncProtocolResult>.ConfigureAwait
	|-Task<Stream>.ConfigureAwait
	|-Task<HttpResponseMessage>.ConfigureAwait
	|-Task<WebResponse>.ConfigureAwait
	|-Task<object>.ConfigureAwait
	|-Task<Task>.ConfigureAwait
	|
	|-RVA: 0x2603F00 Offset: 0x2603F00 VA: 0x2603F00
	|-Task<Nullable<int>>.ConfigureAwait
	|
	|-RVA: 0x25FFCAC Offset: 0x25FFCAC VA: 0x25FFCAC
	|-Task<bool>.ConfigureAwait
	|
	|-RVA: 0x26012C8 Offset: 0x26012C8 VA: 0x26012C8
	|-Task<int>.ConfigureAwait
	|
	|-RVA: 0x26028E4 Offset: 0x26028E4 VA: 0x26028E4
	|-Task<Int32Enum>.ConfigureAwait
	|
	|-RVA: 0x2606B38 Offset: 0x2606B38 VA: 0x2606B38
	|-Task<TaskExtensions.VoidResult>.ConfigureAwait
	|
	|-RVA: 0x2608154 Offset: 0x2608154 VA: 0x2608154
	|-Task<VoidTaskResult>.ConfigureAwait
	*/

	// RVA: -1 Offset: -1
	public Task ContinueWith(Action<Task<TResult>> continuationAction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260555C Offset: 0x260555C VA: 0x260555C
	|-Task<FetchProvidersResult>.ContinueWith
	|-Task<FirebaseUser>.ContinueWith
	|-Task<SignInResult>.ContinueWith
	|-Task<object>.ContinueWith
	|-Task<string>.ContinueWith
	|
	|-RVA: 0x25FFCEC Offset: 0x25FFCEC VA: 0x25FFCEC
	|-Task<bool>.ContinueWith
	|
	|-RVA: 0x2601308 Offset: 0x2601308 VA: 0x2601308
	|-Task<int>.ContinueWith
	|
	|-RVA: 0x2602924 Offset: 0x2602924 VA: 0x2602924
	|-Task<Int32Enum>.ContinueWith
	|
	|-RVA: 0x2603F40 Offset: 0x2603F40 VA: 0x2603F40
	|-Task<Nullable<int>>.ContinueWith
	|
	|-RVA: 0x2606B78 Offset: 0x2606B78 VA: 0x2606B78
	|-Task<TaskExtensions.VoidResult>.ContinueWith
	|
	|-RVA: 0x2608194 Offset: 0x2608194 VA: 0x2608194
	|-Task<VoidTaskResult>.ContinueWith
	*/

	// RVA: -1 Offset: -1
	public Task ContinueWith(Action<Task<TResult>> continuationAction, CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2605618 Offset: 0x2605618 VA: 0x2605618
	|-Task<FirebaseUser>.ContinueWith
	|-Task<object>.ContinueWith
	|
	|-RVA: 0x25FFDA8 Offset: 0x25FFDA8 VA: 0x25FFDA8
	|-Task<bool>.ContinueWith
	|
	|-RVA: 0x26013C4 Offset: 0x26013C4 VA: 0x26013C4
	|-Task<int>.ContinueWith
	|
	|-RVA: 0x26029E0 Offset: 0x26029E0 VA: 0x26029E0
	|-Task<Int32Enum>.ContinueWith
	|
	|-RVA: 0x2603FFC Offset: 0x2603FFC VA: 0x2603FFC
	|-Task<Nullable<int>>.ContinueWith
	|
	|-RVA: 0x2606C34 Offset: 0x2606C34 VA: 0x2606C34
	|-Task<TaskExtensions.VoidResult>.ContinueWith
	|
	|-RVA: 0x2608250 Offset: 0x2608250 VA: 0x2608250
	|-Task<VoidTaskResult>.ContinueWith
	*/

	// RVA: -1 Offset: -1
	internal Task ContinueWith(Action<Task<TResult>> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25FFE68 Offset: 0x25FFE68 VA: 0x25FFE68
	|-Task<bool>.ContinueWith
	|
	|-RVA: 0x2601484 Offset: 0x2601484 VA: 0x2601484
	|-Task<int>.ContinueWith
	|
	|-RVA: 0x2602AA0 Offset: 0x2602AA0 VA: 0x2602AA0
	|-Task<Int32Enum>.ContinueWith
	|
	|-RVA: 0x26040BC Offset: 0x26040BC VA: 0x26040BC
	|-Task<Nullable<int>>.ContinueWith
	|
	|-RVA: 0x26056D8 Offset: 0x26056D8 VA: 0x26056D8
	|-Task<object>.ContinueWith
	|
	|-RVA: 0x2606CF4 Offset: 0x2606CF4 VA: 0x2606CF4
	|-Task<TaskExtensions.VoidResult>.ContinueWith
	|
	|-RVA: 0x2608310 Offset: 0x2608310 VA: 0x2608310
	|-Task<VoidTaskResult>.ContinueWith
	*/

	// RVA: -1 Offset: -1
	public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1921580 Offset: 0x1921580 VA: 0x1921580
	|-Task<DependencyStatus>.ContinueWith<Task<DependencyStatus>>
	|-Task<Int32Enum>.ContinueWith<object>
	|
	|-RVA: 0x19217C8 Offset: 0x19217C8 VA: 0x19217C8
	|-Task<object>.ContinueWith<object>
	*/

	// RVA: -1 Offset: -1
	internal Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, ref StackCrawlMark stackMark) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1921638 Offset: 0x1921638 VA: 0x1921638
	|-Task<Int32Enum>.ContinueWith<object>
	|
	|-RVA: 0x1921880 Offset: 0x1921880 VA: 0x1921880
	|-Task<object>.ContinueWith<object>
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2600000 Offset: 0x2600000 VA: 0x2600000
	|-Task<bool>..cctor
	|
	|-RVA: 0x260161C Offset: 0x260161C VA: 0x260161C
	|-Task<int>..cctor
	|
	|-RVA: 0x2602C38 Offset: 0x2602C38 VA: 0x2602C38
	|-Task<Int32Enum>..cctor
	|
	|-RVA: 0x2604254 Offset: 0x2604254 VA: 0x2604254
	|-Task<Nullable<int>>..cctor
	|
	|-RVA: 0x2605870 Offset: 0x2605870 VA: 0x2605870
	|-Task<object>..cctor
	|
	|-RVA: 0x2606E8C Offset: 0x2606E8C VA: 0x2606E8C
	|-Task<TaskExtensions.VoidResult>..cctor
	|
	|-RVA: 0x26084A8 Offset: 0x26084A8 VA: 0x26084A8
	|-Task<VoidTaskResult>..cctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD909D8 Offset: 0xD909D8 VA: 0xD909D8
[Serializable]
