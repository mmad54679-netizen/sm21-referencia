// namespace: Obi
// kind: class
// source: dump.cs lines 411672-412129

public sealed class ObiSolver : MonoBehaviour // TypeDefIndex: 7612
{
	// Fields
	private static ProfilerMarker m_StateInterpolationPerfMarker; // 0x0
	private static ProfilerMarker m_UpdateVisibilityPerfMarker; // 0x8
	private static ProfilerMarker m_GetSolverBoundsPerfMarker; // 0x10
	private static ProfilerMarker m_TestBoundsPerfMarker; // 0x18
	private static ProfilerMarker m_GetAllCamerasPerfMarker; // 0x20
	private static int initialCapacity; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE27808 Offset: 0xE27808 VA: 0xE27808
	private ObiSolver.CollisionCallback OnCollision; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE27818 Offset: 0xE27818 VA: 0xE27818
	private ObiSolver.CollisionCallback OnParticleCollision; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE27828 Offset: 0xE27828 VA: 0xE27828
	private ObiSolver.SolverCallback OnUpdateParameters; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE27838 Offset: 0xE27838 VA: 0xE27838
	private ObiSolver.SolverStepCallback OnBeginStep; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE27848 Offset: 0xE27848 VA: 0xE27848
	private ObiSolver.SolverStepCallback OnSubstep; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE27858 Offset: 0xE27858 VA: 0xE27858
	private ObiSolver.SolverCallback OnEndStep; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE27868 Offset: 0xE27868 VA: 0xE27868
	private ObiSolver.SolverCallback OnInterpolate; // 0x48
	[TooltipAttribute] // RVA: 0xE27878 Offset: 0xE27878 VA: 0xE27878
	public bool simulateWhenInvisible; // 0x50
	private ISolverImpl m_SolverImpl; // 0x58
	private IObiBackend m_SimulationBackend; // 0x60
	[SerializeField] // RVA: 0xE278B0 Offset: 0xE278B0 VA: 0xE278B0
	private ObiSolver.BackendType m_Backend; // 0x68
	[ChildrenOnly] // RVA: 0xE278C0 Offset: 0xE278C0 VA: 0xE278C0
	public Oni.SolverParameters parameters; // 0x6C
	[RangeAttribute] // RVA: 0xE278D0 Offset: 0xE278D0 VA: 0xE278D0
	public float worldLinearInertiaScale; // 0x94
	[RangeAttribute] // RVA: 0xE278E8 Offset: 0xE278E8 VA: 0xE278E8
	public float worldAngularInertiaScale; // 0x98
	[HideInInspector] // RVA: 0xE27900 Offset: 0xE27900 VA: 0xE27900
	public List<ObiActor> actors; // 0xA0
	[HideInInspector] // RVA: 0xE27910 Offset: 0xE27910 VA: 0xE27910
	public ObiSolver.ParticleInActor[] m_ParticleToActor; // 0xA8
	private int[] activeParticles; // 0xB0
	private int activeParticleCount; // 0xB8
	[HideInInspector] // RVA: 0xE27920 Offset: 0xE27920 VA: 0xE27920
	public bool activeParticleCountChanged; // 0xBC
	private ObiSolver.ObiCollisionEventArgs collisionArgs; // 0xC0
	private ObiSolver.ObiCollisionEventArgs particleCollisionArgs; // 0xC8
	private float m_MaxScale; // 0xD0
	private Bounds bounds; // 0xD4
	private Plane[] planes; // 0xF0
	private Camera[] sceneCameras; // 0xF8
	private bool isVisible; // 0x100
	public Oni.ConstraintParameters distanceConstraintParameters; // 0x104
	public Oni.ConstraintParameters bendingConstraintParameters; // 0x114
	public Oni.ConstraintParameters particleCollisionConstraintParameters; // 0x124
	public Oni.ConstraintParameters particleFrictionConstraintParameters; // 0x134
	public Oni.ConstraintParameters collisionConstraintParameters; // 0x144
	public Oni.ConstraintParameters frictionConstraintParameters; // 0x154
	public Oni.ConstraintParameters skinConstraintParameters; // 0x164
	public Oni.ConstraintParameters volumeConstraintParameters; // 0x174
	public Oni.ConstraintParameters shapeMatchingConstraintParameters; // 0x184
	public Oni.ConstraintParameters tetherConstraintParameters; // 0x194
	public Oni.ConstraintParameters pinConstraintParameters; // 0x1A4
	public Oni.ConstraintParameters stitchConstraintParameters; // 0x1B4
	public Oni.ConstraintParameters densityConstraintParameters; // 0x1C4
	public Oni.ConstraintParameters stretchShearConstraintParameters; // 0x1D4
	public Oni.ConstraintParameters bendTwistConstraintParameters; // 0x1E4
	public Oni.ConstraintParameters chainConstraintParameters; // 0x1F4
	private ObiNativeVector4List m_RigidbodyLinearVelocities; // 0x208
	private ObiNativeVector4List m_RigidbodyAngularVelocities; // 0x210
	private Color[] m_Colors; // 0x218
	private ObiNativeInt4List m_CellCoords; // 0x220
	private ObiNativeVector4List m_Positions; // 0x228
	private ObiNativeVector4List m_RestPositions; // 0x230
	private ObiNativeVector4List m_PrevPositions; // 0x238
	private ObiNativeVector4List m_StartPositions; // 0x240
	private ObiNativeVector4List m_RenderablePositions; // 0x248
	private ObiNativeQuaternionList m_Orientations; // 0x250
	private ObiNativeQuaternionList m_RestOrientations; // 0x258
	private ObiNativeQuaternionList m_PrevOrientations; // 0x260
	private ObiNativeQuaternionList m_StartOrientations; // 0x268
	private ObiNativeQuaternionList m_RenderableOrientations; // 0x270
	private ObiNativeVector4List m_Velocities; // 0x278
	private ObiNativeVector4List m_AngularVelocities; // 0x280
	private ObiNativeFloatList m_InvMasses; // 0x288
	private ObiNativeFloatList m_InvRotationalMasses; // 0x290
	private ObiNativeVector4List m_InvInertiaTensors; // 0x298
	private ObiNativeVector4List m_ExternalForces; // 0x2A0
	private ObiNativeVector4List m_ExternalTorques; // 0x2A8
	private ObiNativeVector4List m_Wind; // 0x2B0
	private ObiNativeVector4List m_PositionDeltas; // 0x2B8
	private ObiNativeQuaternionList m_OrientationDeltas; // 0x2C0
	private ObiNativeIntList m_PositionConstraintCounts; // 0x2C8
	private ObiNativeIntList m_OrientationConstraintCounts; // 0x2D0
	private ObiNativeIntList m_CollisionMaterials; // 0x2D8
	private ObiNativeIntList m_Phases; // 0x2E0
	private ObiNativeVector4List m_Anisotropies; // 0x2E8
	private ObiNativeVector4List m_PrincipalRadii; // 0x2F0
	private ObiNativeVector4List m_Normals; // 0x2F8
	private ObiNativeVector4List m_Vorticities; // 0x300
	private ObiNativeVector4List m_FluidData; // 0x308
	private ObiNativeVector4List m_UserData; // 0x310
	private ObiNativeFloatList m_SmoothingRadii; // 0x318
	private ObiNativeFloatList m_Buoyancies; // 0x320
	private ObiNativeFloatList m_RestDensities; // 0x328
	private ObiNativeFloatList m_Viscosities; // 0x330
	private ObiNativeFloatList m_SurfaceTension; // 0x338
	private ObiNativeFloatList m_VortConfinement; // 0x340
	private ObiNativeFloatList m_AtmosphericDrag; // 0x348
	private ObiNativeFloatList m_AtmosphericPressure; // 0x350
	private ObiNativeFloatList m_Diffusion; // 0x358

