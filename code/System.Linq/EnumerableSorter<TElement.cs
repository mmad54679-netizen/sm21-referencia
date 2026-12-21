// namespace: System.Linq
// kind: class
// source: dump.cs lines 242120-242435

internal class EnumerableSorter<TElement, TKey> : EnumerableSorter<TElement> // TypeDefIndex: 3130
{
	// Fields
	internal Func<TElement, TKey> keySelector; // 0x0
	internal IComparer<TKey> comparer; // 0x0
	internal bool descending; // 0x0
	internal EnumerableSorter<TElement> next; // 0x0
	internal TKey[] keys; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, EnumerableSorter<TElement> next) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22E1FBC Offset: 0x22E1FBC VA: 0x22E1FBC
	|-EnumerableSorter<CupTeamsInfo, byte>..ctor
	|
	|-RVA: 0x22E22B8 Offset: 0x22E22B8 VA: 0x22E22B8
	|-EnumerableSorter<LeagueWeekNumInfo, byte>..ctor
	|
	|-RVA: 0x22E2590 Offset: 0x22E2590 VA: 0x22E2590
	|-EnumerableSorter<LeagueWeekNumInfo, Int32Enum>..ctor
	|
	|-RVA: 0x22E2868 Offset: 0x22E2868 VA: 0x22E2868
	|-EnumerableSorter<KeyValuePair<DateTime, int>, int>..ctor
	|
	|-RVA: 0x22E2B44 Offset: 0x22E2B44 VA: 0x22E2B44
	|-EnumerableSorter<KeyValuePair<short, double>, double>..ctor
	|
	|-RVA: 0x22E2E20 Offset: 0x22E2E20 VA: 0x22E2E20
	|-EnumerableSorter<KeyValuePair<short, short>, short>..ctor
	|
	|-RVA: 0x22E3110 Offset: 0x22E3110 VA: 0x22E3110
	|-EnumerableSorter<KeyValuePair<short, float>, float>..ctor
	|
	|-RVA: 0x22E33E8 Offset: 0x22E33E8 VA: 0x22E33E8
	|-EnumerableSorter<KeyValuePair<int, byte>, byte>..ctor
	|
	|-RVA: 0x22E36C0 Offset: 0x22E36C0 VA: 0x22E36C0
	|-EnumerableSorter<KeyValuePair<int, double>, double>..ctor
	|
	|-RVA: 0x22E399C Offset: 0x22E399C VA: 0x22E399C
	|-EnumerableSorter<KeyValuePair<int, int>, int>..ctor
	|
	|-RVA: 0x22E3C74 Offset: 0x22E3C74 VA: 0x22E3C74
	|-EnumerableSorter<KeyValuePair<int, object>, byte>..ctor
	|
	|-RVA: 0x22E3F50 Offset: 0x22E3F50 VA: 0x22E3F50
	|-EnumerableSorter<KeyValuePair<int, object>, int>..ctor
	|
	|-RVA: 0x22E422C Offset: 0x22E422C VA: 0x22E422C
	|-EnumerableSorter<KeyValuePair<int, object>, object>..ctor
	|
	|-RVA: 0x22E4508 Offset: 0x22E4508 VA: 0x22E4508
	|-EnumerableSorter<KeyValuePair<int, object>, float>..ctor
	|
	|-RVA: 0x22E47E4 Offset: 0x22E47E4 VA: 0x22E47E4
	|-EnumerableSorter<KeyValuePair<int, float>, float>..ctor
	|
	|-RVA: 0x22E4ABC Offset: 0x22E4ABC VA: 0x22E4ABC
	|-EnumerableSorter<KeyValuePair<Int32Enum, object>, int>..ctor
	|
	|-RVA: 0x22E4D98 Offset: 0x22E4D98 VA: 0x22E4D98
	|-EnumerableSorter<short, byte>..ctor
	|
	|-RVA: 0x22E5070 Offset: 0x22E5070 VA: 0x22E5070
	|-EnumerableSorter<short, short>..ctor
	|
	|-RVA: 0x22E5348 Offset: 0x22E5348 VA: 0x22E5348
	|-EnumerableSorter<short, object>..ctor
	|
	|-RVA: 0x22E5620 Offset: 0x22E5620 VA: 0x22E5620
	|-EnumerableSorter<int, byte>..ctor
	|
	|-RVA: 0x22E58F8 Offset: 0x22E58F8 VA: 0x22E58F8
	|-EnumerableSorter<int, DateTime>..ctor
	|
	|-RVA: 0x22E5BD0 Offset: 0x22E5BD0 VA: 0x22E5BD0
	|-EnumerableSorter<int, short>..ctor
	|
	|-RVA: 0x22E5EA8 Offset: 0x22E5EA8 VA: 0x22E5EA8
	|-EnumerableSorter<int, int>..ctor
	|
	|-RVA: 0x22E6180 Offset: 0x22E6180 VA: 0x22E6180
	|-EnumerableSorter<int, object>..ctor
	|
	|-RVA: 0x22E6458 Offset: 0x22E6458 VA: 0x22E6458
	|-EnumerableSorter<int, float>..ctor
	|
	|-RVA: 0x22E6730 Offset: 0x22E6730 VA: 0x22E6730
	|-EnumerableSorter<object, bool>..ctor
	|
	|-RVA: 0x22E6A14 Offset: 0x22E6A14 VA: 0x22E6A14
	|-EnumerableSorter<object, byte>..ctor
	|
	|-RVA: 0x22E6CEC Offset: 0x22E6CEC VA: 0x22E6CEC
	|-EnumerableSorter<object, DateTime>..ctor
	|
	|-RVA: 0x22E6FC4 Offset: 0x22E6FC4 VA: 0x22E6FC4
	|-EnumerableSorter<object, int>..ctor
	|
	|-RVA: 0x22E729C Offset: 0x22E729C VA: 0x22E729C
	|-EnumerableSorter<object, object>..ctor
	|
	|-RVA: 0x22E7574 Offset: 0x22E7574 VA: 0x22E7574
	|-EnumerableSorter<object, float>..ctor
	|
	|-RVA: 0x22E784C Offset: 0x22E784C VA: 0x22E784C
	|-EnumerableSorter<object, uint>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	internal override void ComputeKeys(TElement[] elements, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22E2024 Offset: 0x22E2024 VA: 0x22E2024
	|-EnumerableSorter<CupTeamsInfo, byte>.ComputeKeys
	|
	|-RVA: 0x22E2320 Offset: 0x22E2320 VA: 0x22E2320
	|-EnumerableSorter<LeagueWeekNumInfo, byte>.ComputeKeys
	|
	|-RVA: 0x22E25F8 Offset: 0x22E25F8 VA: 0x22E25F8
	|-EnumerableSorter<LeagueWeekNumInfo, Int32Enum>.ComputeKeys
	|
	|-RVA: 0x22E28D0 Offset: 0x22E28D0 VA: 0x22E28D0
	|-EnumerableSorter<KeyValuePair<DateTime, int>, int>.ComputeKeys
	|
	|-RVA: 0x22E2BAC Offset: 0x22E2BAC VA: 0x22E2BAC
	|-EnumerableSorter<KeyValuePair<short, double>, double>.ComputeKeys
	|
	|-RVA: 0x22E2E88 Offset: 0x22E2E88 VA: 0x22E2E88
	|-EnumerableSorter<KeyValuePair<short, short>, short>.ComputeKeys
	|
	|-RVA: 0x22E3178 Offset: 0x22E3178 VA: 0x22E3178
	|-EnumerableSorter<KeyValuePair<short, float>, float>.ComputeKeys
	|
	|-RVA: 0x22E3450 Offset: 0x22E3450 VA: 0x22E3450
	|-EnumerableSorter<KeyValuePair<int, byte>, byte>.ComputeKeys
	|
	|-RVA: 0x22E3728 Offset: 0x22E3728 VA: 0x22E3728
	|-EnumerableSorter<KeyValuePair<int, double>, double>.ComputeKeys
	|
	|-RVA: 0x22E3A04 Offset: 0x22E3A04 VA: 0x22E3A04
	|-EnumerableSorter<KeyValuePair<int, int>, int>.ComputeKeys
	|
	|-RVA: 0x22E3CDC Offset: 0x22E3CDC VA: 0x22E3CDC
	|-EnumerableSorter<KeyValuePair<int, object>, byte>.ComputeKeys
	|
	|-RVA: 0x22E3FB8 Offset: 0x22E3FB8 VA: 0x22E3FB8
	|-EnumerableSorter<KeyValuePair<int, object>, int>.ComputeKeys
	|
	|-RVA: 0x22E4294 Offset: 0x22E4294 VA: 0x22E4294
	|-EnumerableSorter<KeyValuePair<int, object>, object>.ComputeKeys
	|
	|-RVA: 0x22E4570 Offset: 0x22E4570 VA: 0x22E4570
	|-EnumerableSorter<KeyValuePair<int, object>, float>.ComputeKeys
	|
	|-RVA: 0x22E484C Offset: 0x22E484C VA: 0x22E484C
	|-EnumerableSorter<KeyValuePair<int, float>, float>.ComputeKeys
	|
	|-RVA: 0x22E4B24 Offset: 0x22E4B24 VA: 0x22E4B24
	|-EnumerableSorter<KeyValuePair<Int32Enum, object>, int>.ComputeKeys
	|
	|-RVA: 0x22E4E00 Offset: 0x22E4E00 VA: 0x22E4E00
	|-EnumerableSorter<short, byte>.ComputeKeys
	|
	|-RVA: 0x22E50D8 Offset: 0x22E50D8 VA: 0x22E50D8
	|-EnumerableSorter<short, short>.ComputeKeys
	|
	|-RVA: 0x22E53B0 Offset: 0x22E53B0 VA: 0x22E53B0
	|-EnumerableSorter<short, object>.ComputeKeys
	|
	|-RVA: 0x22E5688 Offset: 0x22E5688 VA: 0x22E5688
	|-EnumerableSorter<int, byte>.ComputeKeys
	|
	|-RVA: 0x22E5960 Offset: 0x22E5960 VA: 0x22E5960
	|-EnumerableSorter<int, DateTime>.ComputeKeys
	|
	|-RVA: 0x22E5C38 Offset: 0x22E5C38 VA: 0x22E5C38
	|-EnumerableSorter<int, short>.ComputeKeys
	|
	|-RVA: 0x22E5F10 Offset: 0x22E5F10 VA: 0x22E5F10
	|-EnumerableSorter<int, int>.ComputeKeys
	|
	|-RVA: 0x22E61E8 Offset: 0x22E61E8 VA: 0x22E61E8
	|-EnumerableSorter<int, object>.ComputeKeys
	|
	|-RVA: 0x22E64C0 Offset: 0x22E64C0 VA: 0x22E64C0
	|-EnumerableSorter<int, float>.ComputeKeys
	|
	|-RVA: 0x22E6798 Offset: 0x22E6798 VA: 0x22E6798
	|-EnumerableSorter<object, bool>.ComputeKeys
	|
	|-RVA: 0x22E6A7C Offset: 0x22E6A7C VA: 0x22E6A7C
	|-EnumerableSorter<object, byte>.ComputeKeys
	|
	|-RVA: 0x22E6D54 Offset: 0x22E6D54 VA: 0x22E6D54
	|-EnumerableSorter<object, DateTime>.ComputeKeys
	|
	|-RVA: 0x22E702C Offset: 0x22E702C VA: 0x22E702C
	|-EnumerableSorter<object, int>.ComputeKeys
	|
	|-RVA: 0x22E7304 Offset: 0x22E7304 VA: 0x22E7304
	|-EnumerableSorter<object, object>.ComputeKeys
	|
	|-RVA: 0x22E75DC Offset: 0x22E75DC VA: 0x22E75DC
	|-EnumerableSorter<object, float>.ComputeKeys
	|
	|-RVA: 0x22E78B4 Offset: 0x22E78B4 VA: 0x22E78B4
	|-EnumerableSorter<object, uint>.ComputeKeys
	*/

	// RVA: -1 Offset: -1 Slot: 5
	internal override int CompareKeys(int index1, int index2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22E216C Offset: 0x22E216C VA: 0x22E216C
	|-EnumerableSorter<CupTeamsInfo, byte>.CompareKeys
	|
	|-RVA: 0x22E2444 Offset: 0x22E2444 VA: 0x22E2444
	|-EnumerableSorter<LeagueWeekNumInfo, byte>.CompareKeys
	|
	|-RVA: 0x22E271C Offset: 0x22E271C VA: 0x22E271C
	|-EnumerableSorter<LeagueWeekNumInfo, Int32Enum>.CompareKeys
	|
	|-RVA: 0x22E29F8 Offset: 0x22E29F8 VA: 0x22E29F8
	|-EnumerableSorter<KeyValuePair<DateTime, int>, int>.CompareKeys
	|
	|-RVA: 0x22E2CD4 Offset: 0x22E2CD4 VA: 0x22E2CD4
	|-EnumerableSorter<KeyValuePair<short, double>, double>.CompareKeys
	|
	|-RVA: 0x22E2FC4 Offset: 0x22E2FC4 VA: 0x22E2FC4
	|-EnumerableSorter<KeyValuePair<short, short>, short>.CompareKeys
	|
	|-RVA: 0x22E329C Offset: 0x22E329C VA: 0x22E329C
	|-EnumerableSorter<KeyValuePair<short, float>, float>.CompareKeys
	|
	|-RVA: 0x22E3574 Offset: 0x22E3574 VA: 0x22E3574
	|-EnumerableSorter<KeyValuePair<int, byte>, byte>.CompareKeys
	|
	|-RVA: 0x22E3850 Offset: 0x22E3850 VA: 0x22E3850
	|-EnumerableSorter<KeyValuePair<int, double>, double>.CompareKeys
	|
	|-RVA: 0x22E3B28 Offset: 0x22E3B28 VA: 0x22E3B28
	|-EnumerableSorter<KeyValuePair<int, int>, int>.CompareKeys
	|
	|-RVA: 0x22E3E04 Offset: 0x22E3E04 VA: 0x22E3E04
	|-EnumerableSorter<KeyValuePair<int, object>, byte>.CompareKeys
	|
	|-RVA: 0x22E40E0 Offset: 0x22E40E0 VA: 0x22E40E0
	|-EnumerableSorter<KeyValuePair<int, object>, int>.CompareKeys
	|
	|-RVA: 0x22E43BC Offset: 0x22E43BC VA: 0x22E43BC
	|-EnumerableSorter<KeyValuePair<int, object>, object>.CompareKeys
	|
	|-RVA: 0x22E4698 Offset: 0x22E4698 VA: 0x22E4698
	|-EnumerableSorter<KeyValuePair<int, object>, float>.CompareKeys
	|
	|-RVA: 0x22E4970 Offset: 0x22E4970 VA: 0x22E4970
	|-EnumerableSorter<KeyValuePair<int, float>, float>.CompareKeys
	|
	|-RVA: 0x22E4C4C Offset: 0x22E4C4C VA: 0x22E4C4C
	|-EnumerableSorter<KeyValuePair<Int32Enum, object>, int>.CompareKeys
	|
	|-RVA: 0x22E4F24 Offset: 0x22E4F24 VA: 0x22E4F24
	|-EnumerableSorter<short, byte>.CompareKeys
	|
	|-RVA: 0x22E51FC Offset: 0x22E51FC VA: 0x22E51FC
	|-EnumerableSorter<short, short>.CompareKeys
	|
	|-RVA: 0x22E54D4 Offset: 0x22E54D4 VA: 0x22E54D4
	|-EnumerableSorter<short, object>.CompareKeys
	|
	|-RVA: 0x22E57AC Offset: 0x22E57AC VA: 0x22E57AC
	|-EnumerableSorter<int, byte>.CompareKeys
	|
	|-RVA: 0x22E5A84 Offset: 0x22E5A84 VA: 0x22E5A84
	|-EnumerableSorter<int, DateTime>.CompareKeys
	|
	|-RVA: 0x22E5D5C Offset: 0x22E5D5C VA: 0x22E5D5C
	|-EnumerableSorter<int, short>.CompareKeys
	|
	|-RVA: 0x22E6034 Offset: 0x22E6034 VA: 0x22E6034
	|-EnumerableSorter<int, int>.CompareKeys
	|
	|-RVA: 0x22E630C Offset: 0x22E630C VA: 0x22E630C
	|-EnumerableSorter<int, object>.CompareKeys
	|
	|-RVA: 0x22E65E4 Offset: 0x22E65E4 VA: 0x22E65E4
	|-EnumerableSorter<int, float>.CompareKeys
	|
	|-RVA: 0x22E68C0 Offset: 0x22E68C0 VA: 0x22E68C0
	|-EnumerableSorter<object, bool>.CompareKeys
	|
	|-RVA: 0x22E6BA0 Offset: 0x22E6BA0 VA: 0x22E6BA0
	|-EnumerableSorter<object, byte>.CompareKeys
	|
	|-RVA: 0x22E6E78 Offset: 0x22E6E78 VA: 0x22E6E78
	|-EnumerableSorter<object, DateTime>.CompareKeys
	|
	|-RVA: 0x22E7150 Offset: 0x22E7150 VA: 0x22E7150
	|-EnumerableSorter<object, int>.CompareKeys
	|
	|-RVA: 0x22E7428 Offset: 0x22E7428 VA: 0x22E7428
	|-EnumerableSorter<object, object>.CompareKeys
	|
	|-RVA: 0x22E7700 Offset: 0x22E7700 VA: 0x22E7700
	|-EnumerableSorter<object, float>.CompareKeys
	|
	|-RVA: 0x22E79D8 Offset: 0x22E79D8 VA: 0x22E79D8
	|-EnumerableSorter<object, uint>.CompareKeys
	*/
}

// Namespace: System.Linq
