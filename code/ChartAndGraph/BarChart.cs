// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 574064-574312

public abstract class BarChart : AxisChart // TypeDefIndex: 11602
{
	// Fields
	[SerializeField] // RVA: 0xE49714 Offset: 0xE49714 VA: 0xE49714
	[TooltipAttribute] // RVA: 0xE49714 Offset: 0xE49714 VA: 0xE49714
	private BarChart.BarType viewType; // 0xD8
	[SerializeField] // RVA: 0xE49760 Offset: 0xE49760 VA: 0xE49760
	[HideInInspector] // RVA: 0xE49760 Offset: 0xE49760 VA: 0xE49760
	[TooltipAttribute] // RVA: 0xE49760 Offset: 0xE49760 VA: 0xE49760
	private bool negativeBars; // 0xDC
	[SerializeField] // RVA: 0xE497BC Offset: 0xE497BC VA: 0xE497BC
	[HideInInspector] // RVA: 0xE497BC Offset: 0xE497BC VA: 0xE497BC
	private bool stacked; // 0xDD
	public BarChart.BarEvent BarClicked; // 0xE0
	public BarChart.BarEvent BarHovered; // 0xE8
	public UnityEvent NonHovered; // 0xF0
	[HideInInspector] // RVA: 0xE497F4 Offset: 0xE497F4 VA: 0xE497F4
	[SerializeField] // RVA: 0xE497F4 Offset: 0xE497F4 VA: 0xE497F4
	private BarData Data; // 0xF8
	protected internal ChartOrientation Orientation; // 0x100
	private Dictionary<ChartItemIndex, BarChart.BarObject> mBars; // 0x108
	[SerializeField] // RVA: 0xE4982C Offset: 0xE4982C VA: 0xE4982C
	[FormerlySerializedAsAttribute] // RVA: 0xE4982C Offset: 0xE4982C VA: 0xE4982C
	[TooltipAttribute] // RVA: 0xE4982C Offset: 0xE4982C VA: 0xE4982C
	protected float heightRatio; // 0x110
	[SerializeField] // RVA: 0xE4989C Offset: 0xE4989C VA: 0xE4989C
	[HideInInspector] // RVA: 0xE4989C Offset: 0xE4989C VA: 0xE4989C
	private float totalWidth; // 0x114
	[SerializeField] // RVA: 0xE498D4 Offset: 0xE498D4 VA: 0xE498D4
	[HideInInspector] // RVA: 0xE498D4 Offset: 0xE498D4 VA: 0xE498D4
	private float totalDepth; // 0x118

	// Properties
	protected override IChartData DataLink { get; }
	public BarChart.BarType ViewType { get; set; }
	protected bool NegativeBars { get; set; }
	protected bool Stacked { get; set; }
	public BarData DataSource { get; }
	protected abstract GameObject BarPrefabLink { get; }
	protected abstract ChartOrientedSize AxisSeperationLink { get; }
	protected abstract ChartOrientedSize BarSeperationLink { get; }
	protected abstract ChartOrientedSize GroupSeperationLink { get; }
	protected abstract ChartOrientedSize BarSizeLink { get; }
	public float HeightRatio { get; set; }
	protected override float TotalDepthLink { get; }
	protected override float TotalHeightLink { get; }
	protected override float TotalWidthLink { get; }
	public override bool SupportRealtimeGeneration { get; }
	protected override LegenedData LegendInfo { get; }
	protected override bool SupportsCategoryLabels { get; }
	protected override bool SupportsGroupLables { get; }
	protected override bool SupportsItemLabels { get; }

	// Methods

	// RVA: 0x13046A4 Offset: 0x13046A4 VA: 0x13046A4 Slot: 43
	protected override IChartData get_DataLink() { }

	// RVA: 0x13046AC Offset: 0x13046AC VA: 0x13046AC Slot: 74
	protected override void OnBeforeSerializeEvent() { }

	// RVA: 0x13046EC Offset: 0x13046EC VA: 0x13046EC Slot: 75
	protected override void OnAfterDeserializeEvent() { }

	// RVA: 0x130471C Offset: 0x130471C VA: 0x130471C
	public BarChart.BarType get_ViewType() { }

	// RVA: 0x1304724 Offset: 0x1304724 VA: 0x1304724
	public void set_ViewType(BarChart.BarType value) { }

	// RVA: 0x1304770 Offset: 0x1304770 VA: 0x1304770
	protected bool get_NegativeBars() { }

