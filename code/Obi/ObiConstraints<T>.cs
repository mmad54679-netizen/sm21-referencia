// namespace: Obi
// kind: class
// source: dump.cs lines 406639-406951

public abstract class ObiConstraints<T> : IObiConstraints // TypeDefIndex: 7511
{
	// Fields
	protected ObiActor actor; // 0x0
	protected ObiConstraints<T> source; // 0x0
	protected bool inSolver; // 0x0
	[HideInInspector] // RVA: 0xE27204 Offset: 0xE27204 VA: 0xE27204
	public List<T> batches; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(ObiActor actor, ObiConstraints<T> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x205801C Offset: 0x205801C VA: 0x205801C
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>..ctor
	|-ObiConstraints<ObiBendConstraintsBatch>..ctor
	|-ObiConstraints<ObiBendTwistConstraintsBatch>..ctor
	|-ObiConstraints<ObiChainConstraintsBatch>..ctor
	|-ObiConstraints<ObiDistanceConstraintsBatch>..ctor
	|-ObiConstraints<ObiPinConstraintsBatch>..ctor
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>..ctor
	|-ObiConstraints<ObiSkinConstraintsBatch>..ctor
	|-ObiConstraints<ObiStretchShearConstraintsBatch>..ctor
	|-ObiConstraints<ObiTetherConstraintsBatch>..ctor
	|-ObiConstraints<ObiVolumeConstraintsBatch>..ctor
	|-ObiConstraints<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public abstract IObiConstraints Clone(ObiActor actor);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-ObiConstraints<object>.Clone
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public virtual void CreateImplementation() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058328 Offset: 0x2058328 VA: 0x2058328
	|-ObiConstraints<object>.CreateImplementation
	*/

	// RVA: -1 Offset: -1 Slot: 18
	public virtual void DestroyImplementation() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x205832C Offset: 0x205832C VA: 0x205832C
	|-ObiConstraints<object>.DestroyImplementation
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public ObiActor GetActor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058330 Offset: 0x2058330 VA: 0x2058330
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.GetActor
	|-ObiConstraints<ObiBendConstraintsBatch>.GetActor
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.GetActor
	|-ObiConstraints<ObiChainConstraintsBatch>.GetActor
	|-ObiConstraints<ObiDistanceConstraintsBatch>.GetActor
	|-ObiConstraints<ObiPinConstraintsBatch>.GetActor
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.GetActor
	|-ObiConstraints<ObiSkinConstraintsBatch>.GetActor
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.GetActor
	|-ObiConstraints<ObiTetherConstraintsBatch>.GetActor
	|-ObiConstraints<ObiVolumeConstraintsBatch>.GetActor
	|-ObiConstraints<object>.GetActor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public IObiConstraintsBatch GetBatch(int i) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058338 Offset: 0x2058338 VA: 0x2058338
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiBendConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiChainConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiDistanceConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiPinConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiSkinConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiTetherConstraintsBatch>.GetBatch
	|-ObiConstraints<ObiVolumeConstraintsBatch>.GetBatch
	|-ObiConstraints<object>.GetBatch
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public int GetBatchCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058360 Offset: 0x2058360 VA: 0x2058360
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiBendConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiChainConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiDistanceConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiPinConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiSkinConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiTetherConstraintsBatch>.GetBatchCount
	|-ObiConstraints<ObiVolumeConstraintsBatch>.GetBatchCount
	|-ObiConstraints<object>.GetBatchCount
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public int GetConstraintCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058380 Offset: 0x2058380 VA: 0x2058380
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiBendConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiChainConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiDistanceConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiPinConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiSkinConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiTetherConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<ObiVolumeConstraintsBatch>.GetConstraintCount
	|-ObiConstraints<object>.GetConstraintCount
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public int GetActiveConstraintCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058590 Offset: 0x2058590 VA: 0x2058590
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiBendConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiChainConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiDistanceConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiPinConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiSkinConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiTetherConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<ObiVolumeConstraintsBatch>.GetActiveConstraintCount
	|-ObiConstraints<object>.GetActiveConstraintCount
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void DeactivateAllConstraints() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20587A4 Offset: 0x20587A4 VA: 0x20587A4
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiBendConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiChainConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiDistanceConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiPinConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiSkinConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiTetherConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<ObiVolumeConstraintsBatch>.DeactivateAllConstraints
	|-ObiConstraints<object>.DeactivateAllConstraints
	*/

	// RVA: -1 Offset: -1
	public T GetFirstBatch() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20589A4 Offset: 0x20589A4 VA: 0x20589A4
	|-ObiConstraints<object>.GetFirstBatch
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public Nullable<Oni.ConstraintType> GetConstraintType() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058A18 Offset: 0x2058A18 VA: 0x2058A18
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiBendConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiChainConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiDistanceConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiPinConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiSkinConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiTetherConstraintsBatch>.GetConstraintType
	|-ObiConstraints<ObiVolumeConstraintsBatch>.GetConstraintType
	|-ObiConstraints<object>.GetConstraintType
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058B48 Offset: 0x2058B48 VA: 0x2058B48
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.Clear
	|-ObiConstraints<ObiBendConstraintsBatch>.Clear
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.Clear
	|-ObiConstraints<ObiChainConstraintsBatch>.Clear
	|-ObiConstraints<ObiDistanceConstraintsBatch>.Clear
	|-ObiConstraints<ObiPinConstraintsBatch>.Clear
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.Clear
	|-ObiConstraints<ObiSkinConstraintsBatch>.Clear
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.Clear
	|-ObiConstraints<ObiTetherConstraintsBatch>.Clear
	|-ObiConstraints<ObiVolumeConstraintsBatch>.Clear
	|-ObiConstraints<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public virtual T CreateBatch(T source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058BA8 Offset: 0x2058BA8 VA: 0x2058BA8
	|-ObiConstraints<object>.CreateBatch
	*/

	// RVA: -1 Offset: -1
	public void AddBatch(T batch) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058BB0 Offset: 0x2058BB0 VA: 0x2058BB0
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.AddBatch
	|-ObiConstraints<ObiBendConstraintsBatch>.AddBatch
	|-ObiConstraints<ObiDistanceConstraintsBatch>.AddBatch
	|-ObiConstraints<ObiPinConstraintsBatch>.AddBatch
	|-ObiConstraints<ObiSkinConstraintsBatch>.AddBatch
	|-ObiConstraints<ObiTetherConstraintsBatch>.AddBatch
	|-ObiConstraints<ObiVolumeConstraintsBatch>.AddBatch
	|-ObiConstraints<object>.AddBatch
	*/

	// RVA: -1 Offset: -1
	public bool RemoveBatch(T batch) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058BE0 Offset: 0x2058BE0 VA: 0x2058BE0
	|-ObiConstraints<ObiPinConstraintsBatch>.RemoveBatch
	|-ObiConstraints<object>.RemoveBatch
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public bool AddToSolver() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058C08 Offset: 0x2058C08 VA: 0x2058C08
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiBendConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiChainConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiDistanceConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiPinConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiSkinConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiTetherConstraintsBatch>.AddToSolver
	|-ObiConstraints<ObiVolumeConstraintsBatch>.AddToSolver
	|-ObiConstraints<object>.AddToSolver
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool RemoveFromSolver() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2058F08 Offset: 0x2058F08 VA: 0x2058F08
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiBendConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiChainConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiDistanceConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiPinConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiSkinConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiTetherConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<ObiVolumeConstraintsBatch>.RemoveFromSolver
	|-ObiConstraints<object>.RemoveFromSolver
	*/

	// RVA: -1 Offset: -1
	private void GenerateBatchDependencies() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20591B8 Offset: 0x20591B8 VA: 0x20591B8
	|-ObiConstraints<object>.GenerateBatchDependencies
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void SetEnabled(bool enabled) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20593CC Offset: 0x20593CC VA: 0x20593CC
	|-ObiConstraints<ObiAerodynamicConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiBendConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiBendTwistConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiChainConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiDistanceConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiPinConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiShapeMatchingConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiSkinConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiStretchShearConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiTetherConstraintsBatch>.SetEnabled
	|-ObiConstraints<ObiVolumeConstraintsBatch>.SetEnabled
	|-ObiConstraints<object>.SetEnabled
	*/
}

// Namespace: Obi
