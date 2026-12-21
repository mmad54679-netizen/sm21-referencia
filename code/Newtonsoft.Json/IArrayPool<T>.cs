// namespace: Newtonsoft.Json
// kind: interface
// source: dump.cs lines 375990-376011

public interface IArrayPool<T> // TypeDefIndex: 6738
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract T[] Rent(int minimumLength);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IArrayPool<object>.Rent
	*/

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Return(T[] array);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IArrayPool<object>.Return
	*/
}

// Namespace: Newtonsoft.Json
