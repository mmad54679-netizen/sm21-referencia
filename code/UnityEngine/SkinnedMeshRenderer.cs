// namespace: UnityEngine
// kind: class
// source: dump.cs lines 267814-267877

public class SkinnedMeshRenderer : Renderer // TypeDefIndex: 3901
{
	// Properties
	public SkinQuality quality { get; set; }
	public Transform rootBone { get; }
	public Transform[] bones { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE410 Offset: 0xDBE410 VA: 0xDBE410
	public Mesh sharedMesh { get; set; }
	public Bounds localBounds { get; set; }

	// Methods

	// RVA: 0x23030EC Offset: 0x23030EC VA: 0x23030EC
	public SkinQuality get_quality() { }

	// RVA: 0x230312C Offset: 0x230312C VA: 0x230312C
	public void set_quality(SkinQuality value) { }

	// RVA: 0x230317C Offset: 0x230317C VA: 0x230317C
	public Transform get_rootBone() { }

	// RVA: 0x23031BC Offset: 0x23031BC VA: 0x23031BC
	public Transform[] get_bones() { }

	// RVA: 0x23031FC Offset: 0x23031FC VA: 0x23031FC
	public void set_bones(Transform[] value) { }

	// RVA: 0x230324C Offset: 0x230324C VA: 0x230324C
	public Mesh get_sharedMesh() { }

	// RVA: 0x230328C Offset: 0x230328C VA: 0x230328C
	public void set_sharedMesh(Mesh value) { }

	// RVA: 0x23032DC Offset: 0x23032DC VA: 0x23032DC
	public float GetBlendShapeWeight(int index) { }

	// RVA: 0x230332C Offset: 0x230332C VA: 0x230332C
	public void SetBlendShapeWeight(int index, float value) { }

	// RVA: 0x230338C Offset: 0x230338C VA: 0x230338C
	public void BakeMesh(Mesh mesh) { }

	[FreeFunctionAttribute] // RVA: 0xDB6918 Offset: 0xDB6918 VA: 0xDB6918
	// RVA: 0x23033DC Offset: 0x23033DC VA: 0x23033DC
	private Bounds GetLocalAABB() { }

	// RVA: 0x2303498 Offset: 0x2303498 VA: 0x2303498
	private void SetLocalAABB(Bounds b) { }

	// RVA: 0x2303538 Offset: 0x2303538 VA: 0x2303538
	public Bounds get_localBounds() { }

	// RVA: 0x23035B8 Offset: 0x23035B8 VA: 0x23035B8
	public void set_localBounds(Bounds value) { }

	// RVA: 0x2303448 Offset: 0x2303448 VA: 0x2303448
	private void GetLocalAABB_Injected(out Bounds ret) { }

	// RVA: 0x23034E8 Offset: 0x23034E8 VA: 0x23034E8
	private void SetLocalAABB_Injected(ref Bounds b) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAE3C0 Offset: 0xDAE3C0 VA: 0xDAE3C0
