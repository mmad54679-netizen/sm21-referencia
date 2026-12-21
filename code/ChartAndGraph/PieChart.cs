// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579981-580224

public abstract class PieChart : AnyChart // TypeDefIndex: 11715
{
	// Fields
	private bool mQuick; // 0xD8
	public PieChart.PieEvent PieClicked; // 0xE0
	public PieChart.PieEvent PieHovered; // 0xE8
	public UnityEvent NonHovered; // 0xF0
	[SerializeField] // RVA: 0xE4A468 Offset: 0xE4A468 VA: 0xE4A468
	[TooltipAttribute] // RVA: 0xE4A468 Offset: 0xE4A468 VA: 0xE4A468
	private int meshSegements; // 0xF8
	[SerializeField] // RVA: 0xE4A4B4 Offset: 0xE4A4B4 VA: 0xE4A4B4
	[TooltipAttribute] // RVA: 0xE4A4B4 Offset: 0xE4A4B4 VA: 0xE4A4B4
	private float startAngle; // 0xFC
	[SerializeField] // RVA: 0xE4A500 Offset: 0xE4A500 VA: 0xE4A500
	[RangeAttribute] // RVA: 0xE4A500 Offset: 0xE4A500 VA: 0xE4A500
	[TooltipAttribute] // RVA: 0xE4A500 Offset: 0xE4A500 VA: 0xE4A500
	private float angleSpan; // 0x100
	[SerializeField] // RVA: 0xE4A568 Offset: 0xE4A568 VA: 0xE4A568
	[RangeAttribute] // RVA: 0xE4A568 Offset: 0xE4A568 VA: 0xE4A568
	[TooltipAttribute] // RVA: 0xE4A568 Offset: 0xE4A568 VA: 0xE4A568
	private float spacingAngle; // 0x104
	[SerializeField] // RVA: 0xE4A5D0 Offset: 0xE4A5D0 VA: 0xE4A5D0
	[TooltipAttribute] // RVA: 0xE4A5D0 Offset: 0xE4A5D0 VA: 0xE4A5D0
	protected float radius; // 0x108
	[SerializeField] // RVA: 0xE4A61C Offset: 0xE4A61C VA: 0xE4A61C
	[TooltipAttribute] // RVA: 0xE4A61C Offset: 0xE4A61C VA: 0xE4A61C
	private float torusRadius; // 0x10C
	[SerializeField] // RVA: 0xE4A668 Offset: 0xE4A668 VA: 0xE4A668
	[TooltipAttribute] // RVA: 0xE4A668 Offset: 0xE4A668 VA: 0xE4A668
	private float extrusion; // 0x110
	[HideInInspector] // RVA: 0xE4A6B4 Offset: 0xE4A6B4 VA: 0xE4A6B4
	[SerializeField] // RVA: 0xE4A6B4 Offset: 0xE4A6B4 VA: 0xE4A6B4
	private PieData Data; // 0x118
	[SerializeField] // RVA: 0xE4A6EC Offset: 0xE4A6EC VA: 0xE4A6EC
	[TooltipAttribute] // RVA: 0xE4A6EC Offset: 0xE4A6EC VA: 0xE4A6EC
	private bool clockWise; // 0x120
	private Dictionary<string, PieChart.PieObject> mPies; // 0x128

	// Properties
	public bool ClockWise { get; set; }
	protected override IChartData DataLink { get; }
	public PieData DataSource { get; }
	protected abstract float LineSpacingLink { get; }
	protected abstract float LineThicknessLink { get; }
	protected abstract Material LineMaterialLink { get; }
	protected override float TotalDepthLink { get; }
	protected override float TotalHeightLink { get; }
	protected override float TotalWidthLink { get; }
	public int MeshSegements { get; set; }
	public float AngleSpan { get; set; }
	public float SpacingAngle { get; set; }
	public override bool SupportRealtimeGeneration { get; }
	public float Radius { get; set; }
	public float TorusRadius { get; set; }
	public float StartAngle { get; set; }
	public float Extrusion { get; set; }
	protected abstract float InnerDepthLink { get; }
	protected abstract float OuterDepthLink { get; }
	protected override LegenedData LegendInfo { get; }
	protected override bool SupportsCategoryLabels { get; }
	protected override bool SupportsGroupLables { get; }
	protected override bool SupportsItemLabels { get; }

	// Methods

