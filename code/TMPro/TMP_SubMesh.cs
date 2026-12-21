// namespace: TMPro
// kind: class
// source: dump.cs lines 394588-394736

public class TMP_SubMesh : MonoBehaviour // TypeDefIndex: 7140
{
	// Fields
	[SerializeField] // RVA: 0xE2392C Offset: 0xE2392C VA: 0xE2392C
	private TMP_FontAsset m_fontAsset; // 0x18
	[SerializeField] // RVA: 0xE2393C Offset: 0xE2393C VA: 0xE2393C
	private TMP_SpriteAsset m_spriteAsset; // 0x20
	[SerializeField] // RVA: 0xE2394C Offset: 0xE2394C VA: 0xE2394C
	private Material m_material; // 0x28
	[SerializeField] // RVA: 0xE2395C Offset: 0xE2395C VA: 0xE2395C
	private Material m_sharedMaterial; // 0x30
	private Material m_fallbackMaterial; // 0x38
	private Material m_fallbackSourceMaterial; // 0x40
	[SerializeField] // RVA: 0xE2396C Offset: 0xE2396C VA: 0xE2396C
	private bool m_isDefaultMaterial; // 0x48
	[SerializeField] // RVA: 0xE2397C Offset: 0xE2397C VA: 0xE2397C
	private float m_padding; // 0x4C
	[SerializeField] // RVA: 0xE2398C Offset: 0xE2398C VA: 0xE2398C
	private Renderer m_renderer; // 0x50
	[SerializeField] // RVA: 0xE2399C Offset: 0xE2399C VA: 0xE2399C
	private MeshFilter m_meshFilter; // 0x58
	private Mesh m_mesh; // 0x60
	[SerializeField] // RVA: 0xE239AC Offset: 0xE239AC VA: 0xE239AC
	private TextMeshPro m_TextComponent; // 0x68
	private bool m_isRegisteredForEvents; // 0x70

	// Properties
	public TMP_FontAsset fontAsset { get; set; }
	public TMP_SpriteAsset spriteAsset { get; set; }
	public Material material { get; set; }
	public Material sharedMaterial { get; set; }
	public Material fallbackMaterial { get; set; }
	public Material fallbackSourceMaterial { get; set; }
	public bool isDefaultMaterial { get; set; }
	public float padding { get; set; }
	public Renderer renderer { get; }
	public MeshFilter meshFilter { get; }
	public Mesh mesh { get; set; }

	// Methods

	// RVA: 0x151605C Offset: 0x151605C VA: 0x151605C
	public TMP_FontAsset get_fontAsset() { }

	// RVA: 0x1516064 Offset: 0x1516064 VA: 0x1516064
	public void set_fontAsset(TMP_FontAsset value) { }

	// RVA: 0x151606C Offset: 0x151606C VA: 0x151606C
	public TMP_SpriteAsset get_spriteAsset() { }

	// RVA: 0x1516074 Offset: 0x1516074 VA: 0x1516074
	public void set_spriteAsset(TMP_SpriteAsset value) { }

	// RVA: 0x151607C Offset: 0x151607C VA: 0x151607C
	public Material get_material() { }

	// RVA: 0x15161B8 Offset: 0x15161B8 VA: 0x15161B8
	public void set_material(Material value) { }

	// RVA: 0x15163B0 Offset: 0x15163B0 VA: 0x15163B0
	public Material get_sharedMaterial() { }

	// RVA: 0x15163B8 Offset: 0x15163B8 VA: 0x15163B8
	public void set_sharedMaterial(Material value) { }

	// RVA: 0x1516410 Offset: 0x1516410 VA: 0x1516410
	public Material get_fallbackMaterial() { }

	// RVA: 0x1516418 Offset: 0x1516418 VA: 0x1516418
	public void set_fallbackMaterial(Material value) { }

	// RVA: 0x151657C Offset: 0x151657C VA: 0x151657C
	public Material get_fallbackSourceMaterial() { }

	// RVA: 0x1516584 Offset: 0x1516584 VA: 0x1516584
	public void set_fallbackSourceMaterial(Material value) { }

	// RVA: 0x151658C Offset: 0x151658C VA: 0x151658C
	public bool get_isDefaultMaterial() { }

	// RVA: 0x1516594 Offset: 0x1516594 VA: 0x1516594
	public void set_isDefaultMaterial(bool value) { }

	// RVA: 0x15165A0 Offset: 0x15165A0 VA: 0x15165A0
	public float get_padding() { }

	// RVA: 0x15165A8 Offset: 0x15165A8 VA: 0x15165A8
	public void set_padding(float value) { }

	// RVA: 0x15165B0 Offset: 0x15165B0 VA: 0x15165B0
	public Renderer get_renderer() { }

	// RVA: 0x1516648 Offset: 0x1516648 VA: 0x1516648
	public MeshFilter get_meshFilter() { }

	// RVA: 0x15166E0 Offset: 0x15166E0 VA: 0x15166E0
	public Mesh get_mesh() { }

	// RVA: 0x15167AC Offset: 0x15167AC VA: 0x15167AC
	public void set_mesh(Mesh value) { }

	// RVA: 0x15167B4 Offset: 0x15167B4 VA: 0x15167B4
	private void OnEnable() { }

	// RVA: 0x15168E4 Offset: 0x15168E4 VA: 0x15168E4
	private void OnDisable() { }

	// RVA: 0x15169A4 Offset: 0x15169A4 VA: 0x15169A4
	private void OnDestroy() { }

	// RVA: 0x1516AB0 Offset: 0x1516AB0 VA: 0x1516AB0
	public static TMP_SubMesh AddSubTextObject(TextMeshPro textComponent, MaterialReference materialReference) { }

	// RVA: 0x1516E10 Offset: 0x1516E10 VA: 0x1516E10
	public void DestroySelf() { }

	// RVA: 0x1516084 Offset: 0x1516084 VA: 0x1516084
	private Material GetMaterial(Material mat) { }

	// RVA: 0x1516E90 Offset: 0x1516E90 VA: 0x1516E90
	private Material CreateMaterialInstance(Material source) { }

	// RVA: 0x1516F4C Offset: 0x1516F4C VA: 0x1516F4C
	private Material GetSharedMaterial() { }

	// RVA: 0x15163E4 Offset: 0x15163E4 VA: 0x15163E4
	private void SetSharedMaterial(Material mat) { }

	// RVA: 0x151623C Offset: 0x151623C VA: 0x151623C
	public float GetPaddingForMaterial() { }

	// RVA: 0x1516FF4 Offset: 0x1516FF4 VA: 0x1516FF4
	public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold) { }

	// RVA: 0x15162D4 Offset: 0x15162D4 VA: 0x15162D4
	public void SetVerticesDirty() { }

	// RVA: 0x15163AC Offset: 0x15163AC VA: 0x15163AC
	public void SetMaterialDirty() { }

	// RVA: 0x15170B8 Offset: 0x15170B8 VA: 0x15170B8
	protected void UpdateMaterial() { }

	// RVA: 0x1517158 Offset: 0x1517158 VA: 0x1517158
	public void .ctor() { }
}

// Namespace: TMPro
[ExecuteAlways] // RVA: 0xE22B74 Offset: 0xE22B74 VA: 0xE22B74
