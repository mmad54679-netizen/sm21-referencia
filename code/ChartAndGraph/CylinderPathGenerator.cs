// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579643-579673

public class CylinderPathGenerator : SmoothPathGenerator // TypeDefIndex: 11706
{
	// Fields
	public int CircleVertices; // 0x48
	[RangeAttribute] // RVA: 0xE4A31C Offset: 0xE4A31C VA: 0xE4A31C
	public float HeightRatio; // 0x4C
	private Vector3[] mCircleTemp; // 0x50
	private Vector3[] mCurrentCircle; // 0x58
	private List<int> mTmpTringle; // 0x60
	private List<Vector2> mTmpUv; // 0x68
	private List<Vector3> mVertices; // 0x70

	// Methods

	// RVA: 0x1D67FA4 Offset: 0x1D67FA4 VA: 0x1D67FA4
	private void EnsureCirlce() { }

	// RVA: 0x1D6811C Offset: 0x1D6811C VA: 0x1D6811C
	private int WriteCircle(float thickness, Quaternion angle, Vector3 center, float u) { }

	// RVA: 0x1D683B8 Offset: 0x1D683B8 VA: 0x1D683B8
	private void AddTringles(List<int> tringles, int from, int to) { }

	// RVA: 0x1D684D0 Offset: 0x1D684D0 VA: 0x1D684D0 Slot: 4
	public override void Generator(Vector3[] path, float thickness, bool closed) { }

	// RVA: 0x1D68CE0 Offset: 0x1D68CE0 VA: 0x1D68CE0
	public void .ctor() { }
}

// Namespace: ChartAndGraph
