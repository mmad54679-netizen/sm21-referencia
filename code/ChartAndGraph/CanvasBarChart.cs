// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 574831-574985

public class CanvasBarChart : BarChart, ICanvas // TypeDefIndex: 11618
{
	// Fields
	[SerializeField] // RVA: 0xE4999C Offset: 0xE4999C VA: 0xE4999C
	private bool fitToContainer; // 0x11C
	[SerializeField] // RVA: 0xE499AC Offset: 0xE499AC VA: 0xE499AC
	private ChartMagin fitMargin; // 0x120
	[SerializeField] // RVA: 0xE499BC Offset: 0xE499BC VA: 0xE499BC
	[TooltipAttribute] // RVA: 0xE499BC Offset: 0xE499BC VA: 0xE499BC
	private CanvasRenderer barPrefab; // 0x130
	[SerializeField] // RVA: 0xE49A08 Offset: 0xE49A08 VA: 0xE49A08
	[TooltipAttribute] // RVA: 0xE49A08 Offset: 0xE49A08 VA: 0xE49A08
	private float axisSeperation; // 0x138
	[SerializeField] // RVA: 0xE49A54 Offset: 0xE49A54 VA: 0xE49A54
	[TooltipAttribute] // RVA: 0xE49A54 Offset: 0xE49A54 VA: 0xE49A54
	private float barSeperation; // 0x13C
	[SerializeField] // RVA: 0xE49AA0 Offset: 0xE49AA0 VA: 0xE49AA0
	[TooltipAttribute] // RVA: 0xE49AA0 Offset: 0xE49AA0 VA: 0xE49AA0
	private float groupSeperation; // 0x140
	[SerializeField] // RVA: 0xE49AEC Offset: 0xE49AEC VA: 0xE49AEC
	[TooltipAttribute] // RVA: 0xE49AEC Offset: 0xE49AEC VA: 0xE49AEC
	private float barSize; // 0x144
	[SerializeField] // RVA: 0xE49B38 Offset: 0xE49B38 VA: 0xE49B38
	[TooltipAttribute] // RVA: 0xE49B38 Offset: 0xE49B38 VA: 0xE49B38
	private AnyChart.FitType barFitType; // 0x148
	[SerializeField] // RVA: 0xE49B84 Offset: 0xE49B84 VA: 0xE49B84
	[TooltipAttribute] // RVA: 0xE49B84 Offset: 0xE49B84 VA: 0xE49B84
	private AnyChart.FitAlign barFitAlign; // 0x14C

	// Properties
	public bool FitToContainer { get; set; }
	public ChartMagin FitMargin { get; set; }
	protected override ChartMagin MarginLink { get; }
	public CanvasRenderer BarPrefab { get; set; }
	public override bool IsCanvas { get; }
	protected override float TotalDepthLink { get; }
	public float AxisSeperation { get; set; }
	public float BarSeperation { get; set; }
	public float GroupSeperation { get; set; }
	public override bool SupportRealtimeGeneration { get; }
	public float BarSize { get; set; }
	protected override ChartOrientedSize AxisSeperationLink { get; }
	protected override ChartOrientedSize BarSeperationLink { get; }
	protected override ChartOrientedSize GroupSeperationLink { get; }
	protected override ChartOrientedSize BarSizeLink { get; }
	public AnyChart.FitType BarFitType { get; set; }
	public AnyChart.FitAlign BarFitAlign { get; set; }
	protected override AnyChart.FitType FitAspectCanvas { get; }
	protected override AnyChart.FitAlign FitAlignCanvas { get; }
	protected override GameObject BarPrefabLink { get; }

	// Methods

	// RVA: 0x1DA6814 Offset: 0x1DA6814 VA: 0x1DA6814
	public bool get_FitToContainer() { }

	// RVA: 0x1DA681C Offset: 0x1DA681C VA: 0x1DA681C
	public void set_FitToContainer(bool value) { }

	// RVA: 0x1DA6834 Offset: 0x1DA6834 VA: 0x1DA6834
	public ChartMagin get_FitMargin() { }

	// RVA: 0x1DA6848 Offset: 0x1DA6848 VA: 0x1DA6848
	public void set_FitMargin(ChartMagin value) { }

	// RVA: 0x1DA6868 Offset: 0x1DA6868 VA: 0x1DA6868 Slot: 64
	protected override ChartMagin get_MarginLink() { }

	// RVA: 0x1DA687C Offset: 0x1DA687C VA: 0x1DA687C
	public CanvasRenderer get_BarPrefab() { }

