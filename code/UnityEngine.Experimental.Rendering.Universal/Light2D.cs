// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 345463-345742

public sealed class Light2D : MonoBehaviour // TypeDefIndex: 5865
{
	// Fields
	[NotKeyableAttribute] // RVA: 0xE00A8C Offset: 0xE00A8C VA: 0xE00A8C
	[SerializeField] // RVA: 0xE00A8C Offset: 0xE00A8C VA: 0xE00A8C
	private Light2D.LightType m_LightType; // 0x18
	private Light2D.LightType m_PreviousLightType; // 0x1C
	[SerializeField] // RVA: 0xE00AC4 Offset: 0xE00AC4 VA: 0xE00AC4
	[FormerlySerializedAsAttribute] // RVA: 0xE00AC4 Offset: 0xE00AC4 VA: 0xE00AC4
	private int m_BlendStyleIndex; // 0x20
	[SerializeField] // RVA: 0xE00B10 Offset: 0xE00B10 VA: 0xE00B10
	private float m_FalloffIntensity; // 0x24
	[ColorUsageAttribute] // RVA: 0xE00B20 Offset: 0xE00B20 VA: 0xE00B20
	[SerializeField] // RVA: 0xE00B20 Offset: 0xE00B20 VA: 0xE00B20
	private Color m_Color; // 0x28
	[SerializeField] // RVA: 0xE00B5C Offset: 0xE00B5C VA: 0xE00B5C
	private float m_Intensity; // 0x38
	[SerializeField] // RVA: 0xE00B6C Offset: 0xE00B6C VA: 0xE00B6C
	private float m_LightVolumeOpacity; // 0x3C
	[SerializeField] // RVA: 0xE00B7C Offset: 0xE00B7C VA: 0xE00B7C
	private int[] m_ApplyToSortingLayers; // 0x40
	[SerializeField] // RVA: 0xE00B8C Offset: 0xE00B8C VA: 0xE00B8C
	private Sprite m_LightCookieSprite; // 0x48
	[SerializeField] // RVA: 0xE00B9C Offset: 0xE00B9C VA: 0xE00B9C
	private bool m_UseNormalMap; // 0x50
	[SerializeField] // RVA: 0xE00BAC Offset: 0xE00BAC VA: 0xE00BAC
	private int m_LightOrder; // 0x54
	[SerializeField] // RVA: 0xE00BBC Offset: 0xE00BBC VA: 0xE00BBC
	private bool m_AlphaBlendOnOverlap; // 0x58
	private int m_PreviousLightOrder; // 0x5C
	private int m_PreviousBlendStyleIndex; // 0x60
	private float m_PreviousLightVolumeOpacity; // 0x64
	private bool m_PreviousLightCookieSpriteExists; // 0x68
	private Sprite m_PreviousLightCookieSprite; // 0x70
	private Mesh m_Mesh; // 0x78
	private int m_LightCullingIndex; // 0x80
	private Bounds m_LocalBounds; // 0x84
	[RangeAttribute] // RVA: 0xE00BCC Offset: 0xE00BCC VA: 0xE00BCC
	[SerializeField] // RVA: 0xE00BCC Offset: 0xE00BCC VA: 0xE00BCC
	private float m_ShadowIntensity; // 0x9C
	[RangeAttribute] // RVA: 0xE00C0C Offset: 0xE00C0C VA: 0xE00C0C
	[SerializeField] // RVA: 0xE00C0C Offset: 0xE00C0C VA: 0xE00C0C
	private float m_ShadowVolumeIntensity; // 0xA0
	private static SortingLayer[] s_SortingLayers; // 0x0
	[SerializeField] // RVA: 0xE00C4C Offset: 0xE00C4C VA: 0xE00C4C
	private float m_PointLightInnerAngle; // 0xA4
	[SerializeField] // RVA: 0xE00C5C Offset: 0xE00C5C VA: 0xE00C5C
	private float m_PointLightOuterAngle; // 0xA8
	[SerializeField] // RVA: 0xE00C6C Offset: 0xE00C6C VA: 0xE00C6C
	private float m_PointLightInnerRadius; // 0xAC
	[SerializeField] // RVA: 0xE00C7C Offset: 0xE00C7C VA: 0xE00C7C
	private float m_PointLightOuterRadius; // 0xB0
	[SerializeField] // RVA: 0xE00C8C Offset: 0xE00C8C VA: 0xE00C8C
	private float m_PointLightDistance; // 0xB4
	[NotKeyableAttribute] // RVA: 0xE00C9C Offset: 0xE00C9C VA: 0xE00C9C
	[SerializeField] // RVA: 0xE00C9C Offset: 0xE00C9C VA: 0xE00C9C
	private Light2D.PointLightQuality m_PointLightQuality; // 0xB8
	[SerializeField] // RVA: 0xE00CD4 Offset: 0xE00CD4 VA: 0xE00CD4
	private int m_ShapeLightParametricSides; // 0xBC
	[SerializeField] // RVA: 0xE00CE4 Offset: 0xE00CE4 VA: 0xE00CE4
	private float m_ShapeLightParametricAngleOffset; // 0xC0
	[SerializeField] // RVA: 0xE00CF4 Offset: 0xE00CF4 VA: 0xE00CF4
	private float m_ShapeLightParametricRadius; // 0xC4
	[SerializeField] // RVA: 0xE00D04 Offset: 0xE00D04 VA: 0xE00D04
	private float m_ShapeLightFalloffSize; // 0xC8
	[SerializeField] // RVA: 0xE00D14 Offset: 0xE00D14 VA: 0xE00D14
	private Vector2 m_ShapeLightFalloffOffset; // 0xCC
	[SerializeField] // RVA: 0xE00D24 Offset: 0xE00D24 VA: 0xE00D24
	private Vector3[] m_ShapePath; // 0xD8
	private float m_PreviousShapeLightFalloffSize; // 0xE0
	private int m_PreviousShapeLightParametricSides; // 0xE4
	private float m_PreviousShapeLightParametricAngleOffset; // 0xE8
	private float m_PreviousShapeLightParametricRadius; // 0xEC
	private Vector2 m_PreviousShapeLightFalloffOffset; // 0xF0