	// RVA: 0x1B03568 Offset: 0x1B03568 VA: 0x1B03568
	public bool get_ClockWise() { }

	// RVA: 0x1B03570 Offset: 0x1B03570 VA: 0x1B03570
	public void set_ClockWise(bool value) { }

	// RVA: 0x1B03580 Offset: 0x1B03580 VA: 0x1B03580 Slot: 43
	protected override IChartData get_DataLink() { }

	// RVA: 0x1B03588 Offset: 0x1B03588 VA: 0x1B03588
	public PieData get_DataSource() { }

	// RVA: -1 Offset: -1 Slot: 79
	protected abstract float get_LineSpacingLink();

	// RVA: -1 Offset: -1 Slot: 80
	protected abstract float get_LineThicknessLink();

	// RVA: -1 Offset: -1 Slot: 81
	protected abstract Material get_LineMaterialLink();

	// RVA: 0x1B03590 Offset: 0x1B03590 VA: 0x1B03590 Slot: 40
	protected override float get_TotalDepthLink() { }

	// RVA: 0x1B03598 Offset: 0x1B03598 VA: 0x1B03598 Slot: 41
	protected override float get_TotalHeightLink() { }

	// RVA: 0x1B035AC Offset: 0x1B035AC VA: 0x1B035AC Slot: 42
	protected override float get_TotalWidthLink() { }

	// RVA: 0x1B035C0 Offset: 0x1B035C0 VA: 0x1B035C0
	public int get_MeshSegements() { }

	// RVA: 0x1B035C8 Offset: 0x1B035C8 VA: 0x1B035C8
	public void set_MeshSegements(int value) { }

	// RVA: 0x1B035DC Offset: 0x1B035DC VA: 0x1B035DC
	public float get_AngleSpan() { }

	// RVA: 0x1B02E24 Offset: 0x1B02E24 VA: 0x1B02E24
	public void set_AngleSpan(float value) { }

	// RVA: 0x1B035E4 Offset: 0x1B035E4 VA: 0x1B035E4
	public float get_SpacingAngle() { }

	// RVA: 0x1B035EC Offset: 0x1B035EC VA: 0x1B035EC
	public void set_SpacingAngle(float value) { }

	// RVA: 0x1B03600 Offset: 0x1B03600 VA: 0x1B03600 Slot: 60
	public override bool get_SupportRealtimeGeneration() { }

	// RVA: 0x1B03608 Offset: 0x1B03608 VA: 0x1B03608
	public float get_Radius() { }

	// RVA: 0x1B03610 Offset: 0x1B03610 VA: 0x1B03610
	public void set_Radius(float value) { }

	// RVA: 0x1B03624 Offset: 0x1B03624 VA: 0x1B03624
	public float get_TorusRadius() { }

	// RVA: 0x1B0362C Offset: 0x1B0362C VA: 0x1B0362C
	public void set_TorusRadius(float value) { }

	// RVA: 0x1B03640 Offset: 0x1B03640 VA: 0x1B03640
	public float get_StartAngle() { }

	// RVA: 0x1B03648 Offset: 0x1B03648 VA: 0x1B03648
	public void set_StartAngle(float value) { }

	// RVA: 0x1B0365C Offset: 0x1B0365C VA: 0x1B0365C
	public float get_Extrusion() { }

	// RVA: 0x1B03664 Offset: 0x1B03664 VA: 0x1B03664
	public void set_Extrusion(float value) { }

	// RVA: -1 Offset: -1 Slot: 82
	protected abstract float get_InnerDepthLink();

	// RVA: -1 Offset: -1 Slot: 83
	protected abstract float get_OuterDepthLink();

	// RVA: 0x1B03678 Offset: 0x1B03678 VA: 0x1B03678 Slot: 54
	protected override LegenedData get_LegendInfo() { }

	// RVA: 0x1B0398C Offset: 0x1B0398C VA: 0x1B0398C
	public void .ctor() { }

	// RVA: 0x1B03C34 Offset: 0x1B03C34 VA: 0x1B03C34
	private void HookEvents() { }

	// RVA: 0x1B040F4 Offset: 0x1B040F4 VA: 0x1B040F4
	private void Data_ProperyUpdated() { }

	// RVA: 0x1B040FC Offset: 0x1B040FC VA: 0x1B040FC
	protected void QuickInvalidate() { }

