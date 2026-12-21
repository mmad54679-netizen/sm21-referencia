// namespace: System.Threading
// kind: struct
// source: dump.cs lines 75687-75727

internal struct SparselyPopulatedArrayAddInfo<T> // TypeDefIndex: 776
{
	// Fields
	private SparselyPopulatedArrayFragment<T> m_source; // 0x0
	private int m_index; // 0x0

	// Properties
	internal SparselyPopulatedArrayFragment<T> Source { get; }
	internal int Index { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SparselyPopulatedArrayFragment<T> source, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B25C Offset: 0xF5B25C VA: 0xF5B25C
	|-SparselyPopulatedArrayAddInfo<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal SparselyPopulatedArrayFragment<T> get_Source() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B268 Offset: 0xF5B268 VA: 0xF5B268
	|-SparselyPopulatedArrayAddInfo<object>.get_Source
	|-SparselyPopulatedArrayAddInfo<CancellationCallbackInfo>.get_Source
	*/

	// RVA: -1 Offset: -1
	internal int get_Index() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B270 Offset: 0xF5B270 VA: 0xF5B270
	|-SparselyPopulatedArrayAddInfo<object>.get_Index
	|-SparselyPopulatedArrayAddInfo<CancellationCallbackInfo>.get_Index
	*/
}

// Namespace: System.Threading
[DefaultMemberAttribute] // RVA: 0xD90460 Offset: 0xD90460 VA: 0xD90460
