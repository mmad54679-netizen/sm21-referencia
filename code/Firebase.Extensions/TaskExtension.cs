// namespace: Firebase.Extensions
// kind: class
// source: dump.cs lines 366421-366459

public static class TaskExtension // TypeDefIndex: 6472
{
	// Methods

	[ExtensionAttribute] // RVA: 0xE10C74 Offset: 0xE10C74 VA: 0xE10C74
	// RVA: 0x2BCFCD0 Offset: 0x2BCFCD0 VA: 0x2BCFCD0
	public static Task ContinueWithOnMainThread(Task task, Action<Task> continuation) { }

	[ExtensionAttribute] // RVA: 0xE10C84 Offset: 0xE10C84 VA: 0xE10C84
	// RVA: -1 Offset: -1
	public static Task ContinueWithOnMainThread<T>(Task<T> task, Action<Task<T>> continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192148C Offset: 0x192148C VA: 0x192148C
	|-TaskExtension.ContinueWithOnMainThread<FirebaseUser>
	|-TaskExtension.ContinueWithOnMainThread<SignInResult>
	|-TaskExtension.ContinueWithOnMainThread<IEnumerable<string>>
	|-TaskExtension.ContinueWithOnMainThread<object>
	|-TaskExtension.ContinueWithOnMainThread<string>
	|
	|-RVA: 0x1921398 Offset: 0x1921398 VA: 0x1921398
	|-TaskExtension.ContinueWithOnMainThread<DependencyStatus>
	|-TaskExtension.ContinueWithOnMainThread<Int32Enum>
	*/

	[ExtensionAttribute] // RVA: 0xE10C94 Offset: 0xE10C94 VA: 0xE10C94
	// RVA: -1 Offset: -1
	public static Task<TResult> ContinueWithOnMainThread<TResult, T>(Task<T> task, Func<Task<T>, TResult> continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1922068 Offset: 0x1922068 VA: 0x1922068
	|-TaskExtension.ContinueWithOnMainThread<Task, Credential>
	|-TaskExtension.ContinueWithOnMainThread<Task, FirebaseUser>
	|-TaskExtension.ContinueWithOnMainThread<object, object>
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE10C44 Offset: 0xE10C44 VA: 0xE10C44
