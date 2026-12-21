// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 424970-425039

public class SimpleLocomotion : MonoBehaviour // TypeDefIndex: 7905
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2D138 Offset: 0xE2D138 VA: 0xE2D138
	[SerializeField] // RVA: 0xE2D138 Offset: 0xE2D138 VA: 0xE2D138
	private CameraController cameraController; // 0x18
	[TooltipAttribute] // RVA: 0xE2D184 Offset: 0xE2D184 VA: 0xE2D184
	[SerializeField] // RVA: 0xE2D184 Offset: 0xE2D184 VA: 0xE2D184
	private float accelerationTime; // 0x20
	[TooltipAttribute] // RVA: 0xE2D1D0 Offset: 0xE2D1D0 VA: 0xE2D1D0
	[SerializeField] // RVA: 0xE2D1D0 Offset: 0xE2D1D0 VA: 0xE2D1D0
	private float turnTime; // 0x24
	[TooltipAttribute] // RVA: 0xE2D21C Offset: 0xE2D21C VA: 0xE2D21C
	[SerializeField] // RVA: 0xE2D21C Offset: 0xE2D21C VA: 0xE2D21C
	private bool walkByDefault; // 0x28
	[TooltipAttribute] // RVA: 0xE2D268 Offset: 0xE2D268 VA: 0xE2D268
	[SerializeField] // RVA: 0xE2D268 Offset: 0xE2D268 VA: 0xE2D268
	private SimpleLocomotion.RotationMode rotationMode; // 0x2C
	[TooltipAttribute] // RVA: 0xE2D2B4 Offset: 0xE2D2B4 VA: 0xE2D2B4
	[SerializeField] // RVA: 0xE2D2B4 Offset: 0xE2D2B4 VA: 0xE2D2B4
	private float moveSpeed; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE2D300 Offset: 0xE2D300 VA: 0xE2D300
	private bool <isGrounded>k__BackingField; // 0x34
	private Animator animator; // 0x38
	private float speed; // 0x40
	private float angleVel; // 0x44
	private float speedVel; // 0x48
	private Vector3 linearTargetDirection; // 0x4C
	private CharacterController characterController; // 0x58

	// Properties
	public bool isGrounded { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE34DE8 Offset: 0xE34DE8 VA: 0xE34DE8
	// RVA: 0x1D3416C Offset: 0x1D3416C VA: 0x1D3416C
	public bool get_isGrounded() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34DF8 Offset: 0xE34DF8 VA: 0xE34DF8
	// RVA: 0x1D34174 Offset: 0x1D34174 VA: 0x1D34174
	private void set_isGrounded(bool value) { }

	// RVA: 0x1D34180 Offset: 0x1D34180 VA: 0x1D34180
	private void Start() { }

	// RVA: 0x1D34208 Offset: 0x1D34208 VA: 0x1D34208
	private void Update() { }

	// RVA: 0x1D34904 Offset: 0x1D34904 VA: 0x1D34904
	private void LateUpdate() { }

	// RVA: 0x1D3425C Offset: 0x1D3425C VA: 0x1D3425C
	private void Rotate() { }

	// RVA: 0x1D3465C Offset: 0x1D3465C VA: 0x1D3465C
	private void Move() { }

	// RVA: 0x1D34940 Offset: 0x1D34940 VA: 0x1D34940
	private Vector3 GetInputVector() { }

	// RVA: 0x1D34A38 Offset: 0x1D34A38 VA: 0x1D34A38
	private Vector3 GetInputVectorRaw() { }

	// RVA: 0x1D34AD8 Offset: 0x1D34AD8 VA: 0x1D34AD8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
