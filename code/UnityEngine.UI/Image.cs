// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 298216-298505

public class Image : MaskableGraphic, ISerializationCallbackReceiver, ILayoutElement, ICanvasRaycastFilter // TypeDefIndex: 4736
{
	// Fields
	protected static Material s_ETC1DefaultUI; // 0x0
	[FormerlySerializedAsAttribute] // RVA: 0xDEA6A4 Offset: 0xDEA6A4 VA: 0xDEA6A4
	[SerializeField] // RVA: 0xDEA6A4 Offset: 0xDEA6A4 VA: 0xDEA6A4
	private Sprite m_Sprite; // 0xC0
	private Sprite m_OverrideSprite; // 0xC8
	[SerializeField] // RVA: 0xDEA6F0 Offset: 0xDEA6F0 VA: 0xDEA6F0
	private Image.Type m_Type; // 0xD0
	[SerializeField] // RVA: 0xDEA700 Offset: 0xDEA700 VA: 0xDEA700
	private bool m_PreserveAspect; // 0xD4
	[SerializeField] // RVA: 0xDEA710 Offset: 0xDEA710 VA: 0xDEA710
	private bool m_FillCenter; // 0xD5
	[SerializeField] // RVA: 0xDEA720 Offset: 0xDEA720 VA: 0xDEA720
	private Image.FillMethod m_FillMethod; // 0xD8
	[RangeAttribute] // RVA: 0xDEA730 Offset: 0xDEA730 VA: 0xDEA730
	[SerializeField] // RVA: 0xDEA730 Offset: 0xDEA730 VA: 0xDEA730
	private float m_FillAmount; // 0xDC
	[SerializeField] // RVA: 0xDEA770 Offset: 0xDEA770 VA: 0xDEA770
	private bool m_FillClockwise; // 0xE0
	[SerializeField] // RVA: 0xDEA780 Offset: 0xDEA780 VA: 0xDEA780
	private int m_FillOrigin; // 0xE4
	private float m_AlphaHitTestMinimumThreshold; // 0xE8
	private bool m_Tracked; // 0xEC
	[SerializeField] // RVA: 0xDEA790 Offset: 0xDEA790 VA: 0xDEA790
	private bool m_UseSpriteMesh; // 0xED
	[SerializeField] // RVA: 0xDEA7A0 Offset: 0xDEA7A0 VA: 0xDEA7A0
	private float m_PixelsPerUnitMultiplier; // 0xF0
	private float m_CachedReferencePixelsPerUnit; // 0xF4
	private static readonly Vector2[] s_VertScratch; // 0x8
	private static readonly Vector2[] s_UVScratch; // 0x10
	private static readonly Vector3[] s_Xy; // 0x18
	private static readonly Vector3[] s_Uv; // 0x20
	private static List<Image> m_TrackedTexturelessImages; // 0x28
	private static bool s_Initialized; // 0x30

	// Properties
	public Sprite sprite { get; set; }
	public Sprite overrideSprite { get; set; }
	private Sprite activeSprite { get; }
	public Image.Type type { get; set; }
	public bool preserveAspect { get; set; }
	public bool fillCenter { get; set; }
	public Image.FillMethod fillMethod { get; set; }
	public float fillAmount { get; set; }
	public bool fillClockwise { get; set; }
	public int fillOrigin { get; set; }
	[ObsoleteAttribute] // RVA: 0xDED88C Offset: 0xDED88C VA: 0xDED88C
	public float eventAlphaThreshold { get; set; }
	public float alphaHitTestMinimumThreshold { get; set; }
	public bool useSpriteMesh { get; set; }
	public static Material defaultETC1GraphicMaterial { get; }
	public override Texture mainTexture { get; }
	public bool hasBorder { get; }
	public float pixelsPerUnitMultiplier { get; set; }
	public float pixelsPerUnit { get; }
	protected float multipliedPixelsPerUnit { get; }
	public override Material material { get; set; }
	public virtual float minWidth { get; }
	public virtual float preferredWidth { get; }
	public virtual float flexibleWidth { get; }
	public virtual float minHeight { get; }
	public virtual float preferredHeight { get; }
	public virtual float flexibleHeight { get; }
	public virtual int layoutPriority { get; }

	// Methods

	// RVA: 0x2092EA4 Offset: 0x2092EA4 VA: 0x2092EA4
	public Sprite get_sprite() { }

	// RVA: 0x2092EAC Offset: 0x2092EAC VA: 0x2092EAC
	public void set_sprite(Sprite value) { }

	// RVA: 0x20932C4 Offset: 0x20932C4 VA: 0x20932C4
	public void DisableSpriteOptimizations() { }

	// RVA: 0x20932CC Offset: 0x20932CC VA: 0x20932CC
	public Sprite get_overrideSprite() { }

	// RVA: 0x2093358 Offset: 0x2093358 VA: 0x2093358
	public void set_overrideSprite(Sprite value) { }

	// RVA: 0x20932D0 Offset: 0x20932D0 VA: 0x20932D0
	private Sprite get_activeSprite() { }

