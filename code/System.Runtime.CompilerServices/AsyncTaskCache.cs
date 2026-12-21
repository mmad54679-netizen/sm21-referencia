// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 95488-95524

internal static class AsyncTaskCache // TypeDefIndex: 1317
{
	// Fields
	internal static readonly Task<bool> TrueTask; // 0x0
	internal static readonly Task<bool> FalseTask; // 0x8
	internal static readonly Task<int>[] Int32Tasks; // 0x10

	// Methods

	// RVA: 0x19F2F1C Offset: 0x19F2F1C VA: 0x19F2F1C
	private static Task<int>[] CreateInt32Tasks() { }

	// RVA: -1 Offset: -1
	internal static Task<TResult> CreateCacheableTask<TResult>(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19223C8 Offset: 0x19223C8 VA: 0x19223C8
	|-AsyncTaskCache.CreateCacheableTask<bool>
	|
	|-RVA: 0x1922438 Offset: 0x1922438 VA: 0x1922438
	|-AsyncTaskCache.CreateCacheableTask<int>
	|
	|-RVA: 0x19224A8 Offset: 0x19224A8 VA: 0x19224A8
	|-AsyncTaskCache.CreateCacheableTask<Nullable<int>>
	|
	|-RVA: 0x1922518 Offset: 0x1922518 VA: 0x1922518
	|-AsyncTaskCache.CreateCacheableTask<object>
	|
	|-RVA: 0x1922588 Offset: 0x1922588 VA: 0x1922588
	|-AsyncTaskCache.CreateCacheableTask<VoidTaskResult>
	*/

	// RVA: 0x19F3024 Offset: 0x19F3024 VA: 0x19F3024
	private static void .cctor() { }
}

// Namespace: System.Runtime.CompilerServices
