// namespace: (global)
// kind: struct
// source: dump.cs lines 35403-35443

private struct Array.SorterGenericArray // TypeDefIndex: 119
{
	// Fields
	private Array keys; // 0x0
	private Array items; // 0x8
	private IComparer comparer; // 0x10

	// Methods

	// RVA: 0xF4AD18 Offset: 0xF4AD18 VA: 0xF4AD18
	internal void .ctor(Array keys, Array items, IComparer comparer) { }

	// RVA: 0xF4AD20 Offset: 0xF4AD20 VA: 0xF4AD20
	internal void SwapIfGreaterWithItems(int a, int b) { }

	// RVA: 0xF4AD28 Offset: 0xF4AD28 VA: 0xF4AD28
	private void Swap(int i, int j) { }

	// RVA: 0xF4AD30 Offset: 0xF4AD30 VA: 0xF4AD30
	internal void Sort(int left, int length) { }

	// RVA: 0xF4AD38 Offset: 0xF4AD38 VA: 0xF4AD38
	private void IntrospectiveSort(int left, int length) { }

	// RVA: 0xF4AD40 Offset: 0xF4AD40 VA: 0xF4AD40
	private void IntroSort(int lo, int hi, int depthLimit) { }

	// RVA: 0xF4AD48 Offset: 0xF4AD48 VA: 0xF4AD48
	private int PickPivotAndPartition(int lo, int hi) { }

	// RVA: 0xF4AD50 Offset: 0xF4AD50 VA: 0xF4AD50
	private void Heapsort(int lo, int hi) { }

	// RVA: 0xF4AD58 Offset: 0xF4AD58 VA: 0xF4AD58
	private void DownHeap(int i, int n, int lo) { }

	// RVA: 0xF4AD60 Offset: 0xF4AD60 VA: 0xF4AD60
	private void InsertionSort(int lo, int hi) { }
}

// Namespace: System
