// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 580712-580914

public abstract class RadarChart : AnyChart // TypeDefIndex: 11729
{
	// Fields
	protected Dictionary<string, List<BillboardText>> mTexts; // 0xD8
	protected HashSet<BillboardText> mActiveTexts; // 0xE0
	private HashSet<string> mOccupiedCateogies; // 0xE8
	private Vector3[] mDirections; // 0xF0
	[SerializeField] // RVA: 0xE4A918 Offset: 0xE4A918 VA: 0xE4A918
	private float radius; // 0xF8
	[SerializeField] // RVA: 0xE4A928 Offset: 0xE4A928 VA: 0xE4A928
	private float angle; // 0xFC
	[SerializeField] // RVA: 0xE4A938 Offset: 0xE4A938 VA: 0xE4A938
	private Material axisPointMaterial; // 0x100
	[SerializeField] // RVA: 0xE4A948 Offset: 0xE4A948 VA: 0xE4A948
	private Material axisLineMaterial; // 0x108
	[SerializeField] // RVA: 0xE4A958 Offset: 0xE4A958 VA: 0xE4A958
	private float axisThickness; // 0x110
	[SerializeField] // RVA: 0xE4A968 Offset: 0xE4A968 VA: 0xE4A968
	private float axisPointSize; // 0x114
	[SerializeField] // RVA: 0xE4A978 Offset: 0xE4A978 VA: 0xE4A978
	private float axisAdd; // 0x118
	[SerializeField] // RVA: 0xE4A988 Offset: 0xE4A988 VA: 0xE4A988
	private int totalAxisDevisions; // 0x11C
	public RadarChart.RadarEvent PointClicked; // 0x120
	public RadarChart.RadarEvent PointHovered; // 0x128
	public UnityEvent NonHovered; // 0x130
	private List<GameObject> mAxisObjects; // 0x138
	[HideInInspector] // RVA: 0xE4A998 Offset: 0xE4A998 VA: 0xE4A998
	[SerializeField] // RVA: 0xE4A998 Offset: 0xE4A998 VA: 0xE4A998
	private RadarChartData Data; // 0x140

	// Properties
	public float Radius { get; set; }
	public float Angle { get; set; }
	public Material AxisPointMaterial { get; set; }
	public Material AxisLineMaterial { get; set; }
	public float AxisThickness { get; set; }
	public float AxisPointSize { get; set; }
	public float AxisAdd { get; set; }
	public int TotalAxisDevisions { get; set; }
	public RadarChartData DataSource { get; }
	public override bool SupportRealtimeGeneration { get; }
	protected override LegenedData LegendInfo { get; }
	protected override IChartData DataLink { get; }
	protected override bool SupportsCategoryLabels { get; }
	protected override bool SupportsGroupLables { get; }
	protected override bool SupportsItemLabels { get; }
	protected override float TotalDepthLink { get; }
	protected override float TotalHeightLink { get; }
	protected override float TotalWidthLink { get; }

	// Methods

	// RVA: 0x15E1E88 Offset: 0x15E1E88 VA: 0x15E1E88
	public float get_Radius() { }

	// RVA: 0x15E1E90 Offset: 0x15E1E90 VA: 0x15E1E90
	public void set_Radius(float value) { }

	// RVA: 0x15E1E9C Offset: 0x15E1E9C VA: 0x15E1E9C
	public float get_Angle() { }

	// RVA: 0x15E1EA4 Offset: 0x15E1EA4 VA: 0x15E1EA4
	public void set_Angle(float value) { }

	// RVA: 0x15E1EB0 Offset: 0x15E1EB0 VA: 0x15E1EB0
	protected void AddBillboardText(string cat, BillboardText text) { }

	// RVA: 0x15E1F98 Offset: 0x15E1F98 VA: 0x15E1F98
	public Material get_AxisPointMaterial() { }

	// RVA: 0x15E1FA0 Offset: 0x15E1FA0 VA: 0x15E1FA0
	public void set_AxisPointMaterial(Material value) { }

	// RVA: 0x15E1FAC Offset: 0x15E1FAC VA: 0x15E1FAC
	public Material get_AxisLineMaterial() { }

	// RVA: 0x15E1FB4 Offset: 0x15E1FB4 VA: 0x15E1FB4
	public void set_AxisLineMaterial(Material value) { }

	// RVA: 0x15E1FC0 Offset: 0x15E1FC0 VA: 0x15E1FC0 Slot: 48
	protected override void Start() { }

	// RVA: 0x15E23C8 Offset: 0x15E23C8 VA: 0x15E23C8
	public float get_AxisThickness() { }

	// RVA: 0x15E23D0 Offset: 0x15E23D0 VA: 0x15E23D0
	public void set_AxisThickness(float value) { }

	// RVA: 0x15E23DC Offset: 0x15E23DC VA: 0x15E23DC
	public float get_AxisPointSize() { }

	// RVA: 0x15E23E4 Offset: 0x15E23E4 VA: 0x15E23E4
	public void set_AxisPointSize(float value) { }

	// RVA: 0x15E23F0 Offset: 0x15E23F0 VA: 0x15E23F0
	public float get_AxisAdd() { }

	// RVA: 0x15E23F8 Offset: 0x15E23F8 VA: 0x15E23F8
	public void set_AxisAdd(float value) { }

