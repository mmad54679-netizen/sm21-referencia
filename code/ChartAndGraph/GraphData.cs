// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 578287-578492

public class GraphData : ScrollableChartData, IInternalGraphData // TypeDefIndex: 11675
{
	// Fields
	private List<DoubleVector3> mTmpDriv; // 0x78
	private GraphData.VectorComparer mComparer; // 0x80
	[SerializeField] // RVA: 0xE4A1FC Offset: 0xE4A1FC VA: 0xE4A1FC
	private GraphData.SerializedCategory[] mSerializedData; // 0x88

	// Properties
	private int ChartAndGraph.IInternalGraphData.TotalCategories { get; }
	private IEnumerable<GraphData.CategoryData> ChartAndGraph.IInternalGraphData.Categories { get; }

	// Methods

	// RVA: 0x1AF7F10 Offset: 0x1AF7F10 VA: 0x1AF7F10
	public void ClearAndMakeBezierCurve(string category) { }

	// RVA: 0x1AF8240 Offset: 0x1AF8240 VA: 0x1AF8240
	public void ClearAndMakeLinear(string category) { }

	// RVA: 0x1AF8324 Offset: 0x1AF8324 VA: 0x1AF8324 Slot: 28
	private void ChartAndGraph.IInternalGraphData.add_InternalRealTimeDataChanged(Action<int, string> value) { }

	// RVA: 0x1AF832C Offset: 0x1AF832C VA: 0x1AF832C Slot: 29
	private void ChartAndGraph.IInternalGraphData.remove_InternalRealTimeDataChanged(Action<int, string> value) { }

	// RVA: 0x1AF8334 Offset: 0x1AF8334 VA: 0x1AF8334 Slot: 26
	private void ChartAndGraph.IInternalGraphData.add_InternalDataChanged(EventHandler value) { }

	// RVA: 0x1AF833C Offset: 0x1AF833C VA: 0x1AF833C Slot: 27
	private void ChartAndGraph.IInternalGraphData.remove_InternalDataChanged(EventHandler value) { }

	// RVA: 0x1AF8344 Offset: 0x1AF8344 VA: 0x1AF8344
	public void RenameCategory(string prevName, string newName) { }

	// RVA: 0x1AF84DC Offset: 0x1AF84DC VA: 0x1AF84DC
	public void AddCategory(string category, Material lineMaterial, double lineThickness, MaterialTiling lineTiling, Material innerFill, bool strechFill, Material pointMaterial, double pointSize) { }

	// RVA: 0x1AF86F8 Offset: 0x1AF86F8 VA: 0x1AF86F8
	public void SetCategoryEnabled(string category, bool enabled) { }

	// RVA: 0x1AF87E4 Offset: 0x1AF87E4 VA: 0x1AF87E4
	public object StoreCategory(string category) { }

	// RVA: 0x1AF88CC Offset: 0x1AF88CC VA: 0x1AF88CC
	public void RestoreCategory(string category, object store) { }

	// RVA: 0x1AF8ABC Offset: 0x1AF8ABC VA: 0x1AF8ABC
	public object[] StoreAllCategoriesinOrder() { }

	// RVA: 0x1AF8C9C Offset: 0x1AF8C9C VA: 0x1AF8C9C
	public void ClearAndSetAllowNonFunctions(string category, bool AllowNonFunctions) { }

	// RVA: 0x1AF8D88 Offset: 0x1AF8D88 VA: 0x1AF8D88
	public void Set2DCategoryPrefabs(string category, ChartItemEffect lineHover, ChartItemEffect pointHover) { }

	// RVA: 0x1AF8E64 Offset: 0x1AF8E64 VA: 0x1AF8E64
	public void AddCategory3DGraph(string category, PathGenerator linePrefab, Material lineMaterial, double lineThickness, MaterialTiling lineTiling, FillPathGenerator fillPrefab, Material innerFill, bool strechFill, GameObject pointPrefab, Material pointMaterial, double pointSize, double depth, bool isCurve, int segmentsPerCurve) { }

	// RVA: 0x1AF901C Offset: 0x1AF901C VA: 0x1AF901C
	public void SetCategoryLine(string category, Material lineMaterial, double lineThickness, MaterialTiling lineTiling) { }

	// RVA: 0x1AF9128 Offset: 0x1AF9128 VA: 0x1AF9128
	public bool RemoveCategory(string category) { }

	// RVA: 0x1AF9210 Offset: 0x1AF9210 VA: 0x1AF9210
	public void SetCategoryPoint(string category, Material pointMaterial, double pointSize) { }

	// RVA: 0x1AF930C Offset: 0x1AF930C VA: 0x1AF930C
	public void Set3DCategoryPrefabs(string category, PathGenerator linePrefab, FillPathGenerator fillPrefab, GameObject dotPrefab) { }

