// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 424819-424946

public class CharacterThirdPerson : CharacterBase // TypeDefIndex: 7902
{
	// Fields
	[HeaderAttribute] // RVA: 0xE2CFC4 Offset: 0xE2CFC4 VA: 0xE2CFC4
	public CharacterAnimationBase characterAnimation; // 0x68
	public UserControlThirdPerson userControl; // 0x70
	public CameraController cam; // 0x78
	[HeaderAttribute] // RVA: 0xE2CFFC Offset: 0xE2CFFC VA: 0xE2CFFC
	public CharacterThirdPerson.MoveMode moveMode; // 0x80
	public bool smoothPhysics; // 0x84
	public float smoothAccelerationTime; // 0x88
	public float linearAccelerationSpeed; // 0x8C
	public float platformFriction; // 0x90
	public float groundStickyEffect; // 0x94
	public float maxVerticalVelocityOnGround; // 0x98
	public float velocityToGroundTangentWeight; // 0x9C
	[HeaderAttribute] // RVA: 0xE2D034 Offset: 0xE2D034 VA: 0xE2D034
	public bool lookInCameraDirection; // 0xA0
	public float turnSpeed; // 0xA4
	public float stationaryTurnSpeedMlp; // 0xA8
	[HeaderAttribute] // RVA: 0xE2D06C Offset: 0xE2D06C VA: 0xE2D06C
	public float airSpeed; // 0xAC
	public float airControl; // 0xB0
	public float jumpPower; // 0xB4
	public float jumpRepeatDelayTime; // 0xB8
	public bool doubleJumpEnabled; // 0xBC
	public float doubleJumpPowerMlp; // 0xC0
	[HeaderAttribute] // RVA: 0xE2D0A4 Offset: 0xE2D0A4 VA: 0xE2D0A4
	[SerializeField] // RVA: 0xE2D0A4 Offset: 0xE2D0A4 VA: 0xE2D0A4
	private LayerMask wallRunLayers; // 0xC4
	public float wallRunMaxLength; // 0xC8
	public float wallRunMinMoveMag; // 0xCC
	public float wallRunMinVelocityY; // 0xD0
	public float wallRunRotationSpeed; // 0xD4
	public float wallRunMaxRotationAngle; // 0xD8
	public float wallRunWeightSpeed; // 0xDC
	[HeaderAttribute] // RVA: 0xE2D0F0 Offset: 0xE2D0F0 VA: 0xE2D0F0
	public float crouchCapsuleScaleMlp; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xE2D128 Offset: 0xE2D128 VA: 0xE2D128
	private bool <onGround>k__BackingField; // 0xE4
	public CharacterThirdPerson.AnimState animState; // 0xE8
	protected Vector3 moveDirection; // 0x100
	private Animator animator; // 0x110
	private Vector3 normal; // 0x118
	private Vector3 platformVelocity; // 0x124
	private Vector3 platformAngularVelocity; // 0x130
	private RaycastHit hit; // 0x13C
	private float jumpLeg; // 0x168
	private float jumpEndTime; // 0x16C
	private float forwardMlp; // 0x170
	private float groundDistance; // 0x174
	private float lastAirTime; // 0x178
	private float stickyForce; // 0x17C
	private Vector3 wallNormal; // 0x180
	private Vector3 moveDirectionVelocity; // 0x18C
	private float wallRunWeight; // 0x198
	private float lastWallRunWeight; // 0x19C
	private Vector3 fixedDeltaPosition; // 0x1A0
	private Quaternion fixedDeltaRotation; // 0x1AC
	private bool fixedFrame; // 0x1BC
	private float wallRunEndTime; // 0x1C0
	private Vector3 gravity; // 0x1C4
	private Vector3 verticalVelocity; // 0x1D0
	private float velocityY; // 0x1DC
	private bool doubleJumped; // 0x1E0
	private bool jumpReleased; // 0x1E1

	// Properties
	public bool onGround { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE34DC8 Offset: 0xE34DC8 VA: 0xE34DC8
	// RVA: 0x1D25E5C Offset: 0x1D25E5C VA: 0x1D25E5C
	public bool get_onGround() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34DD8 Offset: 0xE34DD8 VA: 0xE34DD8
	// RVA: 0x1D25E64 Offset: 0x1D25E64 VA: 0x1D25E64
	private void set_onGround(bool value) { }

	// RVA: 0x1D25E70 Offset: 0x1D25E70 VA: 0x1D25E70 Slot: 5
	protected override void Start() { }

	// RVA: 0x1D25FF4 Offset: 0x1D25FF4 VA: 0x1D25FF4
	private void OnAnimatorMove() { }

	// RVA: 0x1D26084 Offset: 0x1D26084 VA: 0x1D26084 Slot: 4
	public override void Move(Vector3 deltaPosition, Quaternion deltaRotation) { }

	// RVA: 0x1D261C0 Offset: 0x1D261C0 VA: 0x1D261C0
	private void FixedUpdate() { }

	// RVA: 0x1D270FC Offset: 0x1D270FC VA: 0x1D270FC Slot: 7
	protected virtual void Update() { }

	// RVA: 0x1D27494 Offset: 0x1D27494 VA: 0x1D27494 Slot: 8
	protected virtual void LateUpdate() { }

	// RVA: 0x1D267CC Offset: 0x1D267CC VA: 0x1D267CC
	private void MoveFixed(Vector3 deltaPosition) { }

	// RVA: 0x1D2757C Offset: 0x1D2757C VA: 0x1D2757C
	private void WallRun() { }

	// RVA: 0x1D27B6C Offset: 0x1D27B6C VA: 0x1D27B6C
	private bool CanWallRun() { }

	// RVA: 0x1D271D8 Offset: 0x1D271D8 VA: 0x1D271D8
	private Vector3 GetMoveDirection() { }

	// RVA: 0x1D27C0C Offset: 0x1D27C0C VA: 0x1D27C0C Slot: 9
	protected virtual void Rotate() { }

	// RVA: 0x1D2807C Offset: 0x1D2807C VA: 0x1D2807C
	private Vector3 GetForwardDirection() { }

	// RVA: 0x1D28208 Offset: 0x1D28208 VA: 0x1D28208 Slot: 10
	protected virtual bool Jump() { }

	// RVA: 0x1D26CDC Offset: 0x1D26CDC VA: 0x1D26CDC
	private void GroundCheck() { }

	// RVA: 0x1D2839C Offset: 0x1D2839C VA: 0x1D2839C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
