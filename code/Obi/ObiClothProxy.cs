// namespace: Obi
// kind: class
// source: dump.cs lines 404197-404240

public class ObiClothProxy : MonoBehaviour // TypeDefIndex: 7446
{
	// Fields
	[SerializeField] // RVA: 0xE26DDC Offset: 0xE26DDC VA: 0xE26DDC
	[HideInInspector] // RVA: 0xE26DDC Offset: 0xE26DDC VA: 0xE26DDC
	private ObiClothRendererBase m_Master; // 0x18
	public ObiTriangleSkinMap skinMap; // 0x20
	private Mesh slaveMesh; // 0x28
	private Vector3[] slavePositions; // 0x30
	private Vector3[] slaveNormals; // 0x38
	private Vector4[] slaveTangents; // 0x40
	private MeshFilter meshFilter; // 0x48

	// Properties
	public ObiClothRendererBase master { get; set; }

	// Methods

	// RVA: 0x198FBE0 Offset: 0x198FBE0 VA: 0x198FBE0
	public void set_master(ObiClothRendererBase value) { }

	// RVA: 0x198FE88 Offset: 0x198FE88 VA: 0x198FE88
	public ObiClothRendererBase get_master() { }

	// RVA: 0x198FE90 Offset: 0x198FE90 VA: 0x198FE90
	public void OnEnable() { }

	// RVA: 0x198FF78 Offset: 0x198FF78 VA: 0x198FF78
	public void OnDisable() { }

	// RVA: 0x1990048 Offset: 0x1990048 VA: 0x1990048
	private void GetSlaveMeshIfNeeded() { }

	// RVA: 0x199017C Offset: 0x199017C VA: 0x199017C
	public void UpdateSkinning(ObiActor actor) { }

	// RVA: 0x1990A68 Offset: 0x1990A68 VA: 0x1990A68
	public void .ctor() { }
}

// Namespace: Obi
[AddComponentMenu] // RVA: 0xE258DC Offset: 0xE258DC VA: 0xE258DC
[ExecuteInEditMode] // RVA: 0xE258DC Offset: 0xE258DC VA: 0xE258DC
[RequireComponent] // RVA: 0xE258DC Offset: 0xE258DC VA: 0xE258DC
