// namespace: Obi
// kind: class
// source: dump.cs lines 407794-407888

public class ObiColliderWorld // TypeDefIndex: 7538
{
	// Fields
	public List<IColliderWorldImpl> implementations; // 0x10
	public List<ObiColliderHandle> colliderHandles; // 0x18
	public ObiNativeColliderShapeList colliderShapes; // 0x20
	public ObiNativeAabbList colliderAabbs; // 0x28
	public ObiNativeAffineTransformList colliderTransforms; // 0x30
	public List<ObiCollisionMaterialHandle> materialHandles; // 0x38
	public ObiNativeCollisionMaterialList collisionMaterials; // 0x40
	public List<ObiRigidbodyHandle> rigidbodyHandles; // 0x48
	public ObiNativeRigidbodyList rigidbodies; // 0x50
	public ObiTriangleMeshContainer triangleMeshContainer; // 0x58
	public ObiEdgeMeshContainer edgeMeshContainer; // 0x60
	public ObiDistanceFieldContainer distanceFieldContainer; // 0x68
	public ObiHeightFieldContainer heightFieldContainer; // 0x70
	private static ObiColliderWorld instance; // 0x0

	// Methods

	// RVA: 0x19876FC Offset: 0x19876FC VA: 0x19876FC
	public static ObiColliderWorld GetInstance() { }

	// RVA: 0x199314C Offset: 0x199314C VA: 0x199314C
	private void Initialize() { }

	// RVA: 0x1993908 Offset: 0x1993908 VA: 0x1993908
	private void Destroy() { }

	// RVA: 0x1993F60 Offset: 0x1993F60 VA: 0x1993F60
	private void DestroyIfUnused() { }

	// RVA: 0x1993FF4 Offset: 0x1993FF4 VA: 0x1993FF4
	public void RegisterImplementation(IColliderWorldImpl impl) { }

	// RVA: 0x199408C Offset: 0x199408C VA: 0x199408C
	public void UnregisterImplementation(IColliderWorldImpl impl) { }

	// RVA: 0x1992CB4 Offset: 0x1992CB4 VA: 0x1992CB4
	public ObiColliderHandle CreateCollider() { }

	// RVA: 0x19940FC Offset: 0x19940FC VA: 0x19940FC
	public ObiRigidbodyHandle CreateRigidbody() { }

	// RVA: 0x19941E0 Offset: 0x19941E0 VA: 0x19941E0
	public ObiCollisionMaterialHandle CreateCollisionMaterial() { }

	// RVA: 0x1994308 Offset: 0x1994308 VA: 0x1994308
	public ObiTriangleMeshHandle GetOrCreateTriangleMesh(Mesh mesh) { }

	// RVA: 0x1994324 Offset: 0x1994324 VA: 0x1994324
	public void DestroyTriangleMesh(ObiTriangleMeshHandle meshHandle) { }

	// RVA: 0x1994340 Offset: 0x1994340 VA: 0x1994340
	public ObiEdgeMeshHandle GetOrCreateEdgeMesh(EdgeCollider2D collider) { }

	// RVA: 0x19947C8 Offset: 0x19947C8 VA: 0x19947C8
	public void DestroyEdgeMesh(ObiEdgeMeshHandle meshHandle) { }

	// RVA: 0x1994AAC Offset: 0x1994AAC VA: 0x1994AAC
	public ObiDistanceFieldHandle GetOrCreateDistanceField(ObiDistanceField df) { }

	// RVA: 0x1994C00 Offset: 0x1994C00 VA: 0x1994C00
	public void DestroyDistanceField(ObiDistanceFieldHandle dfHandle) { }

	// RVA: 0x1994E78 Offset: 0x1994E78 VA: 0x1994E78
	public ObiHeightFieldHandle GetOrCreateHeightField(TerrainData hf) { }

	// RVA: 0x19950CC Offset: 0x19950CC VA: 0x19950CC
	public void DestroyHeightField(ObiHeightFieldHandle hfHandle) { }

	// RVA: 0x1992DEC Offset: 0x1992DEC VA: 0x1992DEC
	public void DestroyCollider(ObiColliderHandle handle) { }

	// RVA: 0x1995344 Offset: 0x1995344 VA: 0x1995344
	public void DestroyRigidbody(ObiRigidbodyHandle handle) { }

	// RVA: 0x19954D4 Offset: 0x19954D4 VA: 0x19954D4
	public void DestroyCollisionMaterial(ObiCollisionMaterialHandle handle) { }

	// RVA: 0x1995664 Offset: 0x1995664 VA: 0x1995664
	public void UpdateWorld() { }

	// RVA: 0x1995C54 Offset: 0x1995C54 VA: 0x1995C54
	public void UpdateRigidbodies(List<ObiSolver> solvers) { }

	// RVA: 0x1995E6C Offset: 0x1995E6C VA: 0x1995E6C
	public void UpdateRigidbodyVelocities(List<ObiSolver> solvers) { }

	// RVA: 0x1993144 Offset: 0x1993144 VA: 0x1993144
	public void .ctor() { }
}

// Namespace: Obi
[CreateAssetMenuAttribute] // RVA: 0xE25C80 Offset: 0xE25C80 VA: 0xE25C80
