// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80559-80755

public class TaskCompletionSource<TResult> // TypeDefIndex: 883
{
	// Fields
	private readonly Task<TResult> m_task; // 0x0

	// Properties
	public Task<TResult> Task { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C8048 Offset: 0x24C8048 VA: 0x24C8048
	|-TaskCompletionSource<Credential>..ctor
	|-TaskCompletionSource<FetchProvidersResult>..ctor
	|-TaskCompletionSource<FirebaseUser>..ctor
	|-TaskCompletionSource<SignInResult>..ctor
	|-TaskCompletionSource<IEnumerable<string>>..ctor
	|-TaskCompletionSource<HttpResponseMessage>..ctor
	|-TaskCompletionSource<object>..ctor
	|-TaskCompletionSource<string>..ctor
	|
	|-RVA: 0x24C748C Offset: 0x24C748C VA: 0x24C748C
	|-TaskCompletionSource<bool>..ctor
	|
	|-RVA: 0x24C7A6C Offset: 0x24C7A6C VA: 0x24C7A6C
	|-TaskCompletionSource<int>..ctor
	*/

	// RVA: -1 Offset: -1
	public Task<TResult> get_Task() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C80C0 Offset: 0x24C80C0 VA: 0x24C80C0
	|-TaskCompletionSource<Credential>.get_Task
	|-TaskCompletionSource<FetchProvidersResult>.get_Task
	|-TaskCompletionSource<FirebaseUser>.get_Task
	|-TaskCompletionSource<SignInResult>.get_Task
	|-TaskCompletionSource<IEnumerable<string>>.get_Task
	|-TaskCompletionSource<HttpResponseMessage>.get_Task
	|-TaskCompletionSource<string>.get_Task
	|-TaskCompletionSource<object>.get_Task
	|
	|-RVA: 0x24C7504 Offset: 0x24C7504 VA: 0x24C7504
	|-TaskCompletionSource<bool>.get_Task
	|
	|-RVA: 0x24C7AE4 Offset: 0x24C7AE4 VA: 0x24C7AE4
	|-TaskCompletionSource<int>.get_Task
	*/

	// RVA: -1 Offset: -1
	private void SpinUntilCompleted() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C750C Offset: 0x24C750C VA: 0x24C750C
	|-TaskCompletionSource<bool>.SpinUntilCompleted
	|
	|-RVA: 0x24C7AEC Offset: 0x24C7AEC VA: 0x24C7AEC
	|-TaskCompletionSource<int>.SpinUntilCompleted
	|
	|-RVA: 0x24C80C8 Offset: 0x24C80C8 VA: 0x24C80C8
	|-TaskCompletionSource<object>.SpinUntilCompleted
	*/

	// RVA: -1 Offset: -1
	public bool TrySetException(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C7558 Offset: 0x24C7558 VA: 0x24C7558
	|-TaskCompletionSource<bool>.TrySetException
	|
	|-RVA: 0x24C7B38 Offset: 0x24C7B38 VA: 0x24C7B38
	|-TaskCompletionSource<int>.TrySetException
	|
	|-RVA: 0x24C8114 Offset: 0x24C8114 VA: 0x24C8114
	|-TaskCompletionSource<object>.TrySetException
	*/

	// RVA: -1 Offset: -1
	public void SetException(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C8200 Offset: 0x24C8200 VA: 0x24C8200
	|-TaskCompletionSource<Credential>.SetException
	|-TaskCompletionSource<FetchProvidersResult>.SetException
	|-TaskCompletionSource<FirebaseUser>.SetException
	|-TaskCompletionSource<SignInResult>.SetException
	|-TaskCompletionSource<object>.SetException
	|-TaskCompletionSource<string>.SetException
	|
	|-RVA: 0x24C7644 Offset: 0x24C7644 VA: 0x24C7644
	|-TaskCompletionSource<bool>.SetException
	|
	|-RVA: 0x24C7C24 Offset: 0x24C7C24 VA: 0x24C7C24
	|-TaskCompletionSource<int>.SetException
	*/

	// RVA: -1 Offset: -1
	public bool TrySetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C774C Offset: 0x24C774C VA: 0x24C774C
	|-TaskCompletionSource<bool>.TrySetResult
	|
	|-RVA: 0x24C7D2C Offset: 0x24C7D2C VA: 0x24C7D2C
	|-TaskCompletionSource<int>.TrySetResult
	|
	|-RVA: 0x24C8308 Offset: 0x24C8308 VA: 0x24C8308
	|-TaskCompletionSource<object>.TrySetResult
	*/

	// RVA: -1 Offset: -1
	public void SetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C8388 Offset: 0x24C8388 VA: 0x24C8388
	|-TaskCompletionSource<Credential>.SetResult
	|-TaskCompletionSource<FetchProvidersResult>.SetResult
	|-TaskCompletionSource<FirebaseUser>.SetResult
	|-TaskCompletionSource<SignInResult>.SetResult
	|-TaskCompletionSource<IEnumerable<string>>.SetResult
	|-TaskCompletionSource<object>.SetResult
	|-TaskCompletionSource<string>.SetResult
	|
	|-RVA: 0x24C77D0 Offset: 0x24C77D0 VA: 0x24C77D0
	|-TaskCompletionSource<bool>.SetResult
	|
	|-RVA: 0x24C7DAC Offset: 0x24C7DAC VA: 0x24C7DAC
	|-TaskCompletionSource<int>.SetResult
	*/

	// RVA: -1 Offset: -1
	public bool TrySetCanceled() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C7898 Offset: 0x24C7898 VA: 0x24C7898
	|-TaskCompletionSource<bool>.TrySetCanceled
	|
	|-RVA: 0x24C7E74 Offset: 0x24C7E74 VA: 0x24C7E74
	|-TaskCompletionSource<int>.TrySetCanceled
	|
	|-RVA: 0x24C8450 Offset: 0x24C8450 VA: 0x24C8450
	|-TaskCompletionSource<object>.TrySetCanceled
	*/

	// RVA: -1 Offset: -1
	public bool TrySetCanceled(CancellationToken cancellationToken) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C78C0 Offset: 0x24C78C0 VA: 0x24C78C0
	|-TaskCompletionSource<bool>.TrySetCanceled
	|
	|-RVA: 0x24C7E9C Offset: 0x24C7E9C VA: 0x24C7E9C
	|-TaskCompletionSource<int>.TrySetCanceled
	|
	|-RVA: 0x24C8478 Offset: 0x24C8478 VA: 0x24C8478
	|-TaskCompletionSource<object>.TrySetCanceled
	*/

	// RVA: -1 Offset: -1
	public void SetCanceled() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C84F8 Offset: 0x24C84F8 VA: 0x24C84F8
	|-TaskCompletionSource<Credential>.SetCanceled
	|-TaskCompletionSource<FetchProvidersResult>.SetCanceled
	|-TaskCompletionSource<FirebaseUser>.SetCanceled
	|-TaskCompletionSource<SignInResult>.SetCanceled
	|-TaskCompletionSource<HttpResponseMessage>.SetCanceled
	|-TaskCompletionSource<object>.SetCanceled
	|-TaskCompletionSource<string>.SetCanceled
	|
	|-RVA: 0x24C7940 Offset: 0x24C7940 VA: 0x24C7940
	|-TaskCompletionSource<bool>.SetCanceled
	|
	|-RVA: 0x24C7F1C Offset: 0x24C7F1C VA: 0x24C7F1C
	|-TaskCompletionSource<int>.SetCanceled
	*/

	// RVA: -1 Offset: -1
	public void SetException(AggregateException ) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C7A00 Offset: 0x24C7A00 VA: 0x24C7A00
	|-TaskCompletionSource<bool>.SetException
	|
	|-RVA: 0x24C7FDC Offset: 0x24C7FDC VA: 0x24C7FDC
	|-TaskCompletionSource<int>.SetException
	|
	|-RVA: 0x24C85B8 Offset: 0x24C85B8 VA: 0x24C85B8
	|-TaskCompletionSource<object>.SetException
	*/
}

// Namespace: System.Threading.Tasks