	// RVA: 0x15E2404 Offset: 0x15E2404 VA: 0x15E2404
	public int get_TotalAxisDevisions() { }

	// RVA: 0x15E240C Offset: 0x15E240C VA: 0x15E240C
	public void set_TotalAxisDevisions(int value) { }

	// RVA: 0x15E2418 Offset: 0x15E2418 VA: 0x15E2418
	public RadarChartData get_DataSource() { }

	// RVA: 0x15E2050 Offset: 0x15E2050 VA: 0x15E2050
	private void HookEvents() { }

	// RVA: 0x15E2568 Offset: 0x15E2568 VA: 0x15E2568
	private void ValueChanged(object sender, ChartDataSourceBase.DataValueChangedEventArgs e) { }

	// RVA: 0x15E2578 Offset: 0x15E2578 VA: 0x15E2578
	private void StructureUpdated(object sender, EventArgs e) { }

	// RVA: 0x15E2588 Offset: 0x15E2588 VA: 0x15E2588
	private void DataUpdated() { }

	// RVA: 0x15E2598 Offset: 0x15E2598 VA: 0x15E2598 Slot: 60
	public override bool get_SupportRealtimeGeneration() { }

	// RVA: 0x15E25A0 Offset: 0x15E25A0 VA: 0x15E25A0 Slot: 54
	protected override LegenedData get_LegendInfo() { }

	// RVA: 0x15E2990 Offset: 0x15E2990 VA: 0x15E2990 Slot: 43
	protected override IChartData get_DataLink() { }

	// RVA: 0x15E2998 Offset: 0x15E2998 VA: 0x15E2998 Slot: 76
	protected override bool get_SupportsCategoryLabels() { }

	// RVA: 0x15E29A0 Offset: 0x15E29A0 VA: 0x15E29A0 Slot: 78
	protected override bool get_SupportsGroupLables() { }

	// RVA: 0x15E29A8 Offset: 0x15E29A8 VA: 0x15E29A8 Slot: 77
	protected override bool get_SupportsItemLabels() { }

	// RVA: 0x15E29B0 Offset: 0x15E29B0 VA: 0x15E29B0 Slot: 40
	protected override float get_TotalDepthLink() { }

	// RVA: 0x15E29B8 Offset: 0x15E29B8 VA: 0x15E29B8 Slot: 41
	protected override float get_TotalHeightLink() { }

	// RVA: 0x15E29C0 Offset: 0x15E29C0 VA: 0x15E29C0 Slot: 42
	protected override float get_TotalWidthLink() { }

	// RVA: 0x15E29C8 Offset: 0x15E29C8 VA: 0x15E29C8 Slot: 51
	protected override void Update() { }

	// RVA: 0x15E29D0 Offset: 0x15E29D0 VA: 0x15E29D0 Slot: 53
	protected override void OnValidate() { }

	// RVA: 0x15E2A18 Offset: 0x15E2A18 VA: 0x15E2A18 Slot: 63
	protected override void ClearChart() { }

	// RVA: 0x15E2A94 Offset: 0x15E2A94 VA: 0x15E2A94 Slot: 52
	protected override void LateUpdate() { }

	// RVA: 0x15E2A9C Offset: 0x15E2A9C VA: 0x15E2A9C
	public bool ItemToWorldPosition(string group, double amount, out Vector3 worldposition) { }

	// RVA: 0x15E2D98 Offset: 0x15E2D98 VA: 0x15E2D98
	public bool SnapWorldPointToPosition(Vector3 worldSpace, out string group, out double amount) { }

	// RVA: 0x15E30A0 Offset: 0x15E30A0 VA: 0x15E30A0 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x15E3DD4 Offset: 0x15E3DD4 VA: 0x15E3DD4 Slot: 70
	protected override void OnItemSelected(object userData) { }

	// RVA: 0x15E3EB8 Offset: 0x15E3EB8 VA: 0x15E3EB8 Slot: 69
	protected override void OnItemLeave(object userData, string type) { }

	// RVA: 0x15E41C0 Offset: 0x15E41C0 VA: 0x15E41C0 Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: -1 Offset: -1 Slot: 79
	protected abstract GameObject CreateCategoryObject(Vector3[] path, int category);

	// RVA: -1 Offset: -1 Slot: 80
	protected abstract GameObject CreateAxisObject(float thickness, Vector3[] path);

	// RVA: 0x15E455C Offset: 0x15E455C VA: 0x15E455C Slot: 55
	protected override bool HasValues(AxisBase axis) { }

	// RVA: 0x15E4564 Offset: 0x15E4564 VA: 0x15E4564 Slot: 56
	protected override double MaxValue(AxisBase axis) { }

	// RVA: 0x15E456C Offset: 0x15E456C VA: 0x15E456C Slot: 57
	protected override double MinValue(AxisBase axis) { }

	// RVA: 0x15E4574 Offset: 0x15E4574 VA: 0x15E4574
	protected void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE655C0 Offset: 0xE655C0 VA: 0xE655C0
	// RVA: 0x15E47FC Offset: 0x15E47FC VA: 0x15E47FC
	private bool <OnItemLeave>b__77_0(string x) { }
}

// Namespace: 
