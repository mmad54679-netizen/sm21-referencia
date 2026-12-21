// namespace: Obi
// kind: interface
// source: dump.cs lines 404931-404971

public interface IConstraintsBatchImpl // TypeDefIndex: 7466
{
	// Properties
	public abstract Oni.ConstraintType constraintType { get; }
	public abstract IConstraints constraints { get; }
	public abstract bool enabled { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract Oni.ConstraintType get_constraintType();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract IConstraints get_constraints();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void set_enabled(bool value);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract bool get_enabled();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Destroy();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void SetDependency(IConstraintsBatchImpl batch);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void SetConstraintCount(int constraintCount);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void SetActiveConstraints(int activeConstraintCount);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract int GetConstraintCount();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract int GetActiveConstraintCount();
}

// Namespace: Obi
