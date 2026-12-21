// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 578006-578174

public abstract class GraphChartBase : ScrollableAxisChart // TypeDefIndex: 11672
{
	// Fields
	[SerializeField] // RVA: 0xE4A11C Offset: 0xE4A11C VA: 0xE4A11C
	[TooltipAttribute] // RVA: 0xE4A11C Offset: 0xE4A11C VA: 0xE4A11C
	protected float heightRatio; // 0x134
	[SerializeField] // RVA: 0xE4A168 Offset: 0xE4A168 VA: 0xE4A168
	[TooltipAttribute] // RVA: 0xE4A168 Offset: 0xE4A168 VA: 0xE4A168
	protected float widthRatio; // 0x138
	public GraphChartBase.GraphEvent PointClicked; // 0x140
	public GraphChartBase.GraphEvent PointHovered; // 0x148
	public UnityEvent NonHovered; // 0x150
	[SerializeField] // RVA: 0xE4A1B4 Offset: 0xE4A1B4 VA: 0xE4A1B4
	private string itemFormat; // 0x158
	protected bool mRealtimeUpdateIndex; // 0x160
	protected Dictionary<string, int> mMinimumUpdateIndex; // 0x168
	[HideInInspector] // RVA: 0xE4A1C4 Offset: 0xE4A1C4 VA: 0xE4A1C4
	[SerializeField] // RVA: 0xE4A1C4 Offset: 0xE4A1C4 VA: 0xE4A1C4
	protected GraphData Data; // 0x170
	private StringBuilder mTmpBuilder; // 0x178

	// Properties
	[SerializeField] // RVA: 0xE6EE30 Offset: 0xE6EE30 VA: 0xE6EE30
	public float HeightRatio { get; set; }
	public float WidthRatio { get; set; }
	public string ItemFormat { get; set; }
	public GraphData DataSource { get; }
	protected override LegenedData LegendInfo { get; }
	protected override IChartData DataLink { get; }
	protected override bool SupportsCategoryLabels { get; }
	protected override bool SupportsGroupLables { get; }
	protected override bool SupportsItemLabels { get; }
	protected override float TotalHeightLink { get; }
	protected override float TotalWidthLink { get; }
	protected override float TotalDepthLink { get; }

	// Methods

	// RVA: 0x1AF664C Offset: 0x1AF664C VA: 0x1AF664C
	public float get_HeightRatio() { }

	// RVA: 0x1AF6654 Offset: 0x1AF6654 VA: 0x1AF6654
	public void set_HeightRatio(float value) { }

	// RVA: 0x1AF6668 Offset: 0x1AF6668 VA: 0x1AF6668
	public float get_WidthRatio() { }

	// RVA: 0x1AF6670 Offset: 0x1AF6670 VA: 0x1AF6670
	public void set_WidthRatio(float value) { }

	// RVA: 0x1AF6684 Offset: 0x1AF6684 VA: 0x1AF6684
	public string get_ItemFormat() { }

	// RVA: 0x1AF668C Offset: 0x1AF668C VA: 0x1AF668C
	public void set_ItemFormat(string value) { }

	// RVA: 0x1AF66A0 Offset: 0x1AF66A0 VA: 0x1AF66A0
	public GraphData get_DataSource() { }

	// RVA: 0x1AF66A8 Offset: 0x1AF66A8 VA: 0x1AF66A8 Slot: 54
	protected override LegenedData get_LegendInfo() { }

	// RVA: 0x1AF6B68 Offset: 0x1AF6B68 VA: 0x1AF6B68 Slot: 43
	protected override IChartData get_DataLink() { }

	// RVA: -1 Offset: -1 Slot: 83
	public abstract void ClearCache();

	// RVA: 0x1AF6B70 Offset: 0x1AF6B70 VA: 0x1AF6B70
	private void HookEvents() { }

	// RVA: 0x1AF6E30 Offset: 0x1AF6E30 VA: 0x1AF6E30
	private void GraphChartBase_InternalRealTimeDataChanged(int index, string category) { }

	// RVA: 0x1AF1184 Offset: 0x1AF1184 VA: 0x1AF1184
	protected void ClearRealtimeIndexdata() { }

	// RVA: 0x1AF6F20 Offset: 0x1AF6F20 VA: 0x1AF6F20 Slot: 50
	protected override void Invalidate() { }

	// RVA: 0x1AF6F88 Offset: 0x1AF6F88 VA: 0x1AF6F88
	private void GraphChart_InternalDataChanged(object sender, EventArgs e) { }

	// RVA: 0x1AF6F98 Offset: 0x1AF6F98 VA: 0x1AF6F98 Slot: 48
	protected override void Start() { }

	// RVA: 0x1AF7028 Offset: 0x1AF7028 VA: 0x1AF7028 Slot: 53
	protected override void OnValidate() { }

