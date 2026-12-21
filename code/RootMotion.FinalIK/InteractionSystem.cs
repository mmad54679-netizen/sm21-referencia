// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 430573-430809

public class InteractionSystem : MonoBehaviour // TypeDefIndex: 8012
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2F2AC Offset: 0xE2F2AC VA: 0xE2F2AC
	public string targetTag; // 0x18
	[TooltipAttribute] // RVA: 0xE2F2E4 Offset: 0xE2F2E4 VA: 0xE2F2E4
	public float fadeInTime; // 0x20
	[TooltipAttribute] // RVA: 0xE2F31C Offset: 0xE2F31C VA: 0xE2F31C
	public float speed; // 0x24
	[TooltipAttribute] // RVA: 0xE2F354 Offset: 0xE2F354 VA: 0xE2F354
	public float resetToDefaultsSpeed; // 0x28
	[HeaderAttribute] // RVA: 0xE2F38C Offset: 0xE2F38C VA: 0xE2F38C
	[TooltipAttribute] // RVA: 0xE2F38C Offset: 0xE2F38C VA: 0xE2F38C
	[FormerlySerializedAsAttribute] // RVA: 0xE2F38C Offset: 0xE2F38C VA: 0xE2F38C
	public Collider characterCollider; // 0x30
	[TooltipAttribute] // RVA: 0xE2F410 Offset: 0xE2F410 VA: 0xE2F410
	[FormerlySerializedAsAttribute] // RVA: 0xE2F410 Offset: 0xE2F410 VA: 0xE2F410
	public Transform FPSCamera; // 0x38
	[TooltipAttribute] // RVA: 0xE2F470 Offset: 0xE2F470 VA: 0xE2F470
	public LayerMask camRaycastLayers; // 0x40
	[TooltipAttribute] // RVA: 0xE2F4A8 Offset: 0xE2F4A8 VA: 0xE2F4A8
	public float camRaycastDistance; // 0x44
	[CompilerGeneratedAttribute] // RVA: 0xE2F4E0 Offset: 0xE2F4E0 VA: 0xE2F4E0
	private List<InteractionTrigger> <triggersInRange>k__BackingField; // 0x48
	private List<InteractionTrigger> inContact; // 0x50
	private List<int> bestRangeIndexes; // 0x58
	public InteractionSystem.InteractionDelegate OnInteractionStart; // 0x60
	public InteractionSystem.InteractionDelegate OnInteractionPause; // 0x68
	public InteractionSystem.InteractionDelegate OnInteractionPickUp; // 0x70
	public InteractionSystem.InteractionDelegate OnInteractionResume; // 0x78
	public InteractionSystem.InteractionDelegate OnInteractionStop; // 0x80
	public InteractionSystem.InteractionEventDelegate OnInteractionEvent; // 0x88
	public RaycastHit raycastHit; // 0x90
	[SpaceAttribute] // RVA: 0xE2F4F0 Offset: 0xE2F4F0 VA: 0xE2F4F0
	[TooltipAttribute] // RVA: 0xE2F4F0 Offset: 0xE2F4F0 VA: 0xE2F4F0
	[SerializeField] // RVA: 0xE2F4F0 Offset: 0xE2F4F0 VA: 0xE2F4F0
	private FullBodyBipedIK fullBody; // 0xC0
	[TooltipAttribute] // RVA: 0xE2F550 Offset: 0xE2F550 VA: 0xE2F550
	public InteractionLookAt lookAt; // 0xC8
	private InteractionEffector[] interactionEffectors; // 0xD0
	private bool initiated; // 0xD8
	private Collider lastCollider; // 0xE0
	private Collider c; // 0xE8

	// Properties
	public bool inInteraction { get; }
	public FullBodyBipedIK ik { get; set; }
	public List<InteractionTrigger> triggersInRange { get; set; }

	// Methods

	[ContextMenu] // RVA: 0xE360F0 Offset: 0xE360F0 VA: 0xE360F0
	// RVA: 0x1F2C814 Offset: 0x1F2C814 VA: 0x1F2C814
	private void OpenTutorial1() { }

	[ContextMenu] // RVA: 0xE36128 Offset: 0xE36128 VA: 0xE36128
	// RVA: 0x1F2C860 Offset: 0x1F2C860 VA: 0x1F2C860
	private void OpenTutorial2() { }

	[ContextMenu] // RVA: 0xE36160 Offset: 0xE36160 VA: 0xE36160
	// RVA: 0x1F2C8AC Offset: 0x1F2C8AC VA: 0x1F2C8AC
	private void OpenTutorial3() { }

	[ContextMenu] // RVA: 0xE36198 Offset: 0xE36198 VA: 0xE36198
	// RVA: 0x1F2C8F8 Offset: 0x1F2C8F8 VA: 0x1F2C8F8
	private void OpenTutorial4() { }

	[ContextMenu] // RVA: 0xE361D0 Offset: 0xE361D0 VA: 0xE361D0
	// RVA: 0x1F2C944 Offset: 0x1F2C944 VA: 0x1F2C944
	private void SupportGroup() { }

	[ContextMenu] // RVA: 0xE36208 Offset: 0xE36208 VA: 0xE36208
	// RVA: 0x1F2C990 Offset: 0x1F2C990 VA: 0x1F2C990
	private void ASThread() { }

	// RVA: 0x1F2C9DC Offset: 0x1F2C9DC VA: 0x1F2C9DC
	public bool get_inInteraction() { }

	// RVA: 0x1F2CB6C Offset: 0x1F2CB6C VA: 0x1F2CB6C
	public bool IsInInteraction(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2CC38 Offset: 0x1F2CC38 VA: 0x1F2CC38
	public bool IsPaused(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2CD04 Offset: 0x1F2CD04 VA: 0x1F2CD04
	public bool IsPaused() { }

	// RVA: 0x1F2CDB0 Offset: 0x1F2CDB0 VA: 0x1F2CDB0
	public bool IsInSync() { }

	// RVA: 0x1F2CEA8 Offset: 0x1F2CEA8 VA: 0x1F2CEA8
	public bool StartInteraction(FullBodyBipedEffector effectorType, InteractionObject interactionObject, bool interrupt) { }

	// RVA: 0x1F2CFC4 Offset: 0x1F2CFC4 VA: 0x1F2CFC4
	public bool PauseInteraction(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2D054 Offset: 0x1F2D054 VA: 0x1F2D054
	public bool ResumeInteraction(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2D0E4 Offset: 0x1F2D0E4 VA: 0x1F2D0E4
	public bool StopInteraction(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2D174 Offset: 0x1F2D174 VA: 0x1F2D174
	public void PauseAll() { }

	// RVA: 0x1F2D1E8 Offset: 0x1F2D1E8 VA: 0x1F2D1E8
	public void ResumeAll() { }

	// RVA: 0x1F2D25C Offset: 0x1F2D25C VA: 0x1F2D25C
	public void StopAll() { }

	// RVA: 0x1F2D2C4 Offset: 0x1F2D2C4 VA: 0x1F2D2C4
	public InteractionObject GetInteractionObject(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2D350 Offset: 0x1F2D350 VA: 0x1F2D350
	public float GetProgress(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2D404 Offset: 0x1F2D404 VA: 0x1F2D404
	public float GetMinActiveProgress() { }

	// RVA: 0x1F2D4E8 Offset: 0x1F2D4E8 VA: 0x1F2D4E8
	public bool TriggerInteraction(int index, bool interrupt) { }

	// RVA: 0x1F2D78C Offset: 0x1F2D78C VA: 0x1F2D78C
	public bool TriggerInteraction(int index, bool interrupt, out InteractionObject interactionObject) { }

	// RVA: 0x1F2D964 Offset: 0x1F2D964 VA: 0x1F2D964
	public bool TriggerInteraction(int index, bool interrupt, out InteractionTarget interactionTarget) { }

	// RVA: 0x1F2DBD8 Offset: 0x1F2DBD8 VA: 0x1F2DBD8
	public InteractionTrigger.Range GetClosestInteractionRange() { }

	// RVA: 0x1F2DECC Offset: 0x1F2DECC VA: 0x1F2DECC
	public InteractionObject GetClosestInteractionObjectInRange() { }

	// RVA: 0x1F2DF10 Offset: 0x1F2DF10 VA: 0x1F2DF10
	public InteractionTarget GetClosestInteractionTargetInRange() { }

	// RVA: 0x1F2DF88 Offset: 0x1F2DF88 VA: 0x1F2DF88
	public InteractionObject[] GetClosestInteractionObjectsInRange() { }

	// RVA: 0x1F2E0A8 Offset: 0x1F2E0A8 VA: 0x1F2E0A8
	public InteractionTarget[] GetClosestInteractionTargetsInRange() { }

	// RVA: 0x1F2E220 Offset: 0x1F2E220 VA: 0x1F2E220
	public bool TriggerEffectorsReady(int index) { }

	// RVA: 0x1F2E4C8 Offset: 0x1F2E4C8 VA: 0x1F2E4C8
	public InteractionTrigger.Range GetTriggerRange(int index) { }

	// RVA: 0x1F2DCD8 Offset: 0x1F2DCD8 VA: 0x1F2DCD8
	public int GetClosestTriggerIndex() { }

	// RVA: 0x1F2E5F4 Offset: 0x1F2E5F4 VA: 0x1F2E5F4
	public FullBodyBipedIK get_ik() { }

	// RVA: 0x1F2E5FC Offset: 0x1F2E5FC VA: 0x1F2E5FC
	public void set_ik(FullBodyBipedIK value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE36240 Offset: 0xE36240 VA: 0xE36240
	// RVA: 0x1F2E604 Offset: 0x1F2E604 VA: 0x1F2E604
	public List<InteractionTrigger> get_triggersInRange() { }

	[CompilerGeneratedAttribute] // RVA: 0xE36250 Offset: 0xE36250 VA: 0xE36250
	// RVA: 0x1F2E60C Offset: 0x1F2E60C VA: 0x1F2E60C
	private void set_triggersInRange(List<InteractionTrigger> value) { }

	// RVA: 0x1F2E614 Offset: 0x1F2E614 VA: 0x1F2E614
	private void Start() { }

	// RVA: 0x1F2ECC8 Offset: 0x1F2ECC8 VA: 0x1F2ECC8
	private void InteractionPause(FullBodyBipedEffector effector, InteractionObject interactionObject) { }

	// RVA: 0x1F2ECE8 Offset: 0x1F2ECE8 VA: 0x1F2ECE8
	private void InteractionResume(FullBodyBipedEffector effector, InteractionObject interactionObject) { }

	// RVA: 0x1F2ED04 Offset: 0x1F2ED04 VA: 0x1F2ED04
	private void InteractionStop(FullBodyBipedEffector effector, InteractionObject interactionObject) { }

	// RVA: 0x1F2ED20 Offset: 0x1F2ED20 VA: 0x1F2ED20
	private void LookAtInteraction(FullBodyBipedEffector effector, InteractionObject interactionObject) { }

	// RVA: 0x1F2ED80 Offset: 0x1F2ED80 VA: 0x1F2ED80
	public void OnTriggerEnter(Collider c) { }

	// RVA: 0x1F2EE9C Offset: 0x1F2EE9C VA: 0x1F2EE9C
	public void OnTriggerExit(Collider c) { }

	// RVA: 0x1F2EF98 Offset: 0x1F2EF98 VA: 0x1F2EF98
	private bool ContactIsInRange(int index, out int bestRangeIndex) { }

	// RVA: 0x1F2F2F8 Offset: 0x1F2F2F8 VA: 0x1F2F2F8
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1F2F3E4 Offset: 0x1F2F3E4 VA: 0x1F2F3E4
	private void Update() { }

	// RVA: 0x1F2F630 Offset: 0x1F2F630 VA: 0x1F2F630
	private void Raycasting() { }

	// RVA: 0x1F2EA40 Offset: 0x1F2EA40 VA: 0x1F2EA40
	private void UpdateTriggerEventBroadcasting() { }

	// RVA: 0x1F2F770 Offset: 0x1F2F770 VA: 0x1F2F770
	private void UpdateEffectors() { }

	// RVA: 0x1F2F89C Offset: 0x1F2F89C VA: 0x1F2F89C
	private void OnPreFBBIK() { }

	// RVA: 0x1F2F944 Offset: 0x1F2F944 VA: 0x1F2F944
	private void OnPostFBBIK() { }

	// RVA: 0x1F2FA2C Offset: 0x1F2FA2C VA: 0x1F2FA2C
	private void OnFixTransforms() { }

	// RVA: 0x1F2FA44 Offset: 0x1F2FA44 VA: 0x1F2FA44
	private void OnDestroy() { }

	// RVA: 0x1F2CA88 Offset: 0x1F2CA88 VA: 0x1F2CA88
	private bool IsValid(bool log) { }

	// RVA: 0x1F2D688 Offset: 0x1F2D688 VA: 0x1F2D688
	private bool TriggerIndexIsValid(int index) { }

	[ContextMenu] // RVA: 0xE36260 Offset: 0xE36260 VA: 0xE36260
	// RVA: 0x1F2FD34 Offset: 0x1F2FD34 VA: 0x1F2FD34
	private void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE36298 Offset: 0xE36298 VA: 0xE36298
	// RVA: 0x1F2FD80 Offset: 0x1F2FD80 VA: 0x1F2FD80
	private void OpenScriptReference() { }

	// RVA: 0x1F2FDCC Offset: 0x1F2FDCC VA: 0x1F2FDCC
	public void .ctor() { }
}

// Namespace: 
