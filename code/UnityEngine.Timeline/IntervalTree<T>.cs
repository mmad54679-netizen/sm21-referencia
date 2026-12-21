// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 350799-350917

internal class IntervalTree<T> // TypeDefIndex: 5979
{
	// Fields
	private const int kMinNodeSize = 10;
	private const int kInvalidNode = -1;
	private const long kCenterUnknown = 9223372036854775807;
	private readonly List<IntervalTree.Entry<T>> m_Entries; // 0x0
	private readonly List<IntervalTreeNode> m_Nodes; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE0366C Offset: 0xE0366C VA: 0xE0366C
	private bool <dirty>k__BackingField; // 0x0

	// Properties
	public bool dirty { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE03D3C Offset: 0xE03D3C VA: 0xE03D3C
	// RVA: -1 Offset: -1
	public bool get_dirty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B32E30 Offset: 0x2B32E30 VA: 0x2B32E30
	|-IntervalTree<object>.get_dirty
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE03D4C Offset: 0xE03D4C VA: 0xE03D4C
	// RVA: -1 Offset: -1
	internal void set_dirty(bool value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B32E38 Offset: 0x2B32E38 VA: 0x2B32E38
	|-IntervalTree<object>.set_dirty
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B32E44 Offset: 0x2B32E44 VA: 0x2B32E44
	|-IntervalTree<object>.Add
	|-IntervalTree<RuntimeElement>.Add
	*/

	// RVA: -1 Offset: -1
	public void IntersectsWith(long value, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B32FCC Offset: 0x2B32FCC VA: 0x2B32FCC
	|-IntervalTree<object>.IntersectsWith
	|-IntervalTree<RuntimeElement>.IntersectsWith
	*/

	// RVA: -1 Offset: -1
	public void IntersectsWithRange(long start, long end, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B33104 Offset: 0x2B33104 VA: 0x2B33104
	|-IntervalTree<object>.IntersectsWithRange
	*/

	// RVA: -1 Offset: -1
	public void UpdateIntervals() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B3324C Offset: 0x2B3324C VA: 0x2B3324C
	|-IntervalTree<object>.UpdateIntervals
	*/

	// RVA: -1 Offset: -1
	private void Query(IntervalTreeNode intervalTreeNode, long value, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B33478 Offset: 0x2B33478 VA: 0x2B33478
	|-IntervalTree<object>.Query
	*/

	// RVA: -1 Offset: -1
	private void QueryRange(IntervalTreeNode intervalTreeNode, long start, long end, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B33670 Offset: 0x2B33670 VA: 0x2B33670
	|-IntervalTree<object>.QueryRange
	*/

	// RVA: -1 Offset: -1
	private void Rebuild() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B33874 Offset: 0x2B33874 VA: 0x2B33874
	|-IntervalTree<object>.Rebuild
	*/

	// RVA: -1 Offset: -1
	private int Rebuild(int start, int end) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B33950 Offset: 0x2B33950 VA: 0x2B33950
	|-IntervalTree<object>.Rebuild
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B33ED0 Offset: 0x2B33ED0 VA: 0x2B33ED0
	|-IntervalTree<object>.Clear
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B33F50 Offset: 0x2B33F50 VA: 0x2B33F50
	|-IntervalTree<object>..ctor
	|-IntervalTree<RuntimeElement>..ctor
	*/
}

// Namespace: 
