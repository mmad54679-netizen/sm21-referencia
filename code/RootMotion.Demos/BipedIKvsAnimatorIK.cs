// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 422945-422992

public class BipedIKvsAnimatorIK : MonoBehaviour // TypeDefIndex: 7838
{
	// Fields
	[LargeHeader] // RVA: 0xE2C220 Offset: 0xE2C220 VA: 0xE2C220
	public Animator animator; // 0x18
	public BipedIK bipedIK; // 0x20
	[LargeHeader] // RVA: 0xE2C258 Offset: 0xE2C258 VA: 0xE2C258
	public Transform lookAtTargetBiped; // 0x28
	public Transform lookAtTargetAnimator; // 0x30
	[RangeAttribute] // RVA: 0xE2C290 Offset: 0xE2C290 VA: 0xE2C290
	public float lookAtWeight; // 0x38
	[RangeAttribute] // RVA: 0xE2C2A8 Offset: 0xE2C2A8 VA: 0xE2C2A8
	public float lookAtBodyWeight; // 0x3C
	[RangeAttribute] // RVA: 0xE2C2C0 Offset: 0xE2C2C0 VA: 0xE2C2C0
	public float lookAtHeadWeight; // 0x40
	[RangeAttribute] // RVA: 0xE2C2D8 Offset: 0xE2C2D8 VA: 0xE2C2D8
	public float lookAtEyesWeight; // 0x44
	[RangeAttribute] // RVA: 0xE2C2F0 Offset: 0xE2C2F0 VA: 0xE2C2F0
	public float lookAtClampWeight; // 0x48
	[RangeAttribute] // RVA: 0xE2C308 Offset: 0xE2C308 VA: 0xE2C308
	public float lookAtClampWeightHead; // 0x4C
	[RangeAttribute] // RVA: 0xE2C320 Offset: 0xE2C320 VA: 0xE2C320
	public float lookAtClampWeightEyes; // 0x50
	[LargeHeader] // RVA: 0xE2C338 Offset: 0xE2C338 VA: 0xE2C338
	public Transform footTargetBiped; // 0x58
	public Transform footTargetAnimator; // 0x60
	[RangeAttribute] // RVA: 0xE2C370 Offset: 0xE2C370 VA: 0xE2C370
	public float footPositionWeight; // 0x68
	[RangeAttribute] // RVA: 0xE2C388 Offset: 0xE2C388 VA: 0xE2C388
	public float footRotationWeight; // 0x6C
	[LargeHeader] // RVA: 0xE2C3A0 Offset: 0xE2C3A0 VA: 0xE2C3A0
	public Transform handTargetBiped; // 0x70
	public Transform handTargetAnimator; // 0x78
	[RangeAttribute] // RVA: 0xE2C3D8 Offset: 0xE2C3D8 VA: 0xE2C3D8
	public float handPositionWeight; // 0x80
	[RangeAttribute] // RVA: 0xE2C3F0 Offset: 0xE2C3F0 VA: 0xE2C3F0
	public float handRotationWeight; // 0x84

	// Methods

	// RVA: 0x1D23410 Offset: 0x1D23410 VA: 0x1D23410
	private void OnAnimatorIK(int layer) { }

	// RVA: 0x1D239CC Offset: 0x1D239CC VA: 0x1D239CC
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
