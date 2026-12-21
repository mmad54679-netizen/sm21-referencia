// namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
// kind: class
// source: dump.cs lines 347597-347684

internal class PriorityQueue<TValue> // TypeDefIndex: 5913
{
	// Fields
	private PriorityHeap.LessOrEqual<TValue> _leq; // 0x0
	private PriorityHeap<TValue> _heap; // 0x0
	private TValue[] _keys; // 0x0
	private int[] _order; // 0x0
	private int _size; // 0x0
	private int _max; // 0x0
	private bool _initialized; // 0x0

	// Properties
	public bool Empty { get; }

	// Methods

	// RVA: -1 Offset: -1
	public bool get_Empty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527E2C Offset: 0x2527E2C VA: 0x2527E2C
	|-PriorityQueue<object>.get_Empty
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int initialSize, PriorityHeap.LessOrEqual<TValue> leq) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527E64 Offset: 0x2527E64 VA: 0x2527E64
	|-PriorityQueue<object>..ctor
	|-PriorityQueue<MeshUtils.Vertex>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void Swap(ref int a, ref int b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527F2C Offset: 0x2527F2C VA: 0x2527F2C
	|-PriorityQueue<object>.Swap
	*/

	// RVA: -1 Offset: -1
	public void Init() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527F40 Offset: 0x2527F40 VA: 0x2527F40
	|-PriorityQueue<object>.Init
	|-PriorityQueue<MeshUtils.Vertex>.Init
	*/

	// RVA: -1 Offset: -1
	public PQHandle Insert(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2528544 Offset: 0x2528544 VA: 0x2528544
	|-PriorityQueue<object>.Insert
	|-PriorityQueue<MeshUtils.Vertex>.Insert
	*/

	// RVA: -1 Offset: -1
	public TValue ExtractMin() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252860C Offset: 0x252860C VA: 0x252860C
	|-PriorityQueue<object>.ExtractMin
	|-PriorityQueue<MeshUtils.Vertex>.ExtractMin
	*/

	// RVA: -1 Offset: -1
	public TValue Minimum() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252876C Offset: 0x252876C VA: 0x252876C
	|-PriorityQueue<object>.Minimum
	|-PriorityQueue<MeshUtils.Vertex>.Minimum
	*/

	// RVA: -1 Offset: -1
	public void Remove(PQHandle handle) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2528884 Offset: 0x2528884 VA: 0x2528884
	|-PriorityQueue<object>.Remove
	|-PriorityQueue<MeshUtils.Vertex>.Remove
	*/
}

// Namespace: 
