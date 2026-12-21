// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 580611-580659

public class CanvasRadarChart : RadarChart // TypeDefIndex: 11726
{
	// Properties
	public override bool IsCanvas { get; }

	// Methods

	// RVA: 0x1D5A998 Offset: 0x1D5A998 VA: 0x1D5A998
	protected RadarFill CreateFillObject(GameObject conatiner) { }

	// RVA: 0x1D5AD50 Offset: 0x1D5AD50 VA: 0x1D5AD50
	protected CanvasLines CreateLinesObject(GameObject conatiner) { }

	// RVA: 0x1D5AF38 Offset: 0x1D5AF38 VA: 0x1D5AF38 Slot: 80
	protected override GameObject CreateAxisObject(float thickness, Vector3[] path) { }

	// RVA: 0x1D5B33C Offset: 0x1D5B33C VA: 0x1D5B33C Slot: 62
	public override void InternalGenerateChart() { }

	// RVA: 0x1D5B460 Offset: 0x1D5B460 VA: 0x1D5B460 Slot: 79
	protected override GameObject CreateCategoryObject(Vector3[] path, int category) { }

	// RVA: 0x1D5C5E4 Offset: 0x1D5C5E4 VA: 0x1D5C5E4 Slot: 71
	protected override void OnItemHoverted(object userData) { }

	// RVA: 0x1D5C5EC Offset: 0x1D5C5EC VA: 0x1D5C5EC Slot: 69
	protected override void OnItemLeave(object userData, string type) { }

	// RVA: 0x1D5C5F4 Offset: 0x1D5C5F4 VA: 0x1D5C5F4 Slot: 44
	public override bool get_IsCanvas() { }

	// RVA: 0x1D5C5FC Offset: 0x1D5C5FC VA: 0x1D5C5FC Slot: 70
	protected override void OnItemSelected(object userData) { }

	// RVA: 0x1D5C604 Offset: 0x1D5C604 VA: 0x1D5C604
	private void Points_Click(string category, int index, Vector2 position) { }

	// RVA: 0x1D5C754 Offset: 0x1D5C754 VA: 0x1D5C754
	private void Points_Leave(string category) { }

	// RVA: 0x1D5C844 Offset: 0x1D5C844 VA: 0x1D5C844
	private void Points_Hover(string category, int index, Vector2 position) { }

	// RVA: 0x1D5C994 Offset: 0x1D5C994 VA: 0x1D5C994
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D4C8 Offset: 0xE3D4C8 VA: 0xE3D4C8
