// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425871-425938

public class GrounderIK : Grounder // TypeDefIndex: 7930
{
	// Fields
	public IK[] legs; // 0x40
	[TooltipAttribute] // RVA: 0xE2D910 Offset: 0xE2D910 VA: 0xE2D910
	public Transform pelvis; // 0x48
	[TooltipAttribute] // RVA: 0xE2D948 Offset: 0xE2D948 VA: 0xE2D948
	public Transform characterRoot; // 0x50
	[TooltipAttribute] // RVA: 0xE2D980 Offset: 0xE2D980 VA: 0xE2D980
	[RangeAttribute] // RVA: 0xE2D980 Offset: 0xE2D980 VA: 0xE2D980
	public float rootRotationWeight; // 0x58
	[TooltipAttribute] // RVA: 0xE2D9D4 Offset: 0xE2D9D4 VA: 0xE2D9D4
	public float rootRotationSpeed; // 0x5C
	[TooltipAttribute] // RVA: 0xE2DA0C Offset: 0xE2DA0C VA: 0xE2DA0C
	public float maxRootRotationAngle; // 0x60
	private Transform[] feet; // 0x68
	private Quaternion[] footRotations; // 0x70
	private Vector3 animatedPelvisLocalPosition; // 0x78
	private Vector3 solvedPelvisLocalPosition; // 0x84
	private int solvedFeet; // 0x90
	private bool solved; // 0x94
	private float lastWeight; // 0x98
	private Rigidbody characterRootRigidbody; // 0xA0

	// Methods

	[ContextMenu] // RVA: 0xE350D8 Offset: 0xE350D8 VA: 0xE350D8
	// RVA: 0x234FA44 Offset: 0x234FA44 VA: 0x234FA44 Slot: 5
	protected override void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE35110 Offset: 0xE35110 VA: 0xE35110
	// RVA: 0x234FA90 Offset: 0x234FA90 VA: 0x234FA90 Slot: 6
	protected override void OpenScriptReference() { }

	// RVA: 0x234FADC Offset: 0x234FADC VA: 0x234FADC Slot: 4
	public override void ResetPosition() { }

	// RVA: 0x234FAF4 Offset: 0x234FAF4 VA: 0x234FAF4
	private bool IsReadyToInitiate() { }

	// RVA: 0x234FCE4 Offset: 0x234FCE4 VA: 0x234FCE4
	private void OnDisable() { }

	// RVA: 0x234FDE4 Offset: 0x234FDE4 VA: 0x234FDE4
	private void Update() { }

	// RVA: 0x235052C Offset: 0x235052C VA: 0x235052C
	private void Initiate() { }

	// RVA: 0x2350910 Offset: 0x2350910 VA: 0x2350910
	private void OnSolverUpdate() { }

	// RVA: 0x2350B80 Offset: 0x2350B80 VA: 0x2350B80
	private void SetLegIK(int index) { }

	// RVA: 0x2350EA0 Offset: 0x2350EA0 VA: 0x2350EA0
	private void OnPostSolverUpdate() { }

	// RVA: 0x235102C Offset: 0x235102C VA: 0x235102C
	private void OnDestroy() { }

	// RVA: 0x23511F4 Offset: 0x23511F4 VA: 0x23511F4
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[HelpURLAttribute] // RVA: 0xE2B1C0 Offset: 0xE2B1C0 VA: 0xE2B1C0
[AddComponentMenu] // RVA: 0xE2B1C0 Offset: 0xE2B1C0 VA: 0xE2B1C0
