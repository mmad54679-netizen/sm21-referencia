// namespace: Obi
// kind: interface
// source: dump.cs lines 404972-404993

public interface IConstraints // TypeDefIndex: 7467
{
	// Properties
	public abstract Oni.ConstraintType constraintType { get; }
	public abstract ISolverImpl solver { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract Oni.ConstraintType get_constraintType();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract ISolverImpl get_solver();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract int GetConstraintCount();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract int GetActiveConstraintCount();
}

// Namespace: Obi
