// namespace: TMPro
// kind: class
// source: dump.cs lines 397157-397423

public class TextMeshPro : TMP_Text, ILayoutElement // TypeDefIndex: 7184
{
	// Fields
	[SerializeField] // RVA: 0xE23ED8 Offset: 0xE23ED8 VA: 0xE23ED8
	private bool m_hasFontAssetChanged; // 0xB30
	private float m_previousLossyScaleY; // 0xB34
	[SerializeField] // RVA: 0xE23EE8 Offset: 0xE23EE8 VA: 0xE23EE8
	private Renderer m_renderer; // 0xB38
	private MeshFilter m_meshFilter; // 0xB40
	private bool m_isFirstAllocation; // 0xB48
	private int m_max_characters; // 0xB4C
	private int m_max_numberOfLines; // 0xB50
	[SerializeField] // RVA: 0xE23EF8 Offset: 0xE23EF8 VA: 0xE23EF8
	protected TMP_SubMesh[] m_subTextObjects; // 0xB58
	private bool m_isMaskingEnabled; // 0xB60
	private bool isMaskUpdateRequired; // 0xB61
	[SerializeField] // RVA: 0xE23F08 Offset: 0xE23F08 VA: 0xE23F08
	private MaskingTypes m_maskType; // 0xB64
	private Matrix4x4 m_EnvMapMatrix; // 0xB68
	private Vector3[] m_RectTransformCorners; // 0xBA8
	private bool m_isRegisteredForEvents; // 0xBB0
	private int loopCountA; // 0xBB4
	private bool m_currentAutoSizeMode; // 0xBB8

	// Properties
	public int sortingLayerID { get; set; }
	public int sortingOrder { get; set; }
	public override bool autoSizeTextContainer { get; set; }
	[ObsoleteAttribute] // RVA: 0xE244E4 Offset: 0xE244E4 VA: 0xE244E4
	public TextContainer textContainer { get; }
	public Transform transform { get; }
	public Renderer renderer { get; }
	public override Mesh mesh { get; }
	public MeshFilter meshFilter { get; }
	public MaskingTypes maskType { get; set; }

	// Methods

	// RVA: 0x1A327B8 Offset: 0x1A327B8 VA: 0x1A327B8 Slot: 4
	protected override void Awake() { }

	// RVA: 0x1A32CA8 Offset: 0x1A32CA8 VA: 0x1A32CA8 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A32E0C Offset: 0x1A32E0C VA: 0x1A32E0C Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A32E74 Offset: 0x1A32E74 VA: 0x1A32E74 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x1A32F2C Offset: 0x1A32F2C VA: 0x1A32F2C Slot: 85
	protected override void LoadFontAsset() { }

	// RVA: 0x1A3344C Offset: 0x1A3344C VA: 0x1A3344C
	private void UpdateEnvMapMatrix() { }

	// RVA: 0x1A33740 Offset: 0x1A33740 VA: 0x1A33740
	private void SetMask(MaskingTypes maskType) { }

	// RVA: 0x1A338C4 Offset: 0x1A338C4 VA: 0x1A338C4
	private void SetMaskCoordinates(Vector4 coords) { }

	// RVA: 0x1A33974 Offset: 0x1A33974 VA: 0x1A33974
	private void SetMaskCoordinates(Vector4 coords, float softX, float softY) { }

	// RVA: 0x1A33A7C Offset: 0x1A33A7C VA: 0x1A33A7C
	private void EnableMasking() { }

	// RVA: 0x1A33C28 Offset: 0x1A33C28 VA: 0x1A33C28
	private void DisableMasking() { }

	// RVA: 0x1A33B98 Offset: 0x1A33B98 VA: 0x1A33B98
	private void UpdateMask() { }

	// RVA: 0x1A33E08 Offset: 0x1A33E08 VA: 0x1A33E08 Slot: 87
	protected override Material GetMaterial(Material mat) { }

	// RVA: 0x1A33F28 Offset: 0x1A33F28 VA: 0x1A33F28 Slot: 91
	protected override Material[] GetMaterials(Material[] mats) { }

	// RVA: 0x1A340D8 Offset: 0x1A340D8 VA: 0x1A340D8 Slot: 86
	protected override void SetSharedMaterial(Material mat) { }

	// RVA: 0x1A3411C Offset: 0x1A3411C VA: 0x1A3411C Slot: 89
	protected override Material[] GetSharedMaterials() { }

	// RVA: 0x1A342B4 Offset: 0x1A342B4 VA: 0x1A342B4 Slot: 90
	protected override void SetSharedMaterials(Material[] materials) { }

	// RVA: 0x1A3464C Offset: 0x1A3464C VA: 0x1A3464C Slot: 95
	protected override void SetOutlineThickness(float thickness) { }

