// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 574998-575115

public class WorldSpaceBarChart : BarChart // TypeDefIndex: 11620
{
	// Fields
	[SerializeField] // RVA: 0xE49BD0 Offset: 0xE49BD0 VA: 0xE49BD0
	[TooltipAttribute] // RVA: 0xE49BD0 Offset: 0xE49BD0 VA: 0xE49BD0
	private Camera textCamera; // 0x120
	[SerializeField] // RVA: 0xE49C1C Offset: 0xE49C1C VA: 0xE49C1C
	[TooltipAttribute] // RVA: 0xE49C1C Offset: 0xE49C1C VA: 0xE49C1C
	private float textIdleDistance; // 0x128
	[SerializeField] // RVA: 0xE49C68 Offset: 0xE49C68 VA: 0xE49C68
	[TooltipAttribute] // RVA: 0xE49C68 Offset: 0xE49C68 VA: 0xE49C68
	private GameObject barPrefab; // 0x130
	[SerializeField] // RVA: 0xE49CB4 Offset: 0xE49CB4 VA: 0xE49CB4
	[TooltipAttribute] // RVA: 0xE49CB4 Offset: 0xE49CB4 VA: 0xE49CB4
	private ChartOrientedSize AxisSeperation; // 0x138
	[SerializeField] // RVA: 0xE49D00 Offset: 0xE49D00 VA: 0xE49D00
	[TooltipAttribute] // RVA: 0xE49D00 Offset: 0xE49D00 VA: 0xE49D00
	private ChartOrientedSize barSeperation; // 0x140
	[SerializeField] // RVA: 0xE49D4C Offset: 0xE49D4C VA: 0xE49D4C
	[TooltipAttribute] // RVA: 0xE49D4C Offset: 0xE49D4C VA: 0xE49D4C
	private ChartOrientedSize groupSeperation; // 0x148
	[SerializeField] // RVA: 0xE49D98 Offset: 0xE49D98 VA: 0xE49D98
	[TooltipAttribute] // RVA: 0xE49D98 Offset: 0xE49D98 VA: 0xE49D98
	private ChartOrientedSize barSize; // 0x150

	// Properties
	public Camera TextCamera { get; set; }
	public override bool IsCanvas { get; }
	public float TextIdleDistance { get; set; }
	public GameObject BarPrefab { get; set; }
	public ChartOrientedSize axisSeperation { get; set; }
	public ChartOrientedSize BarSeperation { get; set; }
	public ChartOrientedSize GroupSeperation { get; set; }
	public ChartOrientedSize BarSize { get; set; }
	protected override ChartOrientedSize AxisSeperationLink { get; }
	protected override ChartOrientedSize BarSeperationLink { get; }
	protected override ChartOrientedSize GroupSeperationLink { get; }
	protected override ChartOrientedSize BarSizeLink { get; }
	protected override Camera TextCameraLink { get; }
	protected override float TextIdleDistanceLink { get; }
	protected override GameObject BarPrefabLink { get; }

	// Methods

	// RVA: 0x15EF2A0 Offset: 0x15EF2A0 VA: 0x15EF2A0
	public Camera get_TextCamera() { }

	// RVA: 0x15EF2A8 Offset: 0x15EF2A8 VA: 0x15EF2A8
	public void set_TextCamera(Camera value) { }

	// RVA: 0x15EF2BC Offset: 0x15EF2BC VA: 0x15EF2BC Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x15EF2C4 Offset: 0x15EF2C4 VA: 0x15EF2C4
	public float get_TextIdleDistance() { }

	// RVA: 0x15EF2CC Offset: 0x15EF2CC VA: 0x15EF2CC
	public void set_TextIdleDistance(float value) { }

	// RVA: 0x15EF2E0 Offset: 0x15EF2E0 VA: 0x15EF2E0
	public GameObject get_BarPrefab() { }

	// RVA: 0x15EF2E8 Offset: 0x15EF2E8 VA: 0x15EF2E8
	public void set_BarPrefab(GameObject value) { }

	// RVA: 0x15EF2FC Offset: 0x15EF2FC VA: 0x15EF2FC
	public ChartOrientedSize get_axisSeperation() { }

	// RVA: 0x15EF304 Offset: 0x15EF304 VA: 0x15EF304
	public void set_axisSeperation(ChartOrientedSize value) { }

	// RVA: 0x15EF318 Offset: 0x15EF318 VA: 0x15EF318
	public ChartOrientedSize get_BarSeperation() { }

	// RVA: 0x15EF320 Offset: 0x15EF320 VA: 0x15EF320
	public void set_BarSeperation(ChartOrientedSize value) { }

	// RVA: 0x15EF334 Offset: 0x15EF334 VA: 0x15EF334
	public ChartOrientedSize get_GroupSeperation() { }

	// RVA: 0x15EF33C Offset: 0x15EF33C VA: 0x15EF33C
	public void set_GroupSeperation(ChartOrientedSize value) { }

	// RVA: 0x15EF350 Offset: 0x15EF350 VA: 0x15EF350
	public ChartOrientedSize get_BarSize() { }

	// RVA: 0x15EF358 Offset: 0x15EF358 VA: 0x15EF358
	public void set_BarSize(ChartOrientedSize value) { }

	// RVA: 0x15EF36C Offset: 0x15EF36C VA: 0x15EF36C Slot: 80
	protected override ChartOrientedSize get_AxisSeperationLink() { }

	// RVA: 0x15EF374 Offset: 0x15EF374 VA: 0x15EF374 Slot: 81
	protected override ChartOrientedSize get_BarSeperationLink() { }

	// RVA: 0x15EF37C Offset: 0x15EF37C VA: 0x15EF37C Slot: 82
	protected override ChartOrientedSize get_GroupSeperationLink() { }

	// RVA: 0x15EF384 Offset: 0x15EF384 VA: 0x15EF384 Slot: 83
	protected override ChartOrientedSize get_BarSizeLink() { }

	// RVA: 0x15EF38C Offset: 0x15EF38C VA: 0x15EF38C Slot: 36
	protected override Camera get_TextCameraLink() { }

	// RVA: 0x15EF394 Offset: 0x15EF394 VA: 0x15EF394 Slot: 37
	protected override float get_TextIdleDistanceLink() { }

	// RVA: 0x15EF39C Offset: 0x15EF39C VA: 0x15EF39C Slot: 79
	protected override GameObject get_BarPrefabLink() { }

	// RVA: 0x15EF3A4 Offset: 0x15EF3A4 VA: 0x15EF3A4 Slot: 73
	protected override void ValidateProperties() { }

	// RVA: 0x15EF3FC Offset: 0x15EF3FC VA: 0x15EF3FC
	public void .ctor() { }
}

// Namespace: ChartAndGraph