	// RVA: 0x1AF940C Offset: 0x1AF940C VA: 0x1AF940C
	public void Set3DCategoryDepth(string category, double depth) { }

	// RVA: 0x1AF9508 Offset: 0x1AF9508 VA: 0x1AF9508
	public void SetCategoryFill(string category, Material fillMaterial, bool strechFill) { }

	// RVA: 0x1AF7FF8 Offset: 0x1AF7FF8 VA: 0x1AF7FF8
	public void ClearCategory(string category) { }

	// RVA: 0x1AF9610 Offset: 0x1AF9610 VA: 0x1AF9610
	public void AddPointToCategory(string category, DateTime x, DateTime y, double pointSize = -1) { }

	// RVA: 0x1AF9A44 Offset: 0x1AF9A44 VA: 0x1AF9A44
	public bool GetLastPoint(string category, out DoubleVector3 point) { }

	// RVA: 0x1AF5110 Offset: 0x1AF5110 VA: 0x1AF5110
	public DoubleVector3 GetPoint(string category, int index) { }

	// RVA: 0x1AF9B40 Offset: 0x1AF9B40 VA: 0x1AF9B40
	public static void AddPointToCategoryWithLabel(GraphChartBase chart, string category, DateTime x, double y, double pointSize = -1, string xLabel, string yLabel) { }

	// RVA: 0x1AF9D14 Offset: 0x1AF9D14 VA: 0x1AF9D14
	public static void AddPointToCategoryWithLabel(GraphChartBase chart, string category, double x, DateTime y, double pointSize = -1, string xLabel, string yLabel) { }

	// RVA: 0x1AF9DCC Offset: 0x1AF9DCC VA: 0x1AF9DCC
	public static void AddPointToCategoryWithLabel(GraphChartBase chart, string category, DateTime x, DateTime y, double pointSize = -1, string xLabel, string yLabel) { }

	// RVA: 0x1AF9E9C Offset: 0x1AF9E9C VA: 0x1AF9E9C
	public static void AddPointToCategoryWithLabelRealtime(GraphChartBase chart, string category, DateTime x, double y, double slideTime = 0, double pointSize = -1, string xLabel, string yLabel) { }

	// RVA: 0x1AFA0CC Offset: 0x1AFA0CC VA: 0x1AFA0CC
	public static void AddPointToCategoryWithLabelRealtime(GraphChartBase chart, string category, double x, DateTime y, double slideTime = 0, double pointSize = -1, string xLabel, string yLabel) { }

	// RVA: 0x1AFA194 Offset: 0x1AFA194 VA: 0x1AFA194
	public static void AddPointToCategoryWithLabelRealtime(GraphChartBase chart, string category, DateTime x, DateTime y, double slideTime = 0, double pointSize = -1, string xLabel, string yLabel) { }

	// RVA: 0x1AF9F60 Offset: 0x1AF9F60 VA: 0x1AF9F60
	public static void AddPointToCategoryWithLabelRealtime(GraphChartBase chart, string category, double x, double y, double slideTime = 0, double pointSize = -1, string xLabel, string yLabel) { }

	// RVA: 0x1AF9BF4 Offset: 0x1AF9BF4 VA: 0x1AF9BF4
	public static void AddPointToCategoryWithLabel(GraphChartBase chart, string category, double x, double y, double pointSize = -1, string xLabel, string yLabel) { }

	// RVA: 0x1AFA4E8 Offset: 0x1AFA4E8 VA: 0x1AFA4E8
	public void AddPointToCategory(string category, DateTime x, double y, double pointSize = -1) { }

	// RVA: 0x1AFA584 Offset: 0x1AFA584 VA: 0x1AFA584
	public void AddPointToCategory(string category, double x, DateTime y, double pointSize = -1) { }

	// RVA: 0x1AFA624 Offset: 0x1AFA624 VA: 0x1AFA624
	public void AddPointToCategoryRealtime(string category, DateTime x, DateTime y, double slideTime = 0, double pointSize = -1) { }

	// RVA: 0x1AFA6EC Offset: 0x1AFA6EC VA: 0x1AFA6EC
	public void AddPointToCategoryRealtime(string category, DateTime x, double y, double slideTime = 0, double pointSize = -1) { }

	// RVA: 0x1AFA798 Offset: 0x1AFA798 VA: 0x1AFA798
	public void AddPointToCategoryRealtime(string category, double x, DateTime y, double slideTime = 0, double pointSize = -1) { }

	// RVA: 0x1AFA274 Offset: 0x1AFA274 VA: 0x1AFA274
	public void AddPointToCategoryRealtime(string category, double x, double y, double slideTime = 0, double pointSize = -1) { }

