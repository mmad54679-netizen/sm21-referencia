// namespace: Obi
// kind: interface
// source: dump.cs lines 406596-406638

public interface IObiConstraints // TypeDefIndex: 7510
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ObiActor GetActor();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract Nullable<Oni.ConstraintType> GetConstraintType();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract IObiConstraintsBatch GetBatch(int i);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract int GetBatchCount();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Clear();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool AddToSolver();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract bool RemoveFromSolver();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void SetEnabled(bool enabled);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract int GetConstraintCount();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract int GetActiveConstraintCount();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void DeactivateAllConstraints();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract IObiConstraints Clone(ObiActor actor);
}

// Namespace: Obi
[Serializable]