	// RVA: 0x1A347A8 Offset: 0x1A347A8 VA: 0x1A347A8 Slot: 93
	protected override void SetFaceColor(Color32 color) { }

	// RVA: 0x1A348B4 Offset: 0x1A348B4 VA: 0x1A348B4 Slot: 94
	protected override void SetOutlineColor(Color32 color) { }

	// RVA: 0x1A33D40 Offset: 0x1A33D40 VA: 0x1A33D40
	private void CreateMaterialInstance() { }

	// RVA: 0x1A349C0 Offset: 0x1A349C0 VA: 0x1A349C0 Slot: 96
	protected override void SetShaderDepth() { }

	// RVA: 0x1A34AD8 Offset: 0x1A34AD8 VA: 0x1A34AD8 Slot: 97
	protected override void SetCulling() { }

	// RVA: 0x1A34DB8 Offset: 0x1A34DB8 VA: 0x1A34DB8
	private void SetPerspectiveCorrection() { }

	// RVA: 0x1A34E64 Offset: 0x1A34E64 VA: 0x1A34E64 Slot: 99
	protected override float GetPaddingForMaterial(Material mat) { }

	// RVA: 0x1A34F40 Offset: 0x1A34F40 VA: 0x1A34F40 Slot: 98
	protected override float GetPaddingForMaterial() { }

	// RVA: 0x1A3507C Offset: 0x1A3507C VA: 0x1A3507C Slot: 110
	protected override int SetArraySizes(TMP_Text.UnicodeChar[] chars) { }

	// RVA: 0x1A36CCC Offset: 0x1A36CCC VA: 0x1A36CCC Slot: 116
	public override void ComputeMarginSize() { }

	// RVA: 0x1A36DEC Offset: 0x1A36DEC VA: 0x1A36DEC Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x1A36E08 Offset: 0x1A36E08 VA: 0x1A36E08 Slot: 12
	protected override void OnTransformParentChanged() { }

	// RVA: 0x1A36E44 Offset: 0x1A36E44 VA: 0x1A36E44 Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x1A36E94 Offset: 0x1A36E94 VA: 0x1A36E94 Slot: 129
	internal override void InternalUpdate() { }

	// RVA: 0x1A37164 Offset: 0x1A37164 VA: 0x1A37164
	private void OnPreRenderObject() { }

	// RVA: 0x1A372F4 Offset: 0x1A372F4 VA: 0x1A372F4 Slot: 111
	protected override void GenerateTextMesh() { }

	// RVA: 0x1A3F364 Offset: 0x1A3F364 VA: 0x1A3F364 Slot: 100
	protected override Vector3[] GetTextContainerLocalCorners() { }

	// RVA: 0x1A3F410 Offset: 0x1A3F410 VA: 0x1A3F410
	private void SetMeshFilters(bool state) { }

	// RVA: 0x1A3F5FC Offset: 0x1A3F5FC VA: 0x1A3F5FC Slot: 124
	protected override void SetActiveSubMeshes(bool state) { }

	// RVA: 0x1A3F71C Offset: 0x1A3F71C VA: 0x1A3F71C Slot: 125
	protected override void ClearSubMeshObjects() { }

	// RVA: 0x1A3F8A8 Offset: 0x1A3F8A8 VA: 0x1A3F8A8 Slot: 113
	protected override Bounds GetCompoundBounds() { }

	// RVA: 0x1A36F6C Offset: 0x1A36F6C VA: 0x1A36F6C
	private void UpdateSDFScale(float scaleDelta) { }

	// RVA: 0x1A3FBC0 Offset: 0x1A3FBC0 VA: 0x1A3FBC0 Slot: 114
	protected override void AdjustLineOffset(int startIndex, int endIndex, float offset) { }

	// RVA: 0x1A3FFD8 Offset: 0x1A3FFD8 VA: 0x1A3FFD8
	public int get_sortingLayerID() { }

	// RVA: 0x1A3FFF4 Offset: 0x1A3FFF4 VA: 0x1A3FFF4
	public void set_sortingLayerID(int value) { }

	// RVA: 0x1A40010 Offset: 0x1A40010 VA: 0x1A40010
	public int get_sortingOrder() { }

	// RVA: 0x1A4002C Offset: 0x1A4002C VA: 0x1A4002C
	public void set_sortingOrder(int value) { }

	// RVA: 0x1A40048 Offset: 0x1A40048 VA: 0x1A40048 Slot: 73
	public override bool get_autoSizeTextContainer() { }

	// RVA: 0x1A40050 Offset: 0x1A40050 VA: 0x1A40050 Slot: 74
	public override void set_autoSizeTextContainer(bool value) { }

	// RVA: 0x1A400B0 Offset: 0x1A400B0 VA: 0x1A400B0
	public TextContainer get_textContainer() { }

