// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579947-579980

public class PieCanvasGenerator : Image, IPieGenerator, ICanvasRaycastFilter // TypeDefIndex: 11714
{
	// Fields
	private bool mPopulated; // 0xF8
	private float mStartAngle; // 0xFC
	private float mAngleSpan; // 0x100
	private float mRadius; // 0x104
	private float mInnerRadius; // 0x108
	private int mSegements; // 0x10C

	// Methods

	// RVA: 0x1B030F4 Offset: 0x1B030F4 VA: 0x1B030F4 Slot: 42
	protected override void OnFillVBO(List<UIVertex> vbo) { }

	// RVA: 0x1B031CC Offset: 0x1B031CC VA: 0x1B031CC Slot: 44
	protected override void OnPopulateMesh(VertexHelper vh) { }

	// RVA: 0x1B031AC Offset: 0x1B031AC VA: 0x1B031AC
	private void FillChartMesh(IChartMesh mesh) { }

	// RVA: 0x1B0327C Offset: 0x1B0327C VA: 0x1B0327C Slot: 89
	public void Generate(float startAngle, float angleSpan, float radius, float innerRadius, int segments, float outerdepth, float innerdepth) { }

	// RVA: 0x1B033B0 Offset: 0x1B033B0 VA: 0x1B033B0 Slot: 88
	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	// RVA: 0x1B03500 Offset: 0x1B03500 VA: 0x1B03500
	public void .ctor() { }
}

// Namespace: ChartAndGraph
[ExecuteInEditMode] // RVA: 0xE38C4C Offset: 0xE38C4C VA: 0xE38C4C
[Serializable]
