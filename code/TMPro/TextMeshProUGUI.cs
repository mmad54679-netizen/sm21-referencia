// namespace: TMPro
// kind: class
// source: dump.cs lines 397424-397670

public class TextMeshProUGUI : TMP_Text, ILayoutElement // TypeDefIndex: 7185
{
	// Fields
	[SerializeField] // RVA: 0xE23F18 Offset: 0xE23F18 VA: 0xE23F18
	private bool m_hasFontAssetChanged; // 0xB30
	[SerializeField] // RVA: 0xE23F28 Offset: 0xE23F28 VA: 0xE23F28
	protected TMP_SubMeshUI[] m_subTextObjects; // 0xB38
	private float m_previousLossyScaleY; // 0xB40
	private Vector3[] m_RectTransformCorners; // 0xB48
	private CanvasRenderer m_canvasRenderer; // 0xB50
	private Canvas m_canvas; // 0xB58
	private bool m_isFirstAllocation; // 0xB60
	private int m_max_characters; // 0xB64
	private bool m_isMaskingEnabled; // 0xB68
	[SerializeField] // RVA: 0xE23F38 Offset: 0xE23F38 VA: 0xE23F38
	private Material m_baseMaterial; // 0xB70
	private bool m_isScrollRegionSet; // 0xB78
	private int m_stencilID; // 0xB7C
	[SerializeField] // RVA: 0xE23F48 Offset: 0xE23F48 VA: 0xE23F48
	private Vector4 m_maskOffset; // 0xB80
	private Matrix4x4 m_EnvMapMatrix; // 0xB90
	private bool m_isRegisteredForEvents; // 0xBD0
	private int m_recursiveCountA; // 0xBD4
	private int loopCountA; // 0xBD8
	private bool m_isRebuildingLayout; // 0xBDC

	// Properties
	public override Material materialForRendering { get; }
	public override bool autoSizeTextContainer { get; set; }
	public override Mesh mesh { get; }
	public CanvasRenderer canvasRenderer { get; }
	public Vector4 maskOffset { get; set; }

	// Methods

	// RVA: 0x23A81BC Offset: 0x23A81BC VA: 0x23A81BC Slot: 4
	protected override void Awake() { }

	// RVA: 0x23A8578 Offset: 0x23A8578 VA: 0x23A8578 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x23A87E8 Offset: 0x23A87E8 VA: 0x23A87E8 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x23A89BC Offset: 0x23A89BC VA: 0x23A89BC Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x23A8B0C Offset: 0x23A8B0C VA: 0x23A8B0C Slot: 85
	protected override void LoadFontAsset() { }

	// RVA: 0x23A8694 Offset: 0x23A8694 VA: 0x23A8694
	private Canvas GetCanvas() { }

	// RVA: 0x23A90D8 Offset: 0x23A90D8 VA: 0x23A90D8
	private void UpdateEnvMapMatrix() { }

	// RVA: 0x23A93BC Offset: 0x23A93BC VA: 0x23A93BC
	private void EnableMasking() { }

	// RVA: 0x23A9A7C Offset: 0x23A9A7C VA: 0x23A9A7C
	private void DisableMasking() { }

	// RVA: 0x23A958C Offset: 0x23A958C VA: 0x23A958C
	private void UpdateMask() { }

	// RVA: 0x23A9BA8 Offset: 0x23A9BA8 VA: 0x23A9BA8 Slot: 87
	protected override Material GetMaterial(Material mat) { }

	// RVA: 0x23A9CF8 Offset: 0x23A9CF8 VA: 0x23A9CF8 Slot: 91
	protected override Material[] GetMaterials(Material[] mats) { }

	// RVA: 0x23A9EB0 Offset: 0x23A9EB0 VA: 0x23A9EB0 Slot: 86
	protected override void SetSharedMaterial(Material mat) { }

	// RVA: 0x23A9EF4 Offset: 0x23A9EF4 VA: 0x23A9EF4 Slot: 89
	protected override Material[] GetSharedMaterials() { }

	// RVA: 0x23AA08C Offset: 0x23AA08C VA: 0x23AA08C Slot: 90
	protected override void SetSharedMaterials(Material[] materials) { }

	// RVA: 0x23AA4B8 Offset: 0x23AA4B8 VA: 0x23AA4B8 Slot: 95
	protected override void SetOutlineThickness(float thickness) { }

