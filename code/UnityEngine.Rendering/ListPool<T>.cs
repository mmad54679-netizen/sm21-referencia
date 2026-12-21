// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310834-310876

public static class ListPool<T> // TypeDefIndex: 5061
{
	// Fields
	private static readonly ObjectPool<List<T>> s_Pool; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static List<T> Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252E91C Offset: 0x252E91C VA: 0x252E91C
	|-ListPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public static ObjectPool.PooledObject<List<T>> Get(out List<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252EA6C Offset: 0x252EA6C VA: 0x252EA6C
	|-ListPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public static void Release(List<T> toRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252EBC4 Offset: 0x252EBC4 VA: 0x252EBC4
	|-ListPool<object>.Release
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252ED1C Offset: 0x252ED1C VA: 0x252ED1C
	|-ListPool<object>..cctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF507C Offset: 0xDF507C VA: 0xDF507C
[Serializable]
