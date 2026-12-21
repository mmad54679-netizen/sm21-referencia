// namespace: Obi
// kind: class
// source: dump.cs lines 404492-404784

public abstract class ObiActor : MonoBehaviour, IObiParticleCollection // TypeDefIndex: 7454
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE26E34 Offset: 0xE26E34 VA: 0xE26E34
	private ObiActor.ActorBlueprintCallback OnBlueprintLoaded; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE26E44 Offset: 0xE26E44 VA: 0xE26E44
	private ObiActor.ActorBlueprintCallback OnBlueprintUnloaded; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE26E54 Offset: 0xE26E54 VA: 0xE26E54
	private ObiActor.ActorStepCallback OnBeginStep; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE26E64 Offset: 0xE26E64 VA: 0xE26E64
	private ObiActor.ActorStepCallback OnSubstep; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE26E74 Offset: 0xE26E74 VA: 0xE26E74
	private ObiActor.ActorCallback OnEndStep; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE26E84 Offset: 0xE26E84 VA: 0xE26E84
	private ObiActor.ActorCallback OnInterpolate; // 0x40
	protected ObiSolver m_Solver; // 0x48
	protected IObiConstraints[] m_Constraints; // 0x50
	[SerializeField] // RVA: 0xE26E94 Offset: 0xE26E94 VA: 0xE26E94
	[HideInInspector] // RVA: 0xE26E94 Offset: 0xE26E94 VA: 0xE26E94
	protected ObiCollisionMaterial m_CollisionMaterial; // 0x58
	[HideInInspector] // RVA: 0xE26ECC Offset: 0xE26ECC VA: 0xE26ECC
	protected int m_ActiveParticleCount; // 0x60
	[HideInInspector] // RVA: 0xE26EDC Offset: 0xE26EDC VA: 0xE26EDC
	public int[] solverIndices; // 0x68
	protected bool m_Loaded; // 0x70
	private ObiActorBlueprint state; // 0x78

	// Properties
	public ObiSolver solver { get; }
	public bool isLoaded { get; }
	public ObiCollisionMaterial collisionMaterial { get; set; }
	public int particleCount { get; }
	public int activeParticleCount { get; }
	public bool usesOrientedParticles { get; }
	public virtual bool usesAnisotropicParticles { get; }
	public virtual bool usesCustomExternalForces { get; }
	public Matrix4x4 actorLocalToSolverMatrix { get; }
	public Matrix4x4 actorSolverToLocalMatrix { get; }
	public abstract ObiActorBlueprint blueprint { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE28778 Offset: 0xE28778 VA: 0xE28778
	// RVA: 0x1E011E8 Offset: 0x1E011E8 VA: 0x1E011E8
	public void add_OnBlueprintLoaded(ObiActor.ActorBlueprintCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28788 Offset: 0xE28788 VA: 0xE28788
	// RVA: 0x1E0128C Offset: 0x1E0128C VA: 0x1E0128C
	public void remove_OnBlueprintLoaded(ObiActor.ActorBlueprintCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28798 Offset: 0xE28798 VA: 0xE28798
	// RVA: 0x1E01330 Offset: 0x1E01330 VA: 0x1E01330
	public void add_OnBlueprintUnloaded(ObiActor.ActorBlueprintCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE287A8 Offset: 0xE287A8 VA: 0xE287A8
	// RVA: 0x1E013D4 Offset: 0x1E013D4 VA: 0x1E013D4
	public void remove_OnBlueprintUnloaded(ObiActor.ActorBlueprintCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE287B8 Offset: 0xE287B8 VA: 0xE287B8
	// RVA: 0x1E01478 Offset: 0x1E01478 VA: 0x1E01478
	public void add_OnBeginStep(ObiActor.ActorStepCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE287C8 Offset: 0xE287C8 VA: 0xE287C8
	// RVA: 0x1E0151C Offset: 0x1E0151C VA: 0x1E0151C
	public void remove_OnBeginStep(ObiActor.ActorStepCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE287D8 Offset: 0xE287D8 VA: 0xE287D8
	// RVA: 0x1E015C0 Offset: 0x1E015C0 VA: 0x1E015C0
	public void add_OnSubstep(ObiActor.ActorStepCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE287E8 Offset: 0xE287E8 VA: 0xE287E8
	// RVA: 0x1E01664 Offset: 0x1E01664 VA: 0x1E01664
	public void remove_OnSubstep(ObiActor.ActorStepCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE287F8 Offset: 0xE287F8 VA: 0xE287F8
	// RVA: 0x1E01708 Offset: 0x1E01708 VA: 0x1E01708
	public void add_OnEndStep(ObiActor.ActorCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28808 Offset: 0xE28808 VA: 0xE28808
	// RVA: 0x1E017AC Offset: 0x1E017AC VA: 0x1E017AC
	public void remove_OnEndStep(ObiActor.ActorCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28818 Offset: 0xE28818 VA: 0xE28818
	// RVA: 0x1E01850 Offset: 0x1E01850 VA: 0x1E01850
	public void add_OnInterpolate(ObiActor.ActorCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28828 Offset: 0xE28828 VA: 0xE28828
	// RVA: 0x1E018F4 Offset: 0x1E018F4 VA: 0x1E018F4
	public void remove_OnInterpolate(ObiActor.ActorCallback value) { }

	// RVA: 0x1E01998 Offset: 0x1E01998 VA: 0x1E01998
	public ObiSolver get_solver() { }

	// RVA: 0x1E019A0 Offset: 0x1E019A0 VA: 0x1E019A0
	public bool get_isLoaded() { }

	// RVA: 0x1E019A8 Offset: 0x1E019A8 VA: 0x1E019A8
	public ObiCollisionMaterial get_collisionMaterial() { }

	// RVA: 0x1E019B0 Offset: 0x1E019B0 VA: 0x1E019B0
	public void set_collisionMaterial(ObiCollisionMaterial value) { }

	// RVA: 0x1E01B9C Offset: 0x1E01B9C VA: 0x1E01B9C Slot: 4
	public int get_particleCount() { }

	// RVA: 0x1E01C74 Offset: 0x1E01C74 VA: 0x1E01C74 Slot: 5
	public int get_activeParticleCount() { }

	// RVA: 0x1E01C7C Offset: 0x1E01C7C VA: 0x1E01C7C Slot: 6
	public bool get_usesOrientedParticles() { }

	// RVA: 0x1E01DF4 Offset: 0x1E01DF4 VA: 0x1E01DF4 Slot: 13
	public virtual bool get_usesAnisotropicParticles() { }

	// RVA: 0x1E01DFC Offset: 0x1E01DFC VA: 0x1E01DFC Slot: 14
	public virtual bool get_usesCustomExternalForces() { }

	// RVA: 0x1E01E04 Offset: 0x1E01E04 VA: 0x1E01E04
	public Matrix4x4 get_actorLocalToSolverMatrix() { }

	// RVA: 0x1E01F50 Offset: 0x1E01F50 VA: 0x1E01F50
	public Matrix4x4 get_actorSolverToLocalMatrix() { }

	// RVA: -1 Offset: -1 Slot: 15
	public abstract ObiActorBlueprint get_blueprint();

	// RVA: 0x1E02090 Offset: 0x1E02090 VA: 0x1E02090
	protected void Awake() { }

	// RVA: 0x1E02094 Offset: 0x1E02094 VA: 0x1E02094 Slot: 16
	protected virtual void OnEnable() { }

	// RVA: 0x1E02234 Offset: 0x1E02234 VA: 0x1E02234 Slot: 17
	protected virtual void OnDisable() { }

	// RVA: 0x1E02374 Offset: 0x1E02374 VA: 0x1E02374 Slot: 18
	protected virtual void OnValidate() { }

	// RVA: 0x1E02378 Offset: 0x1E02378 VA: 0x1E02378
	private void OnTransformParentChanged() { }

	// RVA: 0x1E020F0 Offset: 0x1E020F0 VA: 0x1E020F0
	public void AddToSolver() { }

	// RVA: 0x1E02238 Offset: 0x1E02238 VA: 0x1E02238
	public void RemoveFromSolver() { }

	// RVA: 0x1E023F0 Offset: 0x1E023F0 VA: 0x1E023F0
	private void SetSolver(ObiSolver newSolver) { }

	// RVA: 0x1E025EC Offset: 0x1E025EC VA: 0x1E025EC Slot: 19
	protected virtual void OnBlueprintRegenerate(ObiActorBlueprint blueprint) { }

	// RVA: 0x1E02610 Offset: 0x1E02610 VA: 0x1E02610
	protected void PushDistanceConstraints(bool enabled, float compliance, float maxCompression, float stretchingScale) { }

	// RVA: 0x1E02824 Offset: 0x1E02824 VA: 0x1E02824
	protected void PushTetherConstraints(bool enabled, float compliance, float scale) { }

	// RVA: 0x1E029DC Offset: 0x1E029DC VA: 0x1E029DC
	protected void PushBendConstraints(bool enabled, float compliance, float maxBending) { }

	// RVA: 0x1E02C4C Offset: 0x1E02C4C VA: 0x1E02C4C
	protected void PushStretchShearConstraints(bool enabled, float stretchCompliance, float shear1Compliance, float shear2Compliance) { }

	// RVA: 0x1E02E4C Offset: 0x1E02E4C VA: 0x1E02E4C
	protected void PushBendTwistConstraints(bool enabled, float torsionCompliance, float bend1Compliance, float bend2Compliance) { }

	// RVA: 0x1E0311C Offset: 0x1E0311C VA: 0x1E0311C
	protected void PushAerodynamicConstraints(bool enabled, float drag, float lift) { }

	// RVA: 0x1E03368 Offset: 0x1E03368 VA: 0x1E03368
	protected void PushVolumeConstraints(bool enabled, float compliance, float pressure) { }

	// RVA: 0x1E03520 Offset: 0x1E03520 VA: 0x1E03520
	protected void PushShapeMatchingConstraints(bool enabled, float stiffness, float yield, float creep, float recovery, float maxDeformation) { }

	// RVA: 0x1E036CC Offset: 0x1E036CC VA: 0x1E036CC
	protected void PushChainConstraints(bool enabled, float tightness) { }

	// RVA: 0x1E01A4C Offset: 0x1E01A4C VA: 0x1E01A4C
	protected void UpdateCollisionMaterials() { }

	// RVA: 0x1E03848 Offset: 0x1E03848 VA: 0x1E03848 Slot: 20
	public virtual void CopyParticle(int actorSourceIndex, int actorDestIndex) { }

	// RVA: 0x1E03DD4 Offset: 0x1E03DD4 VA: 0x1E03DD4
	public void TeleportParticle(int actorIndex, Vector3 position) { }

	// RVA: 0x1E0406C Offset: 0x1E0406C VA: 0x1E0406C Slot: 21
	protected virtual void SwapWithFirstInactiveParticle(int actorIndex) { }

	// RVA: 0x1E041A8 Offset: 0x1E041A8 VA: 0x1E041A8
	public bool ActivateParticle(int actorIndex) { }

	// RVA: 0x1E04218 Offset: 0x1E04218 VA: 0x1E04218
	public bool DeactivateParticle(int actorIndex) { }

	// RVA: 0x1E04208 Offset: 0x1E04208 VA: 0x1E04208
	public bool IsParticleActive(int actorIndex) { }

	// RVA: 0x1E04274 Offset: 0x1E04274 VA: 0x1E04274 Slot: 22
	public virtual void SetSelfCollisions(bool selfCollisions) { }

	// RVA: 0x1E027D8 Offset: 0x1E027D8 VA: 0x1E027D8
	public IObiConstraints GetConstraintsByType(Oni.ConstraintType type) { }

	// RVA: 0x1E043CC Offset: 0x1E043CC VA: 0x1E043CC Slot: 23
	public virtual void UpdateParticleProperties() { }

	// RVA: 0x1E043D0 Offset: 0x1E043D0 VA: 0x1E043D0 Slot: 7
	public int GetParticleRuntimeIndex(int actorIndex) { }

	// RVA: 0x1E0441C Offset: 0x1E0441C VA: 0x1E0441C Slot: 8
	public Vector3 GetParticlePosition(int solverIndex) { }

	// RVA: 0x1E04554 Offset: 0x1E04554 VA: 0x1E04554 Slot: 9
	public Quaternion GetParticleOrientation(int solverIndex) { }

	// RVA: 0x1E046B8 Offset: 0x1E046B8 VA: 0x1E046B8 Slot: 10
	public void GetParticleAnisotropy(int solverIndex, ref Vector4 b1, ref Vector4 b2, ref Vector4 b3) { }

	// RVA: 0x1E04A4C Offset: 0x1E04A4C VA: 0x1E04A4C Slot: 11
	public float GetParticleMaxRadius(int solverIndex) { }

	// RVA: 0x1E04B08 Offset: 0x1E04B08 VA: 0x1E04B08 Slot: 12
	public Color GetParticleColor(int solverIndex) { }

	// RVA: 0x1E04B78 Offset: 0x1E04B78 VA: 0x1E04B78
	public void SetPhase(int newPhase) { }

	// RVA: 0x1E04D10 Offset: 0x1E04D10 VA: 0x1E04D10
	public void SetMass(float mass) { }

	// RVA: 0x1E04E24 Offset: 0x1E04E24 VA: 0x1E04E24
	public float GetMass(out Vector3 com) { }

	// RVA: 0x1E05164 Offset: 0x1E05164 VA: 0x1E05164
	public void AddForce(Vector3 force, ForceMode forceMode) { }

	// RVA: 0x1E0586C Offset: 0x1E0586C VA: 0x1E0586C
	public void AddTorque(Vector3 force, ForceMode forceMode) { }

	// RVA: 0x1E062B0 Offset: 0x1E062B0 VA: 0x1E062B0
	private void LoadBlueprintParticles(ObiActorBlueprint bp) { }

	// RVA: 0x1E06BD8 Offset: 0x1E06BD8 VA: 0x1E06BD8
	private void LoadBlueprintConstraints(ObiActorBlueprint bp) { }

	// RVA: 0x1E07128 Offset: 0x1E07128 VA: 0x1E07128
	private void UnloadBlueprintParticles() { }

	// RVA: 0x1E0715C Offset: 0x1E0715C VA: 0x1E0715C
	private void UnloadBlueprintConstraints() { }

	// RVA: 0x1E07274 Offset: 0x1E07274 VA: 0x1E07274
	public void ResetParticles() { }

	// RVA: 0x1E07634 Offset: 0x1E07634 VA: 0x1E07634
	public void SaveStateToBlueprint(ObiActorBlueprint bp) { }

	// RVA: 0x1E07924 Offset: 0x1E07924 VA: 0x1E07924
	protected void StoreState() { }

	// RVA: 0x1E079C4 Offset: 0x1E079C4 VA: 0x1E079C4
	public void ClearState() { }

	// RVA: 0x1E07A30 Offset: 0x1E07A30 VA: 0x1E07A30 Slot: 24
	public virtual void LoadBlueprint(ObiSolver solver) { }

	// RVA: 0x1E07F10 Offset: 0x1E07F10 VA: 0x1E07F10 Slot: 25
	public virtual void UnloadBlueprint(ObiSolver solver) { }

	// RVA: 0x1E07F70 Offset: 0x1E07F70 VA: 0x1E07F70 Slot: 26
	public virtual void BeginStep(float stepTime) { }

	// RVA: 0x1E083BC Offset: 0x1E083BC VA: 0x1E083BC Slot: 27
	public virtual void Substep(float substepTime) { }

	// RVA: 0x1E083D0 Offset: 0x1E083D0 VA: 0x1E083D0 Slot: 28
	public virtual void EndStep() { }

	// RVA: 0x1E08778 Offset: 0x1E08778 VA: 0x1E08778 Slot: 29
	public virtual void Interpolate() { }

	// RVA: 0x1E08AB8 Offset: 0x1E08AB8 VA: 0x1E08AB8 Slot: 30
	public virtual void OnSolverVisibilityChanged(bool visible) { }

	// RVA: 0x1E08ABC Offset: 0x1E08ABC VA: 0x1E08ABC
	protected void .ctor() { }
}

// Namespace: 
