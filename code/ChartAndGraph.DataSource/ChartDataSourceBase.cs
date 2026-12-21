// namespace: ChartAndGraph.DataSource
// kind: class
// source: dump.cs lines 582251-582300

internal abstract class ChartDataSourceBase // TypeDefIndex: 11761
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE4ACE0 Offset: 0xE4ACE0 VA: 0xE4ACE0
	private EventHandler DataStructureChanged; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE4ACF0 Offset: 0xE4ACF0 VA: 0xE4ACF0
	private EventHandler<ChartDataSourceBase.DataValueChangedEventArgs> DataValueChanged; // 0x18

	// Properties
	public abstract ChartColumnCollection Columns { get; }
	public abstract ChartRowCollection Rows { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE65788 Offset: 0xE65788 VA: 0xE65788
	// RVA: 0x1D69070 Offset: 0x1D69070 VA: 0x1D69070
	public void add_DataStructureChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65798 Offset: 0xE65798 VA: 0xE65798
	// RVA: 0x1D69114 Offset: 0x1D69114 VA: 0x1D69114
	public void remove_DataStructureChanged(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE657A8 Offset: 0xE657A8 VA: 0xE657A8
	// RVA: 0x1D691B8 Offset: 0x1D691B8 VA: 0x1D691B8
	public void add_DataValueChanged(EventHandler<ChartDataSourceBase.DataValueChangedEventArgs> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE657B8 Offset: 0xE657B8 VA: 0xE657B8
	// RVA: 0x1D6925C Offset: 0x1D6925C VA: 0x1D6925C
	public void remove_DataValueChanged(EventHandler<ChartDataSourceBase.DataValueChangedEventArgs> value) { }

	// RVA: 0x1D64A64 Offset: 0x1D64A64 VA: 0x1D64A64
	protected void OnDataStructureChanged() { }

	// RVA: 0x1D65C00 Offset: 0x1D65C00 VA: 0x1D65C00
	protected void OnDataValueChanged(ChartDataSourceBase.DataValueChangedEventArgs data) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract double[,] getRawData();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract ChartColumnCollection get_Columns();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract ChartRowCollection get_Rows();

	// RVA: 0x1D64964 Offset: 0x1D64964 VA: 0x1D64964
	protected void .ctor() { }
}

// Namespace: 
