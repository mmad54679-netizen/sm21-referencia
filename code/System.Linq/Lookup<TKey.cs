// namespace: System.Linq
// kind: class
// source: dump.cs lines 240105-240278

public class Lookup<TKey, TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable // TypeDefIndex: 3119
{
	// Fields
	private IEqualityComparer<TKey> comparer; // 0x0
	private Lookup.Grouping<TKey, TElement>[] groupings; // 0x0
	private Lookup.Grouping<TKey, TElement> lastGrouping; // 0x0
	private int count; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal static Lookup<TKey, TElement> Create<TSource>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191DB40 Offset: 0x191DB40 VA: 0x191DB40
	|-Lookup<short, KeyValuePair<short, object>>.Create<KeyValuePair<short, object>>
	|
	|-RVA: 0x191DFA8 Offset: 0x191DFA8 VA: 0x191DFA8
	|-Lookup<short, short>.Create<short>
	|
	|-RVA: 0x191E3FC Offset: 0x191E3FC VA: 0x191E3FC
	|-Lookup<short, object>.Create<object>
	|
	|-RVA: 0x191E850 Offset: 0x191E850 VA: 0x191E850
	|-Lookup<Int32Enum, object>.Create<object>
	|
	|-RVA: 0x191ECA4 Offset: 0x191ECA4 VA: 0x191ECA4
	|-Lookup<object, KeyValuePair<object, object>>.Create<KeyValuePair<object, object>>
	|
	|-RVA: 0x191F10C Offset: 0x191F10C VA: 0x191F10C
	|-Lookup<object, object>.Create<object>
	*/

	// RVA: -1 Offset: -1
	private void .ctor(IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2176908 Offset: 0x2176908 VA: 0x2176908
	|-Lookup<short, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x2176EBC Offset: 0x2176EBC VA: 0x2176EBC
	|-Lookup<short, short>..ctor
	|
	|-RVA: 0x2177470 Offset: 0x2177470 VA: 0x2177470
	|-Lookup<short, object>..ctor
	|
	|-RVA: 0x2177A24 Offset: 0x2177A24 VA: 0x2177A24
	|-Lookup<Int32Enum, object>..ctor
	|
	|-RVA: 0x2177FD4 Offset: 0x2177FD4 VA: 0x2177FD4
	|-Lookup<object, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x2178594 Offset: 0x2178594 VA: 0x2178594
	|-Lookup<object, object>..ctor
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA7CB8 Offset: 0xDA7CB8 VA: 0xDA7CB8
	// RVA: -1 Offset: -1 Slot: 4
	public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2176990 Offset: 0x2176990 VA: 0x2176990
	|-Lookup<short, KeyValuePair<short, object>>.GetEnumerator
	|
	|-RVA: 0x2176F44 Offset: 0x2176F44 VA: 0x2176F44
	|-Lookup<short, short>.GetEnumerator
	|
	|-RVA: 0x21774F8 Offset: 0x21774F8 VA: 0x21774F8
	|-Lookup<short, object>.GetEnumerator
	|
	|-RVA: 0x2177AAC Offset: 0x2177AAC VA: 0x2177AAC
	|-Lookup<Int32Enum, object>.GetEnumerator
	|
	|-RVA: 0x217805C Offset: 0x217805C VA: 0x217805C
	|-Lookup<object, KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x217861C Offset: 0x217861C VA: 0x217861C
	|-Lookup<object, object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2176A08 Offset: 0x2176A08 VA: 0x2176A08
	|-Lookup<short, KeyValuePair<short, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2176FBC Offset: 0x2176FBC VA: 0x2176FBC
	|-Lookup<short, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2177570 Offset: 0x2177570 VA: 0x2177570
	|-Lookup<short, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2177B24 Offset: 0x2177B24 VA: 0x2177B24
	|-Lookup<Int32Enum, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21780D4 Offset: 0x21780D4 VA: 0x21780D4
	|-Lookup<object, KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2178694 Offset: 0x2178694 VA: 0x2178694
	|-Lookup<object, object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	internal int InternalGetHashCode(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2176A2C Offset: 0x2176A2C VA: 0x2176A2C
	|-Lookup<short, KeyValuePair<short, object>>.InternalGetHashCode
	|
	|-RVA: 0x2176FE0 Offset: 0x2176FE0 VA: 0x2176FE0
	|-Lookup<short, short>.InternalGetHashCode
	|
	|-RVA: 0x2177594 Offset: 0x2177594 VA: 0x2177594
	|-Lookup<short, object>.InternalGetHashCode
	|
	|-RVA: 0x2177B48 Offset: 0x2177B48 VA: 0x2177B48
	|-Lookup<Int32Enum, object>.InternalGetHashCode
	|
	|-RVA: 0x21780F8 Offset: 0x21780F8 VA: 0x21780F8
	|-Lookup<object, KeyValuePair<object, object>>.InternalGetHashCode
	|
	|-RVA: 0x21786B8 Offset: 0x21786B8 VA: 0x21786B8
	|-Lookup<object, object>.InternalGetHashCode
	*/

	// RVA: -1 Offset: -1
	internal Lookup.Grouping<TKey, TElement> GetGrouping(TKey key, bool create) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2176AE4 Offset: 0x2176AE4 VA: 0x2176AE4
	|-Lookup<short, KeyValuePair<short, object>>.GetGrouping
	|
	|-RVA: 0x2177098 Offset: 0x2177098 VA: 0x2177098
	|-Lookup<short, short>.GetGrouping
	|
	|-RVA: 0x217764C Offset: 0x217764C VA: 0x217764C
	|-Lookup<short, object>.GetGrouping
	|
	|-RVA: 0x2177C00 Offset: 0x2177C00 VA: 0x2177C00
	|-Lookup<Int32Enum, object>.GetGrouping
	|
	|-RVA: 0x21781BC Offset: 0x21781BC VA: 0x21781BC
	|-Lookup<object, KeyValuePair<object, object>>.GetGrouping
	|
	|-RVA: 0x217877C Offset: 0x217877C VA: 0x217877C
	|-Lookup<object, object>.GetGrouping
	*/

	// RVA: -1 Offset: -1
	private void Resize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2176D88 Offset: 0x2176D88 VA: 0x2176D88
	|-Lookup<short, KeyValuePair<short, object>>.Resize
	|
	|-RVA: 0x217733C Offset: 0x217733C VA: 0x217733C
	|-Lookup<short, short>.Resize
	|
	|-RVA: 0x21778F0 Offset: 0x21778F0 VA: 0x21778F0
	|-Lookup<short, object>.Resize
	|
	|-RVA: 0x2177EA0 Offset: 0x2177EA0 VA: 0x2177EA0
	|-Lookup<Int32Enum, object>.Resize
	|
	|-RVA: 0x2178460 Offset: 0x2178460 VA: 0x2178460
	|-Lookup<object, KeyValuePair<object, object>>.Resize
	|
	|-RVA: 0x2178A20 Offset: 0x2178A20 VA: 0x2178A20
	|-Lookup<object, object>.Resize
	*/
}

// Namespace: 
