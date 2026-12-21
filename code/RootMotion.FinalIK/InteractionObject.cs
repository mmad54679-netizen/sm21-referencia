// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 430307-430431

public class InteractionObject : MonoBehaviour // TypeDefIndex: 8005
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2F1E4 Offset: 0xE2F1E4 VA: 0xE2F1E4
	public Transform otherLookAtTarget; // 0x18
	[TooltipAttribute] // RVA: 0xE2F21C Offset: 0xE2F21C VA: 0xE2F21C
	public Transform otherTargetsRoot; // 0x20
	[TooltipAttribute] // RVA: 0xE2F254 Offset: 0xE2F254 VA: 0xE2F254
	public Transform positionOffsetSpace; // 0x28
	public InteractionObject.WeightCurve[] weightCurves; // 0x30
	public InteractionObject.Multiplier[] multipliers; // 0x38
	public InteractionObject.InteractionEvent[] events; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE2F28C Offset: 0xE2F28C VA: 0xE2F28C
	private float <length>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE2F29C Offset: 0xE2F29C VA: 0xE2F29C
	private InteractionSystem <lastUsedInteractionSystem>k__BackingField; // 0x50
	private InteractionTarget[] targets; // 0x58

	// Properties
	public float length { get; set; }
	public InteractionSystem lastUsedInteractionSystem { get; set; }
	public Transform lookAtTarget { get; }
	public Transform targetsRoot { get; }

	// Methods

	[ContextMenu] // RVA: 0xE35EF0 Offset: 0xE35EF0 VA: 0xE35EF0
	// RVA: 0x1F2B560 Offset: 0x1F2B560 VA: 0x1F2B560
	private void OpenTutorial1() { }

	[ContextMenu] // RVA: 0xE35F28 Offset: 0xE35F28 VA: 0xE35F28
	// RVA: 0x1F2B5AC Offset: 0x1F2B5AC VA: 0x1F2B5AC
	private void OpenTutorial2() { }

	[ContextMenu] // RVA: 0xE35F60 Offset: 0xE35F60 VA: 0xE35F60
	// RVA: 0x1F2B5F8 Offset: 0x1F2B5F8 VA: 0x1F2B5F8
	private void OpenTutorial3() { }

	[ContextMenu] // RVA: 0xE35F98 Offset: 0xE35F98 VA: 0xE35F98
	// RVA: 0x1F2B644 Offset: 0x1F2B644 VA: 0x1F2B644
	private void OpenTutorial4() { }

	[ContextMenu] // RVA: 0xE35FD0 Offset: 0xE35FD0 VA: 0xE35FD0
	// RVA: 0x1F2B690 Offset: 0x1F2B690 VA: 0x1F2B690
	private void SupportGroup() { }

	[ContextMenu] // RVA: 0xE36008 Offset: 0xE36008 VA: 0xE36008
	// RVA: 0x1F2B6DC Offset: 0x1F2B6DC VA: 0x1F2B6DC
	private void ASThread() { }

	[CompilerGeneratedAttribute] // RVA: 0xE36040 Offset: 0xE36040 VA: 0xE36040
	// RVA: 0x1F2B728 Offset: 0x1F2B728 VA: 0x1F2B728
	public float get_length() { }

	[CompilerGeneratedAttribute] // RVA: 0xE36050 Offset: 0xE36050 VA: 0xE36050
	// RVA: 0x1F2B730 Offset: 0x1F2B730 VA: 0x1F2B730
	private void set_length(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE36060 Offset: 0xE36060 VA: 0xE36060
	// RVA: 0x1F2B738 Offset: 0x1F2B738 VA: 0x1F2B738
	public InteractionSystem get_lastUsedInteractionSystem() { }

	[CompilerGeneratedAttribute] // RVA: 0xE36070 Offset: 0xE36070 VA: 0xE36070
	// RVA: 0x1F2B740 Offset: 0x1F2B740 VA: 0x1F2B740
	private void set_lastUsedInteractionSystem(InteractionSystem value) { }

	// RVA: 0x1F2B748 Offset: 0x1F2B748 VA: 0x1F2B748
	public void Initiate() { }

	// RVA: 0x1F2B95C Offset: 0x1F2B95C VA: 0x1F2B95C
	public Transform get_lookAtTarget() { }

	// RVA: 0x1F2B9EC Offset: 0x1F2B9EC VA: 0x1F2B9EC
	public InteractionTarget GetTarget(FullBodyBipedEffector effectorType, InteractionSystem interactionSystem) { }

	// RVA: 0x1F28F70 Offset: 0x1F28F70 VA: 0x1F28F70
	public bool CurveUsed(InteractionObject.WeightCurve.Type type) { }

	// RVA: 0x1F2BB70 Offset: 0x1F2BB70 VA: 0x1F2BB70
	public InteractionTarget[] GetTargets() { }

	// RVA: 0x1F28E24 Offset: 0x1F28E24 VA: 0x1F28E24
	public Transform GetTarget(FullBodyBipedEffector effectorType, string tag) { }

	// RVA: 0x1F28F68 Offset: 0x1F28F68 VA: 0x1F28F68
	public void OnStartInteraction(InteractionSystem interactionSystem) { }

	// RVA: 0x1F29C0C Offset: 0x1F29C0C VA: 0x1F29C0C
	public void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight) { }

	// RVA: 0x1F2A45C Offset: 0x1F2A45C VA: 0x1F2A45C
	public float GetValue(InteractionObject.WeightCurve.Type weightCurveType, InteractionTarget target, float timer) { }

	// RVA: 0x1F2AB94 Offset: 0x1F2AB94 VA: 0x1F2AB94
	public Transform get_targetsRoot() { }

	// RVA: 0x1F2C2F8 Offset: 0x1F2C2F8 VA: 0x1F2C2F8
	private void Awake() { }

	// RVA: 0x1F2BC74 Offset: 0x1F2BC74 VA: 0x1F2BC74
	private void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, InteractionObject.WeightCurve.Type type, float value, float weight) { }

	// RVA: 0x1F2BB78 Offset: 0x1F2BB78 VA: 0x1F2BB78
	private Transform GetTarget(FullBodyBipedEffector effectorType) { }

	// RVA: 0x1F2C254 Offset: 0x1F2C254 VA: 0x1F2C254
	private int GetWeightCurveIndex(InteractionObject.WeightCurve.Type weightCurveType) { }

	// RVA: 0x1F2C2FC Offset: 0x1F2C2FC VA: 0x1F2C2FC
	private int GetMultiplierIndex(InteractionObject.WeightCurve.Type weightCurveType) { }

	[ContextMenu] // RVA: 0xE36080 Offset: 0xE36080 VA: 0xE36080
	// RVA: 0x1F2C364 Offset: 0x1F2C364 VA: 0x1F2C364
	private void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE360B8 Offset: 0xE360B8 VA: 0xE360B8
	// RVA: 0x1F2C3B0 Offset: 0x1F2C3B0 VA: 0x1F2C3B0
	private void OpenScriptReference() { }

	// RVA: 0x1F2C3FC Offset: 0x1F2C3FC VA: 0x1F2C3FC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