	// RVA: 0x23AA6BC Offset: 0x23AA6BC VA: 0x23AA6BC Slot: 93
	protected override void SetFaceColor(Color32 color) { }

	// RVA: 0x23AA7D8 Offset: 0x23AA7D8 VA: 0x23AA7D8 Slot: 94
	protected override void SetOutlineColor(Color32 color) { }

	// RVA: 0x23AA8F4 Offset: 0x23AA8F4 VA: 0x23AA8F4 Slot: 96
	protected override void SetShaderDepth() { }

	// RVA: 0x23AAA48 Offset: 0x23AAA48 VA: 0x23AAA48 Slot: 97
	protected override void SetCulling() { }

	// RVA: 0x23AAD78 Offset: 0x23AAD78 VA: 0x23AAD78
	private void SetPerspectiveCorrection() { }

	// RVA: 0x23AAE24 Offset: 0x23AAE24 VA: 0x23AAE24 Slot: 99
	protected override float GetPaddingForMaterial(Material mat) { }

	// RVA: 0x23AAF00 Offset: 0x23AAF00 VA: 0x23AAF00 Slot: 98
	protected override float GetPaddingForMaterial() { }

	// RVA: 0x23AAFC4 Offset: 0x23AAFC4 VA: 0x23AAFC4
	private void SetMeshArrays(int size) { }

	// RVA: 0x23AB03C Offset: 0x23AB03C VA: 0x23AB03C Slot: 110
	protected override int SetArraySizes(TMP_Text.UnicodeChar[] chars) { }

	// RVA: 0x23ACD50 Offset: 0x23ACD50 VA: 0x23ACD50 Slot: 116
	public override void ComputeMarginSize() { }

	// RVA: 0x23ACE70 Offset: 0x23ACE70 VA: 0x23ACE70 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x23ACEB4 Offset: 0x23ACEB4 VA: 0x23ACEB4 Slot: 15
	protected override void OnCanvasHierarchyChanged() { }

	// RVA: 0x23ACEE8 Offset: 0x23ACEE8 VA: 0x23ACEE8 Slot: 12
	protected override void OnTransformParentChanged() { }

	// RVA: 0x23ACF38 Offset: 0x23ACF38 VA: 0x23ACF38 Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x23AD0B0 Offset: 0x23AD0B0 VA: 0x23AD0B0 Slot: 129
	internal override void InternalUpdate() { }

	// RVA: 0x23AD404 Offset: 0x23AD404 VA: 0x23AD404
	private void OnPreRenderCanvas() { }

	// RVA: 0x23AD5F8 Offset: 0x23AD5F8 VA: 0x23AD5F8 Slot: 111
	protected override void GenerateTextMesh() { }

	// RVA: 0x23B5964 Offset: 0x23B5964 VA: 0x23B5964 Slot: 100
	protected override Vector3[] GetTextContainerLocalCorners() { }

	// RVA: 0x23B5A10 Offset: 0x23B5A10 VA: 0x23B5A10 Slot: 124
	protected override void SetActiveSubMeshes(bool state) { }

	// RVA: 0x23B5B30 Offset: 0x23B5B30 VA: 0x23B5B30 Slot: 113
	protected override Bounds GetCompoundBounds() { }

	// RVA: 0x23AD188 Offset: 0x23AD188 VA: 0x23AD188
	private void UpdateSDFScale(float scaleDelta) { }

	// RVA: 0x23B5E48 Offset: 0x23B5E48 VA: 0x23B5E48 Slot: 114
	protected override void AdjustLineOffset(int startIndex, int endIndex, float offset) { }

	// RVA: 0x23B6260 Offset: 0x23B6260 VA: 0x23B6260 Slot: 34
	public override Material get_materialForRendering() { }

	// RVA: 0x23B62D0 Offset: 0x23B62D0 VA: 0x23B62D0 Slot: 73
	public override bool get_autoSizeTextContainer() { }

	// RVA: 0x23B62D8 Offset: 0x23B62D8 VA: 0x23B62D8 Slot: 74
	public override void set_autoSizeTextContainer(bool value) { }

	// RVA: 0x23B6390 Offset: 0x23B6390 VA: 0x23B6390 Slot: 75
	public override Mesh get_mesh() { }

	// RVA: 0x23B6398 Offset: 0x23B6398 VA: 0x23B6398
	public CanvasRenderer get_canvasRenderer() { }