	// RVA: 0x1304778 Offset: 0x1304778 VA: 0x1304778
	protected void set_NegativeBars(bool value) { }

	// RVA: 0x1304790 Offset: 0x1304790 VA: 0x1304790
	protected bool get_Stacked() { }

	// RVA: 0x1304798 Offset: 0x1304798 VA: 0x1304798
	protected void set_Stacked(bool value) { }

	// RVA: 0x13047B0 Offset: 0x13047B0 VA: 0x13047B0
	public BarData get_DataSource() { }

	// RVA: -1 Offset: -1 Slot: 79
	protected abstract GameObject get_BarPrefabLink();

	// RVA: -1 Offset: -1 Slot: 80
	protected abstract ChartOrientedSize get_AxisSeperationLink();

	// RVA: -1 Offset: -1 Slot: 81
	protected abstract ChartOrientedSize get_BarSeperationLink();

	// RVA: -1 Offset: -1 Slot: 82
	protected abstract ChartOrientedSize get_GroupSeperationLink();

	// RVA: -1 Offset: -1 Slot: 83
	protected abstract ChartOrientedSize get_BarSizeLink();

	// RVA: 0x13047B8 Offset: 0x13047B8 VA: 0x13047B8
	public float get_HeightRatio() { }

	// RVA: 0x13047C0 Offset: 0x13047C0 VA: 0x13047C0
	public void set_HeightRatio(float value) { }

	// RVA: 0x13047D4 Offset: 0x13047D4 VA: 0x13047D4 Slot: 40
	protected override float get_TotalDepthLink() { }

	// RVA: 0x13047DC Offset: 0x13047DC VA: 0x13047DC Slot: 41
	protected override float get_TotalHeightLink() { }

	// RVA: 0x13047E4 Offset: 0x13047E4 VA: 0x13047E4 Slot: 42
	protected override float get_TotalWidthLink() { }

	// RVA: 0x13047EC Offset: 0x13047EC VA: 0x13047EC Slot: 48
	protected override void Start() { }

	// RVA: 0x1304BF8 Offset: 0x1304BF8 VA: 0x1304BF8 Slot: 73
	protected override void ValidateProperties() { }

	// RVA: 0x1304C28 Offset: 0x1304C28 VA: 0x1304C28 Slot: 51
	protected override void Update() { }

	// RVA: 0x1304CEC Offset: 0x1304CEC VA: 0x1304CEC Slot: 53
	protected override void OnValidate() { }

	// RVA: 0x1304878 Offset: 0x1304878 VA: 0x1304878
	private void HookEvents() { }

	// RVA: 0x1304D30 Offset: 0x1304D30 VA: 0x1304D30
	private void Data_ProperyUpdated() { }

	// RVA: 0x1304D40 Offset: 0x1304D40 VA: 0x1304D40
	private void MDataSource_DataValueChanged1(object sender, ChartDataSourceBase.DataValueChangedEventArgs e) { }

	// RVA: 0x1304E04 Offset: 0x1304E04 VA: 0x1304E04
	private void RefreshAllBars() { }

	// RVA: 0x1305724 Offset: 0x1305724 VA: 0x1305724
	private void FixBarLabels(BarChart.BarObject bar) { }

	// RVA: 0x130535C Offset: 0x130535C VA: 0x130535C
	private void RefreshBar(ChartDataSourceBase.DataValueChangedEventArgs e) { }

	// RVA: 0x1305B2C Offset: 0x1305B2C VA: 0x1305B2C
	private void MDataSource_DataStructureChanged(object sender, EventArgs e) { }

	// RVA: 0x1305B3C Offset: 0x1305B3C VA: 0x1305B3C
	public bool PointToWorldSpace(string category, string group, double value, bool allowOverflow, out Vector3 point) { }

	// RVA: 0x1305EC8 Offset: 0x1305EC8 VA: 0x1305EC8
	public bool GetBarBottomPosition(string category, string group, out Vector3 bottom) { }

	// RVA: 0x130609C Offset: 0x130609C VA: 0x130609C
	public bool GetBarTrackPosition(string category, string group, out Vector3 trackPosition) { }

	// RVA: 0x1305AC8 Offset: 0x1305AC8 VA: 0x1305AC8
	private Vector3 AlignLabel(GroupLabels labels, Vector3 innerPosition, float size) { }

	// RVA: 0x1305A64 Offset: 0x1305A64 VA: 0x1305A64
	private Vector3 AlignLabel(AlignedItemLabels labels, Vector3 innerPosition, float size) { }

