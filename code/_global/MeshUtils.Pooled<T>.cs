// namespace: (global)
// kind: class
// source: dump.cs lines 347224-347286

public abstract class MeshUtils.Pooled<T> // TypeDefIndex: 5904
{
	// Fields
	private static Stack<T> _stack; // 0x0

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Reset();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-MeshUtils.Pooled<object>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public virtual void OnFree() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2526B1C Offset: 0x2526B1C VA: 0x2526B1C
	|-MeshUtils.Pooled<object>.OnFree
	|-MeshUtils.Pooled<MeshUtils.Edge>.OnFree
	|-MeshUtils.Pooled<MeshUtils.Face>.OnFree
	|-MeshUtils.Pooled<MeshUtils.Vertex>.OnFree
	*/

	// RVA: -1 Offset: -1
	public static T Create() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2526B20 Offset: 0x2526B20 VA: 0x2526B20
	|-MeshUtils.Pooled<object>.Create
	|-MeshUtils.Pooled<MeshUtils.Edge>.Create
	|-MeshUtils.Pooled<MeshUtils.Face>.Create
	|-MeshUtils.Pooled<MeshUtils.Vertex>.Create
	*/

	// RVA: -1 Offset: -1
	public void Free() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2526CF0 Offset: 0x2526CF0 VA: 0x2526CF0
	|-MeshUtils.Pooled<object>.Free
	|-MeshUtils.Pooled<Mesh>.Free
	|-MeshUtils.Pooled<MeshUtils.Edge>.Free
	|-MeshUtils.Pooled<MeshUtils.Face>.Free
	|-MeshUtils.Pooled<MeshUtils.Vertex>.Free
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2526E4C Offset: 0x2526E4C VA: 0x2526E4C
	|-MeshUtils.Pooled<object>..ctor
	|-MeshUtils.Pooled<Mesh>..ctor
	|-MeshUtils.Pooled<MeshUtils.Edge>..ctor
	|-MeshUtils.Pooled<MeshUtils.Face>..ctor
	|-MeshUtils.Pooled<MeshUtils.Vertex>..ctor
	*/
}

// Namespace: 
