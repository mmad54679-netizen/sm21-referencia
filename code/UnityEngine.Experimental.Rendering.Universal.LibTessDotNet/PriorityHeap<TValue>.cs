// namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
// kind: class
// source: dump.cs lines 347450-347539

internal class PriorityHeap<TValue> // TypeDefIndex: 5910
{
	// Fields
	private PriorityHeap.LessOrEqual<TValue> _leq; // 0x0
	private int[] _nodes; // 0x0
	private PriorityHeap.HandleElem<TValue>[] _handles; // 0x0
	private int _size; // 0x0
	private int _max; // 0x0
	private int _freeList; // 0x0
	private bool _initialized; // 0x0

	// Properties
	public bool Empty { get; }

	// Methods

	// RVA: -1 Offset: -1
	public bool get_Empty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25272DC Offset: 0x25272DC VA: 0x25272DC
	|-PriorityHeap<object>.get_Empty
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int initialSize, PriorityHeap.LessOrEqual<TValue> leq) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25272EC Offset: 0x25272EC VA: 0x25272EC
	|-PriorityHeap<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private void FloatDown(int curr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527458 Offset: 0x2527458 VA: 0x2527458
	|-PriorityHeap<object>.FloatDown
	*/

	// RVA: -1 Offset: -1
	private void FloatUp(int curr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527678 Offset: 0x2527678 VA: 0x2527678
	|-PriorityHeap<object>.FloatUp
	*/

	// RVA: -1 Offset: -1
	public void Init() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25277FC Offset: 0x25277FC VA: 0x25277FC
	|-PriorityHeap<object>.Init
	*/

	// RVA: -1 Offset: -1
	public PQHandle Insert(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252785C Offset: 0x252785C VA: 0x252785C
	|-PriorityHeap<object>.Insert
	*/

	// RVA: -1 Offset: -1
	public TValue ExtractMin() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527A70 Offset: 0x2527A70 VA: 0x2527A70
	|-PriorityHeap<object>.ExtractMin
	*/

	// RVA: -1 Offset: -1
	public TValue Minimum() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527BB8 Offset: 0x2527BB8 VA: 0x2527BB8
	|-PriorityHeap<object>.Minimum
	*/

	// RVA: -1 Offset: -1
	public void Remove(PQHandle handle) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2527C14 Offset: 0x2527C14 VA: 0x2527C14
	|-PriorityHeap<object>.Remove
	*/
}

// Namespace: 
