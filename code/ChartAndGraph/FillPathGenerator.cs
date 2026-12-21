// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579674-579724

public class FillPathGenerator : SmoothPathGenerator // TypeDefIndex: 11707
{
	// Fields
	public bool WithTop; // 0x48
	public bool MatchLine; // 0x49
	private float mGraphBottom; // 0x4C
	private float mGraphTop; // 0x50
	private bool StretchFill; // 0x54
	private List<int> mTmpTringle; // 0x58
	private List<Vector2> mTmpUv; // 0x60
	private List<Vector3> mVertices; // 0x68
	private bool mHasParent; // 0x70
	private int mParentJointSmoothing; // 0x74
	private float mParentJointSize; // 0x78

	// Properties
	protected override float JointSizeLink { get; }
	protected override int JointSmoothingLink { get; }

	// Methods

	// RVA: 0x1D6BEE8 Offset: 0x1D6BEE8 VA: 0x1D6BEE8 Slot: 7
	protected override float get_JointSizeLink() { }

	// RVA: 0x1D6BF0C Offset: 0x1D6BF0C VA: 0x1D6BF0C Slot: 6
	protected override int get_JointSmoothingLink() { }

	// RVA: 0x1D6BF30 Offset: 0x1D6BF30 VA: 0x1D6BF30
	public void SetLineSmoothing(bool hasParent, int jointSmoothing, float jointSize) { }

	// RVA: 0x1D6BF44 Offset: 0x1D6BF44 VA: 0x1D6BF44
	public void SetStrechFill(bool strech) { }

	// RVA: 0x1D6BF50 Offset: 0x1D6BF50 VA: 0x1D6BF50
	public void SetGraphBounds(float bottom, float top) { }

	// RVA: 0x1D6BF58 Offset: 0x1D6BF58 VA: 0x1D6BF58
	private int WriteVector(Vector3 position, float thickness, float u) { }

	// RVA: 0x1D6C3F4 Offset: 0x1D6C3F4 VA: 0x1D6C3F4
	private void AddTringles(List<int> tringles, int from, int to) { }

	// RVA: 0x1D6C620 Offset: 0x1D6C620 VA: 0x1D6C620 Slot: 4
	public override void Generator(Vector3[] path, float thickness, bool closed) { }

	// RVA: 0x1D6CB80 Offset: 0x1D6CB80 VA: 0x1D6CB80
	public void .ctor() { }
}

// Namespace: ChartAndGraph
[RequireComponent] // RVA: 0xE38B84 Offset: 0xE38B84 VA: 0xE38B84
