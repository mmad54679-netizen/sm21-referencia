// namespace: System.Linq
// kind: class
// source: dump.cs lines 241011-241125

internal class Set<TElement> // TypeDefIndex: 3123
{
	// Fields
	private int[] buckets; // 0x0
	private Set.Slot<TElement>[] slots; // 0x0
	private int count; // 0x0
	private int freeList; // 0x0
	private IEqualityComparer<TElement> comparer; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IEqualityComparer<TElement> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217EEF0 Offset: 0x217EEF0 VA: 0x217EEF0
	|-Set<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x217F73C Offset: 0x217F73C VA: 0x217F73C
	|-Set<char>..ctor
	|
	|-RVA: 0x217FFE8 Offset: 0x217FFE8 VA: 0x217FFE8
	|-Set<int>..ctor
	|
	|-RVA: 0x2180894 Offset: 0x2180894 VA: 0x2180894
	|-Set<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool Add(TElement value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217EFC0 Offset: 0x217EFC0 VA: 0x217EFC0
	|-Set<LeagueWeekNumInfo>.Add
	|
	|-RVA: 0x217F80C Offset: 0x217F80C VA: 0x217F80C
	|-Set<char>.Add
	|
	|-RVA: 0x21800B8 Offset: 0x21800B8 VA: 0x21800B8
	|-Set<int>.Add
	|
	|-RVA: 0x2180964 Offset: 0x2180964 VA: 0x2180964
	|-Set<object>.Add
	*/

	// RVA: -1 Offset: -1
	public bool Remove(TElement value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217EFF8 Offset: 0x217EFF8 VA: 0x217EFF8
	|-Set<LeagueWeekNumInfo>.Remove
	|
	|-RVA: 0x217F844 Offset: 0x217F844 VA: 0x217F844
	|-Set<char>.Remove
	|
	|-RVA: 0x21800F0 Offset: 0x21800F0 VA: 0x21800F0
	|-Set<int>.Remove
	|
	|-RVA: 0x218099C Offset: 0x218099C VA: 0x218099C
	|-Set<object>.Remove
	*/

	// RVA: -1 Offset: -1
	private bool Find(TElement value, bool add) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217F270 Offset: 0x217F270 VA: 0x217F270
	|-Set<LeagueWeekNumInfo>.Find
	|
	|-RVA: 0x217FAF0 Offset: 0x217FAF0 VA: 0x217FAF0
	|-Set<char>.Find
	|
	|-RVA: 0x218039C Offset: 0x218039C VA: 0x218039C
	|-Set<int>.Find
	|
	|-RVA: 0x2180C48 Offset: 0x2180C48 VA: 0x2180C48
	|-Set<object>.Find
	*/

	// RVA: -1 Offset: -1
	private void Resize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217F520 Offset: 0x217F520 VA: 0x217F520
	|-Set<LeagueWeekNumInfo>.Resize
	|
	|-RVA: 0x217FDCC Offset: 0x217FDCC VA: 0x217FDCC
	|-Set<char>.Resize
	|
	|-RVA: 0x2180678 Offset: 0x2180678 VA: 0x2180678
	|-Set<int>.Resize
	|
	|-RVA: 0x2180F24 Offset: 0x2180F24 VA: 0x2180F24
	|-Set<object>.Resize
	*/

	// RVA: -1 Offset: -1
	internal int InternalGetHashCode(TElement value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x217F684 Offset: 0x217F684 VA: 0x217F684
	|-Set<LeagueWeekNumInfo>.InternalGetHashCode
	|
	|-RVA: 0x217FF30 Offset: 0x217FF30 VA: 0x217FF30
	|-Set<char>.InternalGetHashCode
	|
	|-RVA: 0x21807DC Offset: 0x21807DC VA: 0x21807DC
	|-Set<int>.InternalGetHashCode
	|
	|-RVA: 0x2181088 Offset: 0x2181088 VA: 0x2181088
	|-Set<object>.InternalGetHashCode
	*/
}

// Namespace: 
