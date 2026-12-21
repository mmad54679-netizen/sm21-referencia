// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 581357-581396

internal class RadarFillGenerator : MonoBehaviour // TypeDefIndex: 11738
{
	// Fields
	public int Smoothing; // 0x18
	private Mesh mCleanMesh; // 0x20
	private MeshFilter mFilter; // 0x28
	private Vector3[] mPath; // 0x30
	private Rect mPathRect; // 0x38
	private float mCurve; // 0x48

	// Methods

	// RVA: 0x15E7A24 Offset: 0x15E7A24 VA: 0x15E7A24
	private bool EnsureMeshFilter() { }

	// RVA: 0x15E7AF8 Offset: 0x15E7AF8 VA: 0x15E7AF8
	private Vector2 InterpolateInViewRect(Vector3 position) { }

	// RVA: 0x15E7B8C Offset: 0x15E7B8C VA: 0x15E7B8C
	private Vector3 curve(Vector3 origin, Vector3 end, float t) { }

	[IteratorStateMachineAttribute] // RVA: 0xE65674 Offset: 0xE65674 VA: 0xE65674
	// RVA: 0x15E7D0C Offset: 0x15E7D0C VA: 0x15E7D0C
	private IEnumerable<UIVertex> getVerices() { }

	// RVA: 0x15E7DC4 Offset: 0x15E7DC4 VA: 0x15E7DC4
	public void Generate(Vector3[] path, float radius, float curve) { }

	// RVA: 0x15E8470 Offset: 0x15E8470 VA: 0x15E8470
	public void Clear() { }

	// RVA: 0x15E84E0 Offset: 0x15E84E0 VA: 0x15E84E0
	private void OnDestroy() { }

	// RVA: 0x15E84E4 Offset: 0x15E84E4 VA: 0x15E84E4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D4F8 Offset: 0xE3D4F8 VA: 0xE3D4F8
