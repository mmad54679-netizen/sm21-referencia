// namespace: System.Linq
// kind: class
// source: dump.cs lines 241216-241410

internal abstract class OrderedEnumerable<TElement> : IOrderedEnumerable<TElement>, IEnumerable<TElement>, IEnumerable // TypeDefIndex: 3126
{
	// Fields
	internal IEnumerable<TElement> source; // 0x0

	// Methods

	[IteratorStateMachineAttribute] // RVA: 0xDA7E20 Offset: 0xDA7E20 VA: 0xDA7E20
	// RVA: -1 Offset: -1 Slot: 5
	public IEnumerator<TElement> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217ACE4 Offset: 0x217ACE4 VA: 0x217ACE4
	|-OrderedEnumerable<CupTeamsInfo>.GetEnumerator
	|
	|-RVA: 0x217AD98 Offset: 0x217AD98 VA: 0x217AD98
	|-OrderedEnumerable<LeagueWeekNumInfo>.GetEnumerator
	|
	|-RVA: 0x217AE4C Offset: 0x217AE4C VA: 0x217AE4C
	|-OrderedEnumerable<KeyValuePair<DateTime, int>>.GetEnumerator
	|
	|-RVA: 0x217AF00 Offset: 0x217AF00 VA: 0x217AF00
	|-OrderedEnumerable<KeyValuePair<short, double>>.GetEnumerator
	|
	|-RVA: 0x217AFB4 Offset: 0x217AFB4 VA: 0x217AFB4
	|-OrderedEnumerable<KeyValuePair<short, short>>.GetEnumerator
	|
	|-RVA: 0x217B068 Offset: 0x217B068 VA: 0x217B068
	|-OrderedEnumerable<KeyValuePair<short, float>>.GetEnumerator
	|
	|-RVA: 0x217B11C Offset: 0x217B11C VA: 0x217B11C
	|-OrderedEnumerable<KeyValuePair<int, byte>>.GetEnumerator
	|
	|-RVA: 0x217B1D0 Offset: 0x217B1D0 VA: 0x217B1D0
	|-OrderedEnumerable<KeyValuePair<int, double>>.GetEnumerator
	|
	|-RVA: 0x217B284 Offset: 0x217B284 VA: 0x217B284
	|-OrderedEnumerable<KeyValuePair<int, int>>.GetEnumerator
	|
	|-RVA: 0x217B338 Offset: 0x217B338 VA: 0x217B338
	|-OrderedEnumerable<KeyValuePair<int, object>>.GetEnumerator
	|
	|-RVA: 0x217B3EC Offset: 0x217B3EC VA: 0x217B3EC
	|-OrderedEnumerable<KeyValuePair<int, float>>.GetEnumerator
	|
	|-RVA: 0x217B4A0 Offset: 0x217B4A0 VA: 0x217B4A0
	|-OrderedEnumerable<KeyValuePair<Int32Enum, object>>.GetEnumerator
	|
	|-RVA: 0x217B554 Offset: 0x217B554 VA: 0x217B554
	|-OrderedEnumerable<short>.GetEnumerator
	|
	|-RVA: 0x217B608 Offset: 0x217B608 VA: 0x217B608
	|-OrderedEnumerable<int>.GetEnumerator
	|
	|-RVA: 0x217B6BC Offset: 0x217B6BC VA: 0x217B6BC
	|-OrderedEnumerable<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 7
	internal abstract EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-OrderedEnumerable<object>.GetEnumerableSorter
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217AD5C Offset: 0x217AD5C VA: 0x217AD5C
	|-OrderedEnumerable<CupTeamsInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217AE10 Offset: 0x217AE10 VA: 0x217AE10
	|-OrderedEnumerable<LeagueWeekNumInfo>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217AEC4 Offset: 0x217AEC4 VA: 0x217AEC4
	|-OrderedEnumerable<KeyValuePair<DateTime, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217AF78 Offset: 0x217AF78 VA: 0x217AF78
	|-OrderedEnumerable<KeyValuePair<short, double>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B02C Offset: 0x217B02C VA: 0x217B02C
	|-OrderedEnumerable<KeyValuePair<short, short>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B0E0 Offset: 0x217B0E0 VA: 0x217B0E0
	|-OrderedEnumerable<KeyValuePair<short, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B194 Offset: 0x217B194 VA: 0x217B194
	|-OrderedEnumerable<KeyValuePair<int, byte>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B248 Offset: 0x217B248 VA: 0x217B248
	|-OrderedEnumerable<KeyValuePair<int, double>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B2FC Offset: 0x217B2FC VA: 0x217B2FC
	|-OrderedEnumerable<KeyValuePair<int, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B3B0 Offset: 0x217B3B0 VA: 0x217B3B0
	|-OrderedEnumerable<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B464 Offset: 0x217B464 VA: 0x217B464
	|-OrderedEnumerable<KeyValuePair<int, float>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B518 Offset: 0x217B518 VA: 0x217B518
	|-OrderedEnumerable<KeyValuePair<Int32Enum, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B5CC Offset: 0x217B5CC VA: 0x217B5CC
	|-OrderedEnumerable<short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B680 Offset: 0x217B680 VA: 0x217B680
	|-OrderedEnumerable<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217B734 Offset: 0x217B734 VA: 0x217B734
	|-OrderedEnumerable<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IOrderedEnumerable<TElement> System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB953C Offset: 0x1FB953C VA: 0x1FB953C
	|-OrderedEnumerable<CupTeamsInfo>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<byte>
	|
	|-RVA: 0x1FB95D8 Offset: 0x1FB95D8 VA: 0x1FB95D8
	|-OrderedEnumerable<LeagueWeekNumInfo>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<Int32Enum>
	|
	|-RVA: 0x1FB9674 Offset: 0x1FB9674 VA: 0x1FB9674
	|-OrderedEnumerable<short>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<short>
	|
	|-RVA: 0x1FB9710 Offset: 0x1FB9710 VA: 0x1FB9710
	|-OrderedEnumerable<int>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<byte>
	|
	|-RVA: 0x1FB97AC Offset: 0x1FB97AC VA: 0x1FB97AC
	|-OrderedEnumerable<object>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<int>
	|
	|-RVA: 0x1FB9848 Offset: 0x1FB9848 VA: 0x1FB9848
	|-OrderedEnumerable<object>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<object>
	|
	|-RVA: 0x1FB98E4 Offset: 0x1FB98E4 VA: 0x1FB98E4
	|-OrderedEnumerable<object>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<uint>
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217AD80 Offset: 0x217AD80 VA: 0x217AD80
	|-OrderedEnumerable<CupTeamsInfo>..ctor
	|
	|-RVA: 0x217AE34 Offset: 0x217AE34 VA: 0x217AE34
	|-OrderedEnumerable<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x217AEE8 Offset: 0x217AEE8 VA: 0x217AEE8
	|-OrderedEnumerable<KeyValuePair<DateTime, int>>..ctor
	|
	|-RVA: 0x217AF9C Offset: 0x217AF9C VA: 0x217AF9C
	|-OrderedEnumerable<KeyValuePair<short, double>>..ctor
	|
	|-RVA: 0x217B050 Offset: 0x217B050 VA: 0x217B050
	|-OrderedEnumerable<KeyValuePair<short, short>>..ctor
	|
	|-RVA: 0x217B104 Offset: 0x217B104 VA: 0x217B104
	|-OrderedEnumerable<KeyValuePair<short, float>>..ctor
	|
	|-RVA: 0x217B1B8 Offset: 0x217B1B8 VA: 0x217B1B8
	|-OrderedEnumerable<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x217B26C Offset: 0x217B26C VA: 0x217B26C
	|-OrderedEnumerable<KeyValuePair<int, double>>..ctor
	|
	|-RVA: 0x217B320 Offset: 0x217B320 VA: 0x217B320
	|-OrderedEnumerable<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x217B3D4 Offset: 0x217B3D4 VA: 0x217B3D4
	|-OrderedEnumerable<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x217B488 Offset: 0x217B488 VA: 0x217B488
	|-OrderedEnumerable<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x217B53C Offset: 0x217B53C VA: 0x217B53C
	|-OrderedEnumerable<KeyValuePair<Int32Enum, object>>..ctor
	|
	|-RVA: 0x217B5F0 Offset: 0x217B5F0 VA: 0x217B5F0
	|-OrderedEnumerable<short>..ctor
	|
	|-RVA: 0x217B6A4 Offset: 0x217B6A4 VA: 0x217B6A4
	|-OrderedEnumerable<int>..ctor
	|
	|-RVA: 0x217B758 Offset: 0x217B758 VA: 0x217B758
	|-OrderedEnumerable<object>..ctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA5504 Offset: 0xDA5504 VA: 0xDA5504
