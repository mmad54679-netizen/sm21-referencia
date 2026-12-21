// namespace: System.Runtime.CompilerServices
// kind: struct
// source: dump.cs lines 95997-96062

public struct ConfiguredTaskAwaitable<TResult> // TypeDefIndex: 1336
{
	// Fields
	private readonly ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TResult> m_configuredTaskAwaiter; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Task<TResult> task, bool continueOnCapturedContext) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5ACD8 Offset: 0xF5ACD8 VA: 0xF5ACD8
	|-ConfiguredTaskAwaitable<bool>..ctor
	|
	|-RVA: 0xF5AD2C Offset: 0xF5AD2C VA: 0xF5AD2C
	|-ConfiguredTaskAwaitable<int>..ctor
	|
	|-RVA: 0xF5AD80 Offset: 0xF5AD80 VA: 0xF5AD80
	|-ConfiguredTaskAwaitable<Int32Enum>..ctor
	|
	|-RVA: 0xF5ADD4 Offset: 0xF5ADD4 VA: 0xF5ADD4
	|-ConfiguredTaskAwaitable<Nullable<int>>..ctor
	|
	|-RVA: 0xF5AE28 Offset: 0xF5AE28 VA: 0xF5AE28
	|-ConfiguredTaskAwaitable<object>..ctor
	|
	|-RVA: 0xF5AE7C Offset: 0xF5AE7C VA: 0xF5AE7C
	|-ConfiguredTaskAwaitable<TaskExtensions.VoidResult>..ctor
	|
	|-RVA: 0xF5AED0 Offset: 0xF5AED0 VA: 0xF5AED0
	|-ConfiguredTaskAwaitable<VoidTaskResult>..ctor
	*/

	// RVA: -1 Offset: -1
	public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TResult> GetAwaiter() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5AE70 Offset: 0xF5AE70 VA: 0xF5AE70
	|-ConfiguredTaskAwaitable<AsyncProtocolResult>.GetAwaiter
	|-ConfiguredTaskAwaitable<Stream>.GetAwaiter
	|-ConfiguredTaskAwaitable<HttpResponseMessage>.GetAwaiter
	|-ConfiguredTaskAwaitable<WebResponse>.GetAwaiter
	|-ConfiguredTaskAwaitable<object>.GetAwaiter
	|-ConfiguredTaskAwaitable<Task>.GetAwaiter
	|
	|-RVA: 0xF5AE1C Offset: 0xF5AE1C VA: 0xF5AE1C
	|-ConfiguredTaskAwaitable<Nullable<int>>.GetAwaiter
	|
	|-RVA: 0xF5AD20 Offset: 0xF5AD20 VA: 0xF5AD20
	|-ConfiguredTaskAwaitable<bool>.GetAwaiter
	|
	|-RVA: 0xF5AD74 Offset: 0xF5AD74 VA: 0xF5AD74
	|-ConfiguredTaskAwaitable<int>.GetAwaiter
	|
	|-RVA: 0xF5ADC8 Offset: 0xF5ADC8 VA: 0xF5ADC8
	|-ConfiguredTaskAwaitable<Int32Enum>.GetAwaiter
	|
	|-RVA: 0xF5AEC4 Offset: 0xF5AEC4 VA: 0xF5AEC4
	|-ConfiguredTaskAwaitable<TaskExtensions.VoidResult>.GetAwaiter
	|
	|-RVA: 0xF5AF18 Offset: 0xF5AF18 VA: 0xF5AF18
	|-ConfiguredTaskAwaitable<VoidTaskResult>.GetAwaiter
	*/
}

// Namespace: 
