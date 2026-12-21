// namespace: Obi
// kind: interface
// source: dump.cs lines 405076-405084

public interface IStretchShearConstraintsBatchImpl : IConstraintsBatchImpl // TypeDefIndex: 7477
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void SetStretchShearConstraints(ObiNativeIntList particleIndices, ObiNativeIntList orientationIndices, ObiNativeFloatList restLengths, ObiNativeQuaternionList restOrientations, ObiNativeVector3List stiffnesses, ObiNativeFloatList lambdas, int count);
}

// Namespace: Obi