	// RVA: 0x23B6430 Offset: 0x23B6430 VA: 0x23B6430 Slot: 130
	public void CalculateLayoutInputHorizontal() { }

	// RVA: 0x23B64B0 Offset: 0x23B64B0 VA: 0x23B64B0 Slot: 131
	public void CalculateLayoutInputVertical() { }

	// RVA: 0x23B6534 Offset: 0x23B6534 VA: 0x23B6534 Slot: 28
	public override void SetVerticesDirty() { }

	// RVA: 0x23B6634 Offset: 0x23B6634 VA: 0x23B6634 Slot: 27
	public override void SetLayoutDirty() { }

	// RVA: 0x23B6740 Offset: 0x23B6740 VA: 0x23B6740 Slot: 29
	public override void SetMaterialDirty() { }

	// RVA: 0x23B6838 Offset: 0x23B6838 VA: 0x23B6838 Slot: 26
	public override void SetAllDirty() { }

	// RVA: 0x23B6890 Offset: 0x23B6890 VA: 0x23B6890 Slot: 37
	public override void Rebuild(CanvasUpdate update) { }

	// RVA: 0x23ACFBC Offset: 0x23ACFBC VA: 0x23ACFBC
	private void UpdateSubObjectPivot() { }

	// RVA: 0x23B698C Offset: 0x23B698C VA: 0x23B698C Slot: 58
	public override Material GetModifiedMaterial(Material baseMaterial) { }

	// RVA: 0x23B6ADC Offset: 0x23B6ADC VA: 0x23B6ADC Slot: 40
	protected override void UpdateMaterial() { }

	// RVA: 0x23B6BF4 Offset: 0x23B6BF4 VA: 0x23B6BF4
	public Vector4 get_maskOffset() { }

	// RVA: 0x23B6C08 Offset: 0x23B6C08 VA: 0x23B6C08
	public void set_maskOffset(Vector4 value) { }

	// RVA: 0x23B6C40 Offset: 0x23B6C40 VA: 0x23B6C40 Slot: 63
	public override void RecalculateClipping() { }

	// RVA: 0x23B6C48 Offset: 0x23B6C48 VA: 0x23B6C48 Slot: 64
	public override void RecalculateMasking() { }

	// RVA: 0x23B6C60 Offset: 0x23B6C60 VA: 0x23B6C60 Slot: 59
	public override void Cull(Rect clipRect, bool validRect) { }

	// RVA: 0x23B6C78 Offset: 0x23B6C78 VA: 0x23B6C78 Slot: 107
	public override void UpdateMeshPadding() { }

	// RVA: 0x23B6D90 Offset: 0x23B6D90 VA: 0x23B6D90 Slot: 108
	protected override void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	// RVA: 0x23B6E74 Offset: 0x23B6E74 VA: 0x23B6E74 Slot: 109
	protected override void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	// RVA: 0x23B6F20 Offset: 0x23B6F20 VA: 0x23B6F20 Slot: 101
	public override void ForceMeshUpdate() { }

	// RVA: 0x23B6F2C Offset: 0x23B6F2C VA: 0x23B6F2C Slot: 102
	public override void ForceMeshUpdate(bool ignoreInactive) { }

	// RVA: 0x23B6F3C Offset: 0x23B6F3C VA: 0x23B6F3C Slot: 115
	public override TMP_TextInfo GetTextInfo(string text) { }

	// RVA: 0x23B7034 Offset: 0x23B7034 VA: 0x23B7034 Slot: 126
	public override void ClearMesh() { }

	// RVA: 0x23B7144 Offset: 0x23B7144 VA: 0x23B7144 Slot: 103
	public override void UpdateGeometry(Mesh mesh, int index) { }

	// RVA: 0x23B71D0 Offset: 0x23B71D0 VA: 0x23B71D0 Slot: 104
	public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags) { }

	// RVA: 0x23B73C8 Offset: 0x23B73C8 VA: 0x23B73C8 Slot: 105
	public override void UpdateVertexData() { }

	// RVA: 0x23B75B0 Offset: 0x23B75B0 VA: 0x23B75B0
	public void UpdateFontAsset() { }

	// RVA: 0x23B75C0 Offset: 0x23B75C0 VA: 0x23B75C0
	public void .ctor() { }
}

// Namespace: TMPro
