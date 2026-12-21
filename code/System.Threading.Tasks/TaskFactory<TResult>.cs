// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 79101-79286

public class TaskFactory<TResult> // TypeDefIndex: 860
{
	// Fields
	private CancellationToken m_defaultCancellationToken; // 0x0
	private TaskScheduler m_defaultScheduler; // 0x0
	private TaskCreationOptions m_defaultCreationOptions; // 0x0
	private TaskContinuationOptions m_defaultContinuationOptions; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C9DF4 Offset: 0x24C9DF4 VA: 0x24C9DF4
	|-TaskFactory<bool>..ctor
	|
	|-RVA: 0x24CAB04 Offset: 0x24CAB04 VA: 0x24CAB04
	|-TaskFactory<int>..ctor
	|
	|-RVA: 0x24CB810 Offset: 0x24CB810 VA: 0x24CB810
	|-TaskFactory<Int32Enum>..ctor
	|
	|-RVA: 0x24CC51C Offset: 0x24CC51C VA: 0x24CC51C
	|-TaskFactory<Nullable<int>>..ctor
	|
	|-RVA: 0x24CD228 Offset: 0x24CD228 VA: 0x24CD228
	|-TaskFactory<object>..ctor
	|
	|-RVA: 0x24CDF34 Offset: 0x24CDF34 VA: 0x24CDF34
	|-TaskFactory<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x24CEC44 Offset: 0x24CEC44 VA: 0x24CEC44
	|-TaskFactory<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C9E28 Offset: 0x24C9E28 VA: 0x24C9E28
	|-TaskFactory<bool>..ctor
	|
	|-RVA: 0x24CAB38 Offset: 0x24CAB38 VA: 0x24CAB38
	|-TaskFactory<int>..ctor
	|
	|-RVA: 0x24CB844 Offset: 0x24CB844 VA: 0x24CB844
	|-TaskFactory<Int32Enum>..ctor
	|
	|-RVA: 0x24CC550 Offset: 0x24CC550 VA: 0x24CC550
	|-TaskFactory<Nullable<int>>..ctor
	|
	|-RVA: 0x24CD25C Offset: 0x24CD25C VA: 0x24CD25C
	|-TaskFactory<object>..ctor
	|
	|-RVA: 0x24CDF68 Offset: 0x24CDF68 VA: 0x24CDF68
	|-TaskFactory<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0x24CEC78 Offset: 0x24CEC78 VA: 0x24CEC78
	|-TaskFactory<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> StartNew(Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C9E94 Offset: 0x24C9E94 VA: 0x24C9E94
	|-TaskFactory<bool>.StartNew
	|
	|-RVA: 0x24CABA4 Offset: 0x24CABA4 VA: 0x24CABA4
	|-TaskFactory<int>.StartNew
	|
	|-RVA: 0x24CB8B0 Offset: 0x24CB8B0 VA: 0x24CB8B0
	|-TaskFactory<Int32Enum>.StartNew
	|
	|-RVA: 0x24CC5BC Offset: 0x24CC5BC VA: 0x24CC5BC
	|-TaskFactory<Nullable<int>>.StartNew
	|
	|-RVA: 0x24CD2C8 Offset: 0x24CD2C8 VA: 0x24CD2C8
	|-TaskFactory<object>.StartNew
	|
	|-RVA: 0x24CDFD4 Offset: 0x24CDFD4 VA: 0x24CDFD4
	|-TaskFactory<TaskExtensions.VoidResult>.StartNew
	|
	|-RVA: 0x24CECE4 Offset: 0x24CECE4 VA: 0x24CECE4
	|-TaskFactory<VoidTaskResult>.StartNew
	*/

	// RVA: -1 Offset: -1
	private static void FromAsyncCoreLogic(IAsyncResult iar, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, Task<TResult> promise, bool requiresSynchronization) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C9FD0 Offset: 0x24C9FD0 VA: 0x24C9FD0
	|-TaskFactory<bool>.FromAsyncCoreLogic
	|
	|-RVA: 0x24CACE0 Offset: 0x24CACE0 VA: 0x24CACE0
	|-TaskFactory<int>.FromAsyncCoreLogic
	|
	|-RVA: 0x24CB9EC Offset: 0x24CB9EC VA: 0x24CB9EC
	|-TaskFactory<Int32Enum>.FromAsyncCoreLogic
	|
	|-RVA: 0x24CC6F8 Offset: 0x24CC6F8 VA: 0x24CC6F8
	|-TaskFactory<Nullable<int>>.FromAsyncCoreLogic
	|
	|-RVA: 0x24CD404 Offset: 0x24CD404 VA: 0x24CD404
	|-TaskFactory<object>.FromAsyncCoreLogic
	|
	|-RVA: 0x24CE110 Offset: 0x24CE110 VA: 0x24CE110
	|-TaskFactory<TaskExtensions.VoidResult>.FromAsyncCoreLogic
	|
	|-RVA: 0x24CEE20 Offset: 0x24CEE20 VA: 0x24CEE20
	|-TaskFactory<VoidTaskResult>.FromAsyncCoreLogic
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> FromAsync(Func<AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endMethod, object state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24CD82C Offset: 0x24CD82C VA: 0x24CD82C
	|-TaskFactory<Stream>.FromAsync
	|-TaskFactory<WebResponse>.FromAsync
	|-TaskFactory<object>.FromAsync
	|
	|-RVA: 0x24CA3FC Offset: 0x24CA3FC VA: 0x24CA3FC
	|-TaskFactory<bool>.FromAsync
	|
	|-RVA: 0x24CB108 Offset: 0x24CB108 VA: 0x24CB108
	|-TaskFactory<int>.FromAsync
	|
	|-RVA: 0x24CBE14 Offset: 0x24CBE14 VA: 0x24CBE14
	|-TaskFactory<Int32Enum>.FromAsync
	|
	|-RVA: 0x24CCB20 Offset: 0x24CCB20 VA: 0x24CCB20
	|-TaskFactory<Nullable<int>>.FromAsync
	|
	|-RVA: 0x24CE53C Offset: 0x24CE53C VA: 0x24CE53C
	|-TaskFactory<TaskExtensions.VoidResult>.FromAsync
	|
	|-RVA: 0x24CF24C Offset: 0x24CF24C VA: 0x24CF24C
	|-TaskFactory<VoidTaskResult>.FromAsync
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> FromAsyncImpl(Func<AsyncCallback, object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, object state, TaskCreationOptions creationOptions) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24CA420 Offset: 0x24CA420 VA: 0x24CA420
	|-TaskFactory<bool>.FromAsyncImpl
	|
	|-RVA: 0x24CB12C Offset: 0x24CB12C VA: 0x24CB12C
	|-TaskFactory<int>.FromAsyncImpl
	|
	|-RVA: 0x24CBE38 Offset: 0x24CBE38 VA: 0x24CBE38
	|-TaskFactory<Int32Enum>.FromAsyncImpl
	|
	|-RVA: 0x24CCB44 Offset: 0x24CCB44 VA: 0x24CCB44
	|-TaskFactory<Nullable<int>>.FromAsyncImpl
	|
	|-RVA: 0x24CD850 Offset: 0x24CD850 VA: 0x24CD850
	|-TaskFactory<object>.FromAsyncImpl
	|
	|-RVA: 0x24CE560 Offset: 0x24CE560 VA: 0x24CE560
	|-TaskFactory<TaskExtensions.VoidResult>.FromAsyncImpl
	|
	|-RVA: 0x24CF270 Offset: 0x24CF270 VA: 0x24CF270
	|-TaskFactory<VoidTaskResult>.FromAsyncImpl
	*/

	// RVA: -1 Offset: -1
	internal static Task<TResult> FromAsyncTrim<TInstance, TArgs>(TInstance thisRef, TArgs args, Func<TInstance, TArgs, AsyncCallback, object, IAsyncResult> beginMethod, Func<TInstance, IAsyncResult, TResult> endMethod) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1923FF8 Offset: 0x1923FF8 VA: 0x1923FF8
	|-TaskFactory<int>.FromAsyncTrim<Stream, Stream.ReadWriteParameters>
	|-TaskFactory<int>.FromAsyncTrim<object, Stream.ReadWriteParameters>
	|
	|-RVA: 0x19241F0 Offset: 0x19241F0 VA: 0x19241F0
	|-TaskFactory<object>.FromAsyncTrim<object, object>
	|
	|-RVA: 0x19243E0 Offset: 0x19243E0 VA: 0x19243E0
	|-TaskFactory<VoidTaskResult>.FromAsyncTrim<Stream, Stream.ReadWriteParameters>
	|-TaskFactory<VoidTaskResult>.FromAsyncTrim<object, Stream.ReadWriteParameters>
	*/
}

// Namespace: 