	// RVA: 0x20933E8 Offset: 0x20933E8 VA: 0x20933E8
	public Image.Type get_type() { }

	// RVA: 0x20933F0 Offset: 0x20933F0 VA: 0x20933F0
	public void set_type(Image.Type value) { }

	// RVA: 0x2093478 Offset: 0x2093478 VA: 0x2093478
	public bool get_preserveAspect() { }

	// RVA: 0x2093480 Offset: 0x2093480 VA: 0x2093480
	public void set_preserveAspect(bool value) { }

	// RVA: 0x2093508 Offset: 0x2093508 VA: 0x2093508
	public bool get_fillCenter() { }

	// RVA: 0x2093510 Offset: 0x2093510 VA: 0x2093510
	public void set_fillCenter(bool value) { }

	// RVA: 0x2093598 Offset: 0x2093598 VA: 0x2093598
	public Image.FillMethod get_fillMethod() { }

	// RVA: 0x20935A0 Offset: 0x20935A0 VA: 0x20935A0
	public void set_fillMethod(Image.FillMethod value) { }

	// RVA: 0x2093620 Offset: 0x2093620 VA: 0x2093620
	public float get_fillAmount() { }

	// RVA: 0x2093628 Offset: 0x2093628 VA: 0x2093628
	public void set_fillAmount(float value) { }

	// RVA: 0x20936DC Offset: 0x20936DC VA: 0x20936DC
	public bool get_fillClockwise() { }

	// RVA: 0x20936E4 Offset: 0x20936E4 VA: 0x20936E4
	public void set_fillClockwise(bool value) { }

	// RVA: 0x209376C Offset: 0x209376C VA: 0x209376C
	public int get_fillOrigin() { }

	// RVA: 0x2093774 Offset: 0x2093774 VA: 0x2093774
	public void set_fillOrigin(int value) { }

	// RVA: 0x20937FC Offset: 0x20937FC VA: 0x20937FC
	public float get_eventAlphaThreshold() { }

	// RVA: 0x209380C Offset: 0x209380C VA: 0x209380C
	public void set_eventAlphaThreshold(float value) { }

	// RVA: 0x209381C Offset: 0x209381C VA: 0x209381C
	public float get_alphaHitTestMinimumThreshold() { }

	// RVA: 0x2093824 Offset: 0x2093824 VA: 0x2093824
	public void set_alphaHitTestMinimumThreshold(float value) { }

	// RVA: 0x209382C Offset: 0x209382C VA: 0x209382C
	public bool get_useSpriteMesh() { }

	// RVA: 0x2093834 Offset: 0x2093834 VA: 0x2093834
	public void set_useSpriteMesh(bool value) { }

	// RVA: 0x20938BC Offset: 0x20938BC VA: 0x20938BC
	protected void .ctor() { }

	// RVA: 0x2093908 Offset: 0x2093908 VA: 0x2093908
	public static Material get_defaultETC1GraphicMaterial() { }

	// RVA: 0x2093A00 Offset: 0x2093A00 VA: 0x2093A00 Slot: 35
	public override Texture get_mainTexture() { }

	// RVA: 0x2093B9C Offset: 0x2093B9C VA: 0x2093B9C
	public bool get_hasBorder() { }

	// RVA: 0x2093C68 Offset: 0x2093C68 VA: 0x2093C68
	public float get_pixelsPerUnitMultiplier() { }

	// RVA: 0x2093C70 Offset: 0x2093C70 VA: 0x2093C70
	public void set_pixelsPerUnitMultiplier(float value) { }

	// RVA: 0x2093CF4 Offset: 0x2093CF4 VA: 0x2093CF4
	public float get_pixelsPerUnit() { }

	// RVA: 0x2093E08 Offset: 0x2093E08 VA: 0x2093E08
	protected float get_multipliedPixelsPerUnit() { }

	// RVA: 0x2093E30 Offset: 0x2093E30 VA: 0x2093E30 Slot: 32
	public override Material get_material() { }

	// RVA: 0x2093F88 Offset: 0x2093F88 VA: 0x2093F88 Slot: 33
	public override void set_material(Material value) { }

	// RVA: 0x2093F8C Offset: 0x2093F8C VA: 0x2093F8C Slot: 77
	public virtual void OnBeforeSerialize() { }

	// RVA: 0x2093F90 Offset: 0x2093F90 VA: 0x2093F90 Slot: 78
	public virtual void OnAfterDeserialize() { }