	// Properties
	public Light2D.LightType lightType { get; set; }
	public int blendStyleIndex { get; set; }
	public float shadowIntensity { get; set; }
	public float shadowVolumeIntensity { get; set; }
	public Color color { get; set; }
	public float intensity { get; set; }
	public float volumeOpacity { get; }
	public Sprite lightCookieSprite { get; }
	public float falloffIntensity { get; }
	public bool useNormalMap { get; }
	public bool alphaBlendOnOverlap { get; }
	public int lightOrder { get; set; }
	internal int lightCullingIndex { get; }
	public float pointLightInnerAngle { get; set; }
	public float pointLightOuterAngle { get; set; }
	public float pointLightInnerRadius { get; set; }
	public float pointLightOuterRadius { get; set; }
	public float pointLightDistance { get; }
	public Light2D.PointLightQuality pointLightQuality { get; }
	public int shapeLightParametricSides { get; }
	public float shapeLightParametricAngleOffset { get; }
	public float shapeLightParametricRadius { get; }
	public float shapeLightFalloffSize { get; }
	public Vector2 shapeLightFalloffOffset { get; }
	public Vector3[] shapePath { get; }

	// Methods

	// RVA: 0x1C26698 Offset: 0x1C26698 VA: 0x1C26698
	public Light2D.LightType get_lightType() { }

	// RVA: 0x1C266A0 Offset: 0x1C266A0 VA: 0x1C266A0
	public void set_lightType(Light2D.LightType value) { }

	// RVA: 0x1C266A8 Offset: 0x1C266A8 VA: 0x1C266A8
	public int get_blendStyleIndex() { }

	// RVA: 0x1C266B0 Offset: 0x1C266B0 VA: 0x1C266B0
	public void set_blendStyleIndex(int value) { }

