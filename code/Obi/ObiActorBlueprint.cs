// namespace: Obi
// kind: class
// source: dump.cs lines 406984-407177

public abstract class ObiActorBlueprint : ScriptableObject, IObiParticleCollection // TypeDefIndex: 7514
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE27214 Offset: 0xE27214 VA: 0xE27214
	private ObiActorBlueprint.BlueprintCallback OnBlueprintGenerate; // 0x18
	[HideInInspector] // RVA: 0xE27224 Offset: 0xE27224 VA: 0xE27224
	[SerializeField] // RVA: 0xE27224 Offset: 0xE27224 VA: 0xE27224
	protected bool m_Empty; // 0x20
	[HideInInspector] // RVA: 0xE2725C Offset: 0xE2725C VA: 0xE2725C
	[SerializeField] // RVA: 0xE2725C Offset: 0xE2725C VA: 0xE2725C
	protected int m_ActiveParticleCount; // 0x24
	[HideInInspector] // RVA: 0xE27294 Offset: 0xE27294 VA: 0xE27294
	[SerializeField] // RVA: 0xE27294 Offset: 0xE27294 VA: 0xE27294
	protected int m_InitialActiveParticleCount; // 0x28
	[HideInInspector] // RVA: 0xE272CC Offset: 0xE272CC VA: 0xE272CC
	[SerializeField] // RVA: 0xE272CC Offset: 0xE272CC VA: 0xE272CC
	protected Bounds _bounds; // 0x2C
	[HideInInspector] // RVA: 0xE27304 Offset: 0xE27304 VA: 0xE27304
	public Vector3[] positions; // 0x48
	[HideInInspector] // RVA: 0xE27314 Offset: 0xE27314 VA: 0xE27314
	public Vector4[] restPositions; // 0x50
	[HideInInspector] // RVA: 0xE27324 Offset: 0xE27324 VA: 0xE27324
	public Quaternion[] orientations; // 0x58
	[HideInInspector] // RVA: 0xE27334 Offset: 0xE27334 VA: 0xE27334
	public Quaternion[] restOrientations; // 0x60
	[HideInInspector] // RVA: 0xE27344 Offset: 0xE27344 VA: 0xE27344
	public Vector3[] velocities; // 0x68
	[HideInInspector] // RVA: 0xE27354 Offset: 0xE27354 VA: 0xE27354
	public Vector3[] angularVelocities; // 0x70
	[HideInInspector] // RVA: 0xE27364 Offset: 0xE27364 VA: 0xE27364
	public float[] invMasses; // 0x78
	[HideInInspector] // RVA: 0xE27374 Offset: 0xE27374 VA: 0xE27374
	public float[] invRotationalMasses; // 0x80
	[HideInInspector] // RVA: 0xE27384 Offset: 0xE27384 VA: 0xE27384
	public int[] phases; // 0x88
	[HideInInspector] // RVA: 0xE27394 Offset: 0xE27394 VA: 0xE27394
	public Vector3[] principalRadii; // 0x90
	[HideInInspector] // RVA: 0xE273A4 Offset: 0xE273A4 VA: 0xE273A4
	public Color[] colors; // 0x98
	[HideInInspector] // RVA: 0xE273B4 Offset: 0xE273B4 VA: 0xE273B4
	public ObiDistanceConstraintsData distanceConstraintsData; // 0xA0
	[HideInInspector] // RVA: 0xE273C4 Offset: 0xE273C4 VA: 0xE273C4
	public ObiBendConstraintsData bendConstraintsData; // 0xA8
	[HideInInspector] // RVA: 0xE273D4 Offset: 0xE273D4 VA: 0xE273D4
	public ObiPinConstraintsData pinConstraintsData; // 0xB0
	[HideInInspector] // RVA: 0xE273E4 Offset: 0xE273E4 VA: 0xE273E4
	public ObiSkinConstraintsData skinConstraintsData; // 0xB8
	[HideInInspector] // RVA: 0xE273F4 Offset: 0xE273F4 VA: 0xE273F4
	public ObiTetherConstraintsData tetherConstraintsData; // 0xC0
	[HideInInspector] // RVA: 0xE27404 Offset: 0xE27404 VA: 0xE27404
	public ObiStretchShearConstraintsData stretchShearConstraintsData; // 0xC8
	[HideInInspector] // RVA: 0xE27414 Offset: 0xE27414 VA: 0xE27414
	public ObiBendTwistConstraintsData bendTwistConstraintsData; // 0xD0
	[HideInInspector] // RVA: 0xE27424 Offset: 0xE27424 VA: 0xE27424
	public ObiShapeMatchingConstraintsData shapeMatchingConstraintsData; // 0xD8
	[HideInInspector] // RVA: 0xE27434 Offset: 0xE27434 VA: 0xE27434
	public ObiAerodynamicConstraintsData aerodynamicConstraintsData; // 0xE0
	[HideInInspector] // RVA: 0xE27444 Offset: 0xE27444 VA: 0xE27444
	public ObiChainConstraintsData chainConstraintsData; // 0xE8
	[HideInInspector] // RVA: 0xE27454 Offset: 0xE27454 VA: 0xE27454
	public ObiVolumeConstraintsData volumeConstraintsData; // 0xF0
	[HideInInspector] // RVA: 0xE27464 Offset: 0xE27464 VA: 0xE27464
	public List<ObiParticleGroup> groups; // 0xF8

	// Properties
	public int particleCount { get; }
	public int activeParticleCount { get; }
	public bool usesOrientedParticles { get; }
	public virtual bool usesTethers { get; }
	public bool empty { get; }
	public Bounds bounds { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE28848 Offset: 0xE28848 VA: 0xE28848
	// RVA: 0x1E024A4 Offset: 0x1E024A4 VA: 0x1E024A4
	public void add_OnBlueprintGenerate(ObiActorBlueprint.BlueprintCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28858 Offset: 0xE28858 VA: 0xE28858
	// RVA: 0x1E02548 Offset: 0x1E02548 VA: 0x1E02548
	public void remove_OnBlueprintGenerate(ObiActorBlueprint.BlueprintCallback value) { }

	// RVA: 0x1E01C5C Offset: 0x1E01C5C VA: 0x1E01C5C Slot: 4
	public int get_particleCount() { }

	// RVA: 0x1E08CE4 Offset: 0x1E08CE4 VA: 0x1E08CE4 Slot: 5
	public int get_activeParticleCount() { }

	// RVA: 0x1E08CEC Offset: 0x1E08CEC VA: 0x1E08CEC Slot: 6
	public bool get_usesOrientedParticles() { }

	// RVA: 0x1E08D2C Offset: 0x1E08D2C VA: 0x1E08D2C Slot: 13
	public virtual bool get_usesTethers() { }

	// RVA: 0x1E08D34 Offset: 0x1E08D34 VA: 0x1E08D34
	public bool IsParticleActive(int index) { }

	// RVA: 0x1E08D44 Offset: 0x1E08D44 VA: 0x1E08D44 Slot: 14
	protected virtual void SwapWithFirstInactiveParticle(int index) { }

	// RVA: 0x1E08EC8 Offset: 0x1E08EC8 VA: 0x1E08EC8
	public bool ActivateParticle(int index) { }

	// RVA: 0x1E08F18 Offset: 0x1E08F18 VA: 0x1E08F18
	public bool DeactivateParticle(int index) { }

	// RVA: 0x1E08F58 Offset: 0x1E08F58 VA: 0x1E08F58
	public bool get_empty() { }

	// RVA: 0x1E08F60 Offset: 0x1E08F60 VA: 0x1E08F60
	public void RecalculateBounds() { }

	// RVA: 0x1E090B0 Offset: 0x1E090B0 VA: 0x1E090B0
	public Bounds get_bounds() { }

	[IteratorStateMachineAttribute] // RVA: 0xE28868 Offset: 0xE28868 VA: 0xE28868
	// RVA: 0x1E070A8 Offset: 0x1E070A8 VA: 0x1E070A8
	public IEnumerable<IObiConstraints> GetConstraints() { }

	// RVA: 0x1E090FC Offset: 0x1E090FC VA: 0x1E090FC
	public IObiConstraints GetConstraintsByType(Oni.ConstraintType type) { }

	// RVA: 0x1E0917C Offset: 0x1E0917C VA: 0x1E0917C Slot: 7
	public int GetParticleRuntimeIndex(int blueprintIndex) { }

	// RVA: 0x1E09184 Offset: 0x1E09184 VA: 0x1E09184 Slot: 8
	public Vector3 GetParticlePosition(int index) { }

	// RVA: 0x1E09238 Offset: 0x1E09238 VA: 0x1E09238 Slot: 9
	public Quaternion GetParticleOrientation(int index) { }

	// RVA: 0x1E092E8 Offset: 0x1E092E8 VA: 0x1E092E8 Slot: 10
	public void GetParticleAnisotropy(int index, ref Vector4 b1, ref Vector4 b2, ref Vector4 b3) { }

	// RVA: 0x1E095F0 Offset: 0x1E095F0 VA: 0x1E095F0 Slot: 11
	public float GetParticleMaxRadius(int index) { }

	// RVA: 0x1E0963C Offset: 0x1E0963C VA: 0x1E0963C Slot: 12
	public Color GetParticleColor(int index) { }

	// RVA: 0x1E09690 Offset: 0x1E09690 VA: 0x1E09690
	public void GenerateImmediate() { }

	[IteratorStateMachineAttribute] // RVA: 0xE288CC Offset: 0xE288CC VA: 0xE288CC
	// RVA: 0x1E09750 Offset: 0x1E09750 VA: 0x1E09750
	public IEnumerator Generate() { }

	// RVA: 0x1E097EC Offset: 0x1E097EC VA: 0x1E097EC
	public ObiParticleGroup InsertNewParticleGroup(string name, int index) { }

	// RVA: 0x1E098AC Offset: 0x1E098AC VA: 0x1E098AC
	public ObiParticleGroup AppendNewParticleGroup(string name) { }

	// RVA: 0x1E09910 Offset: 0x1E09910 VA: 0x1E09910
	public bool RemoveParticleGroupAt(int index) { }

	// RVA: 0x1E09A38 Offset: 0x1E09A38 VA: 0x1E09A38
	public bool SetParticleGroupName(int index, string name) { }

	// RVA: 0x1E09AD8 Offset: 0x1E09AD8 VA: 0x1E09AD8
	public void ClearParticleGroups() { }

	// RVA: 0x1E09C00 Offset: 0x1E09C00 VA: 0x1E09C00
	private bool IsParticleSharedInConstraint(int index, List<int> particles, bool[] selected) { }

	// RVA: 0x1E09D20 Offset: 0x1E09D20 VA: 0x1E09D20
	private bool DoesParticleShareConstraints(IObiConstraints constraints, int index, List<int> particles, bool[] selected) { }

	// RVA: 0x1E09FA8 Offset: 0x1E09FA8 VA: 0x1E09FA8
	private void DeactivateConstraintsWithInactiveParticles(IObiConstraints constraints, List<int> particles) { }

	// RVA: 0x1E0A2BC Offset: 0x1E0A2BC VA: 0x1E0A2BC
	private void ParticlesSwappedInGroups(int index, int newIndex) { }

	// RVA: 0x1E0A4C0 Offset: 0x1E0A4C0 VA: 0x1E0A4C0
	public void RemoveSelectedParticles(ref bool[] selected, bool optimize = True) { }

	// RVA: 0x1E0ACBC Offset: 0x1E0ACBC VA: 0x1E0ACBC
	public void RestoreRemovedParticles() { }

	// RVA: 0x1E0B194 Offset: 0x1E0B194 VA: 0x1E0B194 Slot: 15
	public virtual void GenerateTethers(bool[] selected) { }

	// RVA: 0x1E0B198 Offset: 0x1E0B198 VA: 0x1E0B198 Slot: 16
	public virtual void ClearTethers() { }

	// RVA: -1 Offset: -1 Slot: 17
	protected abstract IEnumerator Initialize();

	// RVA: 0x1E0B19C Offset: 0x1E0B19C VA: 0x1E0B19C
	protected void .ctor() { }
}

// Namespace: 
