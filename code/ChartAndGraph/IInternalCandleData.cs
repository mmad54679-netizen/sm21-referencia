// namespace: ChartAndGraph
// kind: interface
// source: dump.cs lines 572663-572706

internal interface IInternalCandleData // TypeDefIndex: 11571
{
	// Properties
	public abstract int TotalCategories { get; }
	public abstract IEnumerable<CandleChartData.CategoryData> Categories { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract double GetMinValue(int axis, bool dataValue);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract double GetMaxValue(int axis, bool dataValue);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnBeforeSerialize();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnAfterDeserialize();

	[CompilerGeneratedAttribute] // RVA: 0xE64E38 Offset: 0xE64E38 VA: 0xE64E38
	// RVA: -1 Offset: -1 Slot: 4
	public abstract void add_InternalDataChanged(EventHandler value);

	[CompilerGeneratedAttribute] // RVA: 0xE64E48 Offset: 0xE64E48 VA: 0xE64E48
	// RVA: -1 Offset: -1 Slot: 5
	public abstract void remove_InternalDataChanged(EventHandler value);

	[CompilerGeneratedAttribute] // RVA: 0xE64E58 Offset: 0xE64E58 VA: 0xE64E58
	// RVA: -1 Offset: -1 Slot: 6
	public abstract void add_InternalRealTimeDataChanged(Action<int, string> value);

	[CompilerGeneratedAttribute] // RVA: 0xE64E68 Offset: 0xE64E68 VA: 0xE64E68
	// RVA: -1 Offset: -1 Slot: 7
	public abstract void remove_InternalRealTimeDataChanged(Action<int, string> value);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract int get_TotalCategories();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract IEnumerable<CandleChartData.CategoryData> get_Categories();
}

// Namespace: ChartAndGraph
