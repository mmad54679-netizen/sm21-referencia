// namespace: Obi
// kind: class
// source: dump.cs lines 405256-405375

public class NullSolverImpl : ISolverImpl // TypeDefIndex: 7484
{
	// Methods

	// RVA: 0x1E0110C Offset: 0x1E0110C VA: 0x1E0110C Slot: 4
	public void Destroy() { }

	// RVA: 0x1E01110 Offset: 0x1E01110 VA: 0x1E01110 Slot: 5
	public void InitializeFrame(Vector4 translation, Vector4 scale, Quaternion rotation) { }

	// RVA: 0x1E01114 Offset: 0x1E01114 VA: 0x1E01114 Slot: 6
	public void UpdateFrame(Vector4 translation, Vector4 scale, Quaternion rotation, float deltaTime) { }

	// RVA: 0x1E01118 Offset: 0x1E01118 VA: 0x1E01118 Slot: 7
	public void ApplyFrame(float worldLinearInertiaScale, float worldAngularInertiaScale, float deltaTime) { }

	// RVA: 0x1E0111C Offset: 0x1E0111C VA: 0x1E0111C Slot: 33
	public int GetDeformableTriangleCount() { }

	// RVA: 0x1E01124 Offset: 0x1E01124 VA: 0x1E01124 Slot: 34
	public void SetDeformableTriangles(int[] indices, int num, int destOffset) { }

	// RVA: 0x1E01128 Offset: 0x1E01128 VA: 0x1E01128 Slot: 35
	public int RemoveDeformableTriangles(int num, int sourceOffset) { }

	// RVA: 0x1E01130 Offset: 0x1E01130 VA: 0x1E01130 Slot: 8
	public void ParticleCountChanged(ObiSolver solver) { }

	// RVA: 0x1E01134 Offset: 0x1E01134 VA: 0x1E01134 Slot: 9
	public void ParticleCapacityChanged(ObiSolver solver) { }

	// RVA: 0x1E01138 Offset: 0x1E01138 VA: 0x1E01138 Slot: 12
	public void SetRigidbodyArrays(ObiSolver solver) { }

	// RVA: 0x1E0113C Offset: 0x1E0113C VA: 0x1E0113C Slot: 10
	public void SetActiveParticles(int[] indices, int num) { }

	// RVA: 0x1E01140 Offset: 0x1E01140 VA: 0x1E01140 Slot: 38
	public void ResetForces() { }

	// RVA: 0x1E01144 Offset: 0x1E01144 VA: 0x1E01144 Slot: 37
	public void GetBounds(ref Vector3 min, ref Vector3 max) { }

	// RVA: 0x1E01148 Offset: 0x1E01148 VA: 0x1E01148 Slot: 36
	public void SetParameters(Oni.SolverParameters parameters) { }

	// RVA: 0x1E0114C Offset: 0x1E0114C VA: 0x1E0114C Slot: 26
	public int GetConstraintCount(Oni.ConstraintType type) { }

	// RVA: 0x1E01154 Offset: 0x1E01154 VA: 0x1E01154 Slot: 27
	public void GetCollisionContacts(Oni.Contact[] contacts, int count) { }

	// RVA: 0x1E01158 Offset: 0x1E01158 VA: 0x1E01158 Slot: 28
	public void GetParticleCollisionContacts(Oni.Contact[] contacts, int count) { }

	// RVA: 0x1E0115C Offset: 0x1E0115C VA: 0x1E0115C Slot: 29
	public void SetConstraintGroupParameters(Oni.ConstraintType type, ref Oni.ConstraintParameters parameters) { }

	// RVA: 0x1E01160 Offset: 0x1E01160 VA: 0x1E01160 Slot: 13
	public IConstraintsImpl<IDistanceConstraintsBatchImpl> CreateDistanceConstraints() { }

	// RVA: 0x1E01168 Offset: 0x1E01168 VA: 0x1E01168 Slot: 14
	public IConstraintsImpl<IBendConstraintsBatchImpl> CreateBendConstraints() { }

