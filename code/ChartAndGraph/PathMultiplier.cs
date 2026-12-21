// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579764-579797

internal class PathMultiplier // TypeDefIndex: 11710
{
	// Fields
	public int JointSmoothing; // 0x10
	public float JointSize; // 0x14
	private List<Vector3> mInnerTmpCenters; // 0x18
	protected List<Vector3> mTmpCenters; // 0x20
	protected List<Vector3> mMultipliedPath; // 0x28

	// Methods

	// RVA: 0x1B020AC Offset: 0x1B020AC VA: 0x1B020AC
	protected Quaternion LookRotation(Vector3 diff) { }

	// RVA: 0x1B021A4 Offset: 0x1B021A4 VA: 0x1B021A4
	private void AddJointSegments(Vector3 from, Vector3 curr, Vector3 to) { }

	// RVA: 0x1B02380 Offset: 0x1B02380 VA: 0x1B02380
	private void AddCenters(Vector3 translation, float scale) { }

	// RVA: 0x1B024C4 Offset: 0x1B024C4 VA: 0x1B024C4
	public void ApplyToMesh(WorldSpaceChartMesh mesh) { }

	// RVA: 0x1B024C8 Offset: 0x1B024C8 VA: 0x1B024C8
	public void MultiplyPath(Vector3[] path) { }

	// RVA: 0x1B02590 Offset: 0x1B02590 VA: 0x1B02590
	public void ModifyPath(Vector3[] path, bool closed) { }

	// RVA: 0x1B02BB8 Offset: 0x1B02BB8 VA: 0x1B02BB8
	public void .ctor() { }
}

// Namespace: ChartAndGraph
