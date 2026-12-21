// namespace: Obi
// kind: interface
// source: dump.cs lines 404857-404886

public interface IColliderWorldImpl // TypeDefIndex: 7459
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void UpdateWorld();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void SetColliders(ObiNativeColliderShapeList shapes, ObiNativeAabbList bounds, ObiNativeAffineTransformList transforms, int count);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void SetRigidbodies(ObiNativeRigidbodyList rigidbody);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void SetCollisionMaterials(ObiNativeCollisionMaterialList materials);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void SetTriangleMeshData(ObiNativeTriangleMeshHeaderList headers, ObiNativeBIHNodeList nodes, ObiNativeTriangleList triangles, ObiNativeVector3List vertices);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void SetEdgeMeshData(ObiNativeEdgeMeshHeaderList headers, ObiNativeBIHNodeList nodes, ObiNativeEdgeList triangles, ObiNativeVector2List vertices);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void SetDistanceFieldData(ObiNativeDistanceFieldHeaderList headers, ObiNativeDFNodeList nodes);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void SetHeightFieldData(ObiNativeHeightFieldHeaderList headers, ObiNativeFloatList samples);
}

// Namespace: Obi
