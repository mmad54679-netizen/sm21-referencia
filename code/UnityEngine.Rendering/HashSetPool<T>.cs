// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310910-310952

public static class HashSetPool<T> // TypeDefIndex: 5063
{
	// Fields
	private static readonly ObjectPool<HashSet<T>> s_Pool; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static HashSet<T> Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252DCE0 Offset: 0x252DCE0 VA: 0x252DCE0
	|-HashSetPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public static ObjectPool.PooledObject<HashSet<T>> Get(out HashSet<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252DE30 Offset: 0x252DE30 VA: 0x252DE30
	|-HashSetPool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public static void Release(HashSet<T> toRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252DF88 Offset: 0x252DF88 VA: 0x252DF88
	|-HashSetPool<object>.Release
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252E0E0 Offset: 0x252E0E0 VA: 0x252E0E0
	|-HashSetPool<object>..cctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF508C Offset: 0xDF508C VA: 0xDF508C
[Serializable]
