// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 581762-581803

internal class TextDirection : MonoBehaviour // TypeDefIndex: 11745
{
	// Fields
	public Material PointMaterial; // 0x18
	public Material LineMaterial; // 0x20
	public float Length; // 0x28
	public float Gap; // 0x2C
	public float Thickness; // 0x30
	public float PointSize; // 0x34
	public CanvasLines Lines; // 0x38
	public CanvasLines Point; // 0x40
	public MonoBehaviour Text; // 0x48
	private Transform relativeTo; // 0x50
	private Transform relativeFrom; // 0x58
	private TextController controller; // 0x60

	// Methods

	// RVA: 0x15EDF10 Offset: 0x15EDF10 VA: 0x15EDF10
	public void Start() { }

	// RVA: 0x15EDF14 Offset: 0x15EDF14 VA: 0x15EDF14
	public void SetTextController(TextController control) { }

	// RVA: 0x15EDF1C Offset: 0x15EDF1C VA: 0x15EDF1C
	public void SetRelativeTo(Transform from, Transform to) { }

	// RVA: 0x15EDF24 Offset: 0x15EDF24 VA: 0x15EDF24
	public void LateUpdate() { }

	// RVA: 0x15EE7D8 Offset: 0x15EE7D8 VA: 0x15EE7D8
	public void SetDirection(float angle) { }

	// RVA: 0x15EE19C Offset: 0x15EE19C VA: 0x15EE19C
	private void SetDirection(Vector3 dir) { }

	// RVA: 0x15EE894 Offset: 0x15EE894 VA: 0x15EE894
	public void .ctor() { }
}

// Namespace: ChartAndGraph
[Serializable]
