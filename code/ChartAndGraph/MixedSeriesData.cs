// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 572819-572892

internal class MixedSeriesData : ScrollableChartData // TypeDefIndex: 11574
{
	// Fields
	private IMixedChartDelegate mParent; // 0x78

	// Methods

	// RVA: 0x1B009C0 Offset: 0x1B009C0 VA: 0x1B009C0
	public void .ctor(MixedSeriesChart parent) { }

	// RVA: 0x1B019B8 Offset: 0x1B019B8 VA: 0x1B019B8
	private MixedSeriesData.CategoryChartView CreateCategoryView(Type t, ScrollableAxisChart prefab) { }

	// RVA: 0x1B01B28 Offset: 0x1B01B28 VA: 0x1B01B28
	public void ClearCateogory(string category) { }

	// RVA: -1 Offset: -1
	public void SetCategoryFilter<T>(string category, MixedSeriesData.CategoryFilter filter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1924FD0 Offset: 0x1924FD0 VA: 0x1924FD0
	|-MixedSeriesData.SetCategoryFilter<object>
	*/

	// RVA: 0x1B01CA0 Offset: 0x1B01CA0 VA: 0x1B01CA0
	public void AppendDatumToCategory(string category, MixedSeriesGenericValue data) { }

	// RVA: -1 Offset: -1
	public void AddCategory<T>(string category, float depth, MixedSeriesData.CategoryFilter filter, T prefab) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19249C4 Offset: 0x19249C4 VA: 0x19249C4
	|-MixedSeriesData.AddCategory<object>
	*/

	// RVA: -1 Offset: -1
	public void ChangeCategory<T>(string category, T prefab) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1924B84 Offset: 0x1924B84 VA: 0x1924B84
	|-MixedSeriesData.ChangeCategory<object>
	*/

	// RVA: -1 Offset: -1
	public T GetDataSource<T>(string category) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193DBD8 Offset: 0x193DBD8 VA: 0x193DBD8
	|-MixedSeriesData.GetDataSource<object>
	*/

	// RVA: 0x1B01DB8 Offset: 0x1B01DB8 VA: 0x1B01DB8 Slot: 19
	public override void OnAfterDeserialize() { }

	// RVA: 0x1B01E18 Offset: 0x1B01E18 VA: 0x1B01E18 Slot: 20
	public override void OnBeforeSerialize() { }

	// RVA: 0x1B01E78 Offset: 0x1B01E78 VA: 0x1B01E78 Slot: 16
	protected override void AppendDatum(string category, MixedSeriesGenericValue value) { }

	// RVA: 0x1B01EE4 Offset: 0x1B01EE4 VA: 0x1B01EE4 Slot: 18
	public override BaseScrollableCategoryData GetDefaultCategory() { }

	// RVA: 0x1B01EEC Offset: 0x1B01EEC VA: 0x1B01EEC Slot: 14
	protected override void InnerClearCategory(string category) { }

	// RVA: 0x1B01F4C Offset: 0x1B01F4C VA: 0x1B01F4C Slot: 15
	protected override bool AddCategory(string category, BaseScrollableCategoryData data) { }

	// RVA: 0x1B01FAC Offset: 0x1B01FAC VA: 0x1B01FAC Slot: 17
	protected override void AppendDatum(string category, IList<MixedSeriesGenericValue> value) { }
}

// Namespace: 
