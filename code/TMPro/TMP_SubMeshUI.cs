// namespace: TMPro
// kind: class
// source: dump.cs lines 394737-394925

public class TMP_SubMeshUI : MaskableGraphic, IClippable, IMaskable, IMaterialModifier // TypeDefIndex: 7141
{
	// Fields
	[SerializeField] // RVA: 0xE239BC Offset: 0xE239BC VA: 0xE239BC
	private TMP_FontAsset m_fontAsset; // 0xC0
	[SerializeField] // RVA: 0xE239CC Offset: 0xE239CC VA: 0xE239CC
	private TMP_SpriteAsset m_spriteAsset; // 0xC8
	[SerializeField] // RVA: 0xE239DC Offset: 0xE239DC VA: 0xE239DC
	private Material m_material; // 0xD0
	[SerializeField] // RVA: 0xE239EC Offset: 0xE239EC VA: 0xE239EC
	private Material m_sharedMaterial; // 0xD8
	private Material m_fallbackMaterial; // 0xE0
	private Material m_fallbackSourceMaterial; // 0xE8
	[SerializeField] // RVA: 0xE239FC Offset: 0xE239FC VA: 0xE239FC
	private bool m_isDefaultMaterial; // 0xF0
	[SerializeField] // RVA: 0xE23A0C Offset: 0xE23A0C VA: 0xE23A0C
	private float m_padding; // 0xF4
	[SerializeField] // RVA: 0xE23A1C Offset: 0xE23A1C VA: 0xE23A1C
	private CanvasRenderer m_canvasRenderer; // 0xF8
	private Mesh m_mesh; // 0x100
	[SerializeField] // RVA: 0xE23A2C Offset: 0xE23A2C VA: 0xE23A2C
	private TextMeshProUGUI m_TextComponent; // 0x108
	private bool m_isRegisteredForEvents; // 0x110
	private bool m_materialDirty; // 0x111
	[SerializeField] // RVA: 0xE23A3C Offset: 0xE23A3C VA: 0xE23A3C
	private int m_materialReferenceIndex; // 0x114

	// Properties
	public TMP_FontAsset fontAsset { get; set; }
	public TMP_SpriteAsset spriteAsset { get; set; }
	public override Texture mainTexture { get; }
	public override Material material { get; set; }
	public Material sharedMaterial { get; set; }
	public Material fallbackMaterial { get; set; }
	public Material fallbackSourceMaterial { get; set; }
	public override Material materialForRendering { get; }
	public bool isDefaultMaterial { get; set; }
	public float padding { get; set; }
	public CanvasRenderer canvasRenderer { get; }
	public Mesh mesh { get; set; }

	// Methods

	// RVA: 0x1517160 Offset: 0x1517160 VA: 0x1517160
	public TMP_FontAsset get_fontAsset() { }

	// RVA: 0x1517168 Offset: 0x1517168 VA: 0x1517168
	public void set_fontAsset(TMP_FontAsset value) { }

	// RVA: 0x1517170 Offset: 0x1517170 VA: 0x1517170
	public TMP_SpriteAsset get_spriteAsset() { }

	// RVA: 0x1517178 Offset: 0x1517178 VA: 0x1517178
	public void set_spriteAsset(TMP_SpriteAsset value) { }

	// RVA: 0x1517180 Offset: 0x1517180 VA: 0x1517180 Slot: 35
	public override Texture get_mainTexture() { }

	// RVA: 0x1517248 Offset: 0x1517248 VA: 0x1517248 Slot: 32
	public override Material get_material() { }

	// RVA: 0x1517354 Offset: 0x1517354 VA: 0x1517354 Slot: 33
	public override void set_material(Material value) { }

	// RVA: 0x15174E4 Offset: 0x15174E4 VA: 0x15174E4
	public Material get_sharedMaterial() { }

	// RVA: 0x15174EC Offset: 0x15174EC VA: 0x15174EC
	public void set_sharedMaterial(Material value) { }

	// RVA: 0x1517564 Offset: 0x1517564 VA: 0x1517564
	public Material get_fallbackMaterial() { }

	// RVA: 0x151756C Offset: 0x151756C VA: 0x151756C
	public void set_fallbackMaterial(Material value) { }

	// RVA: 0x15176E0 Offset: 0x15176E0 VA: 0x15176E0
	public Material get_fallbackSourceMaterial() { }

	// RVA: 0x15176E8 Offset: 0x15176E8 VA: 0x15176E8
	public void set_fallbackSourceMaterial(Material value) { }

	// RVA: 0x15176F0 Offset: 0x15176F0 VA: 0x15176F0 Slot: 34
	public override Material get_materialForRendering() { }

