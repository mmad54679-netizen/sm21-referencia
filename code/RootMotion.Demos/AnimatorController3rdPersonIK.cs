// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 423266-423313

public class AnimatorController3rdPersonIK : AnimatorController3rdPerson // TypeDefIndex: 7848
{
	// Fields
	[RangeAttribute] // RVA: 0xE2C4C8 Offset: 0xE2C4C8 VA: 0xE2C4C8
	public float headLookWeight; // 0x5C
	public Vector3 gunHoldOffset; // 0x60
	public Vector3 leftHandOffset; // 0x6C
	public Recoil recoil; // 0x78
	private AimIK aim; // 0x80
	private FullBodyBipedIK ik; // 0x88
	private Vector3 headLookAxis; // 0x90
	private Vector3 leftHandPosRelToRightHand; // 0x9C
	private Quaternion leftHandRotRelToRightHand; // 0xA8
	private Vector3 aimTarget; // 0xB8
	private Quaternion rightHandRotation; // 0xC4

	// Methods

	// RVA: 0x1EB7F44 Offset: 0x1EB7F44 VA: 0x1EB7F44 Slot: 4
	protected override void Start() { }

	// RVA: 0x1EB80B0 Offset: 0x1EB80B0 VA: 0x1EB80B0 Slot: 5
	public override void Move(Vector3 moveInput, bool isMoving, Vector3 faceDirection, Vector3 aimTarget) { }

	// RVA: 0x1EB8124 Offset: 0x1EB8124 VA: 0x1EB8124
	private void Read() { }

	// RVA: 0x1EB827C Offset: 0x1EB827C VA: 0x1EB827C
	private void AimIK() { }

	// RVA: 0x1EB82C4 Offset: 0x1EB82C4 VA: 0x1EB82C4
	private void FBBIK() { }

	// RVA: 0x1EB88BC Offset: 0x1EB88BC VA: 0x1EB88BC
	private void OnPreRead() { }

	// RVA: 0x1EB8680 Offset: 0x1EB8680 VA: 0x1EB8680
	private void HeadLookAt(Vector3 lookAtTarget) { }

	// RVA: 0x1EB8C14 Offset: 0x1EB8C14 VA: 0x1EB8C14
	private void OnDestroy() { }

	// RVA: 0x1EB8D0C Offset: 0x1EB8D0C VA: 0x1EB8D0C
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
[RequireComponent] // RVA: 0xE29BA4 Offset: 0xE29BA4 VA: 0xE29BA4
