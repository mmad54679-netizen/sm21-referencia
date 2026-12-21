// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310752-310792

public static class GenericPool<T> // TypeDefIndex: 5059
{
	// Fields
	private static readonly ObjectPool<T> s_Pool; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252D6E4 Offset: 0x252D6E4 VA: 0x252D6E4
	|-GenericPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public static ObjectPool.PooledObject<T> Get(out T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252D834 Offset: 0x252D834 VA: 0x252D834
	|-GenericPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public static void Release(T toRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252D98C Offset: 0x252D98C VA: 0x252D98C
	|-GenericPool<object>.Release
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252DAE4 Offset: 0x252DAE4 VA: 0x252DAE4
	|-GenericPool<object>..cctor
	*/
}

// Namespace: UnityEngine.Rendering
