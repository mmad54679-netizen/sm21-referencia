// namespace: System.Linq
// kind: class
// source: dump.cs lines 241135-241215

internal class GroupedEnumerable<TSource, TKey, TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable // TypeDefIndex: 3125
{
	// Fields
	private IEnumerable<TSource> source; // 0x0
	private Func<TSource, TKey> keySelector; // 0x0
	private Func<TSource, TElement> elementSelector; // 0x0
	private IEqualityComparer<TKey> comparer; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22ED5CC Offset: 0x22ED5CC VA: 0x22ED5CC
	|-GroupedEnumerable<KeyValuePair<short, object>, short, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x22ED708 Offset: 0x22ED708 VA: 0x22ED708
	|-GroupedEnumerable<KeyValuePair<object, object>, object, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x22ED844 Offset: 0x22ED844 VA: 0x22ED844
	|-GroupedEnumerable<short, short, short>..ctor
	|
	|-RVA: 0x22ED980 Offset: 0x22ED980 VA: 0x22ED980
	|-GroupedEnumerable<object, short, object>..ctor
	|
	|-RVA: 0x22EDABC Offset: 0x22EDABC VA: 0x22EDABC
	|-GroupedEnumerable<object, Int32Enum, object>..ctor
	|
	|-RVA: 0x22EDBF8 Offset: 0x22EDBF8 VA: 0x22EDBF8
	|-GroupedEnumerable<object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22ED690 Offset: 0x22ED690 VA: 0x22ED690
	|-GroupedEnumerable<KeyValuePair<short, object>, short, KeyValuePair<short, object>>.GetEnumerator
	|
	|-RVA: 0x22ED7CC Offset: 0x22ED7CC VA: 0x22ED7CC
	|-GroupedEnumerable<KeyValuePair<object, object>, object, KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x22ED908 Offset: 0x22ED908 VA: 0x22ED908
	|-GroupedEnumerable<short, short, short>.GetEnumerator
	|
	|-RVA: 0x22EDA44 Offset: 0x22EDA44 VA: 0x22EDA44
	|-GroupedEnumerable<object, short, object>.GetEnumerator
	|
	|-RVA: 0x22EDB80 Offset: 0x22EDB80 VA: 0x22EDB80
	|-GroupedEnumerable<object, Int32Enum, object>.GetEnumerator
	|
	|-RVA: 0x22EDCBC Offset: 0x22EDCBC VA: 0x22EDCBC
	|-GroupedEnumerable<object, object, object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22ED6E4 Offset: 0x22ED6E4 VA: 0x22ED6E4
	|-GroupedEnumerable<KeyValuePair<short, object>, short, KeyValuePair<short, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22ED820 Offset: 0x22ED820 VA: 0x22ED820
	|-GroupedEnumerable<KeyValuePair<object, object>, object, KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22ED95C Offset: 0x22ED95C VA: 0x22ED95C
	|-GroupedEnumerable<short, short, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22EDA98 Offset: 0x22EDA98 VA: 0x22EDA98
	|-GroupedEnumerable<object, short, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22EDBD4 Offset: 0x22EDBD4 VA: 0x22EDBD4
	|-GroupedEnumerable<object, Int32Enum, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22EDD10 Offset: 0x22EDD10 VA: 0x22EDD10
	|-GroupedEnumerable<object, object, object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: System.Linq
