// namespace: Obi
// kind: interface
// source: dump.cs lines 405615-405689

public interface IObiConstraintsBatch // TypeDefIndex: 7490
{
	// Properties
	public abstract int constraintCount { get; }
	public abstract int activeConstraintCount { get; set; }
	public abstract int initialActiveConstraintCount { get; set; }
	public abstract Oni.ConstraintType constraintType { get; }
	public abstract IntPtr oniBatch { get; }
	public abstract IConstraintsBatchImpl implementation { get; }
	public abstract IObiConstraints constraints { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract int get_constraintCount();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract int get_activeConstraintCount();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void set_activeConstraintCount(int value);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract int get_initialActiveConstraintCount();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void set_initialActiveConstraintCount(int value);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract Oni.ConstraintType get_constraintType();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract IntPtr get_oniBatch();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract IConstraintsBatchImpl get_implementation();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract IObiConstraints get_constraints();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract IObiConstraintsBatch Clone(IObiConstraints constraints);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void AddToSolver();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract void RemoveFromSolver();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract bool DeactivateConstraint(int constraintIndex);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract bool ActivateConstraint(int constraintIndex);

	// RVA: -1 Offset: -1 Slot: 14
	public abstract void DeactivateAllConstraints();

	// RVA: -1 Offset: -1 Slot: 15
	public abstract void SetEnabled(bool enabled);

	// RVA: -1 Offset: -1 Slot: 16
	public abstract void SetDependency(IObiConstraintsBatch batch);

	// RVA: -1 Offset: -1 Slot: 17
	public abstract void Clear();

	// RVA: -1 Offset: -1 Slot: 18
	public abstract void GetParticlesInvolved(int index, List<int> particles);

	// RVA: -1 Offset: -1 Slot: 19
	public abstract void ParticlesSwapped(int index, int newIndex);
}

// Namespace: Obi
