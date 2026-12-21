// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 385438-385665

public abstract class JContainer : JToken, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable, IBindingList, ICollection, IList, INotifyCollectionChanged // TypeDefIndex: 6933
{
	// Fields
	[NullableAttribute] // RVA: 0xE18C10 Offset: 0xE18C10 VA: 0xE18C10
	internal ListChangedEventHandler _listChanged; // 0x30
	[NullableAttribute] // RVA: 0xE18C24 Offset: 0xE18C24 VA: 0xE18C24
	internal AddingNewEventHandler _addingNew; // 0x38
	[NullableAttribute] // RVA: 0xE18C38 Offset: 0xE18C38 VA: 0xE18C38
	internal NotifyCollectionChangedEventHandler _collectionChanged; // 0x40
	[NullableAttribute] // RVA: 0xE18C4C Offset: 0xE18C4C VA: 0xE18C4C
	private object _syncRoot; // 0x48
	private bool _busy; // 0x50

	// Properties
	protected abstract IList<JToken> ChildrenTokens { get; }
	public override bool HasValues { get; }
	[NullableAttribute] // RVA: 0xE22410 Offset: 0xE22410 VA: 0xE22410
	public override JToken First { get; }
	[NullableAttribute] // RVA: 0xE22424 Offset: 0xE22424 VA: 0xE22424
	public override JToken Last { get; }
	private JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Item { get; set; }
	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private object System.Collections.IList.Item { get; set; }
	public int Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 46
	protected abstract IList<JToken> get_ChildrenTokens();

	// RVA: 0x1CB3CDC Offset: 0x1CB3CDC VA: 0x1CB3CDC
	internal void .ctor() { }

	// RVA: 0x1CB3DC0 Offset: 0x1CB3DC0 VA: 0x1CB3DC0
	internal void .ctor(JContainer other) { }

	// RVA: 0x1CB54F8 Offset: 0x1CB54F8 VA: 0x1CB54F8
	internal void CheckReentrancy() { }

	// RVA: 0x1CB55D4 Offset: 0x1CB55D4 VA: 0x1CB55D4 Slot: 47
	protected virtual void OnListChanged(ListChangedEventArgs e) { }

	// RVA: 0x1CB5640 Offset: 0x1CB5640 VA: 0x1CB5640 Slot: 48
	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	// RVA: 0x1CB56AC Offset: 0x1CB56AC VA: 0x1CB56AC Slot: 13
	public override bool get_HasValues() { }

	[NullableContextAttribute] // RVA: 0xE1C438 Offset: 0xE1C438 VA: 0xE1C438
	// RVA: 0x1CB577C Offset: 0x1CB577C VA: 0x1CB577C Slot: 15
	public override JToken get_First() { }

	[NullableContextAttribute] // RVA: 0xE1C44C Offset: 0xE1C44C VA: 0xE1C44C
	// RVA: 0x1CB58C4 Offset: 0x1CB58C4 VA: 0x1CB58C4 Slot: 16
	public override JToken get_Last() { }

	// RVA: 0x1CB5A0C Offset: 0x1CB5A0C VA: 0x1CB5A0C Slot: 17
	public override JEnumerable<JToken> Children() { }

	// RVA: 0x1CB5A88 Offset: 0x1CB5A88 VA: 0x1CB5A88
	public IEnumerable<JToken> Descendants() { }

	// RVA: 0x1CB5B24 Offset: 0x1CB5B24 VA: 0x1CB5B24
	public IEnumerable<JToken> DescendantsAndSelf() { }

	[IteratorStateMachineAttribute] // RVA: 0xE1C460 Offset: 0xE1C460 VA: 0xE1C460
	// RVA: 0x1CB5A90 Offset: 0x1CB5A90 VA: 0x1CB5A90
	internal IEnumerable<JToken> GetDescendants(bool self) { }

	[NullableContextAttribute] // RVA: 0xE1C4C4 Offset: 0xE1C4C4 VA: 0xE1C4C4
	// RVA: 0x1CB5B64 Offset: 0x1CB5B64 VA: 0x1CB5B64
	internal bool IsMultiContent(object content) { }

