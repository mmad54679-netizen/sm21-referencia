// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 430148-430266

public class InteractionEffector // TypeDefIndex: 8003
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE2F0FC Offset: 0xE2F0FC VA: 0xE2F0FC
	private FullBodyBipedEffector <effectorType>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE2F10C Offset: 0xE2F10C VA: 0xE2F10C
	private bool <isPaused>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xE2F11C Offset: 0xE2F11C VA: 0xE2F11C
	private InteractionObject <interactionObject>k__BackingField; // 0x18
	private Poser poser; // 0x20
	private IKEffector effector; // 0x28
	private float timer; // 0x30
	private float length; // 0x34
	private float weight; // 0x38
	private float fadeInSpeed; // 0x3C
	private float defaultPositionWeight; // 0x40
	private float defaultRotationWeight; // 0x44
	private float defaultPull; // 0x48
	private float defaultReach; // 0x4C
	private float defaultPush; // 0x50
	private float defaultPushParent; // 0x54
	private float resetTimer; // 0x58
	private bool positionWeightUsed; // 0x5C
	private bool rotationWeightUsed; // 0x5D
	private bool pullUsed; // 0x5E
	private bool reachUsed; // 0x5F
	private bool pushUsed; // 0x60
	private bool pushParentUsed; // 0x61
	private bool pickedUp; // 0x62
	private bool defaults; // 0x63
	private bool pickUpOnPostFBBIK; // 0x64
	private Vector3 pickUpPosition; // 0x68
	private Vector3 pausePositionRelative; // 0x74
	private Quaternion pickUpRotation; // 0x80
	private Quaternion pauseRotationRelative; // 0x90
	private InteractionTarget interactionTarget; // 0xA0
	private Transform target; // 0xA8
	private List<bool> triggered; // 0xB0
	private InteractionSystem interactionSystem; // 0xB8
	private bool started; // 0xC0

	// Properties
	public FullBodyBipedEffector effectorType { get; set; }
	public bool isPaused { get; set; }
	public InteractionObject interactionObject { get; set; }
	public bool inInteraction { get; }
	public float progress { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE35E90 Offset: 0xE35E90 VA: 0xE35E90
	// RVA: 0x1F27EE4 Offset: 0x1F27EE4 VA: 0x1F27EE4
	public FullBodyBipedEffector get_effectorType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35EA0 Offset: 0xE35EA0 VA: 0xE35EA0
	// RVA: 0x1F27EEC Offset: 0x1F27EEC VA: 0x1F27EEC
	private void set_effectorType(FullBodyBipedEffector value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE35EB0 Offset: 0xE35EB0 VA: 0xE35EB0
	// RVA: 0x1F27EF4 Offset: 0x1F27EF4 VA: 0x1F27EF4
	public bool get_isPaused() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35EC0 Offset: 0xE35EC0 VA: 0xE35EC0
	// RVA: 0x1F27EFC Offset: 0x1F27EFC VA: 0x1F27EFC
	private void set_isPaused(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE35ED0 Offset: 0xE35ED0 VA: 0xE35ED0
	// RVA: 0x1F27F08 Offset: 0x1F27F08 VA: 0x1F27F08
	public InteractionObject get_interactionObject() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35EE0 Offset: 0xE35EE0 VA: 0xE35EE0
	// RVA: 0x1F27F10 Offset: 0x1F27F10 VA: 0x1F27F10
	private void set_interactionObject(InteractionObject value) { }

	// RVA: 0x1F27F18 Offset: 0x1F27F18 VA: 0x1F27F18
	public bool get_inInteraction() { }

	// RVA: 0x1F27F88 Offset: 0x1F27F88 VA: 0x1F27F88
	public void .ctor(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2800C Offset: 0x1F2800C VA: 0x1F2800C
	public void Initiate(InteractionSystem interactionSystem) { }

	// RVA: 0x1F280B0 Offset: 0x1F280B0 VA: 0x1F280B0
	private void StoreDefaults() { }

	// RVA: 0x1F281F0 Offset: 0x1F281F0 VA: 0x1F281F0
	public bool ResetToDefaults(float speed) { }

	// RVA: 0x1F285F4 Offset: 0x1F285F4 VA: 0x1F285F4
	public bool Pause() { }

	// RVA: 0x1F289B4 Offset: 0x1F289B4 VA: 0x1F289B4
	public bool Resume() { }

	// RVA: 0x1F28A08 Offset: 0x1F28A08 VA: 0x1F28A08
	public bool Start(InteractionObject interactionObject, string tag, float fadeInTime, bool interrupt) { }

	// RVA: 0x1F29548 Offset: 0x1F29548 VA: 0x1F29548
	public void Update(Transform root, float speed) { }

	// RVA: 0x1F2A7D8 Offset: 0x1F2A7D8 VA: 0x1F2A7D8
	public float get_progress() { }

	// RVA: 0x1F2A028 Offset: 0x1F2A028 VA: 0x1F2A028
	private void TriggerUntriggeredEvents(bool checkTime, out bool pickUp, out bool pause) { }

	// RVA: 0x1F2A250 Offset: 0x1F2A250 VA: 0x1F2A250
	private void PickUp(Transform root) { }

	// RVA: 0x1F2A684 Offset: 0x1F2A684 VA: 0x1F2A684
	public bool Stop() { }

	// RVA: 0x1F2ACC0 Offset: 0x1F2ACC0 VA: 0x1F2ACC0
	public void OnPostFBBIK() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
