// namespace: (global)
// kind: class
// source: dump.cs lines 582301-582357

public class ChartDataSourceBase.DataValueChangedEventArgs : EventArgs // TypeDefIndex: 11762
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE4B6E0 Offset: 0xE4B6E0 VA: 0xE4B6E0
	private ChartItemIndex <ItemIndex>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE4B6F0 Offset: 0xE4B6F0 VA: 0xE4B6F0
	private double <OldValue>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE4B700 Offset: 0xE4B700 VA: 0xE4B700
	private double <NewValue>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE4B710 Offset: 0xE4B710 VA: 0xE4B710
	private bool <MinMaxChanged>k__BackingField; // 0x28

	// Properties
	public ChartItemIndex ItemIndex { get; set; }
	public double OldValue { get; set; }
	public double NewValue { get; set; }
	public bool MinMaxChanged { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE6A768 Offset: 0xE6A768 VA: 0xE6A768
	// RVA: 0x1D69300 Offset: 0x1D69300 VA: 0x1D69300
	public ChartItemIndex get_ItemIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A778 Offset: 0xE6A778 VA: 0xE6A778
	// RVA: 0x1D69308 Offset: 0x1D69308 VA: 0x1D69308
	private void set_ItemIndex(ChartItemIndex value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A788 Offset: 0xE6A788 VA: 0xE6A788
	// RVA: 0x1D69310 Offset: 0x1D69310 VA: 0x1D69310
	public double get_OldValue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A798 Offset: 0xE6A798 VA: 0xE6A798
	// RVA: 0x1D69318 Offset: 0x1D69318 VA: 0x1D69318
	private void set_OldValue(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A7A8 Offset: 0xE6A7A8 VA: 0xE6A7A8
	// RVA: 0x1D69320 Offset: 0x1D69320 VA: 0x1D69320
	public double get_NewValue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A7B8 Offset: 0xE6A7B8 VA: 0xE6A7B8
	// RVA: 0x1D69328 Offset: 0x1D69328 VA: 0x1D69328
	private void set_NewValue(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A7C8 Offset: 0xE6A7C8 VA: 0xE6A7C8
	// RVA: 0x1D69330 Offset: 0x1D69330 VA: 0x1D69330
	public bool get_MinMaxChanged() { }

	[CompilerGeneratedAttribute] // RVA: 0xE6A7D8 Offset: 0xE6A7D8 VA: 0xE6A7D8
	// RVA: 0x1D69338 Offset: 0x1D69338 VA: 0x1D69338
	private void set_MinMaxChanged(bool value) { }

	// RVA: 0x1D65B50 Offset: 0x1D65B50 VA: 0x1D65B50
	public void .ctor(int group, int category, double oldValue, double newValue, bool minMaxChanged) { }
}

// Namespace: ChartAndGraph.DataSource
