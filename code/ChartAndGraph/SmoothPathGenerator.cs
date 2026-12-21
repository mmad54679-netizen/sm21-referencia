// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579798-579851

public abstract class SmoothPathGenerator : PathGenerator // TypeDefIndex: 11711
{
	// Fields
	public int JointSmoothing; // 0x18
	public float JointSize; // 0x1C
	protected List<int> mSkipJoints; // 0x20
	private List<Vector3> mInnerTmpCenters; // 0x28
	protected List<Vector3> mTmpCenters; // 0x30
	private MeshFilter mFilter; // 0x38
	private Mesh mCleanMesh; // 0x40

	// Properties
	protected virtual int JointSmoothingLink { get; }
	protected virtual float JointSizeLink { get; }

	// Methods

	// RVA: 0x15ED1E0 Offset: 0x15ED1E0 VA: 0x15ED1E0 Slot: 6
	protected virtual int get_JointSmoothingLink() { }

	// RVA: 0x15ED1E8 Offset: 0x15ED1E8 VA: 0x15ED1E8 Slot: 7
	protected virtual float get_JointSizeLink() { }

	// RVA: 0x15ED1F0 Offset: 0x15ED1F0 VA: 0x15ED1F0 Slot: 5
	public override void Clear() { }

	// RVA: 0x15ED260 Offset: 0x15ED260 VA: 0x15ED260
	public void OnDestroy() { }

	// RVA: 0x15ED26C Offset: 0x15ED26C VA: 0x15ED26C
	protected bool EnsureMeshFilter() { }

	// RVA: 0x15ED340 Offset: 0x15ED340 VA: 0x15ED340
	public void SetMesh(Mesh mesh) { }

	// RVA: 0x15ED45C Offset: 0x15ED45C VA: 0x15ED45C
	protected Quaternion LookRotation(Vector3 diff) { }

	// RVA: 0x15ED5A0 Offset: 0x15ED5A0 VA: 0x15ED5A0
	private void AddJointSegments(Vector3 from, Vector3 curr, Vector3 to) { }

	// RVA: 0x15ED7C0 Offset: 0x15ED7C0 VA: 0x15ED7C0
	protected void ModifyPath(Vector3[] path, bool closed, List<Vector3> res) { }

	// RVA: 0x15EDE3C Offset: 0x15EDE3C VA: 0x15EDE3C
	protected void ModifyPath(Vector3[] path, bool closed) { }

	// RVA: 0x15EDE48 Offset: 0x15EDE48 VA: 0x15EDE48
	protected void .ctor() { }
}

// Namespace: ChartAndGraph
[RequireComponent] // RVA: 0xE38BE8 Offset: 0xE38BE8 VA: 0xE38BE8
[Serializable]
