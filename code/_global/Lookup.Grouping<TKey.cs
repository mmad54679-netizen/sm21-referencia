// namespace: (global)
// kind: class
// source: dump.cs lines 240279-240691

internal class Lookup.Grouping<TKey, TElement> : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable, IList<TElement>, ICollection<TElement> // TypeDefIndex: 3120
{
	// Fields
	internal TKey key; // 0x0
	internal int hashCode; // 0x0
	internal TElement[] elements; // 0x0
	internal int count; // 0x0
	internal Lookup.Grouping<TKey, TElement> hashNext; // 0x0
	internal Lookup.Grouping<TKey, TElement> next; // 0x0

	// Properties
	public TKey Key { get; }
	private int System.Collections.Generic.ICollection<TElement>.Count { get; }
	private bool System.Collections.Generic.ICollection<TElement>.IsReadOnly { get; }
	private TElement System.Collections.Generic.IList<TElement>.Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	internal void Add(TElement element) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFB6C Offset: 0x22EFB6C VA: 0x22EFB6C
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.Add
	|
	|-RVA: 0x22F0008 Offset: 0x22F0008 VA: 0x22F0008
	|-Lookup.Grouping<short, short>.Add
	|
	|-RVA: 0x22F0490 Offset: 0x22F0490 VA: 0x22F0490
	|-Lookup.Grouping<short, object>.Add
	|
	|-RVA: 0x2175B5C Offset: 0x2175B5C VA: 0x2175B5C
	|-Lookup.Grouping<Int32Enum, object>.Add
	|
	|-RVA: 0x2175FE4 Offset: 0x2175FE4 VA: 0x2175FE4
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.Add
	|
	|-RVA: 0x2176480 Offset: 0x2176480 VA: 0x2176480
	|-Lookup.Grouping<object, object>.Add
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA7D1C Offset: 0xDA7D1C VA: 0xDA7D1C
	// RVA: -1 Offset: -1 Slot: 5
	public IEnumerator<TElement> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFC5C Offset: 0x22EFC5C VA: 0x22EFC5C
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.GetEnumerator
	|
	|-RVA: 0x22F00E8 Offset: 0x22F00E8 VA: 0x22F00E8
	|-Lookup.Grouping<short, short>.GetEnumerator
	|
	|-RVA: 0x22F0570 Offset: 0x22F0570 VA: 0x22F0570
	|-Lookup.Grouping<short, object>.GetEnumerator
	|
	|-RVA: 0x2175C3C Offset: 0x2175C3C VA: 0x2175C3C
	|-Lookup.Grouping<Int32Enum, object>.GetEnumerator
	|
	|-RVA: 0x21760D4 Offset: 0x21760D4 VA: 0x21760D4
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x2176560 Offset: 0x2176560 VA: 0x2176560
	|-Lookup.Grouping<object, object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFCD4 Offset: 0x22EFCD4 VA: 0x22EFCD4
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22F0160 Offset: 0x22F0160 VA: 0x22F0160
	|-Lookup.Grouping<short, short>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x22F05E8 Offset: 0x22F05E8 VA: 0x22F05E8
	|-Lookup.Grouping<short, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x2175CB4 Offset: 0x2175CB4 VA: 0x2175CB4
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x217614C Offset: 0x217614C VA: 0x217614C
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x21765D8 Offset: 0x21765D8 VA: 0x21765D8
	|-Lookup.Grouping<object, object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TKey get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFCF8 Offset: 0x22EFCF8 VA: 0x22EFCF8
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.get_Key
	|
	|-RVA: 0x22F0184 Offset: 0x22F0184 VA: 0x22F0184
	|-Lookup.Grouping<short, short>.get_Key
	|
	|-RVA: 0x22F060C Offset: 0x22F060C VA: 0x22F060C
	|-Lookup.Grouping<short, object>.get_Key
	|
	|-RVA: 0x2175CD8 Offset: 0x2175CD8 VA: 0x2175CD8
	|-Lookup.Grouping<Int32Enum, object>.get_Key
	|
	|-RVA: 0x2176170 Offset: 0x2176170 VA: 0x2176170
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.get_Key
	|
	|-RVA: 0x21765FC Offset: 0x21765FC VA: 0x21765FC
	|-Lookup.Grouping<object, object>.get_Key
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private int System.Collections.Generic.ICollection<TElement>.get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFD00 Offset: 0x22EFD00 VA: 0x22EFD00
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.ICollection<TElement>.get_Count
	|
	|-RVA: 0x22F018C Offset: 0x22F018C VA: 0x22F018C
	|-Lookup.Grouping<short, short>.System.Collections.Generic.ICollection<TElement>.get_Count
	|
	|-RVA: 0x22F0614 Offset: 0x22F0614 VA: 0x22F0614
	|-Lookup.Grouping<short, object>.System.Collections.Generic.ICollection<TElement>.get_Count
	|
	|-RVA: 0x2175CE0 Offset: 0x2175CE0 VA: 0x2175CE0
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.ICollection<TElement>.get_Count
	|
	|-RVA: 0x2176178 Offset: 0x2176178 VA: 0x2176178
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TElement>.get_Count
	|
	|-RVA: 0x2176604 Offset: 0x2176604 VA: 0x2176604
	|-Lookup.Grouping<object, object>.System.Collections.Generic.ICollection<TElement>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<TElement>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFD08 Offset: 0x22EFD08 VA: 0x22EFD08
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.ICollection<TElement>.get_IsReadOnly
	|
	|-RVA: 0x22F0194 Offset: 0x22F0194 VA: 0x22F0194
	|-Lookup.Grouping<short, short>.System.Collections.Generic.ICollection<TElement>.get_IsReadOnly
	|
	|-RVA: 0x22F061C Offset: 0x22F061C VA: 0x22F061C
	|-Lookup.Grouping<short, object>.System.Collections.Generic.ICollection<TElement>.get_IsReadOnly
	|
	|-RVA: 0x2175CE8 Offset: 0x2175CE8 VA: 0x2175CE8
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.ICollection<TElement>.get_IsReadOnly
	|
	|-RVA: 0x2176180 Offset: 0x2176180 VA: 0x2176180
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TElement>.get_IsReadOnly
	|
	|-RVA: 0x217660C Offset: 0x217660C VA: 0x217660C
	|-Lookup.Grouping<object, object>.System.Collections.Generic.ICollection<TElement>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private void System.Collections.Generic.ICollection<TElement>.Add(TElement item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFD10 Offset: 0x22EFD10 VA: 0x22EFD10
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.ICollection<TElement>.Add
	|
	|-RVA: 0x22F019C Offset: 0x22F019C VA: 0x22F019C
	|-Lookup.Grouping<short, short>.System.Collections.Generic.ICollection<TElement>.Add
	|
	|-RVA: 0x22F0624 Offset: 0x22F0624 VA: 0x22F0624
	|-Lookup.Grouping<short, object>.System.Collections.Generic.ICollection<TElement>.Add
	|
	|-RVA: 0x2175CF0 Offset: 0x2175CF0 VA: 0x2175CF0
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.ICollection<TElement>.Add
	|
	|-RVA: 0x2176188 Offset: 0x2176188 VA: 0x2176188
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TElement>.Add
	|
	|-RVA: 0x2176614 Offset: 0x2176614 VA: 0x2176614
	|-Lookup.Grouping<object, object>.System.Collections.Generic.ICollection<TElement>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private void System.Collections.Generic.ICollection<TElement>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFD58 Offset: 0x22EFD58 VA: 0x22EFD58
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.ICollection<TElement>.Clear
	|
	|-RVA: 0x22F01E4 Offset: 0x22F01E4 VA: 0x22F01E4
	|-Lookup.Grouping<short, short>.System.Collections.Generic.ICollection<TElement>.Clear
	|
	|-RVA: 0x22F066C Offset: 0x22F066C VA: 0x22F066C
	|-Lookup.Grouping<short, object>.System.Collections.Generic.ICollection<TElement>.Clear
	|
	|-RVA: 0x2175D38 Offset: 0x2175D38 VA: 0x2175D38
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.ICollection<TElement>.Clear
	|
	|-RVA: 0x21761D0 Offset: 0x21761D0 VA: 0x21761D0
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TElement>.Clear
	|
	|-RVA: 0x217665C Offset: 0x217665C VA: 0x217665C
	|-Lookup.Grouping<object, object>.System.Collections.Generic.ICollection<TElement>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.Generic.ICollection<TElement>.Contains(TElement item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFDA0 Offset: 0x22EFDA0 VA: 0x22EFDA0
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.ICollection<TElement>.Contains
	|
	|-RVA: 0x22F022C Offset: 0x22F022C VA: 0x22F022C
	|-Lookup.Grouping<short, short>.System.Collections.Generic.ICollection<TElement>.Contains
	|
	|-RVA: 0x22F06B4 Offset: 0x22F06B4 VA: 0x22F06B4
	|-Lookup.Grouping<short, object>.System.Collections.Generic.ICollection<TElement>.Contains
	|
	|-RVA: 0x2175D80 Offset: 0x2175D80 VA: 0x2175D80
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.ICollection<TElement>.Contains
	|
	|-RVA: 0x2176218 Offset: 0x2176218 VA: 0x2176218
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TElement>.Contains
	|
	|-RVA: 0x21766A4 Offset: 0x21766A4 VA: 0x21766A4
	|-Lookup.Grouping<object, object>.System.Collections.Generic.ICollection<TElement>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private void System.Collections.Generic.ICollection<TElement>.CopyTo(TElement[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFDDC Offset: 0x22EFDDC VA: 0x22EFDDC
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.ICollection<TElement>.CopyTo
	|
	|-RVA: 0x22F0268 Offset: 0x22F0268 VA: 0x22F0268
	|-Lookup.Grouping<short, short>.System.Collections.Generic.ICollection<TElement>.CopyTo
	|
	|-RVA: 0x22F06F0 Offset: 0x22F06F0 VA: 0x22F06F0
	|-Lookup.Grouping<short, object>.System.Collections.Generic.ICollection<TElement>.CopyTo
	|
	|-RVA: 0x2175DBC Offset: 0x2175DBC VA: 0x2175DBC
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.ICollection<TElement>.CopyTo
	|
	|-RVA: 0x2176254 Offset: 0x2176254 VA: 0x2176254
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TElement>.CopyTo
	|
	|-RVA: 0x21766E0 Offset: 0x21766E0 VA: 0x21766E0
	|-Lookup.Grouping<object, object>.System.Collections.Generic.ICollection<TElement>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFDFC Offset: 0x22EFDFC VA: 0x22EFDFC
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.ICollection<TElement>.Remove
	|
	|-RVA: 0x22F0288 Offset: 0x22F0288 VA: 0x22F0288
	|-Lookup.Grouping<short, short>.System.Collections.Generic.ICollection<TElement>.Remove
	|
	|-RVA: 0x22F0710 Offset: 0x22F0710 VA: 0x22F0710
	|-Lookup.Grouping<short, object>.System.Collections.Generic.ICollection<TElement>.Remove
	|
	|-RVA: 0x2175DDC Offset: 0x2175DDC VA: 0x2175DDC
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.ICollection<TElement>.Remove
	|
	|-RVA: 0x2176274 Offset: 0x2176274 VA: 0x2176274
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.ICollection<TElement>.Remove
	|
	|-RVA: 0x2176700 Offset: 0x2176700 VA: 0x2176700
	|-Lookup.Grouping<object, object>.System.Collections.Generic.ICollection<TElement>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private int System.Collections.Generic.IList<TElement>.IndexOf(TElement item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFE44 Offset: 0x22EFE44 VA: 0x22EFE44
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.IList<TElement>.IndexOf
	|
	|-RVA: 0x22F02D0 Offset: 0x22F02D0 VA: 0x22F02D0
	|-Lookup.Grouping<short, short>.System.Collections.Generic.IList<TElement>.IndexOf
	|
	|-RVA: 0x22F0758 Offset: 0x22F0758 VA: 0x22F0758
	|-Lookup.Grouping<short, object>.System.Collections.Generic.IList<TElement>.IndexOf
	|
	|-RVA: 0x2175E24 Offset: 0x2175E24 VA: 0x2175E24
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.IList<TElement>.IndexOf
	|
	|-RVA: 0x21762BC Offset: 0x21762BC VA: 0x21762BC
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.IList<TElement>.IndexOf
	|
	|-RVA: 0x2176748 Offset: 0x2176748 VA: 0x2176748
	|-Lookup.Grouping<object, object>.System.Collections.Generic.IList<TElement>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFE68 Offset: 0x22EFE68 VA: 0x22EFE68
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.IList<TElement>.Insert
	|
	|-RVA: 0x22F02F4 Offset: 0x22F02F4 VA: 0x22F02F4
	|-Lookup.Grouping<short, short>.System.Collections.Generic.IList<TElement>.Insert
	|
	|-RVA: 0x22F077C Offset: 0x22F077C VA: 0x22F077C
	|-Lookup.Grouping<short, object>.System.Collections.Generic.IList<TElement>.Insert
	|
	|-RVA: 0x2175E48 Offset: 0x2175E48 VA: 0x2175E48
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.IList<TElement>.Insert
	|
	|-RVA: 0x21762E0 Offset: 0x21762E0 VA: 0x21762E0
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.IList<TElement>.Insert
	|
	|-RVA: 0x217676C Offset: 0x217676C VA: 0x217676C
	|-Lookup.Grouping<object, object>.System.Collections.Generic.IList<TElement>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private void System.Collections.Generic.IList<TElement>.RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFEB0 Offset: 0x22EFEB0 VA: 0x22EFEB0
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.IList<TElement>.RemoveAt
	|
	|-RVA: 0x22F033C Offset: 0x22F033C VA: 0x22F033C
	|-Lookup.Grouping<short, short>.System.Collections.Generic.IList<TElement>.RemoveAt
	|
	|-RVA: 0x22F07C4 Offset: 0x22F07C4 VA: 0x22F07C4
	|-Lookup.Grouping<short, object>.System.Collections.Generic.IList<TElement>.RemoveAt
	|
	|-RVA: 0x2175E90 Offset: 0x2175E90 VA: 0x2175E90
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.IList<TElement>.RemoveAt
	|
	|-RVA: 0x2176328 Offset: 0x2176328 VA: 0x2176328
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.IList<TElement>.RemoveAt
	|
	|-RVA: 0x21767B4 Offset: 0x21767B4 VA: 0x21767B4
	|-Lookup.Grouping<object, object>.System.Collections.Generic.IList<TElement>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private TElement System.Collections.Generic.IList<TElement>.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFEF8 Offset: 0x22EFEF8 VA: 0x22EFEF8
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.IList<TElement>.get_Item
	|
	|-RVA: 0x22F0384 Offset: 0x22F0384 VA: 0x22F0384
	|-Lookup.Grouping<short, short>.System.Collections.Generic.IList<TElement>.get_Item
	|
	|-RVA: 0x22F080C Offset: 0x22F080C VA: 0x22F080C
	|-Lookup.Grouping<short, object>.System.Collections.Generic.IList<TElement>.get_Item
	|
	|-RVA: 0x2175ED8 Offset: 0x2175ED8 VA: 0x2175ED8
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.IList<TElement>.get_Item
	|
	|-RVA: 0x2176370 Offset: 0x2176370 VA: 0x2176370
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.IList<TElement>.get_Item
	|
	|-RVA: 0x21767FC Offset: 0x21767FC VA: 0x21767FC
	|-Lookup.Grouping<object, object>.System.Collections.Generic.IList<TElement>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFFA8 Offset: 0x22EFFA8 VA: 0x22EFFA8
	|-Lookup.Grouping<short, KeyValuePair<short, object>>.System.Collections.Generic.IList<TElement>.set_Item
	|
	|-RVA: 0x22F0430 Offset: 0x22F0430 VA: 0x22F0430
	|-Lookup.Grouping<short, short>.System.Collections.Generic.IList<TElement>.set_Item
	|
	|-RVA: 0x22F08B8 Offset: 0x22F08B8 VA: 0x22F08B8
	|-Lookup.Grouping<short, object>.System.Collections.Generic.IList<TElement>.set_Item
	|
	|-RVA: 0x2175F84 Offset: 0x2175F84 VA: 0x2175F84
	|-Lookup.Grouping<Int32Enum, object>.System.Collections.Generic.IList<TElement>.set_Item
	|
	|-RVA: 0x2176420 Offset: 0x2176420 VA: 0x2176420
	|-Lookup.Grouping<object, KeyValuePair<object, object>>.System.Collections.Generic.IList<TElement>.set_Item
	|
	|-RVA: 0x21768A8 Offset: 0x21768A8 VA: 0x21768A8
	|-Lookup.Grouping<object, object>.System.Collections.Generic.IList<TElement>.set_Item
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EFFF0 Offset: 0x22EFFF0 VA: 0x22EFFF0
	|-Lookup.Grouping<short, KeyValuePair<short, object>>..ctor
	|
	|-RVA: 0x22F0478 Offset: 0x22F0478 VA: 0x22F0478
	|-Lookup.Grouping<short, short>..ctor
	|
	|-RVA: 0x22F0900 Offset: 0x22F0900 VA: 0x22F0900
	|-Lookup.Grouping<short, object>..ctor
	|
	|-RVA: 0x2175FCC Offset: 0x2175FCC VA: 0x2175FCC
	|-Lookup.Grouping<Int32Enum, object>..ctor
	|
	|-RVA: 0x2176468 Offset: 0x2176468 VA: 0x2176468
	|-Lookup.Grouping<object, KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x21768F0 Offset: 0x21768F0 VA: 0x21768F0
	|-Lookup.Grouping<object, object>..ctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA54E4 Offset: 0xDA54E4 VA: 0xDA54E4