	// Properties
	public ISolverImpl implementation { get; }
	public bool initialized { get; }
	public IObiBackend simulationBackend { get; }
	public ObiSolver.BackendType backendType { get; set; }
	public Bounds Bounds { get; }
	public bool IsVisible { get; }
	public float maxScale { get; }
	public int AllocParticleCount { get; }
	public ObiSolver.ParticleInActor[] particleToActor { get; }
	public ObiNativeVector4List rigidbodyLinearDeltas { get; }
	public ObiNativeVector4List rigidbodyAngularDeltas { get; }
	public Color[] colors { get; }
	public ObiNativeInt4List cellCoords { get; }
	public ObiNativeVector4List positions { get; }
	public ObiNativeVector4List restPositions { get; }
	public ObiNativeVector4List prevPositions { get; }
	public ObiNativeVector4List startPositions { get; }
	public ObiNativeVector4List renderablePositions { get; }
	public ObiNativeQuaternionList orientations { get; }
	public ObiNativeQuaternionList restOrientations { get; }
	public ObiNativeQuaternionList prevOrientations { get; }
	public ObiNativeQuaternionList startOrientations { get; }
	public ObiNativeQuaternionList renderableOrientations { get; }
	public ObiNativeVector4List velocities { get; }
	public ObiNativeVector4List angularVelocities { get; }
	public ObiNativeFloatList invMasses { get; }
	public ObiNativeFloatList invRotationalMasses { get; }
	public ObiNativeVector4List invInertiaTensors { get; }
	public ObiNativeVector4List externalForces { get; }
	public ObiNativeVector4List externalTorques { get; }
	public ObiNativeVector4List wind { get; }
	public ObiNativeVector4List positionDeltas { get; }
	public ObiNativeQuaternionList orientationDeltas { get; }
	public ObiNativeIntList positionConstraintCounts { get; }
	public ObiNativeIntList orientationConstraintCounts { get; }
	public ObiNativeIntList collisionMaterials { get; }
	public ObiNativeIntList phases { get; }
	public ObiNativeVector4List anisotropies { get; }
	public ObiNativeVector4List principalRadii { get; }
	public ObiNativeVector4List normals { get; }
	public ObiNativeVector4List vorticities { get; }
	public ObiNativeVector4List fluidData { get; }
	public ObiNativeVector4List userData { get; }
	public ObiNativeFloatList smoothingRadii { get; }
	public ObiNativeFloatList buoyancies { get; }
	public ObiNativeFloatList restDensities { get; }
	public ObiNativeFloatList viscosities { get; }
	public ObiNativeFloatList surfaceTension { get; }
	public ObiNativeFloatList vortConfinement { get; }
	public ObiNativeFloatList atmosphericDrag { get; }
	public ObiNativeFloatList atmosphericPressure { get; }
	public ObiNativeFloatList diffusion { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE28A6C Offset: 0xE28A6C VA: 0xE28A6C
	// RVA: 0x1C82158 Offset: 0x1C82158 VA: 0x1C82158
	public void add_OnCollision(ObiSolver.CollisionCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28A7C Offset: 0xE28A7C VA: 0xE28A7C
	// RVA: 0x1C821FC Offset: 0x1C821FC VA: 0x1C821FC
	public void remove_OnCollision(ObiSolver.CollisionCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28A8C Offset: 0xE28A8C VA: 0xE28A8C
	// RVA: 0x1C822A0 Offset: 0x1C822A0 VA: 0x1C822A0
	public void add_OnParticleCollision(ObiSolver.CollisionCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28A9C Offset: 0xE28A9C VA: 0xE28A9C
	// RVA: 0x1C82344 Offset: 0x1C82344 VA: 0x1C82344
	public void remove_OnParticleCollision(ObiSolver.CollisionCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28AAC Offset: 0xE28AAC VA: 0xE28AAC
	// RVA: 0x1C823E8 Offset: 0x1C823E8 VA: 0x1C823E8
	public void add_OnUpdateParameters(ObiSolver.SolverCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28ABC Offset: 0xE28ABC VA: 0xE28ABC
	// RVA: 0x1C8248C Offset: 0x1C8248C VA: 0x1C8248C
	public void remove_OnUpdateParameters(ObiSolver.SolverCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28ACC Offset: 0xE28ACC VA: 0xE28ACC
	// RVA: 0x1C82530 Offset: 0x1C82530 VA: 0x1C82530
	public void add_OnBeginStep(ObiSolver.SolverStepCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28ADC Offset: 0xE28ADC VA: 0xE28ADC
	// RVA: 0x1C825D4 Offset: 0x1C825D4 VA: 0x1C825D4
	public void remove_OnBeginStep(ObiSolver.SolverStepCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28AEC Offset: 0xE28AEC VA: 0xE28AEC
	// RVA: 0x1C82678 Offset: 0x1C82678 VA: 0x1C82678
	public void add_OnSubstep(ObiSolver.SolverStepCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28AFC Offset: 0xE28AFC VA: 0xE28AFC
	// RVA: 0x1C8271C Offset: 0x1C8271C VA: 0x1C8271C
	public void remove_OnSubstep(ObiSolver.SolverStepCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28B0C Offset: 0xE28B0C VA: 0xE28B0C
	// RVA: 0x1C827C0 Offset: 0x1C827C0 VA: 0x1C827C0
	public void add_OnEndStep(ObiSolver.SolverCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28B1C Offset: 0xE28B1C VA: 0xE28B1C
	// RVA: 0x1C82864 Offset: 0x1C82864 VA: 0x1C82864
	public void remove_OnEndStep(ObiSolver.SolverCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28B2C Offset: 0xE28B2C VA: 0xE28B2C
	// RVA: 0x1C82908 Offset: 0x1C82908 VA: 0x1C82908
	public void add_OnInterpolate(ObiSolver.SolverCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28B3C Offset: 0xE28B3C VA: 0xE28B3C
	// RVA: 0x1C829AC Offset: 0x1C829AC VA: 0x1C829AC
	public void remove_OnInterpolate(ObiSolver.SolverCallback value) { }

	// RVA: 0x1C82A50 Offset: 0x1C82A50 VA: 0x1C82A50
	public ISolverImpl get_implementation() { }

	// RVA: 0x1C82A58 Offset: 0x1C82A58 VA: 0x1C82A58
	public bool get_initialized() { }

	// RVA: 0x1C82A68 Offset: 0x1C82A68 VA: 0x1C82A68
	public IObiBackend get_simulationBackend() { }

	// RVA: 0x1C82A70 Offset: 0x1C82A70 VA: 0x1C82A70
	public void set_backendType(ObiSolver.BackendType value) { }

	// RVA: 0x1C82C78 Offset: 0x1C82C78 VA: 0x1C82C78
	public ObiSolver.BackendType get_backendType() { }

	// RVA: 0x1C82C80 Offset: 0x1C82C80 VA: 0x1C82C80
	public Bounds get_Bounds() { }

	// RVA: 0x1C82C94 Offset: 0x1C82C94 VA: 0x1C82C94
	public bool get_IsVisible() { }

	// RVA: 0x1C82C9C Offset: 0x1C82C9C VA: 0x1C82C9C
	public float get_maxScale() { }

	// RVA: 0x1C82CA4 Offset: 0x1C82CA4 VA: 0x1C82CA4
	public int get_AllocParticleCount() { }

	// RVA: 0x1C7F880 Offset: 0x1C7F880 VA: 0x1C7F880
	public ObiSolver.ParticleInActor[] get_particleToActor() { }

	// RVA: 0x1C82DD4 Offset: 0x1C82DD4 VA: 0x1C82DD4
	public ObiNativeVector4List get_rigidbodyLinearDeltas() { }

	// RVA: 0x1C82E44 Offset: 0x1C82E44 VA: 0x1C82E44
	public ObiNativeVector4List get_rigidbodyAngularDeltas() { }

	// RVA: 0x1C82EB4 Offset: 0x1C82EB4 VA: 0x1C82EB4
	public Color[] get_colors() { }

	// RVA: 0x1C82FC8 Offset: 0x1C82FC8 VA: 0x1C82FC8
	public ObiNativeInt4List get_cellCoords() { }

	// RVA: 0x1C78544 Offset: 0x1C78544 VA: 0x1C78544
	public ObiNativeVector4List get_positions() { }

	// RVA: 0x1C830B8 Offset: 0x1C830B8 VA: 0x1C830B8
	public ObiNativeVector4List get_restPositions() { }

	// RVA: 0x1C83184 Offset: 0x1C83184 VA: 0x1C83184
	public ObiNativeVector4List get_prevPositions() { }

	// RVA: 0x1C78EE4 Offset: 0x1C78EE4 VA: 0x1C78EE4
	public ObiNativeVector4List get_startPositions() { }

	// RVA: 0x1C7A5A4 Offset: 0x1C7A5A4 VA: 0x1C7A5A4
	public ObiNativeVector4List get_renderablePositions() { }

	// RVA: 0x1C78610 Offset: 0x1C78610 VA: 0x1C78610
	public ObiNativeQuaternionList get_orientations() { }

	// RVA: 0x1C83250 Offset: 0x1C83250 VA: 0x1C83250
	public ObiNativeQuaternionList get_restOrientations() { }

	// RVA: 0x1C83320 Offset: 0x1C83320 VA: 0x1C83320
	public ObiNativeQuaternionList get_prevOrientations() { }

	// RVA: 0x1C7907C Offset: 0x1C7907C VA: 0x1C7907C
	public ObiNativeQuaternionList get_startOrientations() { }

	// RVA: 0x1C833F0 Offset: 0x1C833F0 VA: 0x1C833F0
	public ObiNativeQuaternionList get_renderableOrientations() { }

	// RVA: 0x1C78E18 Offset: 0x1C78E18 VA: 0x1C78E18
	public ObiNativeVector4List get_velocities() { }

	// RVA: 0x1C78FB0 Offset: 0x1C78FB0 VA: 0x1C78FB0
	public ObiNativeVector4List get_angularVelocities() { }

	// RVA: 0x1C78AA0 Offset: 0x1C78AA0 VA: 0x1C78AA0
	public ObiNativeFloatList get_invMasses() { }

	// RVA: 0x1C78B70 Offset: 0x1C78B70 VA: 0x1C78B70
	public ObiNativeFloatList get_invRotationalMasses() { }

	// RVA: 0x1C834C0 Offset: 0x1C834C0 VA: 0x1C834C0
	public ObiNativeVector4List get_invInertiaTensors() { }

	// RVA: 0x1C797A8 Offset: 0x1C797A8 VA: 0x1C797A8
	public ObiNativeVector4List get_externalForces() { }

	// RVA: 0x1C8358C Offset: 0x1C8358C VA: 0x1C8358C
	public ObiNativeVector4List get_externalTorques() { }

	// RVA: 0x1C83658 Offset: 0x1C83658 VA: 0x1C83658
	public ObiNativeVector4List get_wind() { }

	// RVA: 0x1C83724 Offset: 0x1C83724 VA: 0x1C83724
	public ObiNativeVector4List get_positionDeltas() { }

	// RVA: 0x1C837F0 Offset: 0x1C837F0 VA: 0x1C837F0
	public ObiNativeQuaternionList get_orientationDeltas() { }

	// RVA: 0x1C838F0 Offset: 0x1C838F0 VA: 0x1C838F0
	public ObiNativeIntList get_positionConstraintCounts() { }

	// RVA: 0x1C839C0 Offset: 0x1C839C0 VA: 0x1C839C0
	public ObiNativeIntList get_orientationConstraintCounts() { }

	// RVA: 0x1C83A90 Offset: 0x1C83A90 VA: 0x1C83A90
	public ObiNativeIntList get_collisionMaterials() { }

	// RVA: 0x1C83B60 Offset: 0x1C83B60 VA: 0x1C83B60
	public ObiNativeIntList get_phases() { }

	// RVA: 0x1C83C30 Offset: 0x1C83C30 VA: 0x1C83C30
	public ObiNativeVector4List get_anisotropies() { }

	// RVA: 0x1C7A670 Offset: 0x1C7A670 VA: 0x1C7A670
	public ObiNativeVector4List get_principalRadii() { }

	// RVA: 0x1C83D00 Offset: 0x1C83D00 VA: 0x1C83D00
	public ObiNativeVector4List get_normals() { }

	// RVA: 0x1C83DCC Offset: 0x1C83DCC VA: 0x1C83DCC
	public ObiNativeVector4List get_vorticities() { }

	// RVA: 0x1C83E98 Offset: 0x1C83E98 VA: 0x1C83E98
	public ObiNativeVector4List get_fluidData() { }

	// RVA: 0x1C83F64 Offset: 0x1C83F64 VA: 0x1C83F64
	public ObiNativeVector4List get_userData() { }

	// RVA: 0x1C84030 Offset: 0x1C84030 VA: 0x1C84030
	public ObiNativeFloatList get_smoothingRadii() { }

	// RVA: 0x1C84100 Offset: 0x1C84100 VA: 0x1C84100
	public ObiNativeFloatList get_buoyancies() { }

	// RVA: 0x1C841D0 Offset: 0x1C841D0 VA: 0x1C841D0
	public ObiNativeFloatList get_restDensities() { }

	// RVA: 0x1C842A0 Offset: 0x1C842A0 VA: 0x1C842A0
	public ObiNativeFloatList get_viscosities() { }

	// RVA: 0x1C84370 Offset: 0x1C84370 VA: 0x1C84370
	public ObiNativeFloatList get_surfaceTension() { }

	// RVA: 0x1C84440 Offset: 0x1C84440 VA: 0x1C84440
	public ObiNativeFloatList get_vortConfinement() { }

	// RVA: 0x1C84510 Offset: 0x1C84510 VA: 0x1C84510
	public ObiNativeFloatList get_atmosphericDrag() { }

	// RVA: 0x1C845E0 Offset: 0x1C845E0 VA: 0x1C845E0
	public ObiNativeFloatList get_atmosphericPressure() { }

	// RVA: 0x1C846B0 Offset: 0x1C846B0 VA: 0x1C846B0
	public ObiNativeFloatList get_diffusion() { }

	// RVA: 0x1C84780 Offset: 0x1C84780 VA: 0x1C84780
	private void Update() { }

	// RVA: 0x1C84890 Offset: 0x1C84890 VA: 0x1C84890
	private void OnDestroy() { }

	// RVA: 0x1C84B6C Offset: 0x1C84B6C VA: 0x1C84B6C
	private void CreateBackend() { }

	// RVA: 0x1C84BCC Offset: 0x1C84BCC VA: 0x1C84BCC
	public void Initialize() { }

	// RVA: 0x1C84A80 Offset: 0x1C84A80 VA: 0x1C84A80
	public void Teardown() { }

	// RVA: 0x1C82A88 Offset: 0x1C82A88 VA: 0x1C82A88
	public void UpdateBackend() { }

	// RVA: 0x1C85C54 Offset: 0x1C85C54 VA: 0x1C85C54
	private void FreeRigidbodyArrays() { }

	// RVA: 0x1C85CD4 Offset: 0x1C85CD4 VA: 0x1C85CD4
	public void EnsureRigidbodyArraysCapacity(int count) { }

	// RVA: 0x1C858A8 Offset: 0x1C858A8 VA: 0x1C858A8
	private void FreeParticleArrays() { }

	// RVA: 0x1C85E20 Offset: 0x1C85E20 VA: 0x1C85E20
	private void EnsureParticleArraysCapacity(int count) { }

	// RVA: 0x1C867BC Offset: 0x1C867BC VA: 0x1C867BC
	private void AllocateParticles(ObiActor actor, int[] particleIndices) { }

	// RVA: 0x1C869B4 Offset: 0x1C869B4 VA: 0x1C869B4
	public bool AddActor(ObiActor actor) { }

	// RVA: 0x1C84908 Offset: 0x1C84908 VA: 0x1C84908
	public bool RemoveActor(ObiActor actor) { }

	// RVA: 0x1C85024 Offset: 0x1C85024 VA: 0x1C85024
	public void UpdateParameters() { }

	// RVA: 0x1C86ED0 Offset: 0x1C86ED0 VA: 0x1C86ED0
	public Oni.ConstraintParameters GetConstraintParameters(Oni.ConstraintType constraintType) { }

	// RVA: 0x1C86FF4 Offset: 0x1C86FF4 VA: 0x1C86FF4
	public void PushActiveParticles() { }

	// RVA: 0x1C871A0 Offset: 0x1C871A0 VA: 0x1C871A0
	private void UpdateVisibility() { }

	// RVA: 0x1C84E5C Offset: 0x1C84E5C VA: 0x1C84E5C
	private void InitializeTransformFrame() { }

	// RVA: 0x1C879A8 Offset: 0x1C879A8 VA: 0x1C879A8
	public void UpdateTransformFrame(float dt) { }

	// RVA: 0x1C87C04 Offset: 0x1C87C04 VA: 0x1C87C04
	public IObiJobHandle BeginStep(float stepTime) { }

	// RVA: 0x1C8824C Offset: 0x1C8824C VA: 0x1C8824C
	public IObiJobHandle Substep(float substepTime) { }

	// RVA: 0x1C88420 Offset: 0x1C88420 VA: 0x1C88420
	public void EndStep() { }

	// RVA: 0x1C88C34 Offset: 0x1C88C34 VA: 0x1C88C34
	public void Interpolate(float stepTime, float unsimulatedTime) { }

	// RVA: 0x1C88EB0 Offset: 0x1C88EB0 VA: 0x1C88EB0
	public void .ctor() { }

	// RVA: 0x1C8935C Offset: 0x1C8935C VA: 0x1C8935C
	private static void .cctor() { }
}

// Namespace: 
