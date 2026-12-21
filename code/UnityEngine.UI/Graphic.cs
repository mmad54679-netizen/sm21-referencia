// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 297821-298050

public abstract class Graphic : UIBehaviour, ICanvasElement // TypeDefIndex: 4728
{
	// Fields
	protected static Material s_DefaultUI; // 0x0
	protected static Texture2D s_WhiteTexture; // 0x8
	[FormerlySerializedAsAttribute] // RVA: 0xDEA580 Offset: 0xDEA580 VA: 0xDEA580
	[SerializeField] // RVA: 0xDEA580 Offset: 0xDEA580 VA: 0xDEA580
	protected Material m_Material; // 0x18
	[SerializeField] // RVA: 0xDEA5CC Offset: 0xDEA5CC VA: 0xDEA5CC
	private Color m_Color; // 0x20
	protected bool m_SkipLayoutUpdate; // 0x30
	protected bool m_SkipMaterialUpdate; // 0x31
	[SerializeField] // RVA: 0xDEA5DC Offset: 0xDEA5DC VA: 0xDEA5DC
	private bool m_RaycastTarget; // 0x32
	private RectTransform m_RectTransform; // 0x38
	private CanvasRenderer m_CanvasRenderer; // 0x40
	private Canvas m_Canvas; // 0x48
	private bool m_VertsDirty; // 0x50
	private bool m_MaterialDirty; // 0x51
	protected UnityAction m_OnDirtyLayoutCallback; // 0x58
	protected UnityAction m_OnDirtyVertsCallback; // 0x60
	protected UnityAction m_OnDirtyMaterialCallback; // 0x68
	protected static Mesh s_Mesh; // 0x10
	private static readonly VertexHelper s_VertexHelper; // 0x18
	protected Mesh m_CachedMesh; // 0x70
	protected Vector2[] m_CachedUvs; // 0x78
	private readonly TweenRunner<ColorTween> m_ColorTweenRunner; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xDEA5EC Offset: 0xDEA5EC VA: 0xDEA5EC
	private bool <useLegacyMeshGeneration>k__BackingField; // 0x88

	// Properties
	public static Material defaultGraphicMaterial { get; }
	public virtual Color color { get; set; }
	public virtual bool raycastTarget { get; set; }
	protected bool useLegacyMeshGeneration { get; set; }
	public int depth { get; }
	public RectTransform rectTransform { get; }
	public Canvas canvas { get; }
	public CanvasRenderer canvasRenderer { get; }
	public virtual Material defaultMaterial { get; }
	public virtual Material material { get; set; }
	public virtual Material materialForRendering { get; }
	public virtual Texture mainTexture { get; }
	protected static Mesh workerMesh { get; }

	// Methods

	// RVA: 0x208C8A0 Offset: 0x208C8A0 VA: 0x208C8A0
	public static Material get_defaultGraphicMaterial() { }

	// RVA: 0x208C998 Offset: 0x208C998 VA: 0x208C998 Slot: 22
	public virtual Color get_color() { }

	// RVA: 0x208C9A4 Offset: 0x208C9A4 VA: 0x208C9A4 Slot: 23
	public virtual void set_color(Color value) { }

	// RVA: 0x208C9EC Offset: 0x208C9EC VA: 0x208C9EC Slot: 24
	public virtual bool get_raycastTarget() { }

