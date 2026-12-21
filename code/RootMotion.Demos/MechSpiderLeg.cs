// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 423054-423113

public class MechSpiderLeg : MonoBehaviour // TypeDefIndex: 7841
{
	// Fields
	public MechSpider mechSpider; // 0x18
	public MechSpiderLeg unSync; // 0x20
	public Vector3 offset; // 0x28
	public float minDelay; // 0x34
	public float maxOffset; // 0x38
	public float stepSpeed; // 0x3C
	public float footHeight; // 0x40
	public float velocityPrediction; // 0x44
	public float raycastFocus; // 0x48
	public AnimationCurve yOffset; // 0x50
	public ParticleSystem sand; // 0x58
	private IK ik; // 0x60
	private float stepProgress; // 0x68
	private float lastStepTime; // 0x6C
	private Vector3 defaultPosition; // 0x70
	private RaycastHit hit; // 0x7C

	// Properties
	public bool isStepping { get; }
	public Vector3 position { get; set; }

	// Methods

	// RVA: 0x1D2E784 Offset: 0x1D2E784 VA: 0x1D2E784
	public bool get_isStepping() { }

	// RVA: 0x1D2E3D8 Offset: 0x1D2E3D8 VA: 0x1D2E3D8
	public Vector3 get_position() { }

	// RVA: 0x1D2E798 Offset: 0x1D2E798 VA: 0x1D2E798
	public void set_position(Vector3 value) { }

	// RVA: 0x1D2E7E8 Offset: 0x1D2E7E8 VA: 0x1D2E7E8
	private void Awake() { }

	// RVA: 0x1D2E840 Offset: 0x1D2E840 VA: 0x1D2E840
	private void Start() { }

	// RVA: 0x1D2E9E8 Offset: 0x1D2E9E8 VA: 0x1D2E9E8
	private Vector3 GetStepTarget(out bool stepFound, float focus, float distance) { }

	// RVA: 0x1D2EDB8 Offset: 0x1D2EDB8 VA: 0x1D2EDB8
	private void OnEnable() { }

	// RVA: 0x1D2EED4 Offset: 0x1D2EED4 VA: 0x1D2EED4
	private void Update() { }

	[IteratorStateMachineAttribute] // RVA: 0xE34C38 Offset: 0xE34C38 VA: 0xE34C38
	// RVA: 0x1D2EE28 Offset: 0x1D2EE28 VA: 0x1D2EE28
	private IEnumerator Step(Vector3 stepStartPosition, Vector3 targetPosition) { }

	// RVA: 0x1D2F11C Offset: 0x1D2F11C VA: 0x1D2F11C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2BAB4 Offset: 0xE2BAB4 VA: 0xE2BAB4