	// RVA: 0x1B0413C Offset: 0x1B0413C VA: 0x1B0413C Slot: 50
	protected override void Invalidate() { }

	// RVA: 0x1B04164 Offset: 0x1B04164 VA: 0x1B04164
	private void MDataSource_DataValueChanged(object sender, ChartDataSourceBase.DataValueChangedEventArgs e) { }

	// RVA: 0x1B05584 Offset: 0x1B05584 VA: 0x1B05584
	private void MDataSource_DataStructureChanged(object sender, EventArgs e) { }

	// RVA: 0x1B0558C Offset: 0x1B0558C VA: 0x1B0558C Slot: 48
	protected override void Start() { }

	// RVA: 0x1B0561C Offset: 0x1B0561C VA: 0x1B0561C Slot: 53
	protected override void OnValidate() { }

	// RVA: 0x1B05664 Offset: 0x1B05664 VA: 0x1B05664 Slot: 63
	protected override void ClearChart() { }

	// RVA: 0x1B056C8 Offset: 0x1B056C8 VA: 0x1B056C8
	private Vector3 AlignTextPosition(AlignedItemLabels labels, PieChart.PieObject obj, out CanvasLines.LineSegement line, float modifiedRaidus) { }

	// RVA: 0x1B05ACC Offset: 0x1B05ACC VA: 0x1B05ACC
	private CanvasLines AddLineRenderer(GameObject topObject, CanvasLines.LineSegement line) { }

	// RVA: 0x1B0416C Offset: 0x1B0416C VA: 0x1B0416C
	private void GeneratePie(bool update) { }

	// RVA: -1 Offset: -1 Slot: 84
	protected abstract IPieGenerator PreparePieObject(out GameObject pieObject);

	// RVA: 0x1B05DC0 Offset: 0x1B05DC0 VA: 0x1B05DC0 Slot: 39
	protected override void OnLabelSettingChanged() { }

	// RVA: 0x1B05DF4 Offset: 0x1B05DF4 VA: 0x1B05DF4 Slot: 47
	protected override void OnLabelSettingsSet() { }

	// RVA: 0x1B05E28 Offset: 0x1B05E28 VA: 0x1B05E28 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x1B05E7C Offset: 0x1B05E7C VA: 0x1B05E7C Slot: 55
	protected override bool HasValues(AxisBase axis) { }

	// RVA: 0x1B05E84 Offset: 0x1B05E84 VA: 0x1B05E84 Slot: 56
	protected override double MaxValue(AxisBase axis) { }

	// RVA: 0x1B05E8C Offset: 0x1B05E8C VA: 0x1B05E8C Slot: 57
	protected override double MinValue(AxisBase axis) { }

	// RVA: 0x1B05E94 Offset: 0x1B05E94 VA: 0x1B05E94 Slot: 85
	protected virtual void OnPropertyChanged() { }

	// RVA: 0x1B05E9C Offset: 0x1B05E9C VA: 0x1B05E9C Slot: 38
	protected override void OnPropertyUpdated() { }

	// RVA: 0x1B05ED0 Offset: 0x1B05ED0 VA: 0x1B05ED0 Slot: 73
	protected override void ValidateProperties() { }

	// RVA: 0x1B05F68 Offset: 0x1B05F68 VA: 0x1B05F68
	private PieChart.PieEventArgs userDataToEventArgs(object userData) { }

	// RVA: 0x1B06064 Offset: 0x1B06064 VA: 0x1B06064 Slot: 68
	protected override void OnNonHoverted() { }

	// RVA: 0x1B060A0 Offset: 0x1B060A0 VA: 0x1B060A0 Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: 0x1B06130 Offset: 0x1B06130 VA: 0x1B06130 Slot: 70
	protected override void OnItemSelected(object userData) { }

	// RVA: 0x1B061C0 Offset: 0x1B061C0 VA: 0x1B061C0 Slot: 51
	protected override void Update() { }

	// RVA: 0x1B061C8 Offset: 0x1B061C8 VA: 0x1B061C8 Slot: 76
	protected override bool get_SupportsCategoryLabels() { }

	// RVA: 0x1B061D0 Offset: 0x1B061D0 VA: 0x1B061D0 Slot: 78
	protected override bool get_SupportsGroupLables() { }

	// RVA: 0x1B061D8 Offset: 0x1B061D8 VA: 0x1B061D8 Slot: 77
	protected override bool get_SupportsItemLabels() { }
}

// Namespace: 
