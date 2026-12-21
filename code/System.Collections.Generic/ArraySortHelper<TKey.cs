// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 114811-114954

internal class ArraySortHelper<TKey, TValue> // TypeDefIndex: 1481
{
	// Fields
	private static ArraySortHelper<TKey, TValue> s_defaultArraySortHelper; // 0x0

	// Properties
	public static ArraySortHelper<TKey, TValue> Default { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static ArraySortHelper<TKey, TValue> get_Default() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FB0F4 Offset: 0x27FB0F4 VA: 0x27FB0F4
	|-ArraySortHelper<object, object>.get_Default
	|
	|-RVA: 0x27FC6B4 Offset: 0x27FC6B4 VA: 0x27FC6B4
	|-ArraySortHelper<ulong, object>.get_Default
	*/

	// RVA: -1 Offset: -1
	private static ArraySortHelper<TKey, TValue> CreateArraySortHelper() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FB1B0 Offset: 0x27FB1B0 VA: 0x27FB1B0
	|-ArraySortHelper<object, object>.CreateArraySortHelper
	|
	|-RVA: 0x27FC770 Offset: 0x27FC770 VA: 0x27FC770
	|-ArraySortHelper<ulong, object>.CreateArraySortHelper
	*/

	// RVA: -1 Offset: -1
	public void Sort(TKey[] keys, TValue[] values, int index, int length, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FB2C8 Offset: 0x27FB2C8 VA: 0x27FB2C8
	|-ArraySortHelper<object, object>.Sort
	|
	|-RVA: 0x27FC888 Offset: 0x27FC888 VA: 0x27FC888
	|-ArraySortHelper<ulong, object>.Sort
	*/

	// RVA: -1 Offset: -1
	private static void SwapIfGreaterWithItems(TKey[] keys, TValue[] values, IComparer<TKey> comparer, int a, int b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FB488 Offset: 0x27FB488 VA: 0x27FB488
	|-ArraySortHelper<object, object>.SwapIfGreaterWithItems
	|
	|-RVA: 0x27FCA48 Offset: 0x27FCA48 VA: 0x27FCA48
	|-ArraySortHelper<ulong, object>.SwapIfGreaterWithItems
	*/

	// RVA: -1 Offset: -1
	private static void Swap(TKey[] keys, TValue[] values, int i, int j) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FB63C Offset: 0x27FB63C VA: 0x27FB63C
	|-ArraySortHelper<object, object>.Swap
	|
	|-RVA: 0x27FCBFC Offset: 0x27FCBFC VA: 0x27FCBFC
	|-ArraySortHelper<ulong, object>.Swap
	*/

	// RVA: -1 Offset: -1
	internal static void IntrospectiveSort(TKey[] keys, TValue[] values, int left, int length, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FB6E4 Offset: 0x27FB6E4 VA: 0x27FB6E4
	|-ArraySortHelper<object, object>.IntrospectiveSort
	|
	|-RVA: 0x27FCCA4 Offset: 0x27FCCA4 VA: 0x27FCCA4
	|-ArraySortHelper<ulong, object>.IntrospectiveSort
	*/

	// RVA: -1 Offset: -1
	private static void IntroSort(TKey[] keys, TValue[] values, int lo, int hi, int depthLimit, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FB7DC Offset: 0x27FB7DC VA: 0x27FB7DC
	|-ArraySortHelper<object, object>.IntroSort
	|
	|-RVA: 0x27FCD9C Offset: 0x27FCD9C VA: 0x27FCD9C
	|-ArraySortHelper<ulong, object>.IntroSort
	*/

	// RVA: -1 Offset: -1
	private static int PickPivotAndPartition(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FBB98 Offset: 0x27FBB98 VA: 0x27FBB98
	|-ArraySortHelper<object, object>.PickPivotAndPartition
	|
	|-RVA: 0x27FD158 Offset: 0x27FD158 VA: 0x27FD158
	|-ArraySortHelper<ulong, object>.PickPivotAndPartition
	*/

	// RVA: -1 Offset: -1
	private static void Heapsort(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FBFA8 Offset: 0x27FBFA8 VA: 0x27FBFA8
	|-ArraySortHelper<object, object>.Heapsort
	|
	|-RVA: 0x27FD568 Offset: 0x27FD568 VA: 0x27FD568
	|-ArraySortHelper<ulong, object>.Heapsort
	*/

	// RVA: -1 Offset: -1
	private static void DownHeap(TKey[] keys, TValue[] values, int i, int n, int lo, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FC14C Offset: 0x27FC14C VA: 0x27FC14C
	|-ArraySortHelper<object, object>.DownHeap
	|
	|-RVA: 0x27FD70C Offset: 0x27FD70C VA: 0x27FD70C
	|-ArraySortHelper<ulong, object>.DownHeap
	*/

	// RVA: -1 Offset: -1
	private static void InsertionSort(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FC468 Offset: 0x27FC468 VA: 0x27FC468
	|-ArraySortHelper<object, object>.InsertionSort
	|
	|-RVA: 0x27FDA28 Offset: 0x27FDA28 VA: 0x27FDA28
	|-ArraySortHelper<ulong, object>.InsertionSort
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27FC69C Offset: 0x27FC69C VA: 0x27FC69C
	|-ArraySortHelper<object, object>..ctor
	|
	|-RVA: 0x27FDC5C Offset: 0x27FDC5C VA: 0x27FDC5C
	|-ArraySortHelper<ulong, object>..ctor
	*/
}

// Namespace: System.Collections.Generic