	// RVA: 0x13062D8 Offset: 0x13062D8 VA: 0x13062D8
	private void UpdateTextLables() { }

	// RVA: 0x13065DC Offset: 0x13065DC VA: 0x13065DC
	private GameObject CreateBar(Vector3 innerPosition, double value, float size, float elevation, float normalizedSize, string category, string group, int index, int categoryIndex) { }

	// RVA: 0x1306268 Offset: 0x1306268 VA: 0x1306268
	private Vector3 GetTopPosition(BarChart.BarObject barObj) { }

	// RVA: 0x130737C Offset: 0x130737C VA: 0x130737C
	private BarChart.BarEventArgs BarObjToEventArgs(BarChart.BarObject barObj) { }

	// RVA: 0x1307430 Offset: 0x1307430 VA: 0x1307430
	private BarChart.BarEventArgs UserDataToEventArgs(object userData) { }

	// RVA: 0x13074BC Offset: 0x13074BC VA: 0x13074BC Slot: 60
	public override bool get_SupportRealtimeGeneration() { }

	// RVA: 0x13074C4 Offset: 0x13074C4 VA: 0x13074C4 Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: 0x1307550 Offset: 0x1307550 VA: 0x1307550 Slot: 68
	protected override void OnNonHoverted() { }

	// RVA: 0x1307564 Offset: 0x1307564 VA: 0x1307564 Slot: 70
	protected override void OnItemSelected(object userData) { }

	// RVA: 0x13075E4 Offset: 0x13075E4 VA: 0x13075E4 Slot: 38
	protected override void OnPropertyUpdated() { }

	// RVA: 0x1307620 Offset: 0x1307620 VA: 0x1307620 Slot: 84
	protected virtual void SetBarSize(GameObject bar, Vector3 size, float elevation) { }

	// RVA: 0x13076C8 Offset: 0x13076C8 VA: 0x13076C8
	private void AddBarToChart(double depth, double value, double prevValue, double orientedPosition, double orientedInterp, string category, string group, int index, int categoryIndex, double zero) { }

	// RVA: 0x13078C0 Offset: 0x13078C0 VA: 0x13078C0 Slot: 55
	protected override bool HasValues(AxisBase axis) { }

	// RVA: 0x13079AC Offset: 0x13079AC VA: 0x13079AC Slot: 57
	protected override double MinValue(AxisBase axis) { }

	// RVA: 0x1307B14 Offset: 0x1307B14 VA: 0x1307B14 Slot: 56
	protected override double MaxValue(AxisBase axis) { }

	// RVA: 0x1306520 Offset: 0x1306520 VA: 0x1306520
	private Vector3 AlignGroupLabel(BarChart.GroupObject obj) { }

	// RVA: 0x1307C7C Offset: 0x1307C7C VA: 0x1307C7C
	private void AddRowToChartMesh(double[,] data, int rowIndex, double orientedPosition, double depth) { }

	// RVA: 0x13083E8 Offset: 0x13083E8 VA: 0x13083E8 Slot: 63
	protected override void ClearChart() { }

	// RVA: 0x13086D0 Offset: 0x13086D0 VA: 0x13086D0 Slot: 39
	protected override void OnLabelSettingChanged() { }

	// RVA: 0x1308700 Offset: 0x1308700 VA: 0x1308700 Slot: 46
	protected override void OnAxisValuesChanged() { }

	// RVA: 0x1308710 Offset: 0x1308710 VA: 0x1308710 Slot: 47
	protected override void OnLabelSettingsSet() { }

	// RVA: 0x1308720 Offset: 0x1308720 VA: 0x1308720
	protected float MessureWidth() { }

	// RVA: 0x1308968 Offset: 0x1308968 VA: 0x1308968 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x1308E84 Offset: 0x1308E84 VA: 0x1308E84 Slot: 54
	protected override LegenedData get_LegendInfo() { }

	// RVA: 0x13091A0 Offset: 0x13091A0 VA: 0x13091A0 Slot: 76
	protected override bool get_SupportsCategoryLabels() { }

	// RVA: 0x13091A8 Offset: 0x13091A8 VA: 0x13091A8 Slot: 78
	protected override bool get_SupportsGroupLables() { }

	// RVA: 0x13091B0 Offset: 0x13091B0 VA: 0x13091B0 Slot: 77
	protected override bool get_SupportsItemLabels() { }

	// RVA: 0x13091B8 Offset: 0x13091B8 VA: 0x13091B8
	protected void .ctor() { }
}

// Namespace: 
