// namespace: System.Collections.Generic
// kind: interface
// source: dump.cs lines 147370-147388

public interface IReadOnlyList<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 1522
{
	// Properties
	public abstract T Item { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract T get_Item(int index);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IReadOnlyList<object>.get_Item
	*/
}

// Namespace: System.Collections.Generic
[ComVisibleAttribute] // RVA: 0xD95678 Offset: 0xD95678 VA: 0xD95678
[Serializable]
