// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 432453-432516

public class LookAtController : MonoBehaviour // TypeDefIndex: 8060
{
	// Fields
	public LookAtIK ik; // 0x18
	[HeaderAttribute] // RVA: 0xE30160 Offset: 0xE30160 VA: 0xE30160
	[TooltipAttribute] // RVA: 0xE30160 Offset: 0xE30160 VA: 0xE30160
	public Transform target; // 0x20
	[RangeAttribute] // RVA: 0xE301C0 Offset: 0xE301C0 VA: 0xE301C0
	public float weight; // 0x28
	public Vector3 offset; // 0x2C
	[TooltipAttribute] // RVA: 0xE301D8 Offset: 0xE301D8 VA: 0xE301D8
	public float targetSwitchSmoothTime; // 0x38
	[TooltipAttribute] // RVA: 0xE30210 Offset: 0xE30210 VA: 0xE30210
	public float weightSmoothTime; // 0x3C
	[HeaderAttribute] // RVA: 0xE30248 Offset: 0xE30248 VA: 0xE30248
	[TooltipAttribute] // RVA: 0xE30248 Offset: 0xE30248 VA: 0xE30248
	public bool smoothTurnTowardsTarget; // 0x40
	[TooltipAttribute] // RVA: 0xE302A8 Offset: 0xE302A8 VA: 0xE302A8
	public float maxRadiansDelta; // 0x44
	[TooltipAttribute] // RVA: 0xE302E0 Offset: 0xE302E0 VA: 0xE302E0
	public float maxMagnitudeDelta; // 0x48
	[TooltipAttribute] // RVA: 0xE30318 Offset: 0xE30318 VA: 0xE30318
	public float slerpSpeed; // 0x4C
	[TooltipAttribute] // RVA: 0xE30350 Offset: 0xE30350 VA: 0xE30350
	public Vector3 pivotOffsetFromRoot; // 0x50
	[TooltipAttribute] // RVA: 0xE30388 Offset: 0xE30388 VA: 0xE30388
	public float minDistance; // 0x5C
	[HeaderAttribute] // RVA: 0xE303C0 Offset: 0xE303C0 VA: 0xE303C0
	[TooltipAttribute] // RVA: 0xE303C0 Offset: 0xE303C0 VA: 0xE303C0
	[RangeAttribute] // RVA: 0xE303C0 Offset: 0xE303C0 VA: 0xE303C0
	public float maxRootAngle; // 0x60
	private Transform lastTarget; // 0x68
	private float switchWeight; // 0x70
	private float switchWeightV; // 0x74
	private float weightV; // 0x78
	private Vector3 lastPosition; // 0x7C
	private Vector3 dir; // 0x88
	private bool lastSmoothTowardsTarget; // 0x94

	// Properties
	private Vector3 pivot { get; }

	// Methods

	// RVA: 0x1F31850 Offset: 0x1F31850 VA: 0x1F31850
	private void Start() { }

	// RVA: 0x1F31A84 Offset: 0x1F31A84 VA: 0x1F31A84
	private void LateUpdate() { }

	// RVA: 0x1F31938 Offset: 0x1F31938 VA: 0x1F31938
	private Vector3 get_pivot() { }

	// RVA: 0x1F3211C Offset: 0x1F3211C VA: 0x1F3211C
	private void ApplyMinDistance() { }

	// RVA: 0x1F322B8 Offset: 0x1F322B8 VA: 0x1F322B8
	private void RootRotation() { }

	// RVA: 0x1F325D4 Offset: 0x1F325D4 VA: 0x1F325D4
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
