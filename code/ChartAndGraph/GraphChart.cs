// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 577804-577935

public class GraphChart : GraphChartBase, ICanvas // TypeDefIndex: 11668
{
	// Fields
	private HashSet<string> mOccupiedCateogies; // 0x180
	private Dictionary<string, GraphChart.CategoryObject> mCategoryObjects; // 0x188
	private List<DoubleVector3> mTmpData; // 0x190
	private List<DoubleVector4> mClipped; // 0x198
	private List<Vector4> mTransformed; // 0x1A0
	private List<int> mTmpToRemove; // 0x1A8
	private bool SupressRealtimeGeneration; // 0x1B0
	private StringBuilder mRealtimeStringBuilder; // 0x1B8
	public GraphChartBase.GraphEvent LineClicked; // 0x1C0
	public GraphChartBase.GraphEvent LineHovered; // 0x1C8
	[SerializeField] // RVA: 0xE4A0FC Offset: 0xE4A0FC VA: 0xE4A0FC
	private bool fitToContainer; // 0x1D0
	[SerializeField] // RVA: 0xE4A10C Offset: 0xE4A10C VA: 0xE4A10C
	private ChartMagin fitMargin; // 0x1D4
	private bool enableBetaOptimization; // 0x1E4

	// Properties
	public bool FitToContainer { get; set; }
	public ChartMagin FitMargin { get; set; }
	private bool EnableBetaOptimization { get; set; }
	protected override ChartMagin MarginLink { get; }
	public override bool IsCanvas { get; }
	public override bool SupportRealtimeGeneration { get; }
	protected override AnyChart.FitType FitAspectCanvas { get; }

	// Methods

	// RVA: 0x1AF0B10 Offset: 0x1AF0B10 VA: 0x1AF0B10
	protected void OnLineSelected(object userData) { }

	// RVA: 0x1AF0C60 Offset: 0x1AF0C60 VA: 0x1AF0C60
	protected void OnLineHovered(object userData) { }

	// RVA: 0x1AF0D24 Offset: 0x1AF0D24 VA: 0x1AF0D24
	public bool get_FitToContainer() { }

	// RVA: 0x1AF0D2C Offset: 0x1AF0D2C VA: 0x1AF0D2C
	public void set_FitToContainer(bool value) { }

	// RVA: 0x1AF0D44 Offset: 0x1AF0D44 VA: 0x1AF0D44
	public ChartMagin get_FitMargin() { }

	// RVA: 0x1AF0D58 Offset: 0x1AF0D58 VA: 0x1AF0D58
	public void set_FitMargin(ChartMagin value) { }

	// RVA: 0x1AF0D78 Offset: 0x1AF0D78 VA: 0x1AF0D78
	private bool get_EnableBetaOptimization() { }

	// RVA: 0x1AF0D80 Offset: 0x1AF0D80 VA: 0x1AF0D80
	private void set_EnableBetaOptimization(bool value) { }

	// RVA: 0x1AF0D98 Offset: 0x1AF0D98 VA: 0x1AF0D98 Slot: 64
	protected override ChartMagin get_MarginLink() { }

	// RVA: 0x1AF0DAC Offset: 0x1AF0DAC VA: 0x1AF0DAC Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x1AF0DB4 Offset: 0x1AF0DB4 VA: 0x1AF0DB4 Slot: 60
	public override bool get_SupportRealtimeGeneration() { }

	// RVA: 0x1AF0DBC Offset: 0x1AF0DBC VA: 0x1AF0DBC
	private CanvasLines CreateDataObject(GraphData.CategoryData data, GameObject rectMask) { }

	// RVA: 0x1AF10E4 Offset: 0x1AF10E4 VA: 0x1AF10E4 Slot: 51
	protected override void Update() { }

	// RVA: 0x1AF10F4 Offset: 0x1AF10F4 VA: 0x1AF10F4 Slot: 63
	protected override void ClearChart() { }

	// RVA: 0x1AF11E8 Offset: 0x1AF11E8 VA: 0x1AF11E8 Slot: 83
	public override void ClearCache() { }

	// RVA: 0x1AF1240 Offset: 0x1AF1240 VA: 0x1AF1240 Slot: 79
	protected override double GetCategoryDepth(string category) { }

	// RVA: 0x1AF1248 Offset: 0x1AF1248 VA: 0x1AF1248
	private double AddRadius(double radius, double mag, double min, double max) { }

	// RVA: 0x1AF1258 Offset: 0x1AF1258 VA: 0x1AF1258 Slot: 61
	public override void GenerateRealtime() { }

	// RVA: 0x1AF37C8 Offset: 0x1AF37C8 VA: 0x1AF37C8 Slot: 66
	protected override AnyChart.FitType get_FitAspectCanvas() { }

	// RVA: 0x1AF37D0 Offset: 0x1AF37D0 VA: 0x1AF37D0 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x1AF5224 Offset: 0x1AF5224 VA: 0x1AF5224
	private void Dots_Leave(string category) { }

	// RVA: 0x1AF53E4 Offset: 0x1AF53E4 VA: 0x1AF53E4
	private void Lines_Leave(string category) { }

	// RVA: 0x1AF5508 Offset: 0x1AF5508 VA: 0x1AF5508
	private void Dots_Click(string category, int idx, Vector2 pos) { }

	// RVA: 0x1AF5708 Offset: 0x1AF5708 VA: 0x1AF5708
	private void Lines_Clicked(string category, int idx, Vector2 pos) { }

	// RVA: 0x1AF5898 Offset: 0x1AF5898 VA: 0x1AF5898
	private void Lines_Hover(string category, int idx, Vector2 pos) { }

	// RVA: 0x1AF5A28 Offset: 0x1AF5A28 VA: 0x1AF5A28
	private void Dots_Hover(string category, int idx, Vector2 pos) { }

	// RVA: 0x1AF5C28 Offset: 0x1AF5C28 VA: 0x1AF5C28 Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: 0x1AF5D90 Offset: 0x1AF5D90 VA: 0x1AF5D90 Slot: 70
	protected override void OnItemSelected(object userData) { }

	// RVA: 0x1AF0BD4 Offset: 0x1AF0BD4 VA: 0x1AF0BD4
	private void AddOccupiedCategory(string cat, string type) { }

	// RVA: 0x1AF5EF8 Offset: 0x1AF5EF8 VA: 0x1AF5EF8 Slot: 69
	protected override void OnItemLeave(object userData, string type) { }

	// RVA: 0x1AF6048 Offset: 0x1AF6048 VA: 0x1AF6048 Slot: 80
	internal override void SetAsMixedSeries() { }

	// RVA: 0x1AF60A8 Offset: 0x1AF60A8 VA: 0x1AF60A8
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65410 Offset: 0xE65410 VA: 0xE65410
	// RVA: 0x1AF63A8 Offset: 0x1AF63A8 VA: 0x1AF63A8
	private bool <OnItemLeave>b__50_0(string x) { }
}

// Namespace: 