	// RVA: 0x151775C Offset: 0x151775C VA: 0x151775C
	public bool get_isDefaultMaterial() { }

	// RVA: 0x1517764 Offset: 0x1517764 VA: 0x1517764
	public void set_isDefaultMaterial(bool value) { }

	// RVA: 0x1517770 Offset: 0x1517770 VA: 0x1517770
	public float get_padding() { }

	// RVA: 0x1517778 Offset: 0x1517778 VA: 0x1517778
	public void set_padding(float value) { }

	// RVA: 0x1517780 Offset: 0x1517780 VA: 0x1517780
	public CanvasRenderer get_canvasRenderer() { }

	// RVA: 0x1517818 Offset: 0x1517818 VA: 0x1517818
	public Mesh get_mesh() { }

	// RVA: 0x15178CC Offset: 0x15178CC VA: 0x15178CC
	public void set_mesh(Mesh value) { }

	// RVA: 0x15178D4 Offset: 0x15178D4 VA: 0x15178D4
	public static TMP_SubMeshUI AddSubTextObject(TextMeshProUGUI textComponent, MaterialReference materialReference) { }

	// RVA: 0x1517CD4 Offset: 0x1517CD4 VA: 0x1517CD4 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1517D2C Offset: 0x1517D2C VA: 0x1517D2C Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1517E50 Offset: 0x1517E50 VA: 0x1517E50 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x1517FC8 Offset: 0x1517FC8 VA: 0x1517FC8 Slot: 12
	protected override void OnTransformParentChanged() { }

	// RVA: 0x151802C Offset: 0x151802C VA: 0x151802C Slot: 58
	public override Material GetModifiedMaterial(Material baseMaterial) { }

	// RVA: 0x151744C Offset: 0x151744C VA: 0x151744C
	public float GetPaddingForMaterial() { }

	// RVA: 0x1518170 Offset: 0x1518170 VA: 0x1518170
	public float GetPaddingForMaterial(Material mat) { }

	// RVA: 0x1518208 Offset: 0x1518208 VA: 0x1518208
	public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold) { }

	// RVA: 0x1518294 Offset: 0x1518294 VA: 0x1518294 Slot: 26
	public override void SetAllDirty() { }

	// RVA: 0x1518298 Offset: 0x1518298 VA: 0x1518298 Slot: 28
	public override void SetVerticesDirty() { }

	// RVA: 0x1518374 Offset: 0x1518374 VA: 0x1518374 Slot: 27
	public override void SetLayoutDirty() { }

	// RVA: 0x1518378 Offset: 0x1518378 VA: 0x1518378 Slot: 29
	public override void SetMaterialDirty() { }

	// RVA: 0x15183C4 Offset: 0x15183C4 VA: 0x15183C4
	public void SetPivotDirty() { }

	// RVA: 0x1518438 Offset: 0x1518438 VA: 0x1518438 Slot: 59
	public override void Cull(Rect clipRect, bool validRect) { }

	// RVA: 0x1518464 Offset: 0x1518464 VA: 0x1518464 Slot: 41
	protected override void UpdateGeometry() { }

	// RVA: 0x15184D0 Offset: 0x15184D0 VA: 0x15184D0 Slot: 37
	public override void Rebuild(CanvasUpdate update) { }

	// RVA: 0x1518514 Offset: 0x1518514 VA: 0x1518514
	public void RefreshMaterial() { }

	// RVA: 0x1518524 Offset: 0x1518524 VA: 0x1518524 Slot: 40
	protected override void UpdateMaterial() { }

	// RVA: 0x1518620 Offset: 0x1518620 VA: 0x1518620 Slot: 63
	public override void RecalculateClipping() { }

	// RVA: 0x1518628 Offset: 0x1518628 VA: 0x1518628 Slot: 64
	public override void RecalculateMasking() { }

	// RVA: 0x1518640 Offset: 0x1518640 VA: 0x1518640
	private Material GetMaterial() { }

	// RVA: 0x1517250 Offset: 0x1517250 VA: 0x1517250
	private Material GetMaterial(Material mat) { }

	// RVA: 0x1518648 Offset: 0x1518648 VA: 0x1518648
	private Material CreateMaterialInstance(Material source) { }

	// RVA: 0x1518704 Offset: 0x1518704 VA: 0x1518704
	private Material GetSharedMaterial() { }

	// RVA: 0x1517528 Offset: 0x1517528 VA: 0x1517528
	private void SetSharedMaterial(Material mat) { }

	// RVA: 0x15187AC Offset: 0x15187AC VA: 0x15187AC
	public void .ctor() { }
}

// Namespace: TMPro
