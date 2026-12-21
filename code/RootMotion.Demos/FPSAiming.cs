// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 423545-423604

public class FPSAiming : MonoBehaviour // TypeDefIndex: 7858
{
	// Fields
	[RangeAttribute] // RVA: 0xE2C690 Offset: 0xE2C690 VA: 0xE2C690
	public float aimWeight; // 0x18
	[RangeAttribute] // RVA: 0xE2C6A8 Offset: 0xE2C6A8 VA: 0xE2C6A8
	public float sightWeight; // 0x1C
	[RangeAttribute] // RVA: 0xE2C6C0 Offset: 0xE2C6C0 VA: 0xE2C6C0
	public float maxAngle; // 0x20
	public Vector3 aimOffset; // 0x24
	[SerializeField] // RVA: 0xE2C6DC Offset: 0xE2C6DC VA: 0xE2C6DC
	private bool animatePhysics; // 0x30
	[SerializeField] // RVA: 0xE2C6EC Offset: 0xE2C6EC VA: 0xE2C6EC
	private Transform gun; // 0x38
	[SerializeField] // RVA: 0xE2C6FC Offset: 0xE2C6FC VA: 0xE2C6FC
	private Transform gunTarget; // 0x40
	[SerializeField] // RVA: 0xE2C70C Offset: 0xE2C70C VA: 0xE2C70C
	private FullBodyBipedIK ik; // 0x48
	[SerializeField] // RVA: 0xE2C71C Offset: 0xE2C71C VA: 0xE2C71C
	private AimIK gunAim; // 0x50
	[SerializeField] // RVA: 0xE2C72C Offset: 0xE2C72C VA: 0xE2C72C
	private CameraControllerFPS cam; // 0x58
	[SerializeField] // RVA: 0xE2C73C Offset: 0xE2C73C VA: 0xE2C73C
	private Recoil recoil; // 0x60
	[SerializeField] // RVA: 0xE2C74C Offset: 0xE2C74C VA: 0xE2C74C
	[RangeAttribute] // RVA: 0xE2C74C Offset: 0xE2C74C VA: 0xE2C74C
	private float cameraRecoilWeight; // 0x68
	private Vector3 gunTargetDefaultLocalPosition; // 0x6C
	private Quaternion gunTargetDefaultLocalRotation; // 0x78
	private Vector3 camDefaultLocalPosition; // 0x88
	private Vector3 camRelativeToGunTarget; // 0x94
	private bool updateFrame; // 0xA0

	// Methods

	// RVA: 0x1D29E3C Offset: 0x1D29E3C VA: 0x1D29E3C
	private void Start() { }

	// RVA: 0x1D29F9C Offset: 0x1D29F9C VA: 0x1D29F9C
	private void FixedUpdate() { }

	// RVA: 0x1D29FA8 Offset: 0x1D29FA8 VA: 0x1D29FA8
	private void LateUpdate() { }

	// RVA: 0x1D2A2EC Offset: 0x1D2A2EC VA: 0x1D2A2EC
	private void Aiming() { }

	// RVA: 0x1D2A554 Offset: 0x1D2A554 VA: 0x1D2A554
	private void LookDownTheSight() { }

	// RVA: 0x1D2A070 Offset: 0x1D2A070 VA: 0x1D2A070
	private void RotateCharacter() { }

	// RVA: 0x1D2AF60 Offset: 0x1D2AF60 VA: 0x1D2AF60
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
[RequireComponent] // RVA: 0xE29C6C Offset: 0xE29C6C VA: 0xE29C6C
[RequireComponent] // RVA: 0xE29C6C Offset: 0xE29C6C VA: 0xE29C6C
