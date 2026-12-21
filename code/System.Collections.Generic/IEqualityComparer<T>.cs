// namespace: System.Collections.Generic
// kind: interface
// source: dump.cs lines 147225-147248

public interface IEqualityComparer<T> // TypeDefIndex: 1518
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract bool Equals(T x, T y);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IEqualityComparer<object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 1
	public abstract int GetHashCode(T obj);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IEqualityComparer<object>.GetHashCode
	*/
}

// Namespace: System.Collections.Generic
[DefaultMemberAttribute] // RVA: 0xD95548 Offset: 0xD95548 VA: 0xD95548
[TypeDependencyAttribute] // RVA: 0xD95548 Offset: 0xD95548 VA: 0xD95548