	// RVA: 0x1CB5C2C Offset: 0x1CB5C2C VA: 0x1CB5C2C
	internal JToken EnsureParentToken(JToken item, bool skipParentCheck) { }

	[NullableContextAttribute] // RVA: 0xE1C4D8 Offset: 0xE1C4D8 VA: 0xE1C4D8
	// RVA: -1 Offset: -1 Slot: 49
	internal abstract int IndexOfItem(JToken item);

	[NullableContextAttribute] // RVA: 0xE1C4EC Offset: 0xE1C4EC VA: 0xE1C4EC
	// RVA: 0x1CB5CDC Offset: 0x1CB5CDC VA: 0x1CB5CDC Slot: 50
	internal virtual void InsertItem(int index, JToken item, bool skipParentCheck) { }

	// RVA: 0x1CB60D4 Offset: 0x1CB60D4 VA: 0x1CB60D4 Slot: 51
	internal virtual void RemoveItemAt(int index) { }

	[NullableContextAttribute] // RVA: 0xE1C500 Offset: 0xE1C500 VA: 0xE1C500
	// RVA: 0x1CB6524 Offset: 0x1CB6524 VA: 0x1CB6524 Slot: 52
	internal virtual bool RemoveItem(JToken item) { }

	// RVA: 0x1CB657C Offset: 0x1CB657C VA: 0x1CB657C Slot: 53
	internal virtual JToken GetItem(int index) { }

	[NullableContextAttribute] // RVA: 0xE1C514 Offset: 0xE1C514 VA: 0xE1C514
	// RVA: 0x1CB6650 Offset: 0x1CB6650 VA: 0x1CB6650 Slot: 54
	internal virtual void SetItem(int index, JToken item) { }

	// RVA: 0x1CB6BC0 Offset: 0x1CB6BC0 VA: 0x1CB6BC0 Slot: 55
	internal virtual void ClearItems() { }

	// RVA: 0x1CB6F40 Offset: 0x1CB6F40 VA: 0x1CB6F40 Slot: 56
	internal virtual void ReplaceItem(JToken existing, JToken replacement) { }

	[NullableContextAttribute] // RVA: 0xE1C528 Offset: 0xE1C528 VA: 0xE1C528
	// RVA: 0x1CB6FA8 Offset: 0x1CB6FA8 VA: 0x1CB6FA8 Slot: 57
	internal virtual bool ContainsItem(JToken item) { }

	// RVA: 0x1CB6FD0 Offset: 0x1CB6FD0 VA: 0x1CB6FD0 Slot: 58
	internal virtual void CopyItemsTo(Array array, int arrayIndex) { }

	// RVA: 0x1CB6AF4 Offset: 0x1CB6AF4 VA: 0x1CB6AF4
	internal static bool IsTokenUnchanged(JToken currentValue, JToken newValue) { }

	// RVA: 0x1CB7420 Offset: 0x1CB7420 VA: 0x1CB7420 Slot: 59
	internal virtual void ValidateToken(JToken o, JToken existing) { }

	[NullableContextAttribute] // RVA: 0xE1C53C Offset: 0xE1C53C VA: 0xE1C53C
	// RVA: 0x1CB7554 Offset: 0x1CB7554 VA: 0x1CB7554 Slot: 60
	public virtual void Add(object content) { }

	// RVA: 0x1CB7638 Offset: 0x1CB7638 VA: 0x1CB7638
	internal void AddAndSkipParentCheck(JToken token) { }

	[NullableContextAttribute] // RVA: 0xE1C550 Offset: 0xE1C550 VA: 0xE1C550
	// RVA: 0x1CB51D4 Offset: 0x1CB51D4 VA: 0x1CB51D4
	internal void AddInternal(int index, object content, bool skipParentCheck) { }

	// RVA: 0x1CB771C Offset: 0x1CB771C VA: 0x1CB771C
	internal static JToken CreateFromContent(object content) { }

	// RVA: 0x1CB77BC Offset: 0x1CB77BC VA: 0x1CB77BC
	public void RemoveAll() { }

	// RVA: 0x1CB44A4 Offset: 0x1CB44A4 VA: 0x1CB44A4
	internal void ReadTokenFrom(JsonReader reader, JsonLoadSettings options) { }

