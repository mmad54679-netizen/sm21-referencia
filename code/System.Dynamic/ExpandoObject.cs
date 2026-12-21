// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258174-258293

public sealed class ExpandoObject : IDynamicMetaObjectProvider, IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, INotifyPropertyChanged // TypeDefIndex: 3703
{
	// Fields
	private static readonly MethodInfo ExpandoTryGetValue; // 0x0
	private static readonly MethodInfo ExpandoTrySetValue; // 0x8
	private static readonly MethodInfo ExpandoTryDeleteValue; // 0x10
	private static readonly MethodInfo ExpandoPromoteClass; // 0x18
	private static readonly MethodInfo ExpandoCheckVersion; // 0x20
	internal readonly object LockObject; // 0x10
	private ExpandoObject.ExpandoData _data; // 0x18
	private int _count; // 0x20
	internal static readonly object Uninitialized; // 0x28
	private PropertyChangedEventHandler _propertyChanged; // 0x28

	// Properties
	internal ExpandoClass Class { get; }
	private ICollection<string> System.Collections.Generic.IDictionary<System.String,System.Object>.Keys { get; }
	private ICollection<object> System.Collections.Generic.IDictionary<System.String,System.Object>.Values { get; }
	private object System.Collections.Generic.IDictionary<System.String,System.Object>.Item { get; set; }
	private int System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Count { get; }
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.IsReadOnly { get; }

	// Methods

	// RVA: 0x22B4298 Offset: 0x22B4298 VA: 0x22B4298
	public void .ctor() { }

	// RVA: 0x22B4334 Offset: 0x22B4334 VA: 0x22B4334
	internal bool TryGetValue(object indexClass, int index, string name, bool ignoreCase, out object value) { }

	// RVA: 0x22B4514 Offset: 0x22B4514 VA: 0x22B4514
	internal void TrySetValue(object indexClass, int index, object value, string name, bool ignoreCase, bool add) { }

	// RVA: 0x22B4970 Offset: 0x22B4970 VA: 0x22B4970
	internal bool TryDeleteValue(object indexClass, int index, string name, bool ignoreCase, object deleteValue) { }

	// RVA: 0x22B4178 Offset: 0x22B4178 VA: 0x22B4178
	internal bool IsDeletedMember(int index) { }

	// RVA: 0x22B4C78 Offset: 0x22B4C78 VA: 0x22B4C78
	internal ExpandoClass get_Class() { }

	// RVA: 0x22B4828 Offset: 0x22B4828 VA: 0x22B4828
	private ExpandoObject.ExpandoData PromoteClassCore(ExpandoClass oldClass, ExpandoClass newClass) { }

	// RVA: 0x22B4E40 Offset: 0x22B4E40 VA: 0x22B4E40
	internal void PromoteClass(object oldClass, object newClass) { }

	// RVA: 0x22B4F7C Offset: 0x22B4F7C VA: 0x22B4F7C Slot: 4
	private DynamicMetaObject System.Dynamic.IDynamicMetaObjectProvider.GetMetaObject(Expression parameter) { }

	// RVA: 0x22B50A8 Offset: 0x22B50A8 VA: 0x22B50A8
	private void TryAddMember(string key, object value) { }

	// RVA: 0x22B5128 Offset: 0x22B5128 VA: 0x22B5128
	private bool TryGetValueForKey(string key, out object value) { }

	// RVA: 0x22B5140 Offset: 0x22B5140 VA: 0x22B5140
	private bool ExpandoContainsKey(string key) { }

	// RVA: 0x22B5170 Offset: 0x22B5170 VA: 0x22B5170 Slot: 7
	private ICollection<string> System.Collections.Generic.IDictionary<System.String,System.Object>.get_Keys() { }

	// RVA: 0x22B529C Offset: 0x22B529C VA: 0x22B529C Slot: 8
	private ICollection<object> System.Collections.Generic.IDictionary<System.String,System.Object>.get_Values() { }

	// RVA: 0x22B53C8 Offset: 0x22B53C8 VA: 0x22B53C8 Slot: 5
	private object System.Collections.Generic.IDictionary<System.String,System.Object>.get_Item(string key) { }

	// RVA: 0x22B54CC Offset: 0x22B54CC VA: 0x22B54CC Slot: 6
	private void System.Collections.Generic.IDictionary<System.String,System.Object>.set_Item(string key, object value) { }

	// RVA: 0x22B554C Offset: 0x22B554C VA: 0x22B554C Slot: 10
	private void System.Collections.Generic.IDictionary<System.String,System.Object>.Add(string key, object value) { }

	// RVA: 0x22B5550 Offset: 0x22B5550 VA: 0x22B5550 Slot: 9
	private bool System.Collections.Generic.IDictionary<System.String,System.Object>.ContainsKey(string key) { }

	// RVA: 0x22B5620 Offset: 0x22B5620 VA: 0x22B5620 Slot: 11
	private bool System.Collections.Generic.IDictionary<System.String,System.Object>.Remove(string key) { }

	// RVA: 0x22B56C0 Offset: 0x22B56C0 VA: 0x22B56C0 Slot: 12
	private bool System.Collections.Generic.IDictionary<System.String,System.Object>.TryGetValue(string key, out object value) { }

	// RVA: 0x22B56D8 Offset: 0x22B56D8 VA: 0x22B56D8 Slot: 13
	private int System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Count() { }

	// RVA: 0x22B56E0 Offset: 0x22B56E0 VA: 0x22B56E0 Slot: 14
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_IsReadOnly() { }

	// RVA: 0x22B56E8 Offset: 0x22B56E8 VA: 0x22B56E8 Slot: 15
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Add(KeyValuePair<string, object> item) { }

	// RVA: 0x22B5744 Offset: 0x22B5744 VA: 0x22B5744 Slot: 16
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Clear() { }

	// RVA: 0x22B592C Offset: 0x22B592C VA: 0x22B592C Slot: 17
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Contains(KeyValuePair<string, object> item) { }

	// RVA: 0x22B59C4 Offset: 0x22B59C4 VA: 0x22B59C4 Slot: 18
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex) { }

	// RVA: 0x22B5D00 Offset: 0x22B5D00 VA: 0x22B5D00 Slot: 19
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Remove(KeyValuePair<string, object> item) { }

	// RVA: 0x22B5D68 Offset: 0x22B5D68 VA: 0x22B5D68 Slot: 20
	private IEnumerator<KeyValuePair<string, object>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.GetEnumerator() { }

	// RVA: 0x22B5E0C Offset: 0x22B5E0C VA: 0x22B5E0C Slot: 21
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[IteratorStateMachineAttribute] // RVA: 0xDA9DE0 Offset: 0xDA9DE0 VA: 0xDA9DE0
	// RVA: 0x22B5D84 Offset: 0x22B5D84 VA: 0x22B5D84
	private IEnumerator<KeyValuePair<string, object>> GetExpandoEnumerator(ExpandoObject.ExpandoData data, int version) { }

	// RVA: 0x22B5E54 Offset: 0x22B5E54 VA: 0x22B5E54
	private static void .cctor() { }
}

// Namespace: 
