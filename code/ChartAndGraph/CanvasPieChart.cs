// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579852-579937

public class CanvasPieChart : PieChart, ICanvas // TypeDefIndex: 11712
{
	// Fields
	[SerializeField] // RVA: 0xE4A338 Offset: 0xE4A338 VA: 0xE4A338
	[TooltipAttribute] // RVA: 0xE4A338 Offset: 0xE4A338 VA: 0xE4A338
	private PieCanvasGenerator prefab; // 0x130
	[SerializeField] // RVA: 0xE4A384 Offset: 0xE4A384 VA: 0xE4A384
	[TooltipAttribute] // RVA: 0xE4A384 Offset: 0xE4A384 VA: 0xE4A384
	private float lineThickness; // 0x138
	[SerializeField] // RVA: 0xE4A3D0 Offset: 0xE4A3D0 VA: 0xE4A3D0
	[TooltipAttribute] // RVA: 0xE4A3D0 Offset: 0xE4A3D0 VA: 0xE4A3D0
	private float lineSpacing; // 0x13C
	[SerializeField] // RVA: 0xE4A41C Offset: 0xE4A41C VA: 0xE4A41C
	[TooltipAttribute] // RVA: 0xE4A41C Offset: 0xE4A41C VA: 0xE4A41C
	private Material lineMaterial; // 0x140

	// Properties
	public PieCanvasGenerator Prefab { get; set; }
	public override bool IsCanvas { get; }
	protected override float InnerDepthLink { get; }
	protected override float OuterDepthLink { get; }
	protected override Material LineMaterialLink { get; }
	protected override float LineThicknessLink { get; }
	protected override float LineSpacingLink { get; }
	public float LineSpacing { get; set; }
	public float LineThickness { get; set; }
	public Material LineMaterial { get; set; }

	// Methods

	// RVA: 0x1D5A614 Offset: 0x1D5A614 VA: 0x1D5A614
	public void .ctor() { }

	// RVA: 0x1D5A64C Offset: 0x1D5A64C VA: 0x1D5A64C
	public PieCanvasGenerator get_Prefab() { }

	// RVA: 0x1D5A654 Offset: 0x1D5A654 VA: 0x1D5A654
	public void set_Prefab(PieCanvasGenerator value) { }

	// RVA: 0x1D5A668 Offset: 0x1D5A668 VA: 0x1D5A668 Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x1D5A670 Offset: 0x1D5A670 VA: 0x1D5A670 Slot: 82
	protected override float get_InnerDepthLink() { }

	// RVA: 0x1D5A678 Offset: 0x1D5A678 VA: 0x1D5A678 Slot: 83
	protected override float get_OuterDepthLink() { }

	// RVA: 0x1D5A680 Offset: 0x1D5A680 VA: 0x1D5A680 Slot: 81
	protected override Material get_LineMaterialLink() { }

	// RVA: 0x1D5A688 Offset: 0x1D5A688 VA: 0x1D5A688 Slot: 80
	protected override float get_LineThicknessLink() { }

	// RVA: 0x1D5A690 Offset: 0x1D5A690 VA: 0x1D5A690 Slot: 79
	protected override float get_LineSpacingLink() { }

	// RVA: 0x1D5A698 Offset: 0x1D5A698 VA: 0x1D5A698
	public float get_LineSpacing() { }

	// RVA: 0x1D5A6A0 Offset: 0x1D5A6A0 VA: 0x1D5A6A0
	public void set_LineSpacing(float value) { }

	// RVA: 0x1D5A6B4 Offset: 0x1D5A6B4 VA: 0x1D5A6B4 Slot: 73
	protected override void ValidateProperties() { }

	// RVA: 0x1D5A700 Offset: 0x1D5A700 VA: 0x1D5A700
	public float get_LineThickness() { }

	// RVA: 0x1D5A708 Offset: 0x1D5A708 VA: 0x1D5A708
	public void set_LineThickness(float value) { }

	// RVA: 0x1D5A71C Offset: 0x1D5A71C VA: 0x1D5A71C
	public Material get_LineMaterial() { }

	// RVA: 0x1D5A724 Offset: 0x1D5A724 VA: 0x1D5A724
	public void set_LineMaterial(Material value) { }

	// RVA: 0x1D5A738 Offset: 0x1D5A738 VA: 0x1D5A738 Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x1D5A85C Offset: 0x1D5A85C VA: 0x1D5A85C Slot: 84
	protected override IPieGenerator PreparePieObject(out GameObject pieObject) { }
}

// Namespace: ChartAndGraph