	// RVA: 0x1AF70CC Offset: 0x1AF70CC VA: 0x1AF70CC Slot: 39
	protected override void OnLabelSettingChanged() { }

	// RVA: 0x1AF7100 Offset: 0x1AF7100 VA: 0x1AF7100 Slot: 46
	protected override void OnAxisValuesChanged() { }

	// RVA: 0x1AF7134 Offset: 0x1AF7134 VA: 0x1AF7134 Slot: 47
	protected override void OnLabelSettingsSet() { }

	// RVA: 0x1AF7168 Offset: 0x1AF7168 VA: 0x1AF7168
	protected DoubleVector4 TransformPoint(Rect viewRect, Vector3 point, DoubleVector2 min, DoubleVector2 range) { }

	// RVA: 0x1AF10EC Offset: 0x1AF10EC VA: 0x1AF10EC Slot: 51
	protected override void Update() { }

	// RVA: 0x1AF7250 Offset: 0x1AF7250 VA: 0x1AF7250
	private void UpdateMinMax(DoubleVector3 point, ref double minX, ref double minY, ref double maxX, ref double maxY) { }

	// RVA: 0x1AF7338 Offset: 0x1AF7338 VA: 0x1AF7338 Slot: 82
	protected override float GetScrollingRange(int axis) { }

	// RVA: 0x1AF7488 Offset: 0x1AF7488 VA: 0x1AF7488
	private Rect CreateUvRect(Rect completeRect, Rect lineRect) { }

	// RVA: 0x1AF2D48 Offset: 0x1AF2D48 VA: 0x1AF2D48
	protected int ClipPoints(IList<DoubleVector3> points, List<DoubleVector4> res, out Rect uv) { }

	// RVA: 0x1AF762C Offset: 0x1AF762C VA: 0x1AF762C
	protected void TransformPoints(IList<DoubleVector3> points, Rect viewRect, DoubleVector3 min, DoubleVector3 max) { }

	// RVA: 0x1AF33F4 Offset: 0x1AF33F4 VA: 0x1AF33F4
	protected void TransformPoints(IList<DoubleVector4> points, List<Vector4> output, Rect viewRect, DoubleVector3 min, DoubleVector3 max) { }

	// RVA: 0x1AF7958 Offset: 0x1AF7958 VA: 0x1AF7958 Slot: 73
	protected override void ValidateProperties() { }

	// RVA: 0x1AF799C Offset: 0x1AF799C VA: 0x1AF799C Slot: 76
	protected override bool get_SupportsCategoryLabels() { }

	// RVA: 0x1AF79A4 Offset: 0x1AF79A4 VA: 0x1AF79A4 Slot: 78
	protected override bool get_SupportsGroupLables() { }

	// RVA: 0x1AF79AC Offset: 0x1AF79AC VA: 0x1AF79AC Slot: 77
	protected override bool get_SupportsItemLabels() { }

	// RVA: 0x1AF79B4 Offset: 0x1AF79B4 VA: 0x1AF79B4 Slot: 41
	protected override float get_TotalHeightLink() { }

	// RVA: 0x1AF79BC Offset: 0x1AF79BC VA: 0x1AF79BC Slot: 42
	protected override float get_TotalWidthLink() { }

	// RVA: 0x1AF79C4 Offset: 0x1AF79C4 VA: 0x1AF79C4 Slot: 40
	protected override float get_TotalDepthLink() { }

	// RVA: 0x1AF79CC Offset: 0x1AF79CC VA: 0x1AF79CC Slot: 55
	protected override bool HasValues(AxisBase axis) { }

	// RVA: 0x1AF79D4 Offset: 0x1AF79D4 VA: 0x1AF79D4 Slot: 56
	protected override double MaxValue(AxisBase axis) { }

	// RVA: 0x1AF7BBC Offset: 0x1AF7BBC VA: 0x1AF7BBC Slot: 57
	protected override double MinValue(AxisBase axis) { }

	// RVA: 0x1AF5CD0 Offset: 0x1AF5CD0 VA: 0x1AF5CD0 Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: 0x1AF7D9C Offset: 0x1AF7D9C VA: 0x1AF7D9C
	public string FormatItem(string x, string y) { }

	// RVA: 0x1AF36E4 Offset: 0x1AF36E4 VA: 0x1AF36E4
	protected void FormatItem(StringBuilder builder, string x, string y) { }

	// RVA: 0x1AF5E38 Offset: 0x1AF5E38 VA: 0x1AF5E38 Slot: 70
	protected override void OnItemSelected(object userData) { }

	// RVA: 0x1AF6284 Offset: 0x1AF6284 VA: 0x1AF6284
	protected void .ctor() { }
}

// Namespace: 