	// RVA: 0x1CB77CC Offset: 0x1CB77CC VA: 0x1CB77CC
	internal void ReadContentFrom(JsonReader r, JsonLoadSettings settings) { }

	[NullableContextAttribute] // RVA: 0xE1C564 Offset: 0xE1C564 VA: 0xE1C564
	// RVA: 0x1CB7C18 Offset: 0x1CB7C18 VA: 0x1CB7C18
	private static JProperty ReadProperty(JsonReader r, JsonLoadSettings settings, IJsonLineInfo lineInfo, JContainer parent) { }

	// RVA: 0x1CB80D4 Offset: 0x1CB80D4 VA: 0x1CB80D4 Slot: 22
	private int System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.IndexOf(JToken item) { }

	// RVA: 0x1CB80E4 Offset: 0x1CB80E4 VA: 0x1CB80E4 Slot: 23
	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Insert(int index, JToken item) { }

	// RVA: 0x1CB80F8 Offset: 0x1CB80F8 VA: 0x1CB80F8 Slot: 24
	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.RemoveAt(int index) { }

	// RVA: 0x1CB8108 Offset: 0x1CB8108 VA: 0x1CB8108 Slot: 20
	private JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.get_Item(int index) { }

	// RVA: 0x1CB8118 Offset: 0x1CB8118 VA: 0x1CB8118 Slot: 21
	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.set_Item(int index, JToken value) { }

	// RVA: 0x1CB8128 Offset: 0x1CB8128 VA: 0x1CB8128 Slot: 27
	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Add(JToken item) { }

	// RVA: 0x1CB8138 Offset: 0x1CB8138 VA: 0x1CB8138 Slot: 28
	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Clear() { }

	// RVA: 0x1CB8148 Offset: 0x1CB8148 VA: 0x1CB8148 Slot: 29
	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Contains(JToken item) { }

	// RVA: 0x1CB8158 Offset: 0x1CB8158 VA: 0x1CB8158 Slot: 30
	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.CopyTo(JToken[] array, int arrayIndex) { }

	// RVA: 0x1CB8168 Offset: 0x1CB8168 VA: 0x1CB8168 Slot: 26
	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.get_IsReadOnly() { }

	// RVA: 0x1CB8170 Offset: 0x1CB8170 VA: 0x1CB8170 Slot: 31
	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Remove(JToken item) { }

	// RVA: 0x1CB8180 Offset: 0x1CB8180 VA: 0x1CB8180
	private JToken EnsureValue(object value) { }

	// RVA: 0x1CB8238 Offset: 0x1CB8238 VA: 0x1CB8238 Slot: 34
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x1CB827C Offset: 0x1CB827C VA: 0x1CB827C Slot: 36
	private void System.Collections.IList.Clear() { }

	// RVA: 0x1CB828C Offset: 0x1CB828C VA: 0x1CB828C Slot: 35
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x1CB82C0 Offset: 0x1CB82C0 VA: 0x1CB82C0 Slot: 39
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x1CB82F4 Offset: 0x1CB82F4 VA: 0x1CB82F4 Slot: 40
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x1CB8338 Offset: 0x1CB8338 VA: 0x1CB8338 Slot: 38
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x1CB8340 Offset: 0x1CB8340 VA: 0x1CB8340 Slot: 37
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x1CB8348 Offset: 0x1CB8348 VA: 0x1CB8348 Slot: 41
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x1CB837C Offset: 0x1CB837C VA: 0x1CB837C Slot: 42
	private void System.Collections.IList.RemoveAt(int index) { }

	// RVA: 0x1CB838C Offset: 0x1CB838C VA: 0x1CB838C Slot: 32
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x1CB839C Offset: 0x1CB839C VA: 0x1CB839C Slot: 33
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x1CB83DC Offset: 0x1CB83DC VA: 0x1CB83DC Slot: 43
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x1CB735C Offset: 0x1CB735C VA: 0x1CB735C Slot: 44
	public int get_Count() { }

	// RVA: 0x1CB83EC Offset: 0x1CB83EC VA: 0x1CB83EC Slot: 45
	private object System.Collections.ICollection.get_SyncRoot() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE147FC Offset: 0xE147FC VA: 0xE147FC