	// RVA: 0x208C9F4 Offset: 0x208C9F4 VA: 0x208C9F4 Slot: 25
	public virtual void set_raycastTarget(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDEBE14 Offset: 0xDEBE14 VA: 0xDEBE14
	// RVA: 0x208CA00 Offset: 0x208CA00 VA: 0x208CA00
	protected bool get_useLegacyMeshGeneration() { }

	[CompilerGeneratedAttribute] // RVA: 0xDEBE24 Offset: 0xDEBE24 VA: 0xDEBE24
	// RVA: 0x208CA08 Offset: 0x208CA08 VA: 0x208CA08
	protected void set_useLegacyMeshGeneration(bool value) { }

	// RVA: 0x208CA14 Offset: 0x208CA14 VA: 0x208CA14
	protected void .ctor() { }

	// RVA: 0x208CAC0 Offset: 0x208CAC0 VA: 0x208CAC0 Slot: 26
	public virtual void SetAllDirty() { }

	// RVA: 0x208CB34 Offset: 0x208CB34 VA: 0x208CB34 Slot: 27
	public virtual void SetLayoutDirty() { }

	// RVA: 0x208CC3C Offset: 0x208CC3C VA: 0x208CC3C Slot: 28
	public virtual void SetVerticesDirty() { }

	// RVA: 0x208CCDC Offset: 0x208CCDC VA: 0x208CCDC Slot: 29
	public virtual void SetMaterialDirty() { }

	// RVA: 0x208CD7C Offset: 0x208CD7C VA: 0x208CD7C Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x208CE3C Offset: 0x208CE3C VA: 0x208CE3C Slot: 11
	protected override void OnBeforeTransformParentChanged() { }

	// RVA: 0x208D0BC Offset: 0x208D0BC VA: 0x208D0BC Slot: 12
	protected override void OnTransformParentChanged() { }

	// RVA: 0x208D450 Offset: 0x208D450 VA: 0x208D450
	public int get_depth() { }

	// RVA: 0x208CBDC Offset: 0x208CBDC VA: 0x208CBDC Slot: 30
	public RectTransform get_rectTransform() { }

	// RVA: 0x208CEF0 Offset: 0x208CEF0 VA: 0x208CEF0
	public Canvas get_canvas() { }

	// RVA: 0x208D180 Offset: 0x208D180 VA: 0x208D180
	private void CacheCanvas() { }

	// RVA: 0x208D470 Offset: 0x208D470 VA: 0x208D470
	public CanvasRenderer get_canvasRenderer() { }

	// RVA: 0x208D4D0 Offset: 0x208D4D0 VA: 0x208D4D0 Slot: 31
	public virtual Material get_defaultMaterial() { }

	// RVA: 0x208D52C Offset: 0x208D52C VA: 0x208D52C Slot: 32
	public virtual Material get_material() { }

	// RVA: 0x208D5C4 Offset: 0x208D5C4 VA: 0x208D5C4 Slot: 33
	public virtual void set_material(Material value) { }

	// RVA: 0x208D66C Offset: 0x208D66C VA: 0x208D66C Slot: 34
	public virtual Material get_materialForRendering() { }

	// RVA: 0x208D868 Offset: 0x208D868 VA: 0x208D868 Slot: 35
	public virtual Texture get_mainTexture() { }

	// RVA: 0x208D8D0 Offset: 0x208D8D0 VA: 0x208D8D0 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x208DA10 Offset: 0x208DA10 VA: 0x208DA10 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x208DB58 Offset: 0x208DB58 VA: 0x208DB58 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x208DC08 Offset: 0x208DC08 VA: 0x208DC08 Slot: 15
	protected override void OnCanvasHierarchyChanged() { }

	// RVA: 0x208DD2C Offset: 0x208DD2C VA: 0x208DD2C Slot: 36
	public virtual void OnCullingChanged() { }

	// RVA: 0x208DDCC Offset: 0x208DDCC VA: 0x208DDCC Slot: 37
	public virtual void Rebuild(CanvasUpdate update) { }

	// RVA: 0x208DEC0 Offset: 0x208DEC0 VA: 0x208DEC0 Slot: 38
	public virtual void LayoutComplete() { }

	// RVA: 0x208DEC4 Offset: 0x208DEC4 VA: 0x208DEC4 Slot: 39
	public virtual void GraphicUpdateComplete() { }

	// RVA: 0x208DEC8 Offset: 0x208DEC8 VA: 0x208DEC8 Slot: 40
	protected virtual void UpdateMaterial() { }

	// RVA: 0x208DF84 Offset: 0x208DF84 VA: 0x208DF84 Slot: 41
	protected virtual void UpdateGeometry() { }

	// RVA: 0x208E32C Offset: 0x208E32C VA: 0x208E32C
	private void DoMeshGeneration() { }

	// RVA: 0x208DF94 Offset: 0x208DF94 VA: 0x208DF94
	private void DoLegacyMeshGeneration() { }

	// RVA: 0x208E6F8 Offset: 0x208E6F8 VA: 0x208E6F8
	protected static Mesh get_workerMesh() { }

	[EditorBrowsableAttribute] // RVA: 0xDEBE34 Offset: 0xDEBE34 VA: 0xDEBE34
	[ObsoleteAttribute] // RVA: 0xDEBE34 Offset: 0xDEBE34 VA: 0xDEBE34
	// RVA: 0x208E83C Offset: 0x208E83C VA: 0x208E83C Slot: 42
	protected virtual void OnFillVBO(List<UIVertex> vbo) { }

	[ObsoleteAttribute] // RVA: 0xDEBE88 Offset: 0xDEBE88 VA: 0xDEBE88
	// RVA: 0x208E840 Offset: 0x208E840 VA: 0x208E840 Slot: 43
	protected virtual void OnPopulateMesh(Mesh m) { }

	// RVA: 0x208E8E8 Offset: 0x208E8E8 VA: 0x208E8E8 Slot: 44
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	// RVA: 0x208EC88 Offset: 0x208EC88 VA: 0x208EC88 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x208EC98 Offset: 0x208EC98 VA: 0x208EC98 Slot: 45
	public virtual void SetNativeSize() { }

	// RVA: 0x208EC9C Offset: 0x208EC9C VA: 0x208EC9C Slot: 46
	public virtual bool Raycast(Vector2 sp, Camera eventCamera) { }

	// RVA: 0x208F114 Offset: 0x208F114 VA: 0x208F114
	public Vector2 PixelAdjustPoint(Vector2 point) { }

	// RVA: 0x208EB50 Offset: 0x208EB50 VA: 0x208EB50
	public Rect GetPixelAdjustedRect() { }

	// RVA: 0x208F260 Offset: 0x208F260 VA: 0x208F260 Slot: 47
	public virtual void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	// RVA: 0x208F27C Offset: 0x208F27C VA: 0x208F27C Slot: 48
	public virtual void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha, bool useRGB) { }

