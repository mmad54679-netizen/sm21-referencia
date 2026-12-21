// namespace: System.Collections
// kind: interface
// source: dump.cs lines 99112-99131

public interface ICollection : IEnumerable // TypeDefIndex: 1436
{
	// Properties
	public abstract int Count { get; }
	public abstract object SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void CopyTo(Array array, int index);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract int get_Count();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract object get_SyncRoot();
}

// Namespace: System.Collections
[ComVisibleAttribute] // RVA: 0xD93A04 Offset: 0xD93A04 VA: 0xD93A04
