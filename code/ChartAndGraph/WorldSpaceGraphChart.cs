// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 578706-578802

public class WorldSpaceGraphChart : GraphChartBase // TypeDefIndex: 11683
{
	// Fields
	private StringBuilder mRealtimeStringBuilder; // 0x180
	protected Dictionary<string, List<BillboardText>> m3DTexts; // 0x188
	private float totalDepth; // 0x190
	private GameObject mEmptyPointPrefab; // 0x198
	[SerializeField] // RVA: 0xE4A20C Offset: 0xE4A20C VA: 0xE4A20C
	[TooltipAttribute] // RVA: 0xE4A20C Offset: 0xE4A20C VA: 0xE4A20C
	private Camera textCamera; // 0x1A0
	[SerializeField] // RVA: 0xE4A258 Offset: 0xE4A258 VA: 0xE4A258
	[TooltipAttribute] // RVA: 0xE4A258 Offset: 0xE4A258 VA: 0xE4A258
	private float textIdleDistance; // 0x1A8

	// Properties
	public Camera TextCamera { get; set; }
	public float TextIdleDistance { get; set; }
	protected override Camera TextCameraLink { get; }
	protected override float TextIdleDistanceLink { get; }
	protected override float TotalDepthLink { get; }
	public override bool IsCanvas { get; }
	public override bool SupportRealtimeGeneration { get; }

	// Methods

	// RVA: 0x15F09E4 Offset: 0x15F09E4 VA: 0x15F09E4
	public Camera get_TextCamera() { }

	// RVA: 0x15F09EC Offset: 0x15F09EC VA: 0x15F09EC
	public void set_TextCamera(Camera value) { }

	// RVA: 0x15F0A00 Offset: 0x15F0A00 VA: 0x15F0A00
	public float get_TextIdleDistance() { }

	// RVA: 0x15F0A08 Offset: 0x15F0A08 VA: 0x15F0A08
	public void set_TextIdleDistance(float value) { }

	// RVA: 0x15F0A1C Offset: 0x15F0A1C VA: 0x15F0A1C Slot: 36
	protected override Camera get_TextCameraLink() { }

	// RVA: 0x15F0A24 Offset: 0x15F0A24 VA: 0x15F0A24 Slot: 37
	protected override float get_TextIdleDistanceLink() { }

	// RVA: 0x15F0A2C Offset: 0x15F0A2C VA: 0x15F0A2C Slot: 40
	protected override float get_TotalDepthLink() { }

	// RVA: 0x15F0A34 Offset: 0x15F0A34 VA: 0x15F0A34 Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x15F0A3C Offset: 0x15F0A3C VA: 0x15F0A3C Slot: 60
	public override bool get_SupportRealtimeGeneration() { }

	// RVA: 0x15F0A44 Offset: 0x15F0A44 VA: 0x15F0A44 Slot: 38
	protected override void OnPropertyUpdated() { }

	// RVA: 0x15F0A78 Offset: 0x15F0A78 VA: 0x15F0A78
	private GameObject CreatePointObject(GraphData.CategoryData data) { }

	// RVA: 0x15F0D40 Offset: 0x15F0D40 VA: 0x15F0D40
	private FillPathGenerator CreateFillObject(GraphData.CategoryData data) { }

	// RVA: 0x15F0F90 Offset: 0x15F0F90 VA: 0x15F0F90
	private PathGenerator CreateLineObject(GraphData.CategoryData data) { }

	// RVA: 0x15F11E0 Offset: 0x15F11E0 VA: 0x15F11E0 Slot: 68
	protected override void OnNonHoverted() { }

	// RVA: 0x15F13F0 Offset: 0x15F13F0 VA: 0x15F13F0 Slot: 79
	protected override double GetCategoryDepth(string category) { }

	// RVA: 0x15F1554 Offset: 0x15F1554 VA: 0x15F1554 Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: 0x15F18B8 Offset: 0x15F18B8 VA: 0x15F18B8
	private void AddBillboardText(string cat, BillboardText text) { }

	// RVA: 0x15F19A0 Offset: 0x15F19A0 VA: 0x15F19A0 Slot: 63
	protected override void ClearChart() { }

	// RVA: 0x15F1A18 Offset: 0x15F1A18 VA: 0x15F1A18 Slot: 83
	public override void ClearCache() { }

	// RVA: 0x15F1A1C Offset: 0x15F1A1C VA: 0x15F1A1C Slot: 61
	public override void GenerateRealtime() { }

	// RVA: 0x15F1A20 Offset: 0x15F1A20 VA: 0x15F1A20 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x15F3598 Offset: 0x15F3598 VA: 0x15F3598 Slot: 80
	internal override void SetAsMixedSeries() { }

	// RVA: 0x15F35F8 Offset: 0x15F35F8 VA: 0x15F35F8
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D498 Offset: 0xE3D498 VA: 0xE3D498
