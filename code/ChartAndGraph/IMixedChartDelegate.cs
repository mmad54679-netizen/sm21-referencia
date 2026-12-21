// namespace: ChartAndGraph
// kind: interface
// source: dump.cs lines 579416-579436

internal interface IMixedChartDelegate // TypeDefIndex: 11700
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ScrollableAxisChart CreateCategoryView(Type t, ScrollableAxisChart prefab);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void SetData(Dictionary<string, BaseScrollableCategoryData> data);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void RealaseChart(ScrollableAxisChart chart);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void DeactivateChart(ScrollableAxisChart chart);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void ReactivateChart(ScrollableAxisChart chart);
}

// Namespace: ChartAndGraph
