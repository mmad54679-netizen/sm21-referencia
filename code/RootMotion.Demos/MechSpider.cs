// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 422993-423029

public class MechSpider : MonoBehaviour // TypeDefIndex: 7839
{
	// Fields
	public LayerMask raycastLayers; // 0x18
	public float scale; // 0x1C
	public Transform body; // 0x20
	public MechSpiderLeg[] legs; // 0x28
	public float legRotationWeight; // 0x30
	public float rootPositionSpeed; // 0x34
	public float rootRotationSpeed; // 0x38
	public float breatheSpeed; // 0x3C
	public float breatheMagnitude; // 0x40
	public float height; // 0x44
	public float minHeight; // 0x48
	public float raycastHeight; // 0x4C
	public float raycastDistance; // 0x50
	private Vector3 lastPosition; // 0x54
	private Vector3 defaultBodyLocalPosition; // 0x60
	private float sine; // 0x6C
	private RaycastHit rootHit; // 0x70

	// Methods

	// RVA: 0x1D2D830 Offset: 0x1D2D830 VA: 0x1D2D830
	private void Update() { }

	// RVA: 0x1D2E264 Offset: 0x1D2E264 VA: 0x1D2E264
	private Vector3 GetLegCentroid() { }

	// RVA: 0x1D2DF4C Offset: 0x1D2DF4C VA: 0x1D2DF4C
	private Vector3 GetLegsPlaneNormal() { }

	// RVA: 0x1D2E40C Offset: 0x1D2E40C VA: 0x1D2E40C
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
