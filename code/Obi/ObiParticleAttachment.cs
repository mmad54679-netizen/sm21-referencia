// namespace: Obi
// kind: class
// source: dump.cs lines 412743-412870

public class ObiParticleAttachment : MonoBehaviour // TypeDefIndex: 7641
{
	// Fields
	[SerializeField] // RVA: 0xE27A94 Offset: 0xE27A94 VA: 0xE27A94
	[HideInInspector] // RVA: 0xE27A94 Offset: 0xE27A94 VA: 0xE27A94
	private ObiActor m_Actor; // 0x18
	[SerializeField] // RVA: 0xE27ACC Offset: 0xE27ACC VA: 0xE27ACC
	[HideInInspector] // RVA: 0xE27ACC Offset: 0xE27ACC VA: 0xE27ACC
	private Transform m_Target; // 0x20
	[SerializeField] // RVA: 0xE27B04 Offset: 0xE27B04 VA: 0xE27B04
	[HideInInspector] // RVA: 0xE27B04 Offset: 0xE27B04 VA: 0xE27B04
	private ObiParticleGroup m_ParticleGroup; // 0x28
	[SerializeField] // RVA: 0xE27B3C Offset: 0xE27B3C VA: 0xE27B3C
	[HideInInspector] // RVA: 0xE27B3C Offset: 0xE27B3C VA: 0xE27B3C
	private ObiParticleAttachment.AttachmentType m_AttachmentType; // 0x30
	[SerializeField] // RVA: 0xE27B74 Offset: 0xE27B74 VA: 0xE27B74
	[HideInInspector] // RVA: 0xE27B74 Offset: 0xE27B74 VA: 0xE27B74
	private bool m_ConstrainOrientation; // 0x34
	[SerializeField] // RVA: 0xE27BAC Offset: 0xE27BAC VA: 0xE27BAC
	[HideInInspector] // RVA: 0xE27BAC Offset: 0xE27BAC VA: 0xE27BAC
	private float m_Compliance; // 0x38
	[DelayedAttribute] // RVA: 0xE27BE4 Offset: 0xE27BE4 VA: 0xE27BE4
	[SerializeField] // RVA: 0xE27BE4 Offset: 0xE27BE4 VA: 0xE27BE4
	[HideInInspector] // RVA: 0xE27BE4 Offset: 0xE27BE4 VA: 0xE27BE4
	private float m_BreakThreshold; // 0x3C
	[SerializeField] // RVA: 0xE27C2C Offset: 0xE27C2C VA: 0xE27C2C
	[HideInInspector] // RVA: 0xE27C2C Offset: 0xE27C2C VA: 0xE27C2C
	private int[] m_SolverIndices; // 0x40
	[SerializeField] // RVA: 0xE27C64 Offset: 0xE27C64 VA: 0xE27C64
	[HideInInspector] // RVA: 0xE27C64 Offset: 0xE27C64 VA: 0xE27C64
	private Vector3[] m_PositionOffsets; // 0x48
	[SerializeField] // RVA: 0xE27C9C Offset: 0xE27C9C VA: 0xE27C9C
	[HideInInspector] // RVA: 0xE27C9C Offset: 0xE27C9C VA: 0xE27C9C
	private Quaternion[] m_OrientationOffsets; // 0x50
	private ObiPinConstraintsBatch pinBatch; // 0x58

	// Properties
	public ObiActor actor { get; }
	public Transform target { get; set; }
	public ObiParticleGroup particleGroup { get; set; }
	public bool isBound { get; }
	public ObiParticleAttachment.AttachmentType attachmentType { get; set; }
	public bool constrainOrientation { get; set; }
	public float compliance { get; set; }
	public float breakThreshold { get; set; }

	// Methods

	// RVA: 0x1C76874 Offset: 0x1C76874 VA: 0x1C76874
	public ObiActor get_actor() { }

	// RVA: 0x1C7687C Offset: 0x1C7687C VA: 0x1C7687C
	public Transform get_target() { }

	// RVA: 0x1C76884 Offset: 0x1C76884 VA: 0x1C76884
	public void set_target(Transform value) { }

	// RVA: 0x1C77008 Offset: 0x1C77008 VA: 0x1C77008
	public ObiParticleGroup get_particleGroup() { }

	// RVA: 0x1C77010 Offset: 0x1C77010 VA: 0x1C77010
	public void set_particleGroup(ObiParticleGroup value) { }

	// RVA: 0x1C770AC Offset: 0x1C770AC VA: 0x1C770AC
	public bool get_isBound() { }

	// RVA: 0x1C77140 Offset: 0x1C77140 VA: 0x1C77140
	public ObiParticleAttachment.AttachmentType get_attachmentType() { }

	// RVA: 0x1C77148 Offset: 0x1C77148 VA: 0x1C77148
	public void set_attachmentType(ObiParticleAttachment.AttachmentType value) { }

	// RVA: 0x1C779D4 Offset: 0x1C779D4 VA: 0x1C779D4
	public bool get_constrainOrientation() { }

	// RVA: 0x1C779DC Offset: 0x1C779DC VA: 0x1C779DC
	public void set_constrainOrientation(bool value) { }

	// RVA: 0x1C77A2C Offset: 0x1C77A2C VA: 0x1C77A2C
	public float get_compliance() { }

	// RVA: 0x1C77A34 Offset: 0x1C77A34 VA: 0x1C77A34
	public void set_compliance(float value) { }

	// RVA: 0x1C77B30 Offset: 0x1C77B30 VA: 0x1C77B30
	public float get_breakThreshold() { }

	// RVA: 0x1C77B38 Offset: 0x1C77B38 VA: 0x1C77B38
	public void set_breakThreshold(float value) { }

	// RVA: 0x1C77C2C Offset: 0x1C77C2C VA: 0x1C77C2C
	private void Awake() { }

	// RVA: 0x1C77D88 Offset: 0x1C77D88 VA: 0x1C77D88
	private void OnDestroy() { }

	// RVA: 0x1C77E58 Offset: 0x1C77E58 VA: 0x1C77E58
	private void OnEnable() { }

	// RVA: 0x1C77E60 Offset: 0x1C77E60 VA: 0x1C77E60
	private void OnDisable() { }

	// RVA: 0x1C77E68 Offset: 0x1C77E68 VA: 0x1C77E68
	private void OnValidate() { }

	// RVA: 0x1C77D84 Offset: 0x1C77D84 VA: 0x1C77D84
	private void Actor_OnBlueprintLoaded(ObiActor act, ObiActorBlueprint blueprint) { }

	// RVA: 0x1C77EE0 Offset: 0x1C77EE0 VA: 0x1C77EE0
	private void Actor_OnSolverStep(ObiActor act, float stepTime) { }

	// RVA: 0x1C76920 Offset: 0x1C76920 VA: 0x1C76920
	private void Bind() { }

	// RVA: 0x1C774B4 Offset: 0x1C774B4 VA: 0x1C774B4
	private void Enable(ObiParticleAttachment.AttachmentType type) { }

	// RVA: 0x1C7718C Offset: 0x1C7718C VA: 0x1C7718C
	private void Disable(ObiParticleAttachment.AttachmentType type) { }

	// RVA: 0x1C77EE4 Offset: 0x1C77EE4 VA: 0x1C77EE4
	private void UpdateAttachment(float stepTime) { }

	// RVA: 0x1C7914C Offset: 0x1C7914C VA: 0x1C7914C
	public void .ctor() { }
}

// Namespace: 
