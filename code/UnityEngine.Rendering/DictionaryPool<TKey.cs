// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310986-311028

public static class DictionaryPool<TKey, TValue> // TypeDefIndex: 5065
{
	// Fields
	private static readonly ObjectPool<Dictionary<TKey, TValue>> s_Pool; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public static Dictionary<TKey, TValue> Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252C614 Offset: 0x252C614 VA: 0x252C614
	|-DictionaryPool<object, object>.Get
	*/

	// RVA: -1 Offset: -1
	public static ObjectPool.PooledObject<Dictionary<TKey, TValue>> Get(out Dictionary<TKey, TValue> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252C764 Offset: 0x252C764 VA: 0x252C764
	|-DictionaryPool<object, object>.Get
	*/

	// RVA: -1 Offset: -1
	public static void Release(Dictionary<TKey, TValue> toRelease) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252C8BC Offset: 0x252C8BC VA: 0x252C8BC
	|-DictionaryPool<object, object>.Release
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252CA14 Offset: 0x252CA14 VA: 0x252CA14
	|-DictionaryPool<object, object>..cctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF509C Offset: 0xDF509C VA: 0xDF509C
[Serializable]