	// RVA: 0x1A32C10 Offset: 0x1A32C10 VA: 0x1A32C10
	public Transform get_transform() { }

	// RVA: 0x1A400B8 Offset: 0x1A400B8 VA: 0x1A400B8
	public Renderer get_renderer() { }

	// RVA: 0x1A40150 Offset: 0x1A40150 VA: 0x1A40150 Slot: 75
	public override Mesh get_mesh() { }

	// RVA: 0x1A32D74 Offset: 0x1A32D74 VA: 0x1A32D74
	public MeshFilter get_meshFilter() { }

	// RVA: 0x1A4021C Offset: 0x1A4021C VA: 0x1A4021C
	public MaskingTypes get_maskType() { }

	// RVA: 0x1A40224 Offset: 0x1A40224 VA: 0x1A40224
	public void set_maskType(MaskingTypes value) { }

	// RVA: 0x1A4022C Offset: 0x1A4022C VA: 0x1A4022C
	public void SetMask(MaskingTypes type, Vector4 maskCoords) { }

	// RVA: 0x1A40280 Offset: 0x1A40280 VA: 0x1A40280
	public void SetMask(MaskingTypes type, Vector4 maskCoords, float softnessX, float softnessY) { }

	// RVA: 0x1A402EC Offset: 0x1A402EC VA: 0x1A402EC Slot: 28
	public override void SetVerticesDirty() { }

	// RVA: 0x1A4038C Offset: 0x1A4038C VA: 0x1A4038C Slot: 27
	public override void SetLayoutDirty() { }

	// RVA: 0x1A40434 Offset: 0x1A40434 VA: 0x1A40434 Slot: 29
	public override void SetMaterialDirty() { }

	// RVA: 0x1A40444 Offset: 0x1A40444 VA: 0x1A40444 Slot: 26
	public override void SetAllDirty() { }

	// RVA: 0x1A4049C Offset: 0x1A4049C VA: 0x1A4049C Slot: 37
	public override void Rebuild(CanvasUpdate update) { }

	// RVA: 0x1A40598 Offset: 0x1A40598 VA: 0x1A40598 Slot: 40
	protected override void UpdateMaterial() { }

	// RVA: 0x1A406BC Offset: 0x1A406BC VA: 0x1A406BC Slot: 107
	public override void UpdateMeshPadding() { }

	// RVA: 0x1A407D4 Offset: 0x1A407D4 VA: 0x1A407D4 Slot: 101
	public override void ForceMeshUpdate() { }

	// RVA: 0x1A407E0 Offset: 0x1A407E0 VA: 0x1A407E0 Slot: 102
	public override void ForceMeshUpdate(bool ignoreInactive) { }

	// RVA: 0x1A407F0 Offset: 0x1A407F0 VA: 0x1A407F0 Slot: 115
	public override TMP_TextInfo GetTextInfo(string text) { }

	// RVA: 0x1A40868 Offset: 0x1A40868 VA: 0x1A40868 Slot: 127
	public override void ClearMesh(bool updateMesh) { }

	// RVA: 0x1A40940 Offset: 0x1A40940 VA: 0x1A40940 Slot: 103
	public override void UpdateGeometry(Mesh mesh, int index) { }

	// RVA: 0x1A4095C Offset: 0x1A4095C VA: 0x1A4095C Slot: 104
	public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags) { }

	// RVA: 0x1A40B00 Offset: 0x1A40B00 VA: 0x1A40B00 Slot: 105
	public override void UpdateVertexData() { }

	// RVA: 0x1A40CA0 Offset: 0x1A40CA0 VA: 0x1A40CA0
	public void UpdateFontAsset() { }

	// RVA: 0x1A40CB0 Offset: 0x1A40CB0 VA: 0x1A40CB0 Slot: 130
	public void CalculateLayoutInputHorizontal() { }

	// RVA: 0x1A40DE0 Offset: 0x1A40DE0 VA: 0x1A40DE0 Slot: 131
	public void CalculateLayoutInputVertical() { }

	// RVA: 0x1A40EEC Offset: 0x1A40EEC VA: 0x1A40EEC
	public void .ctor() { }
}

// Namespace: TMPro
[DisallowMultipleComponent] // RVA: 0xE22C64 Offset: 0xE22C64 VA: 0xE22C64
[RequireComponent] // RVA: 0xE22C64 Offset: 0xE22C64 VA: 0xE22C64
[RequireComponent] // RVA: 0xE22C64 Offset: 0xE22C64 VA: 0xE22C64
[AddComponentMenu] // RVA: 0xE22C64 Offset: 0xE22C64 VA: 0xE22C64
[ExecuteAlways] // RVA: 0xE22C64 Offset: 0xE22C64 VA: 0xE22C64
