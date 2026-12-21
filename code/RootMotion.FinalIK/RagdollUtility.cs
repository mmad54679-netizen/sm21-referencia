// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431211-431298

public class RagdollUtility : MonoBehaviour // TypeDefIndex: 8026
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2F7C8 Offset: 0xE2F7C8 VA: 0xE2F7C8
	public IK ik; // 0x18
	[TooltipAttribute] // RVA: 0xE2F800 Offset: 0xE2F800 VA: 0xE2F800
	public float ragdollToAnimationTime; // 0x20
	[TooltipAttribute] // RVA: 0xE2F838 Offset: 0xE2F838 VA: 0xE2F838
	public bool applyIkOnRagdoll; // 0x24
	[TooltipAttribute] // RVA: 0xE2F870 Offset: 0xE2F870 VA: 0xE2F870
	public float applyVelocity; // 0x28
	[TooltipAttribute] // RVA: 0xE2F8A8 Offset: 0xE2F8A8 VA: 0xE2F8A8
	public float applyAngularVelocity; // 0x2C
	private Animator animator; // 0x30
	private RagdollUtility.Rigidbone[] rigidbones; // 0x38
	private RagdollUtility.Child[] children; // 0x40
	private bool enableRagdollFlag; // 0x48
	private AnimatorUpdateMode animatorUpdateMode; // 0x4C
	private IK[] allIKComponents; // 0x50
	private bool[] fixTransforms; // 0x58
	private float ragdollWeight; // 0x60
	private float ragdollWeightV; // 0x64
	private bool fixedFrame; // 0x68
	private bool[] disabledIKComponents; // 0x70

	// Properties
	private bool isRagdoll { get; }
	private bool ikUsed { get; }

	// Methods

	// RVA: 0x1F34258 Offset: 0x1F34258 VA: 0x1F34258
	public void EnableRagdoll() { }

	// RVA: 0x1F34308 Offset: 0x1F34308 VA: 0x1F34308
	public void DisableRagdoll() { }

	// RVA: 0x1F34438 Offset: 0x1F34438 VA: 0x1F34438
	public void Start() { }

	[IteratorStateMachineAttribute] // RVA: 0xE36570 Offset: 0xE36570 VA: 0xE36570
	// RVA: 0x1F343C8 Offset: 0x1F343C8 VA: 0x1F343C8
	private IEnumerator DisableRagdollSmooth() { }

	// RVA: 0x1F349B4 Offset: 0x1F349B4 VA: 0x1F349B4
	private void Update() { }

	// RVA: 0x1F34C00 Offset: 0x1F34C00 VA: 0x1F34C00
	private void FixedUpdate() { }

	// RVA: 0x1F34CB8 Offset: 0x1F34CB8 VA: 0x1F34CB8
	private void LateUpdate() { }

	// RVA: 0x1F34EF8 Offset: 0x1F34EF8 VA: 0x1F34EF8
	private void AfterLastIK() { }

	// RVA: 0x1F34D38 Offset: 0x1F34D38 VA: 0x1F34D38
	private void AfterAnimation() { }

	// RVA: 0x1F34EB4 Offset: 0x1F34EB4 VA: 0x1F34EB4
	private void OnFinalPose() { }

	// RVA: 0x1F34F94 Offset: 0x1F34F94 VA: 0x1F34F94
	private void RagdollEnabler() { }

	// RVA: 0x1F34290 Offset: 0x1F34290 VA: 0x1F34290
	private bool get_isRagdoll() { }

	// RVA: 0x1F34F2C Offset: 0x1F34F2C VA: 0x1F34F2C
	private void RecordVelocities() { }

	// RVA: 0x1F34D74 Offset: 0x1F34D74 VA: 0x1F34D74
	private bool get_ikUsed() { }

	// RVA: 0x1F34360 Offset: 0x1F34360 VA: 0x1F34360
	private void StoreLocalState() { }

	// RVA: 0x1F34C40 Offset: 0x1F34C40 VA: 0x1F34C40
	private void FixTransforms(float weight) { }

	// RVA: 0x1F3573C Offset: 0x1F3573C VA: 0x1F3573C
	private void OnDestroy() { }

	// RVA: 0x1F35840 Offset: 0x1F35840 VA: 0x1F35840
	public void .ctor() { }
}

// Namespace: 
