// namespace: (global)
// kind: struct
// source: dump.cs lines 310726-310751

public struct ObjectPool.PooledObject<T> : IDisposable // TypeDefIndex: 5058
{
	// Fields
	private readonly T m_ToReturn; // 0x0
	private readonly ObjectPool<T> m_Pool; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(T value, ObjectPool<T> pool) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5CAFC Offset: 0xF5CAFC VA: 0xF5CAFC
	|-ObjectPool.PooledObject<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5CB04 Offset: 0xF5CB04 VA: 0xF5CB04
	|-ObjectPool.PooledObject<object>.System.IDisposable.Dispose
	*/
}

// Namespace: UnityEngine.Rendering
