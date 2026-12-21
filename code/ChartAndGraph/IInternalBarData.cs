// namespace: ChartAndGraph
// kind: interface
// source: dump.cs lines 578955-578981

internal interface IInternalBarData // TypeDefIndex: 11687
{
	// Properties
	public abstract ChartSparseDataSource InternalDataSource { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ChartSparseDataSource get_InternalDataSource();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Update();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract double GetMinValue();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract double GetMaxValue();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void OnBeforeSerialize();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void OnAfterDeserialize();
}

// Namespace: ChartAndGraph
