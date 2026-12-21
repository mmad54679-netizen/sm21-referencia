// namespace: (global)
// kind: struct
// source: dump.cs lines 35362-35402

private struct Array.SorterObjectArray // TypeDefIndex: 118
{
	// Fields
	private object[] keys; // 0x0
	private object[] items; // 0x8
	private IComparer comparer; // 0x10

	// Methods

	// RVA: 0xF4ADA4 Offset: 0xF4ADA4 VA: 0xF4ADA4
	internal void .ctor(object[] keys, object[] items, IComparer comparer) { }

	// RVA: 0xF4ADAC Offset: 0xF4ADAC VA: 0xF4ADAC
	internal void SwapIfGreaterWithItems(int a, int b) { }

	// RVA: 0xF4ADB4 Offset: 0xF4ADB4 VA: 0xF4ADB4
	private void Swap(int i, int j) { }

	// RVA: 0xF4ADBC Offset: 0xF4ADBC VA: 0xF4ADBC
	internal void Sort(int left, int length) { }

	// RVA: 0xF4ADC4 Offset: 0xF4ADC4 VA: 0xF4ADC4
	private void IntrospectiveSort(int left, int length) { }

	// RVA: 0xF4ADCC Offset: 0xF4ADCC VA: 0xF4ADCC
	private void IntroSort(int lo, int hi, int depthLimit) { }

	// RVA: 0xF4ADD4 Offset: 0xF4ADD4 VA: 0xF4ADD4
	private int PickPivotAndPartition(int lo, int hi) { }

	// RVA: 0xF4ADDC Offset: 0xF4ADDC VA: 0xF4ADDC
	private void Heapsort(int lo, int hi) { }

	// RVA: 0xF4ADE4 Offset: 0xF4ADE4 VA: 0xF4ADE4
	private void DownHeap(int i, int n, int lo) { }

	// RVA: 0xF4ADEC Offset: 0xF4ADEC VA: 0xF4ADEC
	private void InsertionSort(int lo, int hi) { }
}

// Namespace: 
