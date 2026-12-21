// namespace: System.Linq
// kind: class
// source: dump.cs lines 241734-241947

internal class OrderedEnumerable<TElement, TKey> : OrderedEnumerable<TElement> // TypeDefIndex: 3128
{
	// Fields
	internal OrderedEnumerable<TElement> parent; // 0x0
	internal Func<TElement, TKey> keySelector; // 0x0
	internal IComparer<TKey> comparer; // 0x0
	internal bool descending; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217B770 Offset: 0x217B770 VA: 0x217B770
	|-OrderedEnumerable<CupTeamsInfo, byte>..ctor
	|
	|-RVA: 0x217B92C Offset: 0x217B92C VA: 0x217B92C
	|-OrderedEnumerable<LeagueWeekNumInfo, byte>..ctor
	|
	|-RVA: 0x217BAE8 Offset: 0x217BAE8 VA: 0x217BAE8
	|-OrderedEnumerable<LeagueWeekNumInfo, Int32Enum>..ctor
	|
	|-RVA: 0x217BCA4 Offset: 0x217BCA4 VA: 0x217BCA4
	|-OrderedEnumerable<KeyValuePair<DateTime, int>, int>..ctor
	|
	|-RVA: 0x217BE60 Offset: 0x217BE60 VA: 0x217BE60
	|-OrderedEnumerable<KeyValuePair<short, double>, double>..ctor
	|
	|-RVA: 0x217C01C Offset: 0x217C01C VA: 0x217C01C
	|-OrderedEnumerable<KeyValuePair<short, short>, short>..ctor
	|
	|-RVA: 0x217C1D8 Offset: 0x217C1D8 VA: 0x217C1D8
	|-OrderedEnumerable<KeyValuePair<short, float>, float>..ctor
	|
	|-RVA: 0x217C394 Offset: 0x217C394 VA: 0x217C394
	|-OrderedEnumerable<KeyValuePair<int, byte>, byte>..ctor
	|
	|-RVA: 0x217C550 Offset: 0x217C550 VA: 0x217C550
	|-OrderedEnumerable<KeyValuePair<int, double>, double>..ctor
	|
	|-RVA: 0x217C70C Offset: 0x217C70C VA: 0x217C70C
	|-OrderedEnumerable<KeyValuePair<int, int>, int>..ctor
	|
	|-RVA: 0x217C8C8 Offset: 0x217C8C8 VA: 0x217C8C8
	|-OrderedEnumerable<KeyValuePair<int, object>, byte>..ctor
	|
	|-RVA: 0x217CA84 Offset: 0x217CA84 VA: 0x217CA84
	|-OrderedEnumerable<KeyValuePair<int, object>, int>..ctor
	|
	|-RVA: 0x217CC40 Offset: 0x217CC40 VA: 0x217CC40
	|-OrderedEnumerable<KeyValuePair<int, object>, object>..ctor
	|
	|-RVA: 0x217CDFC Offset: 0x217CDFC VA: 0x217CDFC
	|-OrderedEnumerable<KeyValuePair<int, object>, float>..ctor
	|
	|-RVA: 0x217CFB8 Offset: 0x217CFB8 VA: 0x217CFB8
	|-OrderedEnumerable<KeyValuePair<int, float>, float>..ctor
	|
	|-RVA: 0x217D174 Offset: 0x217D174 VA: 0x217D174
	|-OrderedEnumerable<KeyValuePair<Int32Enum, object>, int>..ctor
	|
	|-RVA: 0x217D330 Offset: 0x217D330 VA: 0x217D330
	|-OrderedEnumerable<short, byte>..ctor
	|
	|-RVA: 0x217D4EC Offset: 0x217D4EC VA: 0x217D4EC
	|-OrderedEnumerable<short, short>..ctor
	|
	|-RVA: 0x217D6A8 Offset: 0x217D6A8 VA: 0x217D6A8
	|-OrderedEnumerable<short, object>..ctor
	|
	|-RVA: 0x217D864 Offset: 0x217D864 VA: 0x217D864
	|-OrderedEnumerable<int, byte>..ctor
	|
	|-RVA: 0x217DA20 Offset: 0x217DA20 VA: 0x217DA20
	|-OrderedEnumerable<int, DateTime>..ctor
	|
	|-RVA: 0x217DBDC Offset: 0x217DBDC VA: 0x217DBDC
	|-OrderedEnumerable<int, short>..ctor
	|
	|-RVA: 0x217DD98 Offset: 0x217DD98 VA: 0x217DD98
	|-OrderedEnumerable<int, int>..ctor
	|
	|-RVA: 0x217DF54 Offset: 0x217DF54 VA: 0x217DF54
	|-OrderedEnumerable<int, object>..ctor
	|
	|-RVA: 0x217E110 Offset: 0x217E110 VA: 0x217E110
	|-OrderedEnumerable<int, float>..ctor
	|
	|-RVA: 0x217E2CC Offset: 0x217E2CC VA: 0x217E2CC
	|-OrderedEnumerable<object, bool>..ctor
	|
	|-RVA: 0x217E488 Offset: 0x217E488 VA: 0x217E488
	|-OrderedEnumerable<object, byte>..ctor
	|
	|-RVA: 0x217E644 Offset: 0x217E644 VA: 0x217E644
	|-OrderedEnumerable<object, DateTime>..ctor
	|
	|-RVA: 0x217E800 Offset: 0x217E800 VA: 0x217E800
	|-OrderedEnumerable<object, int>..ctor
	|
	|-RVA: 0x217E9BC Offset: 0x217E9BC VA: 0x217E9BC
	|-OrderedEnumerable<object, object>..ctor
	|
	|-RVA: 0x217EB78 Offset: 0x217EB78 VA: 0x217EB78
	|-OrderedEnumerable<object, float>..ctor
	|
	|-RVA: 0x217ED34 Offset: 0x217ED34 VA: 0x217ED34
	|-OrderedEnumerable<object, uint>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 7
	internal override EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217B864 Offset: 0x217B864 VA: 0x217B864
	|-OrderedEnumerable<CupTeamsInfo, byte>.GetEnumerableSorter
	|
	|-RVA: 0x217BA20 Offset: 0x217BA20 VA: 0x217BA20
	|-OrderedEnumerable<LeagueWeekNumInfo, byte>.GetEnumerableSorter
	|
	|-RVA: 0x217BBDC Offset: 0x217BBDC VA: 0x217BBDC
	|-OrderedEnumerable<LeagueWeekNumInfo, Int32Enum>.GetEnumerableSorter
	|
	|-RVA: 0x217BD98 Offset: 0x217BD98 VA: 0x217BD98
	|-OrderedEnumerable<KeyValuePair<DateTime, int>, int>.GetEnumerableSorter
	|
	|-RVA: 0x217BF54 Offset: 0x217BF54 VA: 0x217BF54
	|-OrderedEnumerable<KeyValuePair<short, double>, double>.GetEnumerableSorter
	|
	|-RVA: 0x217C110 Offset: 0x217C110 VA: 0x217C110
	|-OrderedEnumerable<KeyValuePair<short, short>, short>.GetEnumerableSorter
	|
	|-RVA: 0x217C2CC Offset: 0x217C2CC VA: 0x217C2CC
	|-OrderedEnumerable<KeyValuePair<short, float>, float>.GetEnumerableSorter
	|
	|-RVA: 0x217C488 Offset: 0x217C488 VA: 0x217C488
	|-OrderedEnumerable<KeyValuePair<int, byte>, byte>.GetEnumerableSorter
	|
	|-RVA: 0x217C644 Offset: 0x217C644 VA: 0x217C644
	|-OrderedEnumerable<KeyValuePair<int, double>, double>.GetEnumerableSorter
	|
	|-RVA: 0x217C800 Offset: 0x217C800 VA: 0x217C800
	|-OrderedEnumerable<KeyValuePair<int, int>, int>.GetEnumerableSorter
	|
	|-RVA: 0x217C9BC Offset: 0x217C9BC VA: 0x217C9BC
	|-OrderedEnumerable<KeyValuePair<int, object>, byte>.GetEnumerableSorter
	|
	|-RVA: 0x217CB78 Offset: 0x217CB78 VA: 0x217CB78
	|-OrderedEnumerable<KeyValuePair<int, object>, int>.GetEnumerableSorter
	|
	|-RVA: 0x217CD34 Offset: 0x217CD34 VA: 0x217CD34
	|-OrderedEnumerable<KeyValuePair<int, object>, object>.GetEnumerableSorter
	|
	|-RVA: 0x217CEF0 Offset: 0x217CEF0 VA: 0x217CEF0
	|-OrderedEnumerable<KeyValuePair<int, object>, float>.GetEnumerableSorter
	|
	|-RVA: 0x217D0AC Offset: 0x217D0AC VA: 0x217D0AC
	|-OrderedEnumerable<KeyValuePair<int, float>, float>.GetEnumerableSorter
	|
	|-RVA: 0x217D268 Offset: 0x217D268 VA: 0x217D268
	|-OrderedEnumerable<KeyValuePair<Int32Enum, object>, int>.GetEnumerableSorter
	|
	|-RVA: 0x217D424 Offset: 0x217D424 VA: 0x217D424
	|-OrderedEnumerable<short, byte>.GetEnumerableSorter
	|
	|-RVA: 0x217D5E0 Offset: 0x217D5E0 VA: 0x217D5E0
	|-OrderedEnumerable<short, short>.GetEnumerableSorter
	|
	|-RVA: 0x217D79C Offset: 0x217D79C VA: 0x217D79C
	|-OrderedEnumerable<short, object>.GetEnumerableSorter
	|
	|-RVA: 0x217D958 Offset: 0x217D958 VA: 0x217D958
	|-OrderedEnumerable<int, byte>.GetEnumerableSorter
	|
	|-RVA: 0x217DB14 Offset: 0x217DB14 VA: 0x217DB14
	|-OrderedEnumerable<int, DateTime>.GetEnumerableSorter
	|
	|-RVA: 0x217DCD0 Offset: 0x217DCD0 VA: 0x217DCD0
	|-OrderedEnumerable<int, short>.GetEnumerableSorter
	|
	|-RVA: 0x217DE8C Offset: 0x217DE8C VA: 0x217DE8C
	|-OrderedEnumerable<int, int>.GetEnumerableSorter
	|
	|-RVA: 0x217E048 Offset: 0x217E048 VA: 0x217E048
	|-OrderedEnumerable<int, object>.GetEnumerableSorter
	|
	|-RVA: 0x217E204 Offset: 0x217E204 VA: 0x217E204
	|-OrderedEnumerable<int, float>.GetEnumerableSorter
	|
	|-RVA: 0x217E3C0 Offset: 0x217E3C0 VA: 0x217E3C0
	|-OrderedEnumerable<object, bool>.GetEnumerableSorter
	|
	|-RVA: 0x217E57C Offset: 0x217E57C VA: 0x217E57C
	|-OrderedEnumerable<object, byte>.GetEnumerableSorter
	|
	|-RVA: 0x217E738 Offset: 0x217E738 VA: 0x217E738
	|-OrderedEnumerable<object, DateTime>.GetEnumerableSorter
	|
	|-RVA: 0x217E8F4 Offset: 0x217E8F4 VA: 0x217E8F4
	|-OrderedEnumerable<object, int>.GetEnumerableSorter
	|
	|-RVA: 0x217EAB0 Offset: 0x217EAB0 VA: 0x217EAB0
	|-OrderedEnumerable<object, object>.GetEnumerableSorter
	|
	|-RVA: 0x217EC6C Offset: 0x217EC6C VA: 0x217EC6C
	|-OrderedEnumerable<object, float>.GetEnumerableSorter
	|
	|-RVA: 0x217EE28 Offset: 0x217EE28 VA: 0x217EE28
	|-OrderedEnumerable<object, uint>.GetEnumerableSorter
	*/
}

// Namespace: System.Linq
