// namespace: UnityEngine
// kind: class
// source: dump.cs lines 266832-266934

public class Renderer : Component // TypeDefIndex: 3868
{
	// Properties
	public Bounds bounds { get; }
	public bool enabled { set; }
	public ShadowCastingMode shadowCastingMode { get; set; }
	public bool receiveShadows { get; set; }
	public int sortingLayerID { get; set; }
	public int sortingOrder { get; set; }
	public Material material { get; set; }
	public Material sharedMaterial { get; set; }
	public Material[] sharedMaterials { get; set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB5F80 Offset: 0xDB5F80 VA: 0xDB5F80
	// RVA: 0x22F3E5C Offset: 0x22F3E5C VA: 0x22F3E5C
	public Bounds get_bounds() { }

	[FreeFunctionAttribute] // RVA: 0xDB5FC4 Offset: 0xDB5FC4 VA: 0xDB5FC4
	// RVA: 0x22F3F18 Offset: 0x22F3F18 VA: 0x22F3F18
	private Material GetMaterial() { }

	[FreeFunctionAttribute] // RVA: 0xDB6008 Offset: 0xDB6008 VA: 0xDB6008
	// RVA: 0x22F3F58 Offset: 0x22F3F58 VA: 0x22F3F58
	private Material GetSharedMaterial() { }

	[FreeFunctionAttribute] // RVA: 0xDB604C Offset: 0xDB604C VA: 0xDB604C
	// RVA: 0x22F3F98 Offset: 0x22F3F98 VA: 0x22F3F98
	private void SetMaterial(Material m) { }

	[FreeFunctionAttribute] // RVA: 0xDB6090 Offset: 0xDB6090 VA: 0xDB6090
	// RVA: 0x22F3FE8 Offset: 0x22F3FE8 VA: 0x22F3FE8
	private void CopySharedMaterialArray([Out] Material[] m) { }

	[FreeFunctionAttribute] // RVA: 0xDB60D4 Offset: 0xDB60D4 VA: 0xDB60D4
	// RVA: 0x22F4038 Offset: 0x22F4038 VA: 0x22F4038
	private void SetMaterialArray(Material[] m) { }

	// RVA: 0x22F4088 Offset: 0x22F4088 VA: 0x22F4088
	public void set_enabled(bool value) { }

	// RVA: 0x22F40D8 Offset: 0x22F40D8 VA: 0x22F40D8
	public ShadowCastingMode get_shadowCastingMode() { }

	// RVA: 0x22F4118 Offset: 0x22F4118 VA: 0x22F4118
	public void set_shadowCastingMode(ShadowCastingMode value) { }

	// RVA: 0x22F4168 Offset: 0x22F4168 VA: 0x22F4168
	public bool get_receiveShadows() { }

	// RVA: 0x22F41A8 Offset: 0x22F41A8 VA: 0x22F41A8
	public void set_receiveShadows(bool value) { }

	// RVA: 0x22F41F8 Offset: 0x22F41F8 VA: 0x22F41F8
	public int get_sortingLayerID() { }

	// RVA: 0x22F4238 Offset: 0x22F4238 VA: 0x22F4238
	public void set_sortingLayerID(int value) { }

	// RVA: 0x22F4288 Offset: 0x22F4288 VA: 0x22F4288
	public int get_sortingOrder() { }

	// RVA: 0x22F42C8 Offset: 0x22F42C8 VA: 0x22F42C8
	public void set_sortingOrder(int value) { }

	// RVA: 0x22F4318 Offset: 0x22F4318 VA: 0x22F4318
	private int GetMaterialCount() { }

	[NativeNameAttribute] // RVA: 0xDB6118 Offset: 0xDB6118 VA: 0xDB6118
	// RVA: 0x22F4358 Offset: 0x22F4358 VA: 0x22F4358
	private Material[] GetSharedMaterialArray() { }

	// RVA: 0x22F4398 Offset: 0x22F4398 VA: 0x22F4398
	public Material get_material() { }

	// RVA: 0x22F43D8 Offset: 0x22F43D8 VA: 0x22F43D8
	public void set_material(Material value) { }

	// RVA: 0x22F4428 Offset: 0x22F4428 VA: 0x22F4428
	public Material get_sharedMaterial() { }

	// RVA: 0x22F4468 Offset: 0x22F4468 VA: 0x22F4468
	public void set_sharedMaterial(Material value) { }

	// RVA: 0x22F44B8 Offset: 0x22F44B8 VA: 0x22F44B8
	public Material[] get_sharedMaterials() { }

	// RVA: 0x22F44F8 Offset: 0x22F44F8 VA: 0x22F44F8
	public void set_sharedMaterials(Material[] value) { }

	// RVA: 0x22F4548 Offset: 0x22F4548 VA: 0x22F4548
	public void GetSharedMaterials(List<Material> m) { }

	// RVA: 0x22F3EC8 Offset: 0x22F3EC8 VA: 0x22F3EC8
	private void get_bounds_Injected(out Bounds ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDADF34 Offset: 0xDADF34 VA: 0xDADF34
[NativeHeaderAttribute] // RVA: 0xDADF34 Offset: 0xDADF34 VA: 0xDADF34
[NativeHeaderAttribute] // RVA: 0xDADF34 Offset: 0xDADF34 VA: 0xDADF34
[StaticAccessorAttribute] // RVA: 0xDADF34 Offset: 0xDADF34 VA: 0xDADF34
