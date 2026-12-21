// namespace: System.Linq.Expressions
// kind: interface
// source: dump.cs lines 245792-245806

public interface IArgumentProvider // TypeDefIndex: 3212
{
	// Properties
	public abstract int ArgumentCount { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract Expression GetArgument(int index);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract int get_ArgumentCount();
}

// Namespace: System.Linq.Expressions
