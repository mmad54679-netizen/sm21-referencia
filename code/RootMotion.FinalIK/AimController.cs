// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431700-431783

public class AimController : MonoBehaviour // TypeDefIndex: 8037
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2FA68 Offset: 0xE2FA68 VA: 0xE2FA68
	public AimIK ik; // 0x18
	[TooltipAttribute] // RVA: 0xE2FAA0 Offset: 0xE2FAA0 VA: 0xE2FAA0
	[RangeAttribute] // RVA: 0xE2FAA0 Offset: 0xE2FAA0 VA: 0xE2FAA0
	public float weight; // 0x20
	[HeaderAttribute] // RVA: 0xE2FAF4 Offset: 0xE2FAF4 VA: 0xE2FAF4
	[TooltipAttribute] // RVA: 0xE2FAF4 Offset: 0xE2FAF4 VA: 0xE2FAF4
	public Transform target; // 0x28
	[TooltipAttribute] // RVA: 0xE2FB54 Offset: 0xE2FB54 VA: 0xE2FB54
	public float targetSwitchSmoothTime; // 0x30
	[TooltipAttribute] // RVA: 0xE2FB8C Offset: 0xE2FB8C VA: 0xE2FB8C
	public float weightSmoothTime; // 0x34
	[HeaderAttribute] // RVA: 0xE2FBC4 Offset: 0xE2FBC4 VA: 0xE2FBC4
	[TooltipAttribute] // RVA: 0xE2FBC4 Offset: 0xE2FBC4 VA: 0xE2FBC4
	public bool smoothTurnTowardsTarget; // 0x38
	[TooltipAttribute] // RVA: 0xE2FC24 Offset: 0xE2FC24 VA: 0xE2FC24
	public float maxRadiansDelta; // 0x3C
	[TooltipAttribute] // RVA: 0xE2FC5C Offset: 0xE2FC5C VA: 0xE2FC5C
	public float maxMagnitudeDelta; // 0x40
	[TooltipAttribute] // RVA: 0xE2FC94 Offset: 0xE2FC94 VA: 0xE2FC94
	public float slerpSpeed; // 0x44
	[TooltipAttribute] // RVA: 0xE2FCCC Offset: 0xE2FCCC VA: 0xE2FCCC
	public Vector3 pivotOffsetFromRoot; // 0x48
	[TooltipAttribute] // RVA: 0xE2FD04 Offset: 0xE2FD04 VA: 0xE2FD04
	public float minDistance; // 0x54
	[TooltipAttribute] // RVA: 0xE2FD3C Offset: 0xE2FD3C VA: 0xE2FD3C
	public Vector3 offset; // 0x58
	[HeaderAttribute] // RVA: 0xE2FD74 Offset: 0xE2FD74 VA: 0xE2FD74
	[TooltipAttribute] // RVA: 0xE2FD74 Offset: 0xE2FD74 VA: 0xE2FD74
	[RangeAttribute] // RVA: 0xE2FD74 Offset: 0xE2FD74 VA: 0xE2FD74
	public float maxRootAngle; // 0x64
	[TooltipAttribute] // RVA: 0xE2FDF0 Offset: 0xE2FDF0 VA: 0xE2FDF0
	public bool turnToTarget; // 0x68
	[TooltipAttribute] // RVA: 0xE2FE28 Offset: 0xE2FE28 VA: 0xE2FE28
	public float turnToTargetTime; // 0x6C
	[HeaderAttribute] // RVA: 0xE2FE60 Offset: 0xE2FE60 VA: 0xE2FE60
	[TooltipAttribute] // RVA: 0xE2FE60 Offset: 0xE2FE60 VA: 0xE2FE60
	public bool useAnimatedAimDirection; // 0x70
	[TooltipAttribute] // RVA: 0xE2FEC0 Offset: 0xE2FEC0 VA: 0xE2FEC0
	public Vector3 animatedAimDirection; // 0x74
	private Transform lastTarget; // 0x80
	private float switchWeight; // 0x88
	private float switchWeightV; // 0x8C
	private float weightV; // 0x90
	private Vector3 lastPosition; // 0x94
	private Vector3 dir; // 0xA0
	private bool lastSmoothTowardsTarget; // 0xAC
	private bool turningToTarget; // 0xAD
	private float turnToTargetMlp; // 0xB0
	private float turnToTargetMlpV; // 0xB4

	// Properties
	private Vector3 pivot { get; }

	// Methods

	// RVA: 0x1D383CC Offset: 0x1D383CC VA: 0x1D383CC
	private void Start() { }

	// RVA: 0x1D38614 Offset: 0x1D38614 VA: 0x1D38614
	private void LateUpdate() { }

	// RVA: 0x1D384C8 Offset: 0x1D384C8 VA: 0x1D384C8
	private Vector3 get_pivot() { }

	// RVA: 0x1D38D30 Offset: 0x1D38D30 VA: 0x1D38D30
	private void ApplyMinDistance() { }

	// RVA: 0x1D38ECC Offset: 0x1D38ECC VA: 0x1D38ECC
	private void RootRotation() { }

	[IteratorStateMachineAttribute] // RVA: 0xE36954 Offset: 0xE36954 VA: 0xE36954
	// RVA: 0x1D3923C Offset: 0x1D3923C VA: 0x1D3923C
	private IEnumerator TurnToTarget() { }

	// RVA: 0x1D392D8 Offset: 0x1D392D8 VA: 0x1D392D8
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2BB04 Offset: 0xE2BB04 VA: 0xE2BB04