	// RVA: 0x1DA6884 Offset: 0x1DA6884 VA: 0x1DA6884
	public void set_BarPrefab(CanvasRenderer value) { }

	// RVA: 0x1DA6898 Offset: 0x1DA6898 VA: 0x1DA6898 Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x1DA68A0 Offset: 0x1DA68A0 VA: 0x1DA68A0 Slot: 40
	protected override float get_TotalDepthLink() { }

	// RVA: 0x1DA68A8 Offset: 0x1DA68A8 VA: 0x1DA68A8
	public float get_AxisSeperation() { }

	// RVA: 0x1DA68B0 Offset: 0x1DA68B0 VA: 0x1DA68B0
	public void set_AxisSeperation(float value) { }

	// RVA: 0x1DA68C4 Offset: 0x1DA68C4 VA: 0x1DA68C4
	public float get_BarSeperation() { }

	// RVA: 0x1DA68CC Offset: 0x1DA68CC VA: 0x1DA68CC
	public void set_BarSeperation(float value) { }

	// RVA: 0x1DA68E0 Offset: 0x1DA68E0 VA: 0x1DA68E0
	public float get_GroupSeperation() { }

	// RVA: 0x1DA68E8 Offset: 0x1DA68E8 VA: 0x1DA68E8
	public void set_GroupSeperation(float value) { }

	// RVA: 0x1DA68FC Offset: 0x1DA68FC VA: 0x1DA68FC Slot: 60
	public override bool get_SupportRealtimeGeneration() { }

	// RVA: 0x1DA6904 Offset: 0x1DA6904 VA: 0x1DA6904
	public float get_BarSize() { }

	// RVA: 0x1DA690C Offset: 0x1DA690C VA: 0x1DA690C
	public void set_BarSize(float value) { }

	// RVA: 0x1DA6920 Offset: 0x1DA6920 VA: 0x1DA6920 Slot: 80
	protected override ChartOrientedSize get_AxisSeperationLink() { }

	// RVA: 0x1DA6990 Offset: 0x1DA6990 VA: 0x1DA6990 Slot: 81
	protected override ChartOrientedSize get_BarSeperationLink() { }

	// RVA: 0x1DA6A00 Offset: 0x1DA6A00 VA: 0x1DA6A00 Slot: 82
	protected override ChartOrientedSize get_GroupSeperationLink() { }

	// RVA: 0x1DA6A70 Offset: 0x1DA6A70 VA: 0x1DA6A70 Slot: 83
	protected override ChartOrientedSize get_BarSizeLink() { }

	// RVA: 0x1DA6AE0 Offset: 0x1DA6AE0 VA: 0x1DA6AE0 Slot: 84
	protected override void SetBarSize(GameObject bar, Vector3 size, float elevation) { }

	// RVA: 0x1DA6CB4 Offset: 0x1DA6CB4 VA: 0x1DA6CB4 Slot: 51
	protected override void Update() { }

	// RVA: 0x1DA6CBC Offset: 0x1DA6CBC VA: 0x1DA6CBC
	public AnyChart.FitType get_BarFitType() { }

	// RVA: 0x1DA6CC4 Offset: 0x1DA6CC4 VA: 0x1DA6CC4
	public void set_BarFitType(AnyChart.FitType value) { }

	// RVA: 0x1DA6CD8 Offset: 0x1DA6CD8 VA: 0x1DA6CD8
	public AnyChart.FitAlign get_BarFitAlign() { }

	// RVA: 0x1DA6CE0 Offset: 0x1DA6CE0 VA: 0x1DA6CE0
	public void set_BarFitAlign(AnyChart.FitAlign value) { }

	// RVA: 0x1DA6CF4 Offset: 0x1DA6CF4 VA: 0x1DA6CF4 Slot: 66
	protected override AnyChart.FitType get_FitAspectCanvas() { }

	// RVA: 0x1DA6CFC Offset: 0x1DA6CFC VA: 0x1DA6CFC Slot: 67
	protected override AnyChart.FitAlign get_FitAlignCanvas() { }

	[ContextMenu] // RVA: 0xE64F78 Offset: 0xE64F78 VA: 0xE64F78
	// RVA: 0x1DA6D04 Offset: 0x1DA6D04 VA: 0x1DA6D04 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x1DA6DEC Offset: 0x1DA6DEC VA: 0x1DA6DEC Slot: 79
	protected override GameObject get_BarPrefabLink() { }

	// RVA: 0x1DA6E84 Offset: 0x1DA6E84 VA: 0x1DA6E84
	public void .ctor() { }
}

// Namespace: ChartAndGraph
