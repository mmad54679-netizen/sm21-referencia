// namespace: Obi
// kind: interface
// source: dump.cs lines 405124-405240

public interface ISolverImpl // TypeDefIndex: 7482
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void Destroy();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void InitializeFrame(Vector4 translation, Vector4 scale, Quaternion rotation);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void UpdateFrame(Vector4 translation, Vector4 scale, Quaternion rotation, float deltaTime);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void ApplyFrame(float worldLinearInertiaScale, float worldAngularInertiaScale, float deltaTime);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void ParticleCountChanged(ObiSolver solver);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void ParticleCapacityChanged(ObiSolver solver);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void SetActiveParticles(int[] indices, int num);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void InterpolateDiffuseProperties(ObiNativeVector4List properties, ObiNativeVector4List diffusePositions, ObiNativeVector4List diffuseProperties, ObiNativeIntList neighbourCount, int diffuseCount);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void SetRigidbodyArrays(ObiSolver solver);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract IConstraintsImpl<IDistanceConstraintsBatchImpl> CreateDistanceConstraints();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract IConstraintsImpl<IBendConstraintsBatchImpl> CreateBendConstraints();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract IConstraintsImpl<IVolumeConstraintsBatchImpl> CreateVolumeConstraints();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract IConstraintsImpl<IAerodynamicConstraintsBatchImpl> CreateAerodynamicConstraints();

	// RVA: -1 Offset: -1 Slot: 13
	public abstract IConstraintsImpl<IStretchShearConstraintsBatchImpl> CreateStretchShearConstraints();

	// RVA: -1 Offset: -1 Slot: 14
	public abstract IConstraintsImpl<IBendTwistConstraintsBatchImpl> CreateBendTwistConstraints();

	// RVA: -1 Offset: -1 Slot: 15
	public abstract IConstraintsImpl<IChainConstraintsBatchImpl> CreateChainConstraints();

	// RVA: -1 Offset: -1 Slot: 16
	public abstract IConstraintsImpl<ITetherConstraintsBatchImpl> CreateTetherConstraints();

	// RVA: -1 Offset: -1 Slot: 17
	public abstract IConstraintsImpl<IStitchConstraintsBatchImpl> CreateStitchConstraints();

	// RVA: -1 Offset: -1 Slot: 18
	public abstract IConstraintsImpl<ISkinConstraintsBatchImpl> CreateSkinConstraints();

	// RVA: -1 Offset: -1 Slot: 19
	public abstract IConstraintsImpl<IShapeMatchingConstraintsBatchImpl> CreateShapeMatchingConstraints();

	// RVA: -1 Offset: -1 Slot: 20
	public abstract IConstraintsImpl<IPinConstraintsBatchImpl> CreatePinConstraints();

	// RVA: -1 Offset: -1 Slot: 21
	public abstract void DestroyConstraintsGroup(IConstraints group);

	// RVA: -1 Offset: -1 Slot: 22
	public abstract int GetConstraintCount(Oni.ConstraintType type);

	// RVA: -1 Offset: -1 Slot: 23
	public abstract void GetCollisionContacts(Oni.Contact[] contacts, int count);

	// RVA: -1 Offset: -1 Slot: 24
	public abstract void GetParticleCollisionContacts(Oni.Contact[] contacts, int count);

	// RVA: -1 Offset: -1 Slot: 25
	public abstract void SetConstraintGroupParameters(Oni.ConstraintType type, ref Oni.ConstraintParameters parameters);

	// RVA: -1 Offset: -1 Slot: 26
	public abstract IObiJobHandle CollisionDetection(float stepTime);

	// RVA: -1 Offset: -1 Slot: 27
	public abstract IObiJobHandle Substep(float substepTime);

	// RVA: -1 Offset: -1 Slot: 28
	public abstract void ApplyInterpolation(ObiNativeVector4List startPositions, ObiNativeQuaternionList startOrientations, float stepTime, float unsimulatedTime);

	// RVA: -1 Offset: -1 Slot: 29
	public abstract int GetDeformableTriangleCount();

	// RVA: -1 Offset: -1 Slot: 30
	public abstract void SetDeformableTriangles(int[] indices, int num, int destOffset);

	// RVA: -1 Offset: -1 Slot: 31
	public abstract int RemoveDeformableTriangles(int num, int sourceOffset);

	// RVA: -1 Offset: -1 Slot: 32
	public abstract void SetParameters(Oni.SolverParameters parameters);

	// RVA: -1 Offset: -1 Slot: 33
	public abstract void GetBounds(ref Vector3 min, ref Vector3 max);

	// RVA: -1 Offset: -1 Slot: 34
	public abstract void ResetForces();

	// RVA: -1 Offset: -1 Slot: 35
	public abstract int GetParticleGridSize();

	// RVA: -1 Offset: -1 Slot: 36
	public abstract void GetParticleGrid(ObiNativeAabbList cells);
}

// Namespace: Obi
