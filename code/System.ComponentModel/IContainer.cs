// namespace: System.ComponentModel
// kind: interface
// source: dump.cs lines 214568-214582

public interface IContainer : IDisposable // TypeDefIndex: 2678
{
	// Properties
	public abstract ComponentCollection Components { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ComponentCollection get_Components();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Remove(IComponent component);
}

// Namespace: System.ComponentModel
