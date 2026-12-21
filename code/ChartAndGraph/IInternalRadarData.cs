// namespace: ChartAndGraph
// kind: interface
// source: dump.cs lines 580682-580711

internal interface IInternalRadarData // TypeDefIndex: 11728
{
	// Properties
	public abstract ChartSparseDataSource InternalDataSource { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ChartSparseDataSource get_InternalDataSource();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract double GetMinValue();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract double GetMaxValue();

	[CompilerGeneratedAttribute] // RVA: 0xE655A0 Offset: 0xE655A0 VA: 0xE655A0
	// RVA: -1 Offset: -1 Slot: 3
	public abstract void add_InternalDataChanged(EventHandler value);

	[CompilerGeneratedAttribute] // RVA: 0xE655B0 Offset: 0xE655B0 VA: 0xE655B0
	// RVA: -1 Offset: -1 Slot: 4
	public abstract void remove_InternalDataChanged(EventHandler value);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract RadarChartData.CategoryData getCategoryData(int i);
}

// Namespace: ChartAndGraph
[ExecuteInEditMode] // RVA: 0xE38C5C Offset: 0xE38C5C VA: 0xE38C5C
