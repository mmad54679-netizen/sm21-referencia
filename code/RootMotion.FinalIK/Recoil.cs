// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 432825-432911

public class Recoil : OffsetModifier // TypeDefIndex: 8071
{
	// Fields
	[TooltipAttribute] // RVA: 0xE30554 Offset: 0xE30554 VA: 0xE30554
	public AimIK aimIK; // 0x30
	[TooltipAttribute] // RVA: 0xE3058C Offset: 0xE3058C VA: 0xE3058C
	public bool aimIKSolvedLast; // 0x38
	[TooltipAttribute] // RVA: 0xE305C4 Offset: 0xE305C4 VA: 0xE305C4
	public Recoil.Handedness handedness; // 0x3C
	[TooltipAttribute] // RVA: 0xE305FC Offset: 0xE305FC VA: 0xE305FC
	public bool twoHanded; // 0x40
	[TooltipAttribute] // RVA: 0xE30634 Offset: 0xE30634 VA: 0xE30634
	public AnimationCurve recoilWeight; // 0x48
	[TooltipAttribute] // RVA: 0xE3066C Offset: 0xE3066C VA: 0xE3066C
	public float magnitudeRandom; // 0x50
	[TooltipAttribute] // RVA: 0xE306A4 Offset: 0xE306A4 VA: 0xE306A4
	public Vector3 rotationRandom; // 0x54
	[TooltipAttribute] // RVA: 0xE306DC Offset: 0xE306DC VA: 0xE306DC
	public Vector3 handRotationOffset; // 0x60
	[TooltipAttribute] // RVA: 0xE30714 Offset: 0xE30714 VA: 0xE30714
	public float blendTime; // 0x6C
	[SpaceAttribute] // RVA: 0xE3074C Offset: 0xE3074C VA: 0xE3074C
	[TooltipAttribute] // RVA: 0xE3074C Offset: 0xE3074C VA: 0xE3074C
	public Recoil.RecoilOffset[] offsets; // 0x70
	[HideInInspector] // RVA: 0xE3079C Offset: 0xE3079C VA: 0xE3079C
	public Quaternion rotationOffset; // 0x78
	private float magnitudeMlp; // 0x88
	private float endTime; // 0x8C
	private Quaternion handRotation; // 0x90
	private Quaternion secondaryHandRelativeRotation; // 0xA0
	private Quaternion randomRotation; // 0xB0
	private float length; // 0xC0
	private bool initiated; // 0xC4
	private float blendWeight; // 0xC8
	private float w; // 0xCC
	private Quaternion primaryHandRotation; // 0xD0
	private bool handRotationsSet; // 0xE0
	private Vector3 aimIKAxis; // 0xE4

	// Properties
	public bool isFinished { get; }
	private IKEffector primaryHandEffector { get; }
	private IKEffector secondaryHandEffector { get; }
	private Transform primaryHand { get; }
	private Transform secondaryHand { get; }

	// Methods

	// RVA: 0x1F35BC4 Offset: 0x1F35BC4 VA: 0x1F35BC4
	public bool get_isFinished() { }

	// RVA: 0x1F35BF4 Offset: 0x1F35BF4 VA: 0x1F35BF4
	public void SetHandRotations(Quaternion leftHandRotation, Quaternion rightHandRotation) { }

	// RVA: 0x1F35C20 Offset: 0x1F35C20 VA: 0x1F35C20
	public void Fire(float magnitude) { }

	// RVA: 0x1F35E9C Offset: 0x1F35E9C VA: 0x1F35E9C Slot: 4
	protected override void OnModifyOffset() { }

	// RVA: 0x1F36CB0 Offset: 0x1F36CB0 VA: 0x1F36CB0
	private void AfterFBBIK() { }

	// RVA: 0x1F36E08 Offset: 0x1F36E08 VA: 0x1F36E08
	private void AfterAimIK() { }

	// RVA: 0x1F36C30 Offset: 0x1F36C30 VA: 0x1F36C30
	private IKEffector get_primaryHandEffector() { }

	// RVA: 0x1F36C70 Offset: 0x1F36C70 VA: 0x1F36C70
	private IKEffector get_secondaryHandEffector() { }

	// RVA: 0x1F36BF0 Offset: 0x1F36BF0 VA: 0x1F36BF0
	private Transform get_primaryHand() { }

	// RVA: 0x1F36C10 Offset: 0x1F36C10 VA: 0x1F36C10
	private Transform get_secondaryHand() { }

	// RVA: 0x1F36E44 Offset: 0x1F36E44 VA: 0x1F36E44 Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x1F36FDC Offset: 0x1F36FDC VA: 0x1F36FDC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
