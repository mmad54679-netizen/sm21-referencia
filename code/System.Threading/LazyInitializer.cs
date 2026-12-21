// namespace: System.Threading
// kind: class
// source: dump.cs lines 75807-75833

public static class LazyInitializer // TypeDefIndex: 779
{
	// Methods

	// RVA: -1 Offset: -1
	public static T EnsureInitialized<T>(ref T target, Func<T> valueFactory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x172326C Offset: 0x172326C VA: 0x172326C
	|-LazyInitializer.EnsureInitialized<object>
	|-LazyInitializer.EnsureInitialized<ManualResetEvent>
	|-LazyInitializer.EnsureInitialized<SemaphoreSlim>
	|-LazyInitializer.EnsureInitialized<Task.ContingentProperties>
	*/

	// RVA: -1 Offset: -1
	private static T EnsureInitializedCore<T>(ref T target, Func<T> valueFactory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17232CC Offset: 0x17232CC VA: 0x17232CC
	|-LazyInitializer.EnsureInitializedCore<object>
	*/
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD90498 Offset: 0xD90498 VA: 0xD90498
[DebuggerDisplayAttribute] // RVA: 0xD90498 Offset: 0xD90498 VA: 0xD90498
