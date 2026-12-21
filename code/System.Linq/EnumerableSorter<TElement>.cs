// namespace: System.Linq
// kind: class
// source: dump.cs lines 241948-242119

internal abstract class EnumerableSorter<TElement> // TypeDefIndex: 3129
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	internal abstract void ComputeKeys(TElement[] elements, int count);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-EnumerableSorter<object>.ComputeKeys
	*/

	// RVA: -1 Offset: -1 Slot: 5
	internal abstract int CompareKeys(int index1, int index2);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-EnumerableSorter<object>.CompareKeys
	*/

	// RVA: -1 Offset: -1
	internal int[] Sort(TElement[] elements, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22DF2F8 Offset: 0x22DF2F8 VA: 0x22DF2F8
	|-EnumerableSorter<CupTeamsInfo>.Sort
	|
	|-RVA: 0x22DF5F4 Offset: 0x22DF5F4 VA: 0x22DF5F4
	|-EnumerableSorter<LeagueWeekNumInfo>.Sort
	|
	|-RVA: 0x22DF8F0 Offset: 0x22DF8F0 VA: 0x22DF8F0
	|-EnumerableSorter<KeyValuePair<DateTime, int>>.Sort
	|
	|-RVA: 0x22DFBEC Offset: 0x22DFBEC VA: 0x22DFBEC
	|-EnumerableSorter<KeyValuePair<short, double>>.Sort
	|
	|-RVA: 0x22DFEE8 Offset: 0x22DFEE8 VA: 0x22DFEE8
	|-EnumerableSorter<KeyValuePair<short, short>>.Sort
	|
	|-RVA: 0x22E01E4 Offset: 0x22E01E4 VA: 0x22E01E4
	|-EnumerableSorter<KeyValuePair<short, float>>.Sort
	|
	|-RVA: 0x22E04E0 Offset: 0x22E04E0 VA: 0x22E04E0
	|-EnumerableSorter<KeyValuePair<int, byte>>.Sort
	|
	|-RVA: 0x22E07DC Offset: 0x22E07DC VA: 0x22E07DC
	|-EnumerableSorter<KeyValuePair<int, double>>.Sort
	|
	|-RVA: 0x22E0AD8 Offset: 0x22E0AD8 VA: 0x22E0AD8
	|-EnumerableSorter<KeyValuePair<int, int>>.Sort
	|
	|-RVA: 0x22E0DD4 Offset: 0x22E0DD4 VA: 0x22E0DD4
	|-EnumerableSorter<KeyValuePair<int, object>>.Sort
	|
	|-RVA: 0x22E10D0 Offset: 0x22E10D0 VA: 0x22E10D0
	|-EnumerableSorter<KeyValuePair<int, float>>.Sort
	|
	|-RVA: 0x22E13CC Offset: 0x22E13CC VA: 0x22E13CC
	|-EnumerableSorter<KeyValuePair<Int32Enum, object>>.Sort
	|
	|-RVA: 0x22E16C8 Offset: 0x22E16C8 VA: 0x22E16C8
	|-EnumerableSorter<short>.Sort
	|
	|-RVA: 0x22E19C4 Offset: 0x22E19C4 VA: 0x22E19C4
	|-EnumerableSorter<int>.Sort
	|
	|-RVA: 0x22E1CC0 Offset: 0x22E1CC0 VA: 0x22E1CC0
	|-EnumerableSorter<object>.Sort
	*/

	// RVA: -1 Offset: -1
	private void QuickSort(int[] map, int left, int right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22DF3F0 Offset: 0x22DF3F0 VA: 0x22DF3F0
	|-EnumerableSorter<CupTeamsInfo>.QuickSort
	|
	|-RVA: 0x22DF6EC Offset: 0x22DF6EC VA: 0x22DF6EC
	|-EnumerableSorter<LeagueWeekNumInfo>.QuickSort
	|
	|-RVA: 0x22DF9E8 Offset: 0x22DF9E8 VA: 0x22DF9E8
	|-EnumerableSorter<KeyValuePair<DateTime, int>>.QuickSort
	|
	|-RVA: 0x22DFCE4 Offset: 0x22DFCE4 VA: 0x22DFCE4
	|-EnumerableSorter<KeyValuePair<short, double>>.QuickSort
	|
	|-RVA: 0x22DFFE0 Offset: 0x22DFFE0 VA: 0x22DFFE0
	|-EnumerableSorter<KeyValuePair<short, short>>.QuickSort
	|
	|-RVA: 0x22E02DC Offset: 0x22E02DC VA: 0x22E02DC
	|-EnumerableSorter<KeyValuePair<short, float>>.QuickSort
	|
	|-RVA: 0x22E05D8 Offset: 0x22E05D8 VA: 0x22E05D8
	|-EnumerableSorter<KeyValuePair<int, byte>>.QuickSort
	|
	|-RVA: 0x22E08D4 Offset: 0x22E08D4 VA: 0x22E08D4
	|-EnumerableSorter<KeyValuePair<int, double>>.QuickSort
	|
	|-RVA: 0x22E0BD0 Offset: 0x22E0BD0 VA: 0x22E0BD0
	|-EnumerableSorter<KeyValuePair<int, int>>.QuickSort
	|
	|-RVA: 0x22E0ECC Offset: 0x22E0ECC VA: 0x22E0ECC
	|-EnumerableSorter<KeyValuePair<int, object>>.QuickSort
	|
	|-RVA: 0x22E11C8 Offset: 0x22E11C8 VA: 0x22E11C8
	|-EnumerableSorter<KeyValuePair<int, float>>.QuickSort
	|
	|-RVA: 0x22E14C4 Offset: 0x22E14C4 VA: 0x22E14C4
	|-EnumerableSorter<KeyValuePair<Int32Enum, object>>.QuickSort
	|
	|-RVA: 0x22E17C0 Offset: 0x22E17C0 VA: 0x22E17C0
	|-EnumerableSorter<short>.QuickSort
	|
	|-RVA: 0x22E1ABC Offset: 0x22E1ABC VA: 0x22E1ABC
	|-EnumerableSorter<int>.QuickSort
	|
	|-RVA: 0x22E1DB8 Offset: 0x22E1DB8 VA: 0x22E1DB8
	|-EnumerableSorter<object>.QuickSort
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22DF5DC Offset: 0x22DF5DC VA: 0x22DF5DC
	|-EnumerableSorter<CupTeamsInfo>..ctor
	|
	|-RVA: 0x22DF8D8 Offset: 0x22DF8D8 VA: 0x22DF8D8
	|-EnumerableSorter<LeagueWeekNumInfo>..ctor
	|
	|-RVA: 0x22DFBD4 Offset: 0x22DFBD4 VA: 0x22DFBD4
	|-EnumerableSorter<KeyValuePair<DateTime, int>>..ctor
	|
	|-RVA: 0x22DFED0 Offset: 0x22DFED0 VA: 0x22DFED0
	|-EnumerableSorter<KeyValuePair<short, double>>..ctor
	|
	|-RVA: 0x22E01CC Offset: 0x22E01CC VA: 0x22E01CC
	|-EnumerableSorter<KeyValuePair<short, short>>..ctor
	|
	|-RVA: 0x22E04C8 Offset: 0x22E04C8 VA: 0x22E04C8
	|-EnumerableSorter<KeyValuePair<short, float>>..ctor
	|
	|-RVA: 0x22E07C4 Offset: 0x22E07C4 VA: 0x22E07C4
	|-EnumerableSorter<KeyValuePair<int, byte>>..ctor
	|
	|-RVA: 0x22E0AC0 Offset: 0x22E0AC0 VA: 0x22E0AC0
	|-EnumerableSorter<KeyValuePair<int, double>>..ctor
	|
	|-RVA: 0x22E0DBC Offset: 0x22E0DBC VA: 0x22E0DBC
	|-EnumerableSorter<KeyValuePair<int, int>>..ctor
	|
	|-RVA: 0x22E10B8 Offset: 0x22E10B8 VA: 0x22E10B8
	|-EnumerableSorter<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x22E13B4 Offset: 0x22E13B4 VA: 0x22E13B4
	|-EnumerableSorter<KeyValuePair<int, float>>..ctor
	|
	|-RVA: 0x22E16B0 Offset: 0x22E16B0 VA: 0x22E16B0
	|-EnumerableSorter<KeyValuePair<Int32Enum, object>>..ctor
	|
	|-RVA: 0x22E19AC Offset: 0x22E19AC VA: 0x22E19AC
	|-EnumerableSorter<short>..ctor
	|
	|-RVA: 0x22E1CA8 Offset: 0x22E1CA8 VA: 0x22E1CA8
	|-EnumerableSorter<int>..ctor
	|
	|-RVA: 0x22E1FA4 Offset: 0x22E1FA4 VA: 0x22E1FA4
	|-EnumerableSorter<object>..ctor
	*/
}

// Namespace: System.Linq
