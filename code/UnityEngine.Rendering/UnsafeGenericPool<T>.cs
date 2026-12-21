// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310793-310833

public static class UnsafeGenericPool<T> // TypeDefIndex: 5060
{
	// Fields
	private static readonly ObjectPool<T> s_Pool; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E470 Offset: 0x2B2E470 VA: 0x2B2E470
	|-UnsafeGenericPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public static ObjectPool.PooledObject<T> Get(out T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E5C0 Offset: 0x2B2E5C0 VA: 0x2B2E5C0
	|-UnsafeGenericPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public static void Release(T toRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E718 Offset: 0x2B2E718 VA: 0x2B2E718
	|-UnsafeGenericPool<object>.Release
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2E870 Offset: 0x2B2E870 VA: 0x2B2E870
	|-UnsafeGenericPool<object>..cctor
	*/
}

// Namespace: UnityEngine.Rendering
