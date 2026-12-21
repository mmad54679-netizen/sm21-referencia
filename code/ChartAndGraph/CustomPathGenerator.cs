// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579593-579642

internal class CustomPathGenerator : SmoothPathGenerator, IPieGenerator, IBarGenerator // TypeDefIndex: 11705
{
	// Fields
	private List<Vector3> mOfPAth; // 0x48
	private List<float> mTmpScales; // 0x50
	private List<Quaternion> mTmpAngles; // 0x58
	private List<int> mTmpTringle; // 0x60
	private List<Vector2> mTmpUv; // 0x68
	private List<Vector3> mVertices; // 0x70
	private bool mClosedSmooth; // 0x78

	// Methods

	// RVA: 0x1D664E8 Offset: 0x1D664E8 VA: 0x1D664E8
	private int writeItem(Quaternion angle, Vector3 center, float scale, float u) { }

	// RVA: 0x1D66708 Offset: 0x1D66708 VA: 0x1D66708
	private void AddTringles(List<int> tringles, int from, int to) { }

	// RVA: 0x1D66830 Offset: 0x1D66830 VA: 0x1D66830
	protected void OfPath(Vector3[] path) { }

	// RVA: 0x1D66840 Offset: 0x1D66840 VA: 0x1D66840
	private Quaternion getAngle(int index, Quaternion def) { }

	// RVA: 0x1D668F0 Offset: 0x1D668F0 VA: 0x1D668F0
	private float getScale(int index) { }

	// RVA: 0x1D66974 Offset: 0x1D66974 VA: 0x1D66974 Slot: 4
	public override void Generator(Vector3[] path, float thickness, bool closed) { }

	// RVA: 0x1D67278 Offset: 0x1D67278 VA: 0x1D67278
	private float quickBlend(float blend) { }

	// RVA: 0x1D6730C Offset: 0x1D6730C VA: 0x1D6730C Slot: 8
	public void Generate(float startAngle, float angleSpan, float radius, float innerRadius, int segments, float outerdepth, float innerdepth) { }

	// RVA: 0x1D678F4 Offset: 0x1D678F4 VA: 0x1D678F4 Slot: 9
	private void ChartAndGraph.IBarGenerator.Generate(float normalizedSize, float scale) { }

	// RVA: 0x1D67E68 Offset: 0x1D67E68 VA: 0x1D67E68 Slot: 10
	private void ChartAndGraph.IBarGenerator.Clear() { }

	// RVA: 0x1D67E74 Offset: 0x1D67E74 VA: 0x1D67E74
	public void .ctor() { }
}

// Namespace: ChartAndGraph
[RequireComponent] // RVA: 0xE38AF8 Offset: 0xE38AF8 VA: 0xE38AF8
[RequireComponent] // RVA: 0xE38AF8 Offset: 0xE38AF8 VA: 0xE38AF8
