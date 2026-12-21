// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 379226-379513

internal class DictionaryWrapper<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IWrappedDictionary, IDictionary, ICollection // TypeDefIndex: 6798
{
	// Fields
	[NullableAttribute] // RVA: 0xE1618C Offset: 0xE1618C VA: 0xE1618C
	private readonly IDictionary _dictionary; // 0x0
	[NullableAttribute] // RVA: 0xE161A0 Offset: 0xE161A0 VA: 0xE161A0
	private readonly IDictionary<TKey, TValue> _genericDictionary; // 0x0
	[NullableAttribute] // RVA: 0xE16214 Offset: 0xE16214 VA: 0xE16214
	private readonly IReadOnlyDictionary<TKey, TValue> _readOnlyDictionary; // 0x0
	[NullableAttribute] // RVA: 0xE16288 Offset: 0xE16288 VA: 0xE16288
	private object _syncRoot; // 0x0

	// Properties
	internal IDictionary<TKey, TValue> GenericDictionary { get; }
	public ICollection<TKey> Keys { get; }
	public ICollection<TValue> Values { get; }
	public TValue Item { get; set; }
	public int Count { get; }
	public bool IsReadOnly { get; }
	[NullableAttribute] // RVA: 0xE21840 Offset: 0xE21840 VA: 0xE21840
	private object System.Collections.IDictionary.Item { get; set; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	public object UnderlyingDictionary { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IDictionary dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20509AC Offset: 0x20509AC VA: 0x20509AC
	|-DictionaryWrapper<object, object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2050A28 Offset: 0x2050A28 VA: 0x2050A28
	|-DictionaryWrapper<object, object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IReadOnlyDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2050AA4 Offset: 0x2050AA4 VA: 0x2050AA4
	|-DictionaryWrapper<object, object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal IDictionary<TKey, TValue> get_GenericDictionary() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2050B20 Offset: 0x2050B20 VA: 0x2050B20
	|-DictionaryWrapper<object, object>.get_GenericDictionary
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2050B28 Offset: 0x2050B28 VA: 0x2050B28
	|-DictionaryWrapper<object, object>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2050C94 Offset: 0x2050C94 VA: 0x2050C94
	|-DictionaryWrapper<object, object>.ContainsKey
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public ICollection<TKey> get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2050E50 Offset: 0x2050E50 VA: 0x2050E50
	|-DictionaryWrapper<object, object>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2051070 Offset: 0x2051070 VA: 0x2051070
	|-DictionaryWrapper<object, object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20512A4 Offset: 0x20512A4 VA: 0x20512A4
	|-DictionaryWrapper<object, object>.TryGetValue
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public ICollection<TValue> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2051570 Offset: 0x2051570 VA: 0x2051570
	|-DictionaryWrapper<object, object>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2051790 Offset: 0x2051790 VA: 0x2051790
	|-DictionaryWrapper<object, object>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20519C0 Offset: 0x20519C0 VA: 0x20519C0
	|-DictionaryWrapper<object, object>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void Add(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2051B50 Offset: 0x2051B50 VA: 0x2051B50
	|-DictionaryWrapper<object, object>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 28
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2051D7C Offset: 0x2051D7C VA: 0x2051D7C
	|-DictionaryWrapper<object, object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public bool Contains(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2051F00 Offset: 0x2051F00 VA: 0x2051F00
	|-DictionaryWrapper<object, object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2052128 Offset: 0x2052128 VA: 0x2052128
	|-DictionaryWrapper<object, object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20525B4 Offset: 0x20525B4 VA: 0x20525B4
	|-DictionaryWrapper<object, object>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 29
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x205275C Offset: 0x205275C VA: 0x205275C
	|-DictionaryWrapper<object, object>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 18
	public bool Remove(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20528C4 Offset: 0x20528C4 VA: 0x20528C4
	|-DictionaryWrapper<object, object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2052B88 Offset: 0x2052B88 VA: 0x2052B88
	|-DictionaryWrapper<object, object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2052EF4 Offset: 0x2052EF4 VA: 0x2052EF4
	|-DictionaryWrapper<object, object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private void System.Collections.IDictionary.Add(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2052F18 Offset: 0x2052F18 VA: 0x2052F18
	|-DictionaryWrapper<object, object>.System.Collections.IDictionary.Add
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private object System.Collections.IDictionary.get_Item(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2053164 Offset: 0x2053164 VA: 0x2053164
	|-DictionaryWrapper<object, object>.System.Collections.IDictionary.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private void System.Collections.IDictionary.set_Item(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20533D0 Offset: 0x20533D0 VA: 0x20533D0
	|-DictionaryWrapper<object, object>.System.Collections.IDictionary.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 30
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x205361C Offset: 0x205361C VA: 0x205361C
	|-DictionaryWrapper<object, object>.System.Collections.IDictionary.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private bool System.Collections.IDictionary.Contains(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2053830 Offset: 0x2053830 VA: 0x2053830
	|-DictionaryWrapper<object, object>.System.Collections.IDictionary.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private ICollection System.Collections.IDictionary.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2053A88 Offset: 0x2053A88 VA: 0x2053A88
	|-DictionaryWrapper<object, object>.System.Collections.IDictionary.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 31
	public void Remove(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2053C60 Offset: 0x2053C60 VA: 0x2053C60
	|-DictionaryWrapper<object, object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private ICollection System.Collections.IDictionary.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2053E54 Offset: 0x2053E54 VA: 0x2053E54
	|-DictionaryWrapper<object, object>.System.Collections.IDictionary.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 32
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x205402C Offset: 0x205402C VA: 0x205402C
	|-DictionaryWrapper<object, object>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 34
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2054220 Offset: 0x2054220 VA: 0x2054220
	|-DictionaryWrapper<object, object>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 21
	public object get_UnderlyingDictionary() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x205429C Offset: 0x205429C VA: 0x205429C
	|-DictionaryWrapper<object, object>.get_UnderlyingDictionary
	*/
}

// Namespace: 
[IsReadOnlyAttribute] // RVA: 0xE134A4 Offset: 0xE134A4 VA: 0xE134A4
[NullableAttribute] // RVA: 0xE134A4 Offset: 0xE134A4 VA: 0xE134A4
