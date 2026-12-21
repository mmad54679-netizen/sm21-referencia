// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 228560-228585

public static class TaskExtensions // TypeDefIndex: 3082
{
	// Methods

	[ExtensionAttribute] // RVA: 0xDA6CAC Offset: 0xDA6CAC VA: 0xDA6CAC
	// RVA: 0x2B3EEA8 Offset: 0x2B3EEA8 VA: 0x2B3EEA8
	public static Task Unwrap(Task<Task> task) { }

	[ExtensionAttribute] // RVA: 0xDA6CBC Offset: 0xDA6CBC VA: 0xDA6CBC
	// RVA: -1 Offset: -1
	public static Task<TResult> Unwrap<TResult>(Task<Task<TResult>> task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1923BB8 Offset: 0x1923BB8 VA: 0x1923BB8
	|-TaskExtensions.Unwrap<DependencyStatus>
	|-TaskExtensions.Unwrap<Int32Enum>
	|
	|-RVA: 0x1923AF8 Offset: 0x1923AF8 VA: 0x1923AF8
	|-TaskExtensions.Unwrap<bool>
	|
	|-RVA: 0x1923C78 Offset: 0x1923C78 VA: 0x1923C78
	|-TaskExtensions.Unwrap<object>
	*/
}

// Namespace: 
