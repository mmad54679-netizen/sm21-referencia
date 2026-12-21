// namespace: System.ComponentModel
// kind: interface
// source: dump.cs lines 214627-214647

public interface ISite : IServiceProvider // TypeDefIndex: 2683
{
	// Properties
	public abstract IContainer Container { get; }
	public abstract bool DesignMode { get; }
	public abstract string Name { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract IContainer get_Container();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool get_DesignMode();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract string get_Name();
}

// Namespace: System.ComponentModel
[ComVisibleAttribute] // RVA: 0xDA3494 Offset: 0xDA3494 VA: 0xDA3494
