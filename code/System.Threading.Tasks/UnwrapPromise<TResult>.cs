// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80348-80478

internal sealed class UnwrapPromise<TResult> : Task<TResult>, ITaskCompletionAction // TypeDefIndex: 880
{
	// Fields
	private byte _state; // 0x0
	private readonly bool _lookForOce; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Task outerTask, bool lookForOce) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2608DD4 Offset: 0x2608DD4 VA: 0x2608DD4
	|-UnwrapPromise<bool>..ctor
	|
	|-RVA: 0x2609844 Offset: 0x2609844 VA: 0x2609844
	|-UnwrapPromise<Int32Enum>..ctor
	|
	|-RVA: 0x260A2B4 Offset: 0x260A2B4 VA: 0x260A2B4
	|-UnwrapPromise<object>..ctor
	|
	|-RVA: 0x260AD10 Offset: 0x260AD10 VA: 0x260AD10
	|-UnwrapPromise<TaskExtensions.VoidResult>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 20
	public void Invoke(Task completingTask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2608FB4 Offset: 0x2608FB4 VA: 0x2608FB4
	|-UnwrapPromise<bool>.Invoke
	|
	|-RVA: 0x2609A24 Offset: 0x2609A24 VA: 0x2609A24
	|-UnwrapPromise<Int32Enum>.Invoke
	|
	|-RVA: 0x260A494 Offset: 0x260A494 VA: 0x260A494
	|-UnwrapPromise<object>.Invoke
	|
	|-RVA: 0x260AEF0 Offset: 0x260AEF0 VA: 0x260AEF0
	|-UnwrapPromise<TaskExtensions.VoidResult>.Invoke
	*/

	// RVA: -1 Offset: -1
	private void InvokeCore(Task completingTask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26090DC Offset: 0x26090DC VA: 0x26090DC
	|-UnwrapPromise<bool>.InvokeCore
	|
	|-RVA: 0x2609B4C Offset: 0x2609B4C VA: 0x2609B4C
	|-UnwrapPromise<Int32Enum>.InvokeCore
	|
	|-RVA: 0x260A5BC Offset: 0x260A5BC VA: 0x260A5BC
	|-UnwrapPromise<object>.InvokeCore
	|
	|-RVA: 0x260B018 Offset: 0x260B018 VA: 0x260B018
	|-UnwrapPromise<TaskExtensions.VoidResult>.InvokeCore
	*/

	// RVA: -1 Offset: -1
	private void InvokeCoreAsync(Task completingTask) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x260914C Offset: 0x260914C VA: 0x260914C
	|-UnwrapPromise<bool>.InvokeCoreAsync
	|
	|-RVA: 0x2609BBC Offset: 0x2609BBC VA: 0x2609BBC
	|-UnwrapPromise<Int32Enum>.InvokeCoreAsync
	|
	|-RVA: 0x260A62C Offset: 0x260A62C VA: 0x260A62C
	|-UnwrapPromise<object>.InvokeCoreAsync
	|
	|-RVA: 0x260B088 Offset: 0x260B088 VA: 0x260B088
	|-UnwrapPromise<TaskExtensions.VoidResult>.InvokeCoreAsync
	*/

	// RVA: -1 Offset: -1
	private void ProcessCompletedOuterTask(Task task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2609340 Offset: 0x2609340 VA: 0x2609340
	|-UnwrapPromise<bool>.ProcessCompletedOuterTask
	|
	|-RVA: 0x2609DB0 Offset: 0x2609DB0 VA: 0x2609DB0
	|-UnwrapPromise<Int32Enum>.ProcessCompletedOuterTask
	|
	|-RVA: 0x260A820 Offset: 0x260A820 VA: 0x260A820
	|-UnwrapPromise<object>.ProcessCompletedOuterTask
	|
	|-RVA: 0x260B27C Offset: 0x260B27C VA: 0x260B27C
	|-UnwrapPromise<TaskExtensions.VoidResult>.ProcessCompletedOuterTask
	*/

	// RVA: -1 Offset: -1
	private bool TrySetFromTask(Task task, bool lookForOce) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26094B4 Offset: 0x26094B4 VA: 0x26094B4
	|-UnwrapPromise<bool>.TrySetFromTask
	|
	|-RVA: 0x2609F24 Offset: 0x2609F24 VA: 0x2609F24
	|-UnwrapPromise<Int32Enum>.TrySetFromTask
	|
	|-RVA: 0x260A994 Offset: 0x260A994 VA: 0x260A994
	|-UnwrapPromise<object>.TrySetFromTask
	|
	|-RVA: 0x260B3F0 Offset: 0x260B3F0 VA: 0x260B3F0
	|-UnwrapPromise<TaskExtensions.VoidResult>.TrySetFromTask
	*/

	// RVA: -1 Offset: -1
	private void ProcessInnerTask(Task task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2609794 Offset: 0x2609794 VA: 0x2609794
	|-UnwrapPromise<bool>.ProcessInnerTask
	|
	|-RVA: 0x260A204 Offset: 0x260A204 VA: 0x260A204
	|-UnwrapPromise<Int32Enum>.ProcessInnerTask
	|
	|-RVA: 0x260AC60 Offset: 0x260AC60 VA: 0x260AC60
	|-UnwrapPromise<object>.ProcessInnerTask
	|
	|-RVA: 0x260B6BC Offset: 0x260B6BC VA: 0x260B6BC
	|-UnwrapPromise<TaskExtensions.VoidResult>.ProcessInnerTask
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD90AE0 Offset: 0xD90AE0 VA: 0xD90AE0
[Serializable]
