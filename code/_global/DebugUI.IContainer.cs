// namespace: (global)
// kind: interface
// source: dump.cs lines 312864-312886

public interface DebugUI.IContainer // TypeDefIndex: 5106
{
	// Properties
	public abstract ObservableList<DebugUI.Widget> children { get; }
	public abstract string displayName { get; set; }
	public abstract string queryPath { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ObservableList<DebugUI.Widget> get_children();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract string get_displayName();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void set_displayName(string value);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract string get_queryPath();
}

// Namespace: 