	// RVA: 0x2094044 Offset: 0x2094044 VA: 0x2094044
	private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize) { }

	// RVA: 0x20941A0 Offset: 0x20941A0 VA: 0x20941A0
	private Vector4 GetDrawingDimensions(bool shouldPreserveAspect) { }

	// RVA: 0x2094510 Offset: 0x2094510 VA: 0x2094510 Slot: 45
	public override void SetNativeSize() { }

	// RVA: 0x20946A8 Offset: 0x20946A8 VA: 0x20946A8 Slot: 44
	protected override void OnPopulateMesh(VertexHelper toFill) { }

	// RVA: 0x20931BC Offset: 0x20931BC VA: 0x20931BC
	private void TrackSprite() { }

	// RVA: 0x2097AD0 Offset: 0x2097AD0 VA: 0x2097AD0 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x2097AF8 Offset: 0x2097AF8 VA: 0x2097AF8 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x2097C00 Offset: 0x2097C00 VA: 0x2097C00 Slot: 40
	protected override void UpdateMaterial() { }

	// RVA: 0x2097D18 Offset: 0x2097D18 VA: 0x2097D18 Slot: 15
	protected override void OnCanvasHierarchyChanged() { }

	// RVA: 0x20947F8 Offset: 0x20947F8 VA: 0x20947F8
	private void GenerateSimpleSprite(VertexHelper vh, bool lPreserveAspect) { }

	// RVA: 0x2094B40 Offset: 0x2094B40 VA: 0x2094B40
	private void GenerateSprite(VertexHelper vh, bool lPreserveAspect) { }

	// RVA: 0x2094F7C Offset: 0x2094F7C VA: 0x2094F7C
	private void GenerateSlicedSprite(VertexHelper toFill) { }

	// RVA: 0x20956D0 Offset: 0x20956D0 VA: 0x20956D0
	private void GenerateTiledSprite(VertexHelper toFill) { }

	// RVA: 0x2098238 Offset: 0x2098238 VA: 0x2098238
	private static void AddQuad(VertexHelper vertexHelper, Vector3[] quadPositions, Color32 color, Vector3[] quadUVs) { }

	// RVA: 0x209802C Offset: 0x209802C VA: 0x209802C
	private static void AddQuad(VertexHelper vertexHelper, Vector2 posMin, Vector2 posMax, Color32 color, Vector2 uvMin, Vector2 uvMax) { }

	// RVA: 0x2097E30 Offset: 0x2097E30 VA: 0x2097E30
	private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect) { }

	// RVA: 0x2096B64 Offset: 0x2096B64 VA: 0x2096B64
	private void GenerateFilledSprite(VertexHelper toFill, bool preserveAspect) { }

	// RVA: 0x20983C0 Offset: 0x20983C0 VA: 0x20983C0
	private static bool RadialCut(Vector3[] xy, Vector3[] uv, float fill, bool invert, int corner) { }

	// RVA: 0x209852C Offset: 0x209852C VA: 0x209852C
	private static void RadialCut(Vector3[] xy, float cos, float sin, bool invert, int corner) { }

	// RVA: 0x2098AA4 Offset: 0x2098AA4 VA: 0x2098AA4 Slot: 79
	public virtual void CalculateLayoutInputHorizontal() { }

	// RVA: 0x2098AA8 Offset: 0x2098AA8 VA: 0x2098AA8 Slot: 80
	public virtual void CalculateLayoutInputVertical() { }

	// RVA: 0x2098AAC Offset: 0x2098AAC VA: 0x2098AAC Slot: 81
	public virtual float get_minWidth() { }

	// RVA: 0x2098AB4 Offset: 0x2098AB4 VA: 0x2098AB4 Slot: 82
	public virtual float get_preferredWidth() { }

	// RVA: 0x2098BA8 Offset: 0x2098BA8 VA: 0x2098BA8 Slot: 83
	public virtual float get_flexibleWidth() { }

	// RVA: 0x2098BB0 Offset: 0x2098BB0 VA: 0x2098BB0 Slot: 84
	public virtual float get_minHeight() { }

	// RVA: 0x2098BB8 Offset: 0x2098BB8 VA: 0x2098BB8 Slot: 85
	public virtual float get_preferredHeight() { }

	// RVA: 0x2098CAC Offset: 0x2098CAC VA: 0x2098CAC Slot: 86
	public virtual float get_flexibleHeight() { }

	// RVA: 0x2098CB4 Offset: 0x2098CB4 VA: 0x2098CB4 Slot: 87
	public virtual int get_layoutPriority() { }

	// RVA: 0x2098CBC Offset: 0x2098CBC VA: 0x2098CBC Slot: 88
	public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) { }

	// RVA: 0x2099054 Offset: 0x2099054 VA: 0x2099054
	private Vector2 MapCoordinate(Vector2 local, Rect rect) { }

	// RVA: 0x2099544 Offset: 0x2099544 VA: 0x2099544
	private static void RebuildImage(SpriteAtlas spriteAtlas) { }

	// RVA: 0x2097998 Offset: 0x2097998 VA: 0x2097998
	private static void TrackImage(Image g) { }

	// RVA: 0x2097B7C Offset: 0x2097B7C VA: 0x2097B7C
	private static void UnTrackImage(Image g) { }

	// RVA: 0x20996A4 Offset: 0x20996A4 VA: 0x20996A4 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x20996E0 Offset: 0x20996E0 VA: 0x20996E0
	private static void .cctor() { }
}

// Namespace: 
