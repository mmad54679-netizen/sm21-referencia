// namespace: (global)
// kind: class
// source: dump.cs lines 309636-309691

private class RenderGraphObjectPool.SharedObjectPool<T> // TypeDefIndex: 5029
{
	// Fields
	private Stack<T> m_Pool; // 0x0
	private static readonly Lazy<RenderGraphObjectPool.SharedObjectPool<T>> s_Instance; // 0x0

	// Properties
	public static RenderGraphObjectPool.SharedObjectPool<T> sharedPool { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25260F0 Offset: 0x25260F0 VA: 0x25260F0
	|-RenderGraphObjectPool.SharedObjectPool<object>.Get
	|-RenderGraphObjectPool.SharedObjectPool<MaterialPropertyBlock>.Get
	*/

	// RVA: -1 Offset: -1
	public void Release(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2526168 Offset: 0x2526168 VA: 0x2526168
	|-RenderGraphObjectPool.SharedObjectPool<object>.Release
	|-RenderGraphObjectPool.SharedObjectPool<MaterialPropertyBlock>.Release
	*/

	// RVA: -1 Offset: -1
	public static RenderGraphObjectPool.SharedObjectPool<T> get_sharedPool() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2526190 Offset: 0x2526190 VA: 0x2526190
	|-RenderGraphObjectPool.SharedObjectPool<object>.get_sharedPool
	|-RenderGraphObjectPool.SharedObjectPool<MaterialPropertyBlock>.get_sharedPool
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25262E0 Offset: 0x25262E0 VA: 0x25262E0
	|-RenderGraphObjectPool.SharedObjectPool<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2526358 Offset: 0x2526358 VA: 0x2526358
	|-RenderGraphObjectPool.SharedObjectPool<object>..cctor
	*/
}

// Namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