	// RVA: 0x1E01170 Offset: 0x1E01170 VA: 0x1E01170 Slot: 15
	public IConstraintsImpl<IVolumeConstraintsBatchImpl> CreateVolumeConstraints() { }

	// RVA: 0x1E01178 Offset: 0x1E01178 VA: 0x1E01178 Slot: 16
	public IConstraintsImpl<IAerodynamicConstraintsBatchImpl> CreateAerodynamicConstraints() { }

	// RVA: 0x1E01180 Offset: 0x1E01180 VA: 0x1E01180 Slot: 17
	public IConstraintsImpl<IStretchShearConstraintsBatchImpl> CreateStretchShearConstraints() { }

	// RVA: 0x1E01188 Offset: 0x1E01188 VA: 0x1E01188 Slot: 18
	public IConstraintsImpl<IBendTwistConstraintsBatchImpl> CreateBendTwistConstraints() { }

	// RVA: 0x1E01190 Offset: 0x1E01190 VA: 0x1E01190 Slot: 19
	public IConstraintsImpl<IChainConstraintsBatchImpl> CreateChainConstraints() { }

	// RVA: 0x1E01198 Offset: 0x1E01198 VA: 0x1E01198 Slot: 20
	public IConstraintsImpl<ITetherConstraintsBatchImpl> CreateTetherConstraints() { }

	// RVA: 0x1E011A0 Offset: 0x1E011A0 VA: 0x1E011A0 Slot: 21
	public IConstraintsImpl<IStitchConstraintsBatchImpl> CreateStitchConstraints() { }

	// RVA: 0x1E011A8 Offset: 0x1E011A8 VA: 0x1E011A8 Slot: 22
	public IConstraintsImpl<ISkinConstraintsBatchImpl> CreateSkinConstraints() { }

	// RVA: 0x1E011B0 Offset: 0x1E011B0 VA: 0x1E011B0 Slot: 23
	public IConstraintsImpl<IShapeMatchingConstraintsBatchImpl> CreateShapeMatchingConstraints() { }

	// RVA: 0x1E011B8 Offset: 0x1E011B8 VA: 0x1E011B8 Slot: 24
	public IConstraintsImpl<IPinConstraintsBatchImpl> CreatePinConstraints() { }

	// RVA: 0x1E011C0 Offset: 0x1E011C0 VA: 0x1E011C0 Slot: 25
	public void DestroyConstraintsGroup(IConstraints group) { }

	// RVA: 0x1E011C4 Offset: 0x1E011C4 VA: 0x1E011C4 Slot: 30
	public IObiJobHandle CollisionDetection(float stepTime) { }

	// RVA: 0x1E011CC Offset: 0x1E011CC VA: 0x1E011CC Slot: 31
	public IObiJobHandle Substep(float substepTime) { }

	// RVA: 0x1E011D4 Offset: 0x1E011D4 VA: 0x1E011D4 Slot: 32
	public void ApplyInterpolation(ObiNativeVector4List startPositions, ObiNativeQuaternionList startOrientations, float stepTime, float unsimulatedTime) { }

	// RVA: 0x1E011D8 Offset: 0x1E011D8 VA: 0x1E011D8 Slot: 11
	public void InterpolateDiffuseProperties(ObiNativeVector4List properties, ObiNativeVector4List diffusePositions, ObiNativeVector4List diffuseProperties, ObiNativeIntList neighbourCount, int diffuseCount) { }

	// RVA: 0x1E011DC Offset: 0x1E011DC VA: 0x1E011DC Slot: 39
	public int GetParticleGridSize() { }

	// RVA: 0x1E011E4 Offset: 0x1E011E4 VA: 0x1E011E4 Slot: 40
	public void GetParticleGrid(ObiNativeAabbList cells) { }

	// RVA: 0x1E010F8 Offset: 0x1E010F8 VA: 0x1E010F8
	public void .ctor() { }
}

// Namespace: Obi
