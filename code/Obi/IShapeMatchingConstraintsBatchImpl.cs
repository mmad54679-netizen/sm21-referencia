// namespace: Obi
// kind: interface
// source: dump.cs lines 405046-405057

public interface IShapeMatchingConstraintsBatchImpl : IConstraintsBatchImpl // TypeDefIndex: 7474
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void SetShapeMatchingConstraints(ObiNativeIntList particleIndices, ObiNativeIntList firstIndex, ObiNativeIntList numIndices, ObiNativeIntList explicitGroup, ObiNativeFloatList shapeMaterialParameters, ObiNativeVector4List restComs, ObiNativeVector4List coms, ObiNativeQuaternionList orientations, ObiNativeFloatList lambdas, int count);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void CalculateRestShapeMatching();
}

// Namespace: Obi
