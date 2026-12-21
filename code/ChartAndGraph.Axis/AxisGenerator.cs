// namespace: ChartAndGraph.Axis
// kind: class
// source: dump.cs lines 582443-582493

internal class AxisGenerator : MonoBehaviour, IAxisGenerator // TypeDefIndex: 11766
{
	// Fields
	private MeshRenderer mRenderer; // 0x18
	private MeshFilter mFilter; // 0x20
	private Mesh mCleanMesh; // 0x28
	private List<BillboardText> mTexts; // 0x30
	private AxisBase mAxis; // 0x38
	private Material mDispose; // 0x40
	private Material mMaterial; // 0x48
	private float mTiling; // 0x50
	private WorldSpaceChartMesh mMesh; // 0x58
	private Mesh mCreated; // 0x60
	private double mScroll; // 0x68
	private AnyChart mParent; // 0x70
	private ChartOrientation mOrientation; // 0x78
	private bool mIsSubDivision; // 0x7C

	// Methods

	// RVA: 0x13008B8 Offset: 0x13008B8 VA: 0x13008B8
	private void Start() { }

	// RVA: 0x13008BC Offset: 0x13008BC VA: 0x13008BC
	private void OnDestroy() { }

	// RVA: 0x1300938 Offset: 0x1300938 VA: 0x1300938 Slot: 6
	public void FixLabels(AnyChart parent) { }

	// RVA: 0x1301278 Offset: 0x1301278 VA: 0x1301278
	private float GetTiling(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo inf) { }

	// RVA: 0x1300D14 Offset: 0x1300D14 VA: 0x1300D14 Slot: 7
	public void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions) { }

	// RVA: 0x1301994 Offset: 0x1301994 VA: 0x1301994 Slot: 8
	protected virtual void Update() { }

	// RVA: 0x1301AD0 Offset: 0x1301AD0 VA: 0x1301AD0 Slot: 4
	public Object This() { }

	// RVA: 0x1301AD4 Offset: 0x1301AD4 VA: 0x1301AD4 Slot: 5
	public GameObject GetGameObject() { }

	// RVA: 0x1301ADC Offset: 0x1301ADC VA: 0x1301ADC
	public void .ctor() { }
}

// Namespace: ChartAndGraph.Axis
[RequireComponent] // RVA: 0xE38DB4 Offset: 0xE38DB4 VA: 0xE38DB4
[ExecuteInEditMode] // RVA: 0xE38DB4 Offset: 0xE38DB4 VA: 0xE38DB4
