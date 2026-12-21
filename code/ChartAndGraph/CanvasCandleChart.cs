// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 572216-572310

internal class CanvasCandleChart : CandleChart // TypeDefIndex: 11562
{
	// Fields
	private List<CandleChartData.CandleValue> mClipped; // 0x190
	private List<CandleChartData.CandleValue> mTransformed; // 0x198
	private List<CandleChartData.CandleValue> mCurrentSeries; // 0x1A0
	private int mTmpCurrentIndex; // 0x1A8
	private List<int> mUpToIndex; // 0x1B0
	private List<int> mDownToIndex; // 0x1B8
	private Dictionary<string, CanvasCandleChart.CategoryObject> mCategoryObjects; // 0x1C0
	private StringBuilder mRealtimeStringBuilder; // 0x1C8
	private HashSet<string> mOccupiedCateogies; // 0x1D0
	private List<int> mTmpToRemove; // 0x1D8
	private bool SupressRealtimeGeneration; // 0x1E0

	// Properties
	protected override float TotalDepthLink { get; }
	public override bool SupportRealtimeGeneration { get; }
	public override bool IsCanvas { get; }
	protected override AnyChart.FitType FitAspectCanvas { get; }

	// Methods

	// RVA: 0x1DA8170 Offset: 0x1DA8170 VA: 0x1DA8170 Slot: 40
	protected override float get_TotalDepthLink() { }

	// RVA: 0x1DA8178 Offset: 0x1DA8178 VA: 0x1DA8178 Slot: 60
	public override bool get_SupportRealtimeGeneration() { }

	// RVA: 0x1DA8180 Offset: 0x1DA8180 VA: 0x1DA8180 Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x1DA8188 Offset: 0x1DA8188 VA: 0x1DA8188
	private CanvasCandle CreateDataObject(CandleChartData.CategoryData data, GameObject rectMask) { }

	// RVA: 0x1DA84A0 Offset: 0x1DA84A0 VA: 0x1DA84A0 Slot: 79
	protected override double GetCategoryDepth(string category) { }

	// RVA: 0x1DA84A8 Offset: 0x1DA84A8 VA: 0x1DA84A8 Slot: 61
	public override void GenerateRealtime() { }

	// RVA: 0x1DA9964 Offset: 0x1DA9964 VA: 0x1DA9964 Slot: 63
	protected override void ClearChart() { }

	// RVA: 0x1DA8FA0 Offset: 0x1DA8FA0 VA: 0x1DA8FA0
	private void GenerateItemLabels(bool realTime, CanvasCandleChart.CategoryObject categoryObj, CandleChartData.CategoryData data, Rect viewRect, int refrenceIndex, bool edit) { }

	// RVA: 0x1DA9A64 Offset: 0x1DA9A64 VA: 0x1DA9A64
	private bool UpPredicate(CandleChartData.CandleValue x) { }

	// RVA: 0x1DA9B08 Offset: 0x1DA9B08 VA: 0x1DA9B08
	private bool DownPredicate(CandleChartData.CandleValue x) { }

	// RVA: 0x1DA9838 Offset: 0x1DA9838 VA: 0x1DA9838
	private void FillCurrentSeries(bool isUp, int refrenceIndex) { }

	// RVA: 0x1DA9BAC Offset: 0x1DA9BAC VA: 0x1DA9BAC Slot: 66
	protected override AnyChart.FitType get_FitAspectCanvas() { }

	// RVA: 0x1DA9BB4 Offset: 0x1DA9BB4 VA: 0x1DA9BB4
	private int MapIndex(int index, bool isUp) { }

	// RVA: 0x1DA9C44 Offset: 0x1DA9C44 VA: 0x1DA9C44 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x1DAAAB0 Offset: 0x1DAAAB0 VA: 0x1DAAAB0
	private void Category_Hover(string category, int index, int type, object data, Vector2 position) { }

	// RVA: 0x1DAAC94 Offset: 0x1DAAC94 VA: 0x1DAAC94
	private void Category_Click(string category, int index, int type, object data, Vector2 position) { }

	// RVA: 0x1DAAE78 Offset: 0x1DAAE78 VA: 0x1DAAE78
	private void Category_Leave(string cat) { }

	// RVA: 0x1DAAF2C Offset: 0x1DAAF2C VA: 0x1DAAF2C Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: 0x1DAAFD8 Offset: 0x1DAAFD8 VA: 0x1DAAFD8 Slot: 70
	protected override void OnItemSelected(object userData) { }

	// RVA: 0x1DAB084 Offset: 0x1DAB084 VA: 0x1DAB084 Slot: 69
	protected override void OnItemLeave(object userData, string type) { }

	// RVA: 0x1DAB1B0 Offset: 0x1DAB1B0 VA: 0x1DAB1B0 Slot: 80
	internal override void SetAsMixedSeries() { }

	// RVA: 0x1DAB210 Offset: 0x1DAB210 VA: 0x1DAB210
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64CFC Offset: 0xE64CFC VA: 0xE64CFC
	// RVA: 0x1DAB37C Offset: 0x1DAB37C VA: 0x1DAB37C
	private bool <OnItemLeave>b__35_0(string x) { }
}

// Namespace: 
