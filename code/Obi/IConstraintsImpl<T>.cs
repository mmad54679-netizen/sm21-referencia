// namespace: Obi
// kind: interface
// source: dump.cs lines 404994-405015

public interface IConstraintsImpl<T> : IConstraints // TypeDefIndex: 7468
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract T CreateConstraintsBatch();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IConstraintsImpl<object>.CreateConstraintsBatch
	*/

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void RemoveBatch(T batch);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IConstraintsImpl<object>.RemoveBatch
	*/
}

// Namespace: Obi
