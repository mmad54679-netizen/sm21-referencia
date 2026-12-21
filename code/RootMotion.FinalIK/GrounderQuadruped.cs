// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425939-426048

public class GrounderQuadruped : Grounder // TypeDefIndex: 7931
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2DA44 Offset: 0xE2DA44 VA: 0xE2DA44
	public Grounding forelegSolver; // 0x40
	[TooltipAttribute] // RVA: 0xE2DA7C Offset: 0xE2DA7C VA: 0xE2DA7C
	[RangeAttribute] // RVA: 0xE2DA7C Offset: 0xE2DA7C VA: 0xE2DA7C
	public float rootRotationWeight; // 0x48
	[TooltipAttribute] // RVA: 0xE2DAD0 Offset: 0xE2DAD0 VA: 0xE2DAD0
	[RangeAttribute] // RVA: 0xE2DAD0 Offset: 0xE2DAD0 VA: 0xE2DAD0
	public float minRootRotation; // 0x4C
	[TooltipAttribute] // RVA: 0xE2DB28 Offset: 0xE2DB28 VA: 0xE2DB28
	[RangeAttribute] // RVA: 0xE2DB28 Offset: 0xE2DB28 VA: 0xE2DB28
	public float maxRootRotation; // 0x50
	[TooltipAttribute] // RVA: 0xE2DB80 Offset: 0xE2DB80 VA: 0xE2DB80
	public float rootRotationSpeed; // 0x54
	[TooltipAttribute] // RVA: 0xE2DBB8 Offset: 0xE2DBB8 VA: 0xE2DBB8
	public float maxLegOffset; // 0x58
	[TooltipAttribute] // RVA: 0xE2DBF0 Offset: 0xE2DBF0 VA: 0xE2DBF0
	public float maxForeLegOffset; // 0x5C
	[TooltipAttribute] // RVA: 0xE2DC28 Offset: 0xE2DC28 VA: 0xE2DC28
	[RangeAttribute] // RVA: 0xE2DC28 Offset: 0xE2DC28 VA: 0xE2DC28
	public float maintainHeadRotationWeight; // 0x60
	[TooltipAttribute] // RVA: 0xE2DC7C Offset: 0xE2DC7C VA: 0xE2DC7C
	public Transform characterRoot; // 0x68
	[TooltipAttribute] // RVA: 0xE2DCB4 Offset: 0xE2DCB4 VA: 0xE2DCB4
	public Transform pelvis; // 0x70
	[TooltipAttribute] // RVA: 0xE2DCEC Offset: 0xE2DCEC VA: 0xE2DCEC
	public Transform lastSpineBone; // 0x78
	[TooltipAttribute] // RVA: 0xE2DD24 Offset: 0xE2DD24 VA: 0xE2DD24
	public Transform head; // 0x80
	public IK[] legs; // 0x88
	public IK[] forelegs; // 0x90
	[HideInInspector] // RVA: 0xE2DD5C Offset: 0xE2DD5C VA: 0xE2DD5C
	public Vector3 gravity; // 0x98
	private GrounderQuadruped.Foot[] feet; // 0xA8
	private Vector3 animatedPelvisLocalPosition; // 0xB0
	private Quaternion animatedPelvisLocalRotation; // 0xBC
	private Quaternion animatedHeadLocalRotation; // 0xCC
	private Vector3 solvedPelvisLocalPosition; // 0xDC
	private Quaternion solvedPelvisLocalRotation; // 0xE8
	private Quaternion solvedHeadLocalRotation; // 0xF8
	private int solvedFeet; // 0x108
	private bool solved; // 0x10C
	private float angle; // 0x110
	private Transform forefeetRoot; // 0x118
	private Quaternion headRotation; // 0x120
	private float lastWeight; // 0x130
	private Rigidbody characterRootRigidbody; // 0x138

	// Methods

	[ContextMenu] // RVA: 0xE35148 Offset: 0xE35148 VA: 0xE35148
	// RVA: 0x2351274 Offset: 0x2351274 VA: 0x2351274 Slot: 5
	protected override void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE35180 Offset: 0xE35180 VA: 0xE35180
	// RVA: 0x23512C0 Offset: 0x23512C0 VA: 0x23512C0 Slot: 6
	protected override void OpenScriptReference() { }

	// RVA: 0x235130C Offset: 0x235130C VA: 0x235130C Slot: 4
	public override void ResetPosition() { }

	// RVA: 0x2351340 Offset: 0x2351340 VA: 0x2351340
	private bool IsReadyToInitiate() { }

	// RVA: 0x2351470 Offset: 0x2351470 VA: 0x2351470
	private bool IsReadyToInitiateLegs(IK[] ikComponents) { }

	// RVA: 0x2351630 Offset: 0x2351630 VA: 0x2351630
	private void OnDisable() { }

	// RVA: 0x2351698 Offset: 0x2351698 VA: 0x2351698
	private void Update() { }

	// RVA: 0x2351750 Offset: 0x2351750 VA: 0x2351750
	private void Initiate() { }

	// RVA: 0x2351A50 Offset: 0x2351A50 VA: 0x2351A50
	private Transform[] InitiateFeet(IK[] ikComponents, ref GrounderQuadruped.Foot[] f, int indexOffset) { }

	// RVA: 0x2351DB0 Offset: 0x2351DB0 VA: 0x2351DB0
	private void LateUpdate() { }

	// RVA: 0x2351EFC Offset: 0x2351EFC VA: 0x2351EFC
	private void RootRotation() { }

	// RVA: 0x23523A0 Offset: 0x23523A0 VA: 0x23523A0
	private void OnSolverUpdate() { }

	// RVA: 0x2352B90 Offset: 0x2352B90 VA: 0x2352B90
	private void UpdateForefeetRoot() { }

	// RVA: 0x2352E50 Offset: 0x2352E50 VA: 0x2352E50
	private void SetFootIK(GrounderQuadruped.Foot foot, float maxOffset) { }

	// RVA: 0x2352FB0 Offset: 0x2352FB0 VA: 0x2352FB0
	private void OnPostSolverUpdate() { }

	// RVA: 0x235328C Offset: 0x235328C VA: 0x235328C
	private void OnDestroy() { }

	// RVA: 0x23532C4 Offset: 0x23532C4 VA: 0x23532C4
	private void DestroyLegs(IK[] ikComponents) { }

	// RVA: 0x2353484 Offset: 0x2353484 VA: 0x2353484
	public void .ctor() { }
}

// Namespace: 