	// RVA: 0x1C266B8 Offset: 0x1C266B8 VA: 0x1C266B8
	public float get_shadowIntensity() { }

	// RVA: 0x1C266C0 Offset: 0x1C266C0 VA: 0x1C266C0
	public void set_shadowIntensity(float value) { }

	// RVA: 0x1C2673C Offset: 0x1C2673C VA: 0x1C2673C
	public float get_shadowVolumeIntensity() { }

	// RVA: 0x1C26744 Offset: 0x1C26744 VA: 0x1C26744
	public void set_shadowVolumeIntensity(float value) { }

	// RVA: 0x1C267C0 Offset: 0x1C267C0 VA: 0x1C267C0
	public Color get_color() { }

	// RVA: 0x1C267CC Offset: 0x1C267CC VA: 0x1C267CC
	public void set_color(Color value) { }

	// RVA: 0x1C267D8 Offset: 0x1C267D8 VA: 0x1C267D8
	public float get_intensity() { }

	// RVA: 0x1C267E0 Offset: 0x1C267E0 VA: 0x1C267E0
	public void set_intensity(float value) { }

	// RVA: 0x1C267E8 Offset: 0x1C267E8 VA: 0x1C267E8
	public float get_volumeOpacity() { }

	// RVA: 0x1C267F0 Offset: 0x1C267F0 VA: 0x1C267F0
	public Sprite get_lightCookieSprite() { }

	// RVA: 0x1C267F8 Offset: 0x1C267F8 VA: 0x1C267F8
	public float get_falloffIntensity() { }

	// RVA: 0x1C26800 Offset: 0x1C26800 VA: 0x1C26800
	public bool get_useNormalMap() { }

	// RVA: 0x1C26808 Offset: 0x1C26808 VA: 0x1C26808
	public bool get_alphaBlendOnOverlap() { }

	// RVA: 0x1C26810 Offset: 0x1C26810 VA: 0x1C26810
	public int get_lightOrder() { }

	// RVA: 0x1C26818 Offset: 0x1C26818 VA: 0x1C26818
	public void set_lightOrder(int value) { }

	// RVA: 0x1C26820 Offset: 0x1C26820 VA: 0x1C26820
	internal int get_lightCullingIndex() { }

	// RVA: 0x1C26828 Offset: 0x1C26828 VA: 0x1C26828
	internal static void SetupCulling(ScriptableRenderContext context, Camera camera) { }

	// RVA: 0x1C26DC0 Offset: 0x1C26DC0 VA: 0x1C26DC0
	internal static bool IsSceneLit(Camera camera) { }

	// RVA: 0x1C26FD0 Offset: 0x1C26FD0 VA: 0x1C26FD0
	internal static List<Light2D> GetLightsByBlendStyle(int blendStyleIndex) { }

	// RVA: 0x1C2705C Offset: 0x1C2705C VA: 0x1C2705C
	internal int GetTopMostLitLayer() { }

	// RVA: 0x1C271D4 Offset: 0x1C271D4 VA: 0x1C271D4
	private void UpdateMesh() { }

	// RVA: 0x1C273AC Offset: 0x1C273AC VA: 0x1C273AC
	internal bool IsLitLayer(int layer) { }

	// RVA: 0x1C2741C Offset: 0x1C2741C VA: 0x1C2741C
	private void InsertLight() { }

	// RVA: 0x1C27528 Offset: 0x1C27528 VA: 0x1C27528
	private void UpdateBlendStyle() { }

	// RVA: 0x1C26D98 Offset: 0x1C26D98 VA: 0x1C26D98
	internal BoundingSphere GetBoundingSphere() { }

	// RVA: 0x1C271DC Offset: 0x1C271DC VA: 0x1C271DC
	internal Mesh GetMesh(bool forceUpdate = False) { }

	// RVA: 0x1C26F1C Offset: 0x1C26F1C VA: 0x1C26F1C
	internal bool IsLightVisible(Camera camera) { }

