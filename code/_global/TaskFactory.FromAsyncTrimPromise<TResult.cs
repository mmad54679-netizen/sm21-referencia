// namespace: (global)
// kind: class
// source: dump.cs lines 79287-79354

private sealed class TaskFactory.FromAsyncTrimPromise<TResult, TInstance> : Task<TResult> // TypeDefIndex: 861
{
	// Fields
	internal static readonly AsyncCallback s_completeFromAsyncResult; // 0x0
	private TInstance m_thisRef; // 0x0
	private Func<TInstance, IAsyncResult, TResult> m_endMethod; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C8BF0 Offset: 0x24C8BF0 VA: 0x24C8BF0
	|-TaskFactory.FromAsyncTrimPromise<int, object>..ctor
	|
	|-RVA: 0x24C91F0 Offset: 0x24C91F0 VA: 0x24C91F0
	|-TaskFactory.FromAsyncTrimPromise<object, object>..ctor
	|
	|-RVA: 0x24C97F0 Offset: 0x24C97F0 VA: 0x24C97F0
	|-TaskFactory.FromAsyncTrimPromise<VoidTaskResult, object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal static void CompleteFromAsyncResult(IAsyncResult asyncResult) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C8CB8 Offset: 0x24C8CB8 VA: 0x24C8CB8
	|-TaskFactory.FromAsyncTrimPromise<int, object>.CompleteFromAsyncResult
	|
	|-RVA: 0x24C92B8 Offset: 0x24C92B8 VA: 0x24C92B8
	|-TaskFactory.FromAsyncTrimPromise<object, object>.CompleteFromAsyncResult
	|
	|-RVA: 0x24C98B8 Offset: 0x24C98B8 VA: 0x24C98B8
	|-TaskFactory.FromAsyncTrimPromise<VoidTaskResult, object>.CompleteFromAsyncResult
	*/

	// RVA: -1 Offset: -1
	internal void Complete(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod, IAsyncResult asyncResult, bool requiresSynchronization) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C8F48 Offset: 0x24C8F48 VA: 0x24C8F48
	|-TaskFactory.FromAsyncTrimPromise<int, object>.Complete
	|
	|-RVA: 0x24C9548 Offset: 0x24C9548 VA: 0x24C9548
	|-TaskFactory.FromAsyncTrimPromise<object, object>.Complete
	|
	|-RVA: 0x24C9B48 Offset: 0x24C9B48 VA: 0x24C9B48
	|-TaskFactory.FromAsyncTrimPromise<VoidTaskResult, object>.Complete
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C9134 Offset: 0x24C9134 VA: 0x24C9134
	|-TaskFactory.FromAsyncTrimPromise<int, object>..cctor
	|
	|-RVA: 0x24C9734 Offset: 0x24C9734 VA: 0x24C9734
	|-TaskFactory.FromAsyncTrimPromise<object, object>..cctor
	|
	|-RVA: 0x24C9D38 Offset: 0x24C9D38 VA: 0x24C9D38
	|-TaskFactory.FromAsyncTrimPromise<VoidTaskResult, object>..cctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD909E8 Offset: 0xD909E8 VA: 0xD909E8
