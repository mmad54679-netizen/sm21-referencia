// namespace: System.Linq
// kind: interface
// source: dump.cs lines 240087-240104

public interface IGrouping<TKey, TElement> : IEnumerable<TElement>, IEnumerable // TypeDefIndex: 3118
{
	// Properties
	public abstract TKey Key { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract TKey get_Key();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IGrouping<object, object>.get_Key
	*/
}

// Namespace: System.Linq
[DefaultMemberAttribute] // RVA: 0xDA54AC Offset: 0xDA54AC VA: 0xDA54AC