	// RVA: 0x1C2760C Offset: 0x1C2760C VA: 0x1C2760C
	internal void ErrorIfDuplicateGlobalLight() { }

	// RVA: 0x1C28E10 Offset: 0x1C28E10 VA: 0x1C28E10
	private void Awake() { }

	// RVA: 0x1C28E18 Offset: 0x1C28E18 VA: 0x1C28E18
	private void OnEnable() { }

	// RVA: 0x1C2902C Offset: 0x1C2902C VA: 0x1C2902C
	private void OnDisable() { }

	// RVA: 0x1C29214 Offset: 0x1C29214 VA: 0x1C29214
	internal List<Vector2> GetFalloffShape() { }

	// RVA: 0x1C2948C Offset: 0x1C2948C VA: 0x1C2948C
	internal static Light2D.LightStats GetLightStatsByLayer(int layer, Camera camera) { }

	// RVA: 0x1C29670 Offset: 0x1C29670 VA: 0x1C29670
	private void LateUpdate() { }

	// RVA: 0x1C299AC Offset: 0x1C299AC VA: 0x1C299AC
	public float get_pointLightInnerAngle() { }

	// RVA: 0x1C299B4 Offset: 0x1C299B4 VA: 0x1C299B4
	public void set_pointLightInnerAngle(float value) { }

	// RVA: 0x1C299BC Offset: 0x1C299BC VA: 0x1C299BC
	public float get_pointLightOuterAngle() { }

	// RVA: 0x1C299C4 Offset: 0x1C299C4 VA: 0x1C299C4
	public void set_pointLightOuterAngle(float value) { }

	// RVA: 0x1C299CC Offset: 0x1C299CC VA: 0x1C299CC
	public float get_pointLightInnerRadius() { }

	// RVA: 0x1C299D4 Offset: 0x1C299D4 VA: 0x1C299D4
	public void set_pointLightInnerRadius(float value) { }

	// RVA: 0x1C299DC Offset: 0x1C299DC VA: 0x1C299DC
	public float get_pointLightOuterRadius() { }

	// RVA: 0x1C299E4 Offset: 0x1C299E4 VA: 0x1C299E4
	public void set_pointLightOuterRadius(float value) { }

	// RVA: 0x1C299EC Offset: 0x1C299EC VA: 0x1C299EC
	public float get_pointLightDistance() { }

	// RVA: 0x1C299F4 Offset: 0x1C299F4 VA: 0x1C299F4
	public Light2D.PointLightQuality get_pointLightQuality() { }

	// RVA: 0x1C27848 Offset: 0x1C27848 VA: 0x1C27848
	private BoundingSphere GetPointLightBoundingSphere() { }

	// RVA: 0x1C299FC Offset: 0x1C299FC VA: 0x1C299FC
	public int get_shapeLightParametricSides() { }

	// RVA: 0x1C29A04 Offset: 0x1C29A04 VA: 0x1C29A04
	public float get_shapeLightParametricAngleOffset() { }

	// RVA: 0x1C29A0C Offset: 0x1C29A0C VA: 0x1C29A0C
	public float get_shapeLightParametricRadius() { }

	// RVA: 0x1C29A14 Offset: 0x1C29A14 VA: 0x1C29A14
	public float get_shapeLightFalloffSize() { }

	// RVA: 0x1C29A1C Offset: 0x1C29A1C VA: 0x1C29A1C
	public Vector2 get_shapeLightFalloffOffset() { }

	// RVA: 0x1C29A24 Offset: 0x1C29A24 VA: 0x1C29A24
	public Vector3[] get_shapePath() { }

	// RVA: 0x1C27838 Offset: 0x1C27838 VA: 0x1C27838
	internal bool IsShapeLight() { }

	// RVA: 0x1C27880 Offset: 0x1C27880 VA: 0x1C27880
	private BoundingSphere GetShapeLightBoundingSphere() { }

	// RVA: 0x1C29A2C Offset: 0x1C29A2C VA: 0x1C29A2C
	public void .ctor() { }
}

// Namespace: 
