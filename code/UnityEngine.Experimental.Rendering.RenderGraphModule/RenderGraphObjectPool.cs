// namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
// kind: class
// source: dump.cs lines 309589-309635

public sealed class RenderGraphObjectPool // TypeDefIndex: 5028
{
	// Fields
	private Dictionary<ValueTuple<Type, int>, Stack<object>> m_ArrayPool; // 0x10
	private List<ValueTuple<object, ValueTuple<Type, int>>> m_AllocatedArrays; // 0x18
	private List<MaterialPropertyBlock> m_AllocatedMaterialPropertyBlocks; // 0x20

	// Methods

	// RVA: 0x1BDD304 Offset: 0x1BDD304 VA: 0x1BDD304
	internal void .ctor() { }

	// RVA: -1 Offset: -1
	public T[] GetTempArray<T>(int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5B678 Offset: 0x1F5B678 VA: 0x1F5B678
	|-RenderGraphObjectPool.GetTempArray<object>
	|
	|-RVA: 0x1F5B924 Offset: 0x1F5B924 VA: 0x1F5B924
	|-RenderGraphObjectPool.GetTempArray<RenderTargetIdentifier>
	*/

	// RVA: 0x1BE13A4 Offset: 0x1BE13A4 VA: 0x1BE13A4
	public MaterialPropertyBlock GetTempMaterialPropertyBlock() { }

	// RVA: 0x1BDF754 Offset: 0x1BDF754 VA: 0x1BDF754
	internal void ReleaseAllTempAlloc() { }

	// RVA: -1 Offset: -1
	internal T Get<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724168 Offset: 0x1724168 VA: 0x1724168
	|-RenderGraphObjectPool.Get<object>
	*/

	// RVA: -1 Offset: -1
	internal void Release<T>(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1939B38 Offset: 0x1939B38 VA: 0x1939B38
	|-RenderGraphObjectPool.Release<object>
	*/
}

// Namespace: 
