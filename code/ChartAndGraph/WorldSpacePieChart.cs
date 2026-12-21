// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 580486-580587

public class WorldSpacePieChart : PieChart // TypeDefIndex: 11724
{
	// Fields
	[SerializeField] // RVA: 0xE4A778 Offset: 0xE4A778 VA: 0xE4A778
	[TooltipAttribute] // RVA: 0xE4A778 Offset: 0xE4A778 VA: 0xE4A778
	private Camera textCamera; // 0x130
	[SerializeField] // RVA: 0xE4A7C4 Offset: 0xE4A7C4 VA: 0xE4A7C4
	[TooltipAttribute] // RVA: 0xE4A7C4 Offset: 0xE4A7C4 VA: 0xE4A7C4
	private float textIdleDistance; // 0x138
	[SerializeField] // RVA: 0xE4A810 Offset: 0xE4A810 VA: 0xE4A810
	[TooltipAttribute] // RVA: 0xE4A810 Offset: 0xE4A810 VA: 0xE4A810
	private float innerDepth; // 0x13C
	[SerializeField] // RVA: 0xE4A85C Offset: 0xE4A85C VA: 0xE4A85C
	[FormerlySerializedAsAttribute] // RVA: 0xE4A85C Offset: 0xE4A85C VA: 0xE4A85C
	[TooltipAttribute] // RVA: 0xE4A85C Offset: 0xE4A85C VA: 0xE4A85C
	private float outerDepth; // 0x140
	[SerializeField] // RVA: 0xE4A8CC Offset: 0xE4A8CC VA: 0xE4A8CC
	[TooltipAttribute] // RVA: 0xE4A8CC Offset: 0xE4A8CC VA: 0xE4A8CC
	private GameObject prefab; // 0x148

	// Properties
	public Camera TextCamera { get; set; }
	public float TextIdleDistance { get; set; }
	protected override Camera TextCameraLink { get; }
	public override bool IsCanvas { get; }
	protected override float TextIdleDistanceLink { get; }
	public GameObject Prefab { get; set; }
	public float OuterDepth { get; set; }
	public float InnerDepth { get; set; }
	protected override float InnerDepthLink { get; }
	protected override float OuterDepthLink { get; }
	protected override Material LineMaterialLink { get; }
	protected override float LineThicknessLink { get; }
	protected override float LineSpacingLink { get; }

	// Methods

	// RVA: 0x15F374C Offset: 0x15F374C VA: 0x15F374C
	public Camera get_TextCamera() { }

	// RVA: 0x15F3754 Offset: 0x15F3754 VA: 0x15F3754
	public void set_TextCamera(Camera value) { }

	// RVA: 0x15F3768 Offset: 0x15F3768 VA: 0x15F3768
	public float get_TextIdleDistance() { }

	// RVA: 0x15F3770 Offset: 0x15F3770 VA: 0x15F3770
	public void set_TextIdleDistance(float value) { }

	// RVA: 0x15F3784 Offset: 0x15F3784 VA: 0x15F3784 Slot: 36
	protected override Camera get_TextCameraLink() { }

	// RVA: 0x15F378C Offset: 0x15F378C VA: 0x15F378C Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x15F3794 Offset: 0x15F3794 VA: 0x15F3794 Slot: 37
	protected override float get_TextIdleDistanceLink() { }

	// RVA: 0x15F379C Offset: 0x15F379C VA: 0x15F379C
	public void .ctor() { }

	// RVA: 0x15F37D0 Offset: 0x15F37D0 VA: 0x15F37D0
	public GameObject get_Prefab() { }

	// RVA: 0x15F37D8 Offset: 0x15F37D8 VA: 0x15F37D8
	public void set_Prefab(GameObject value) { }

	// RVA: 0x15F37EC Offset: 0x15F37EC VA: 0x15F37EC
	public float get_OuterDepth() { }

	// RVA: 0x15F37F4 Offset: 0x15F37F4 VA: 0x15F37F4
	public void set_OuterDepth(float value) { }

	// RVA: 0x15F3808 Offset: 0x15F3808 VA: 0x15F3808
	public float get_InnerDepth() { }

	// RVA: 0x15F3810 Offset: 0x15F3810 VA: 0x15F3810
	public void set_InnerDepth(float value) { }

	// RVA: 0x15F3824 Offset: 0x15F3824 VA: 0x15F3824 Slot: 82
	protected override float get_InnerDepthLink() { }

	// RVA: 0x15F3838 Offset: 0x15F3838 VA: 0x15F3838 Slot: 83
	protected override float get_OuterDepthLink() { }

	// RVA: 0x15F3840 Offset: 0x15F3840 VA: 0x15F3840 Slot: 84
	protected override IPieGenerator PreparePieObject(out GameObject pieObject) { }

	// RVA: 0x15F39C4 Offset: 0x15F39C4 VA: 0x15F39C4 Slot: 73
	protected override void ValidateProperties() { }

	// RVA: 0x15F3A08 Offset: 0x15F3A08 VA: 0x15F3A08 Slot: 81
	protected override Material get_LineMaterialLink() { }

	// RVA: 0x15F3A10 Offset: 0x15F3A10 VA: 0x15F3A10 Slot: 80
	protected override float get_LineThicknessLink() { }

	// RVA: 0x15F3A18 Offset: 0x15F3A18 VA: 0x15F3A18 Slot: 79
	protected override float get_LineSpacingLink() { }
}

// Namespace: ChartAndGraph
