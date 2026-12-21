// namespace: System.Collections
// kind: class
// source: dump.cs lines 99615-99651

public abstract class ReadOnlyCollectionBase : ICollection, IEnumerable // TypeDefIndex: 1455
{
	// Fields
	private ArrayList list; // 0x10

	// Properties
	protected ArrayList InnerList { get; }
	public virtual int Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: 0x20D46F0 Offset: 0x20D46F0 VA: 0x20D46F0
	protected ArrayList get_InnerList() { }

	// RVA: 0x20D475C Offset: 0x20D475C VA: 0x20D475C Slot: 8
	public virtual int get_Count() { }

	// RVA: 0x20D4784 Offset: 0x20D4784 VA: 0x20D4784 Slot: 6
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x20D47AC Offset: 0x20D47AC VA: 0x20D47AC Slot: 4
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x20D47EC Offset: 0x20D47EC VA: 0x20D47EC Slot: 9
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x20D4814 Offset: 0x20D4814 VA: 0x20D4814
	protected void .ctor() { }
}

// Namespace: System.Collections
[DebuggerDisplayAttribute] // RVA: 0xD93CB8 Offset: 0xD93CB8 VA: 0xD93CB8
[DebuggerTypeProxyAttribute] // RVA: 0xD93CB8 Offset: 0xD93CB8 VA: 0xD93CB8
[DefaultMemberAttribute] // RVA: 0xD93CB8 Offset: 0xD93CB8 VA: 0xD93CB8
[ComVisibleAttribute] // RVA: 0xD93CB8 Offset: 0xD93CB8 VA: 0xD93CB8
[Serializable]