	// RVA: 0x1AFA874 Offset: 0x1AFA874 VA: 0x1AFA874
	public void SetCurveInitialPoint(string category, DateTime x, double y, double pointSize = -1) { }

	// RVA: 0x1AFABF0 Offset: 0x1AFABF0 VA: 0x1AFABF0
	public void SetCurveInitialPoint(string category, DateTime x, DateTime y, double pointSize = -1) { }

	// RVA: 0x1AFACA8 Offset: 0x1AFACA8 VA: 0x1AFACA8
	public void SetCurveInitialPoint(string category, double x, DateTime y, double pointSize = -1) { }

	// RVA: 0x1AFA910 Offset: 0x1AFA910 VA: 0x1AFA910
	public void SetCurveInitialPoint(string category, double x, double y, double pointSize = -1) { }

	// RVA: 0x1AFAD48 Offset: 0x1AFAD48 VA: 0x1AFAD48
	private double min3(double a, double b, double c) { }

	// RVA: 0x1AFADDC Offset: 0x1AFADDC VA: 0x1AFADDC
	private double max3(double a, double b, double c) { }

	// RVA: 0x1AFAE70 Offset: 0x1AFAE70 VA: 0x1AFAE70
	private DoubleVector2 max3(DoubleVector2 a, DoubleVector2 b, DoubleVector2 c) { }

	// RVA: 0x1AFAEE0 Offset: 0x1AFAEE0 VA: 0x1AFAEE0
	private DoubleVector2 min3(DoubleVector2 a, DoubleVector2 b, DoubleVector2 c) { }

	// RVA: 0x1AFAF50 Offset: 0x1AFAF50 VA: 0x1AFAF50
	public void MakeCurveCategorySmooth(string category) { }

	// RVA: 0x1AFB30C Offset: 0x1AFB30C VA: 0x1AFB30C
	public void AddLinearCurveToCategory(string category, DoubleVector2 toPoint, double pointSize = -1) { }

	// RVA: 0x1AFB4F0 Offset: 0x1AFB4F0 VA: 0x1AFB4F0
	public void AddCurveToCategory(string category, DoubleVector2 controlPointA, DoubleVector2 controlPointB, DoubleVector2 toPoint, double pointSize = -1) { }

	// RVA: 0x1AF96C8 Offset: 0x1AF96C8 VA: 0x1AF96C8
	public void AddPointToCategory(string category, double x, double y, double pointSize = -1) { }

	// RVA: 0x1AFB88C Offset: 0x1AFB88C VA: 0x1AFB88C Slot: 22
	private double ChartAndGraph.IInternalGraphData.GetMaxValue(int axis, bool dataValue) { }

	// RVA: 0x1AFB89C Offset: 0x1AFB89C VA: 0x1AFB89C Slot: 21
	private double ChartAndGraph.IInternalGraphData.GetMinValue(int axis, bool dataValue) { }

	// RVA: 0x1AFB8B0 Offset: 0x1AFB8B0 VA: 0x1AFB8B0 Slot: 19
	public override void OnAfterDeserialize() { }

	// RVA: 0x1AFBAE8 Offset: 0x1AFBAE8 VA: 0x1AFBAE8 Slot: 20
	public override void OnBeforeSerialize() { }

	// RVA: 0x1AFC05C Offset: 0x1AFC05C VA: 0x1AFC05C Slot: 16
	protected override void AppendDatum(string category, MixedSeriesGenericValue value) { }

	// RVA: 0x1AFC0BC Offset: 0x1AFC0BC VA: 0x1AFC0BC Slot: 14
	protected override void InnerClearCategory(string category) { }

	// RVA: 0x1AFC11C Offset: 0x1AFC11C VA: 0x1AFC11C Slot: 15
	protected override bool AddCategory(string category, BaseScrollableCategoryData data) { }

	// RVA: 0x1AFC17C Offset: 0x1AFC17C VA: 0x1AFC17C Slot: 17
	protected override void AppendDatum(string category, IList<MixedSeriesGenericValue> value) { }

	// RVA: 0x1AFC1DC Offset: 0x1AFC1DC VA: 0x1AFC1DC Slot: 18
	public override BaseScrollableCategoryData GetDefaultCategory() { }

	// RVA: 0x1AFC23C Offset: 0x1AFC23C VA: 0x1AFC23C Slot: 30
	private int ChartAndGraph.IInternalGraphData.get_TotalCategories() { }

	// RVA: 0x1AFC294 Offset: 0x1AFC294 VA: 0x1AFC294 Slot: 31
	private IEnumerable<GraphData.CategoryData> ChartAndGraph.IInternalGraphData.get_Categories() { }

	// RVA: 0x1AF7DE0 Offset: 0x1AF7DE0 VA: 0x1AF7DE0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
