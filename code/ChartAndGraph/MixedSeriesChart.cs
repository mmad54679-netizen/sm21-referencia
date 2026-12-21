// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 572719-572818

internal abstract class MixedSeriesChart : ScrollableAxisChart, IMixedChartDelegate // TypeDefIndex: 11573
{
	// Fields
	private HashSet<ScrollableAxisChart> mContainedCharts; // 0x138
	private List<MixedSeriesGenericValue> mFilteredData; // 0x140
	private MixedSeriesData mData; // 0x148
	private Dictionary<string, BaseScrollableCategoryData> mCategories; // 0x150
	private static Dictionary<string, ScrollableAxisChart> mPrefabs; // 0x0

	// Properties
	public MixedSeriesData Data { get; }
	public override bool SupportRealtimeGeneration { get; }
	protected override IChartData DataLink { get; }
	protected override LegenedData LegendInfo { get; }
	protected override bool SupportsCategoryLabels { get; }
	protected override bool SupportsGroupLables { get; }
	protected override bool SupportsItemLabels { get; }
	protected override float TotalDepthLink { get; }
	protected override float TotalHeightLink { get; }
	protected override float TotalWidthLink { get; }

	// Methods

	// RVA: 0x1B008F8 Offset: 0x1B008F8 VA: 0x1B008F8
	public MixedSeriesData get_Data() { }

	// RVA: 0x1B00900 Offset: 0x1B00900 VA: 0x1B00900
	public static void EnsureLoadPrefabs() { }

	// RVA: 0x1B00904 Offset: 0x1B00904 VA: 0x1B00904
	public void .ctor() { }

	// RVA: 0x1B00A94 Offset: 0x1B00A94 VA: 0x1B00A94 Slot: 48
	protected override void Start() { }

	// RVA: 0x1B00AFC Offset: 0x1B00AFC VA: 0x1B00AFC Slot: 60
	public override bool get_SupportRealtimeGeneration() { }

	// RVA: 0x1B00B04 Offset: 0x1B00B04 VA: 0x1B00B04 Slot: 43
	protected override IChartData get_DataLink() { }

	// RVA: 0x1B00B0C Offset: 0x1B00B0C VA: 0x1B00B0C Slot: 54
	protected override LegenedData get_LegendInfo() { }

	// RVA: 0x1B00B6C Offset: 0x1B00B6C VA: 0x1B00B6C Slot: 76
	protected override bool get_SupportsCategoryLabels() { }

	// RVA: 0x1B00B74 Offset: 0x1B00B74 VA: 0x1B00B74 Slot: 78
	protected override bool get_SupportsGroupLables() { }

	// RVA: 0x1B00B7C Offset: 0x1B00B7C VA: 0x1B00B7C Slot: 77
	protected override bool get_SupportsItemLabels() { }

	// RVA: 0x1B00B84 Offset: 0x1B00B84 VA: 0x1B00B84 Slot: 40
	protected override float get_TotalDepthLink() { }

	// RVA: 0x1B00BE4 Offset: 0x1B00BE4 VA: 0x1B00BE4 Slot: 41
	protected override float get_TotalHeightLink() { }

	// RVA: 0x1B00C44 Offset: 0x1B00C44 VA: 0x1B00C44 Slot: 42
	protected override float get_TotalWidthLink() { }

	// RVA: 0x1B00CA4 Offset: 0x1B00CA4 VA: 0x1B00CA4 Slot: 82
	protected override float GetScrollingRange(int axis) { }

	// RVA: 0x1B00D14 Offset: 0x1B00D14 VA: 0x1B00D14 Slot: 55
	protected override bool HasValues(AxisBase axis) { }

	// RVA: 0x1B00D1C Offset: 0x1B00D1C VA: 0x1B00D1C Slot: 56
	protected override double MaxValue(AxisBase axis) { }

	// RVA: 0x1B00E40 Offset: 0x1B00E40 VA: 0x1B00E40 Slot: 57
	protected override double MinValue(AxisBase axis) { }

	// RVA: 0x1B00F68 Offset: 0x1B00F68 VA: 0x1B00F68 Slot: 63
	protected override void ClearChart() { }

	// RVA: 0x1B00FD8 Offset: 0x1B00FD8 VA: 0x1B00FD8 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x1B015A0 Offset: 0x1B015A0 VA: 0x1B015A0 Slot: 83
	private ScrollableAxisChart ChartAndGraph.IMixedChartDelegate.CreateCategoryView(Type t, ScrollableAxisChart prefab) { }

	// RVA: 0x1B017F0 Offset: 0x1B017F0 VA: 0x1B017F0 Slot: 85
	private void ChartAndGraph.IMixedChartDelegate.RealaseChart(ScrollableAxisChart chart) { }

	// RVA: 0x1B0189C Offset: 0x1B0189C VA: 0x1B0189C Slot: 86
	private void ChartAndGraph.IMixedChartDelegate.DeactivateChart(ScrollableAxisChart chart) { }

	// RVA: 0x1B01924 Offset: 0x1B01924 VA: 0x1B01924 Slot: 84
	private void ChartAndGraph.IMixedChartDelegate.SetData(Dictionary<string, BaseScrollableCategoryData> data) { }

	// RVA: 0x1B0192C Offset: 0x1B0192C VA: 0x1B0192C Slot: 87
	private void ChartAndGraph.IMixedChartDelegate.ReactivateChart(ScrollableAxisChart chart) { }

	// RVA: 0x1B019B4 Offset: 0x1B019B4 VA: 0x1B019B4
	private static void .cctor() { }
}

// Namespace: ChartAndGraph
