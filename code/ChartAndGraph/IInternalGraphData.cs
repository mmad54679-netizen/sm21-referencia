// namespace: ChartAndGraph
// kind: interface
// source: dump.cs lines 578982-579028

internal interface IInternalGraphData // TypeDefIndex: 11688
{
	// Properties
	public abstract int TotalCategories { get; }
	public abstract IEnumerable<GraphData.CategoryData> Categories { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract double GetMinValue(int axis, bool dataValue);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract double GetMaxValue(int axis, bool dataValue);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnBeforeSerialize();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnAfterDeserialize();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Update();

	[CompilerGeneratedAttribute] // RVA: 0xE65440 Offset: 0xE65440 VA: 0xE65440
	// RVA: -1 Offset: -1 Slot: 5
	public abstract void add_InternalDataChanged(EventHandler value);

	[CompilerGeneratedAttribute] // RVA: 0xE65450 Offset: 0xE65450 VA: 0xE65450
	// RVA: -1 Offset: -1 Slot: 6
	public abstract void remove_InternalDataChanged(EventHandler value);

	[CompilerGeneratedAttribute] // RVA: 0xE65460 Offset: 0xE65460 VA: 0xE65460
	// RVA: -1 Offset: -1 Slot: 7
	public abstract void add_InternalRealTimeDataChanged(Action<int, string> value);

	[CompilerGeneratedAttribute] // RVA: 0xE65470 Offset: 0xE65470 VA: 0xE65470
	// RVA: -1 Offset: -1 Slot: 8
	public abstract void remove_InternalRealTimeDataChanged(Action<int, string> value);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract int get_TotalCategories();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract IEnumerable<GraphData.CategoryData> get_Categories();
}

// Namespace: ChartAndGraph
