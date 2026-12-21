// namespace: ChartAndGraph.DataSource
// kind: interface
// source: dump.cs lines 582373-582398

public interface IDataItem // TypeDefIndex: 11764
{
	// Properties
	public abstract string Name { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract string get_Name();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void set_Name(string value);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void CancelNameChange();

	[CompilerGeneratedAttribute] // RVA: 0xE657C8 Offset: 0xE657C8 VA: 0xE657C8
	// RVA: -1 Offset: -1 Slot: 3
	public abstract void add_NameChanged(Action<string, IDataItem> value);

	[CompilerGeneratedAttribute] // RVA: 0xE657D8 Offset: 0xE657D8 VA: 0xE657D8
	// RVA: -1 Offset: -1 Slot: 4
	public abstract void remove_NameChanged(Action<string, IDataItem> value);
}

// Namespace: ChartAndGraph.Common