	// RVA: 0x208F4C8 Offset: 0x208F4C8 VA: 0x208F4C8
	private static Color CreateColorFromAlpha(float alpha) { }

	// RVA: 0x208F4F0 Offset: 0x208F4F0 VA: 0x208F4F0 Slot: 49
	public virtual void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	// RVA: 0x208F598 Offset: 0x208F598 VA: 0x208F598
	public void RegisterDirtyLayoutCallback(UnityAction action) { }

	// RVA: 0x208F618 Offset: 0x208F618 VA: 0x208F618
	public void UnregisterDirtyLayoutCallback(UnityAction action) { }

	// RVA: 0x208F698 Offset: 0x208F698 VA: 0x208F698
	public void RegisterDirtyVerticesCallback(UnityAction action) { }

	// RVA: 0x208F718 Offset: 0x208F718 VA: 0x208F718
	public void UnregisterDirtyVerticesCallback(UnityAction action) { }

	// RVA: 0x208F798 Offset: 0x208F798 VA: 0x208F798
	public void RegisterDirtyMaterialCallback(UnityAction action) { }

	// RVA: 0x208F818 Offset: 0x208F818 VA: 0x208F818
	public void UnregisterDirtyMaterialCallback(UnityAction action) { }

	// RVA: 0x208F898 Offset: 0x208F898 VA: 0x208F898
	private static void .cctor() { }

	// RVA: 0x208F91C Offset: 0x208F91C VA: 0x208F91C Slot: 18
	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }
}

// Namespace: UnityEngine.UI
[AddComponentMenu] // RVA: 0xDE8EDC Offset: 0xDE8EDC VA: 0xDE8EDC
[RequireComponent] // RVA: 0xDE8EDC Offset: 0xDE8EDC VA: 0xDE8EDC
