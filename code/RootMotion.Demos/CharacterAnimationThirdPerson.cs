// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 424709-424754

public class CharacterAnimationThirdPerson : CharacterAnimationBase // TypeDefIndex: 7900
{
	// Fields
	public CharacterThirdPerson characterController; // 0x60
	[SerializeField] // RVA: 0xE2CE54 Offset: 0xE2CE54 VA: 0xE2CE54
	private float turnSensitivity; // 0x68
	[SerializeField] // RVA: 0xE2CE64 Offset: 0xE2CE64 VA: 0xE2CE64
	private float turnSpeed; // 0x6C
	[SerializeField] // RVA: 0xE2CE74 Offset: 0xE2CE74 VA: 0xE2CE74
	private float runCycleLegOffset; // 0x70
	[RangeAttribute] // RVA: 0xE2CE84 Offset: 0xE2CE84 VA: 0xE2CE84
	[SerializeField] // RVA: 0xE2CE84 Offset: 0xE2CE84 VA: 0xE2CE84
	private float animSpeedMultiplier; // 0x74
	protected Animator animator; // 0x78
	private Vector3 lastForward; // 0x80
	private const string groundedDirectional = "Grounded Directional";
	private const string groundedStrafe = "Grounded Strafe";
	private float deltaAngle; // 0x8C

	// Properties
	public override bool animationGrounded { get; }

	// Methods

	// RVA: 0x1D242EC Offset: 0x1D242EC VA: 0x1D242EC Slot: 6
	protected override void Start() { }

	// RVA: 0x1D24370 Offset: 0x1D24370 VA: 0x1D24370 Slot: 4
	public override Vector3 GetPivotPoint() { }

	// RVA: 0x1D2438C Offset: 0x1D2438C VA: 0x1D2438C Slot: 5
	public override bool get_animationGrounded() { }

	// RVA: 0x1D2447C Offset: 0x1D2447C VA: 0x1D2447C Slot: 9
	protected virtual void Update() { }

	// RVA: 0x1D24830 Offset: 0x1D24830 VA: 0x1D24830
	private void OnAnimatorMove() { }

	// RVA: 0x1D249E4 Offset: 0x1D249E4 VA: 0x1D249E4
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
[RequireComponent] // RVA: 0xE29F50 Offset: 0xE29F50 VA: 0xE29F50
[RequireComponent] // RVA: 0xE29F50 Offset: 0xE29F50 VA: 0xE29F50
