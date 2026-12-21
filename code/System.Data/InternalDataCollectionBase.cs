// namespace: System.Data
// kind: class
// source: dump.cs lines 319319-319358

public class InternalDataCollectionBase : ICollection, IEnumerable // TypeDefIndex: 5292
{
	// Fields
	internal static readonly CollectionChangeEventArgs s_refreshEventArgs; // 0x0

	// Properties
	[BrowsableAttribute] // RVA: 0xDF93A8 Offset: 0xDF93A8 VA: 0xDF93A8
	public virtual int Count { get; }
	[BrowsableAttribute] // RVA: 0xDF93BC Offset: 0xDF93BC VA: 0xDF93BC
	public object SyncRoot { get; }
	protected virtual ArrayList List { get; }

	// Methods

	// RVA: 0x1B6AB64 Offset: 0x1B6AB64 VA: 0x1B6AB64 Slot: 8
	public virtual int get_Count() { }

	// RVA: 0x1B6AB94 Offset: 0x1B6AB94 VA: 0x1B6AB94 Slot: 9
	public virtual void CopyTo(Array ar, int index) { }

	// RVA: 0x1B6ABE0 Offset: 0x1B6ABE0 VA: 0x1B6ABE0 Slot: 10
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x1B6AC10 Offset: 0x1B6AC10 VA: 0x1B6AC10
	internal int NamesEqual(string s1, string s2, bool fCaseSensitive, CultureInfo locale) { }

	// RVA: 0x1B6ACCC Offset: 0x1B6ACCC VA: 0x1B6ACCC Slot: 6
	public object get_SyncRoot() { }

	// RVA: 0x1B6ACD0 Offset: 0x1B6ACD0 VA: 0x1B6ACD0 Slot: 11
	protected virtual ArrayList get_List() { }

	// RVA: 0x1B6ACD8 Offset: 0x1B6ACD8 VA: 0x1B6ACD8
	public void .ctor() { }

	// RVA: 0x1B6ACE0 Offset: 0x1B6ACE0 VA: 0x1B6ACE0
	private static void .cctor() { }
}

// Namespace: System.Data
