// namespace: System.Collections.ObjectModel
// kind: class
// source: dump.cs lines 100528-100668

public abstract class KeyedCollection<TKey, TItem> : Collection<TItem> // TypeDefIndex: 1466
{
	// Fields
	private IEqualityComparer<TKey> comparer; // 0x0
	private Dictionary<TKey, TItem> dict; // 0x0
	private int keyCount; // 0x0
	private int threshold; // 0x0

	// Properties
	public TItem Item { get; }
	protected IDictionary<TKey, TItem> Dictionary { get; }

	// Methods

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26934AC Offset: 0x26934AC VA: 0x26934AC
	|-KeyedCollection<object, object>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26934D8 Offset: 0x26934D8 VA: 0x26934D8
	|-KeyedCollection<object, object>..ctor
	|-KeyedCollection<string, JsonProperty>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(IEqualityComparer<TKey> comparer, int dictionaryCreationThreshold) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693500 Offset: 0x2693500 VA: 0x2693500
	|-KeyedCollection<object, object>..ctor
	*/

	// RVA: -1 Offset: -1
	public TItem get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693594 Offset: 0x2693594 VA: 0x2693594
	|-KeyedCollection<string, JsonProperty>.get_Item
	|-KeyedCollection<object, object>.get_Item
	*/

	// RVA: -1 Offset: -1
	public bool Contains(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x269399C Offset: 0x269399C VA: 0x269399C
	|-KeyedCollection<object, object>.Contains
	|-KeyedCollection<string, JsonProperty>.Contains
	*/

	// RVA: -1 Offset: -1
	protected IDictionary<TKey, TItem> get_Dictionary() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693DAC Offset: 0x2693DAC VA: 0x2693DAC
	|-KeyedCollection<string, JsonProperty>.get_Dictionary
	|-KeyedCollection<object, object>.get_Dictionary
	*/

	// RVA: -1 Offset: -1 Slot: 34
	protected override void ClearItems() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693DB4 Offset: 0x2693DB4 VA: 0x2693DB4
	|-KeyedCollection<object, object>.ClearItems
	|-KeyedCollection<string, JsonProperty>.ClearItems
	*/

	// RVA: -1 Offset: -1 Slot: 38
	protected abstract TKey GetKeyForItem(TItem item);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-KeyedCollection<object, object>.GetKeyForItem
	*/

	// RVA: -1 Offset: -1 Slot: 35
	protected override void InsertItem(int index, TItem item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693E10 Offset: 0x2693E10 VA: 0x2693E10
	|-KeyedCollection<object, object>.InsertItem
	|-KeyedCollection<string, JsonProperty>.InsertItem
	*/

	// RVA: -1 Offset: -1 Slot: 36
	protected override void RemoveItem(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693E9C Offset: 0x2693E9C VA: 0x2693E9C
	|-KeyedCollection<object, object>.RemoveItem
	|-KeyedCollection<string, JsonProperty>.RemoveItem
	*/

	// RVA: -1 Offset: -1 Slot: 37
	protected override void SetItem(int index, TItem item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2693FC4 Offset: 0x2693FC4 VA: 0x2693FC4
	|-KeyedCollection<object, object>.SetItem
	|-KeyedCollection<string, JsonProperty>.SetItem
	*/

	// RVA: -1 Offset: -1
	private void AddKey(TKey key, TItem item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26941FC Offset: 0x26941FC VA: 0x26941FC
	|-KeyedCollection<object, object>.AddKey
	*/

	// RVA: -1 Offset: -1
	private void CreateDictionary() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26942BC Offset: 0x26942BC VA: 0x26942BC
	|-KeyedCollection<object, object>.CreateDictionary
	*/

	// RVA: -1 Offset: -1
	private void RemoveKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x26945EC Offset: 0x26945EC VA: 0x26945EC
	|-KeyedCollection<object, object>.RemoveKey
	*/
}

// Namespace: System.Collections.ObjectModel
[DebuggerTypeProxyAttribute] // RVA: 0xD9503C Offset: 0xD9503C VA: 0xD9503C
[DebuggerDisplayAttribute] // RVA: 0xD9503C Offset: 0xD9503C VA: 0xD9503C
[ComVisibleAttribute] // RVA: 0xD9503C Offset: 0xD9503C VA: 0xD9503C
[DefaultMemberAttribute] // RVA: 0xD9503C Offset: 0xD9503C VA: 0xD9503C
[Serializable]
