// namespace: Firebase.Internal
// kind: class
// source: dump.cs lines 340284-340307

internal static class TaskCompletionSourceCompat<T> // TypeDefIndex: 5697
{
	// Methods

	// RVA: -1 Offset: -1
	private static void SetExceptionInternal(TaskCompletionSource<T> tcs, AggregateException exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204894C Offset: 0x204894C VA: 0x204894C
	|-TaskCompletionSourceCompat<object>.SetExceptionInternal
	*/

	// RVA: -1 Offset: -1
	public static void SetException(TaskCompletionSource<T> tcs, AggregateException exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20489D8 Offset: 0x20489D8 VA: 0x20489D8
	|-TaskCompletionSourceCompat<FirebaseUser>.SetException
	|-TaskCompletionSourceCompat<SignInResult>.SetException
	|-TaskCompletionSourceCompat<object>.SetException
	*/
}

// Namespace: Firebase.Platform
