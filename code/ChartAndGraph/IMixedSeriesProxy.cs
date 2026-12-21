// namespace: ChartAndGraph
// kind: interface
// source: dump.cs lines 579437-579457

internal interface IMixedSeriesProxy // TypeDefIndex: 11701
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract bool AddCategory(string category, BaseScrollableCategoryData data);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool HasCategory(string catgeory);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void ClearCategory(string category);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void AppendDatum(string category, MixedSeriesGenericValue value);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void AppendDatum(string category, IList<MixedSeriesGenericValue> value);
}

// Namespace: ChartAndGraph
