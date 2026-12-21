// namespace: System.Collections.Concurrent
// kind: class
// source: dump.cs lines 109366-110006

public class ConcurrentDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>> // TypeDefIndex: 1470
{
	// Fields
	private ConcurrentDictionary.Tables<TKey, TValue> _tables; // 0x0
	private IEqualityComparer<TKey> _comparer; // 0x0
	private readonly bool _growLockArray; // 0x0
	private int _budget; // 0x0
	private static readonly bool s_isValueWriteAtomic; // 0x0

	// Properties
	public TValue Item { get; set; }
	public int Count { get; }
	public ICollection<TKey> Keys { get; }
	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys { get; }
	public ICollection<TValue> Values { get; }
	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values { get; }
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private object System.Collections.IDictionary.Item { get; set; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private static int DefaultConcurrencyLevel { get; }

	// Methods

	// RVA: -1 Offset: -1
	private static bool IsValueWriteAtomic() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279880C Offset: 0x279880C VA: 0x279880C
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.IsValueWriteAtomic
	|
	|-RVA: 0x279CEFC Offset: 0x279CEFC VA: 0x279CEFC
	|-ConcurrentDictionary<object, object>.IsValueWriteAtomic
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2798918 Offset: 0x2798918 VA: 0x2798918
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>..ctor
	|
	|-RVA: 0x279D008 Offset: 0x279D008 VA: 0x279D008
	|-ConcurrentDictionary<object, object>..ctor
	|-ConcurrentDictionary<MemberHolder, MemberInfo[]>..ctor
	|-ConcurrentDictionary<string, object>..ctor
	|-ConcurrentDictionary<Type, Tuple<bool, bool, bool, bool>>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(int concurrencyLevel, int capacity, bool growLockArray, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27989EC Offset: 0x27989EC VA: 0x27989EC
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>..ctor
	|
	|-RVA: 0x279D0DC Offset: 0x279D0DC VA: 0x279D0DC
	|-ConcurrentDictionary<object, object>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool TryAdd(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2798C58 Offset: 0x2798C58 VA: 0x2798C58
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.TryAdd
	|
	|-RVA: 0x279D348 Offset: 0x279D348 VA: 0x279D348
	|-ConcurrentDictionary<object, object>.TryAdd
	*/

	// RVA: -1 Offset: -1 Slot: 34
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2798D78 Offset: 0x2798D78 VA: 0x2798D78
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.ContainsKey
	|
	|-RVA: 0x279D4D8 Offset: 0x279D4D8 VA: 0x279D4D8
	|-ConcurrentDictionary<object, object>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public bool TryRemove(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2798DB8 Offset: 0x2798DB8 VA: 0x2798DB8
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.TryRemove
	|
	|-RVA: 0x279D5C0 Offset: 0x279D5C0 VA: 0x279D5C0
	|-ConcurrentDictionary<object, object>.TryRemove
	*/

	// RVA: -1 Offset: -1
	private bool TryRemoveInternal(TKey key, out TValue value, bool matchValue, TValue oldValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2798DE4 Offset: 0x2798DE4 VA: 0x2798DE4
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.TryRemoveInternal
	|
	|-RVA: 0x279D6A8 Offset: 0x279D6A8 VA: 0x279D6A8
	|-ConcurrentDictionary<object, object>.TryRemoveInternal
	*/

	// RVA: -1 Offset: -1 Slot: 35
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279932C Offset: 0x279932C VA: 0x279932C
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.TryGetValue
	|
	|-RVA: 0x279DBDC Offset: 0x279DBDC VA: 0x279DBDC
	|-ConcurrentDictionary<object, object>.TryGetValue
	|-ConcurrentDictionary<string, object>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	private bool TryGetValueInternal(TKey key, int hashcode, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279942C Offset: 0x279942C VA: 0x279942C
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.TryGetValueInternal
	|
	|-RVA: 0x279DD4C Offset: 0x279DD4C VA: 0x279DD4C
	|-ConcurrentDictionary<object, object>.TryGetValueInternal
	*/

	// RVA: -1 Offset: -1 Slot: 27
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2799624 Offset: 0x2799624 VA: 0x2799624
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.Clear
	|
	|-RVA: 0x279DF28 Offset: 0x279DF28 VA: 0x279DF28
	|-ConcurrentDictionary<object, object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2799858 Offset: 0x2799858 VA: 0x2799858
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x279E15C Offset: 0x279E15C VA: 0x279E15C
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	*/

	// RVA: -1 Offset: -1
	private void CopyToPairs(KeyValuePair<TKey, TValue>[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2799AD4 Offset: 0x2799AD4 VA: 0x2799AD4
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.CopyToPairs
	|
	|-RVA: 0x279E3D8 Offset: 0x279E3D8 VA: 0x279E3D8
	|-ConcurrentDictionary<object, object>.CopyToPairs
	*/

	// RVA: -1 Offset: -1
	private void CopyToEntries(DictionaryEntry[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2799BE4 Offset: 0x2799BE4 VA: 0x2799BE4
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.CopyToEntries
	|
	|-RVA: 0x279E4B8 Offset: 0x279E4B8 VA: 0x279E4B8
	|-ConcurrentDictionary<object, object>.CopyToEntries
	*/

	// RVA: -1 Offset: -1
	private void CopyToObjects(object[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2799CF8 Offset: 0x2799CF8 VA: 0x2799CF8
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.CopyToObjects
	|
	|-RVA: 0x279E58C Offset: 0x279E58C VA: 0x279E58C
	|-ConcurrentDictionary<object, object>.CopyToObjects
	*/

	[IteratorStateMachineAttribute] // RVA: 0xD9AFC4 Offset: 0xD9AFC4 VA: 0xD9AFC4
	// RVA: -1 Offset: -1 Slot: 19
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2799E44 Offset: 0x2799E44 VA: 0x2799E44
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.GetEnumerator
	|
	|-RVA: 0x279E6C8 Offset: 0x279E6C8 VA: 0x279E6C8
	|-ConcurrentDictionary<object, object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	private bool TryAddInternal(TKey key, int hashcode, TValue value, bool updateIfExists, bool acquireLock, out TValue resultingValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2799EBC Offset: 0x2799EBC VA: 0x2799EBC
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.TryAddInternal
	|
	|-RVA: 0x279E740 Offset: 0x279E740 VA: 0x279E740
	|-ConcurrentDictionary<object, object>.TryAddInternal
	*/

	// RVA: -1 Offset: -1 Slot: 36
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279A5E0 Offset: 0x279A5E0 VA: 0x279A5E0
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.get_Item
	|
	|-RVA: 0x279EE48 Offset: 0x279EE48 VA: 0x279EE48
	|-ConcurrentDictionary<object, object>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279A6B0 Offset: 0x279A6B0 VA: 0x279A6B0
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.set_Item
	|
	|-RVA: 0x279EF18 Offset: 0x279EF18 VA: 0x279EF18
	|-ConcurrentDictionary<object, object>.set_Item
	|-ConcurrentDictionary<string, object>.set_Item
	*/

	// RVA: -1 Offset: -1
	private static void ThrowKeyNotFoundException() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279A7CC Offset: 0x279A7CC VA: 0x279A7CC
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.ThrowKeyNotFoundException
	|
	|-RVA: 0x279F0A4 Offset: 0x279F0A4 VA: 0x279F0A4
	|-ConcurrentDictionary<object, object>.ThrowKeyNotFoundException
	*/

	// RVA: -1 Offset: -1
	private static void ThrowKeyNullException() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279A82C Offset: 0x279A82C VA: 0x279A82C
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.ThrowKeyNullException
	|
	|-RVA: 0x279F104 Offset: 0x279F104 VA: 0x279F104
	|-ConcurrentDictionary<object, object>.ThrowKeyNullException
	*/

	// RVA: -1 Offset: -1 Slot: 39
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279A898 Offset: 0x279A898 VA: 0x279A898
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.get_Count
	|
	|-RVA: 0x279F170 Offset: 0x279F170 VA: 0x279F170
	|-ConcurrentDictionary<object, object>.get_Count
	*/

	// RVA: -1 Offset: -1
	private int GetCountInternal() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279A980 Offset: 0x279A980 VA: 0x279A980
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.GetCountInternal
	|
	|-RVA: 0x279F258 Offset: 0x279F258 VA: 0x279F258
	|-ConcurrentDictionary<object, object>.GetCountInternal
	*/

	// RVA: -1 Offset: -1
	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279F2FC Offset: 0x279F2FC VA: 0x279F2FC
	|-ConcurrentDictionary<Type, Tuple<bool, bool, bool, bool>>.GetOrAdd
	|-ConcurrentDictionary<object, object>.GetOrAdd
	|-ConcurrentDictionary<MemberHolder, MemberInfo[]>.GetOrAdd
	|
	|-RVA: 0x279AA24 Offset: 0x279AA24 VA: 0x279AA24
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.GetOrAdd
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279ABF8 Offset: 0x279ABF8 VA: 0x279ABF8
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.IDictionary<TKey,TValue>.Add
	|
	|-RVA: 0x279F538 Offset: 0x279F538 VA: 0x279F538
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279ACC4 Offset: 0x279ACC4 VA: 0x279ACC4
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.IDictionary<TKey,TValue>.Remove
	|
	|-RVA: 0x279F5FC Offset: 0x279F5FC VA: 0x279F5FC
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public ICollection<TKey> get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AD04 Offset: 0x279AD04 VA: 0x279AD04
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.get_Keys
	|
	|-RVA: 0x279F63C Offset: 0x279F63C VA: 0x279F63C
	|-ConcurrentDictionary<object, object>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 37
	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AD28 Offset: 0x279AD28 VA: 0x279AD28
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x279F660 Offset: 0x279F660 VA: 0x279F660
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public ICollection<TValue> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AD4C Offset: 0x279AD4C VA: 0x279AD4C
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.get_Values
	|
	|-RVA: 0x279F684 Offset: 0x279F684 VA: 0x279F684
	|-ConcurrentDictionary<object, object>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 38
	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AD70 Offset: 0x279AD70 VA: 0x279AD70
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x279F6A8 Offset: 0x279F6A8 VA: 0x279F6A8
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AD94 Offset: 0x279AD94 VA: 0x279AD94
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x279F6CC Offset: 0x279F6CC VA: 0x279F6CC
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AE58 Offset: 0x279AE58 VA: 0x279AE58
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x279F784 Offset: 0x279F784 VA: 0x279F784
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AEE8 Offset: 0x279AEE8 VA: 0x279AEE8
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x279F80C Offset: 0x279F80C VA: 0x279F80C
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AEF0 Offset: 0x279AEF0 VA: 0x279AEF0
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x279F814 Offset: 0x279F814 VA: 0x279F814
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AF80 Offset: 0x279AF80 VA: 0x279AF80
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x279F8F4 Offset: 0x279F8F4 VA: 0x279F8F4
	|-ConcurrentDictionary<object, object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IDictionary.Add(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279AFA4 Offset: 0x279AFA4 VA: 0x279AFA4
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x279F918 Offset: 0x279F918 VA: 0x279F918
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.Add
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private bool System.Collections.IDictionary.Contains(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B298 Offset: 0x279B298 VA: 0x279B298
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x279FC00 Offset: 0x279FC00 VA: 0x279FC00
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B400 Offset: 0x279B400 VA: 0x279B400
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x279FD64 Offset: 0x279FD64 VA: 0x279FD64
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 28
	private bool System.Collections.IDictionary.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B46C Offset: 0x279B46C VA: 0x279B46C
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x279FDD0 Offset: 0x279FDD0 VA: 0x279FDD0
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private ICollection System.Collections.IDictionary.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B474 Offset: 0x279B474 VA: 0x279B474
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x279FDD8 Offset: 0x279FDD8 VA: 0x279FDD8
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 30
	private void System.Collections.IDictionary.Remove(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B498 Offset: 0x279B498 VA: 0x279B498
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x279FDFC Offset: 0x279FDFC VA: 0x279FDFC
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private ICollection System.Collections.IDictionary.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B5F0 Offset: 0x279B5F0 VA: 0x279B5F0
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x279FF50 Offset: 0x279FF50 VA: 0x279FF50
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private object System.Collections.IDictionary.get_Item(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B614 Offset: 0x279B614 VA: 0x279B614
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x279FF74 Offset: 0x279FF74 VA: 0x279FF74
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.IDictionary.set_Item(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B778 Offset: 0x279B778 VA: 0x279B778
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x27A00D4 Offset: 0x27A00D4 VA: 0x27A00D4
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279B9CC Offset: 0x279B9CC VA: 0x279B9CC
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x27A0320 Offset: 0x27A0320 VA: 0x27A0320
	|-ConcurrentDictionary<object, object>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 33
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279BD4C Offset: 0x279BD4C VA: 0x279BD4C
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x27A06A0 Offset: 0x27A06A0 VA: 0x27A06A0
	|-ConcurrentDictionary<object, object>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1
	private void GrowTable(ConcurrentDictionary.Tables<TKey, TValue> tables) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279BDB8 Offset: 0x279BDB8 VA: 0x279BDB8
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.GrowTable
	|
	|-RVA: 0x27A070C Offset: 0x27A070C VA: 0x27A070C
	|-ConcurrentDictionary<object, object>.GrowTable
	*/

	// RVA: -1 Offset: -1
	private static int GetBucket(int hashcode, int bucketCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279C634 Offset: 0x279C634 VA: 0x279C634
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.GetBucket
	|
	|-RVA: 0x27A0F7C Offset: 0x27A0F7C VA: 0x27A0F7C
	|-ConcurrentDictionary<object, object>.GetBucket
	*/

	// RVA: -1 Offset: -1
	private static void GetBucketAndLockNo(int hashcode, out int bucketNo, out int lockNo, int bucketCount, int lockCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279C644 Offset: 0x279C644 VA: 0x279C644
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.GetBucketAndLockNo
	|
	|-RVA: 0x27A0F8C Offset: 0x27A0F8C VA: 0x27A0F8C
	|-ConcurrentDictionary<object, object>.GetBucketAndLockNo
	*/

	// RVA: -1 Offset: -1
	private static int get_DefaultConcurrencyLevel() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279C664 Offset: 0x279C664 VA: 0x279C664
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.get_DefaultConcurrencyLevel
	|
	|-RVA: 0x27A0FAC Offset: 0x27A0FAC VA: 0x27A0FAC
	|-ConcurrentDictionary<object, object>.get_DefaultConcurrencyLevel
	*/

	// RVA: -1 Offset: -1
	private void AcquireAllLocks(ref int locksAcquired) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279C66C Offset: 0x279C66C VA: 0x279C66C
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.AcquireAllLocks
	|
	|-RVA: 0x27A0FB4 Offset: 0x27A0FB4 VA: 0x27A0FB4
	|-ConcurrentDictionary<object, object>.AcquireAllLocks
	*/

	// RVA: -1 Offset: -1
	private void AcquireLocks(int fromInclusive, int toExclusive, ref int locksAcquired) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279C7B0 Offset: 0x279C7B0 VA: 0x279C7B0
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.AcquireLocks
	|
	|-RVA: 0x27A10F8 Offset: 0x27A10F8 VA: 0x27A10F8
	|-ConcurrentDictionary<object, object>.AcquireLocks
	*/

	// RVA: -1 Offset: -1
	private void ReleaseLocks(int fromInclusive, int toExclusive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279C8C8 Offset: 0x279C8C8 VA: 0x279C8C8
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.ReleaseLocks
	|
	|-RVA: 0x27A1210 Offset: 0x27A1210 VA: 0x27A1210
	|-ConcurrentDictionary<object, object>.ReleaseLocks
	*/

	// RVA: -1 Offset: -1
	private ReadOnlyCollection<TKey> GetKeys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279C948 Offset: 0x279C948 VA: 0x279C948
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.GetKeys
	|
	|-RVA: 0x27A1290 Offset: 0x27A1290 VA: 0x27A1290
	|-ConcurrentDictionary<object, object>.GetKeys
	*/

	// RVA: -1 Offset: -1
	private ReadOnlyCollection<TValue> GetValues() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279CBD0 Offset: 0x279CBD0 VA: 0x279CBD0
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>.GetValues
	|
	|-RVA: 0x27A1518 Offset: 0x27A1518 VA: 0x27A1518
	|-ConcurrentDictionary<object, object>.GetValues
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279CE58 Offset: 0x279CE58 VA: 0x279CE58
	|-ConcurrentDictionary<StructMultiKey<object, object>, object>..cctor
	|
	|-RVA: 0x27A17A0 Offset: 0x27A17A0 VA: 0x27A17A0
	|-ConcurrentDictionary<object, object>..cctor
	*/
}

// Namespace: 
