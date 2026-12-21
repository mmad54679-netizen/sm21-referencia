// namespace: Obi
// kind: interface
// source: dump.cs lines 405103-405114

public interface IObiBackend // TypeDefIndex: 7480
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ISolverImpl CreateSolver(ObiSolver solver, int capacity);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void DestroySolver(ISolverImpl solver);
}

// Namespace: Obi
