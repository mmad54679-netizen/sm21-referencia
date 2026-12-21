// namespace: TMPro
// kind: class
// source: dump.cs lines 393883-394093

public class TMP_Settings : ScriptableObject // TypeDefIndex: 7128
{
	// Fields
	private static TMP_Settings s_Instance; // 0x0
	[SerializeField] // RVA: 0xE236AC Offset: 0xE236AC VA: 0xE236AC
	private bool m_enableWordWrapping; // 0x18
	[SerializeField] // RVA: 0xE236BC Offset: 0xE236BC VA: 0xE236BC
	private bool m_enableKerning; // 0x19
	[SerializeField] // RVA: 0xE236CC Offset: 0xE236CC VA: 0xE236CC
	private bool m_enableExtraPadding; // 0x1A
	[SerializeField] // RVA: 0xE236DC Offset: 0xE236DC VA: 0xE236DC
	private bool m_enableTintAllSprites; // 0x1B
	[SerializeField] // RVA: 0xE236EC Offset: 0xE236EC VA: 0xE236EC
	private bool m_enableParseEscapeCharacters; // 0x1C
	[SerializeField] // RVA: 0xE236FC Offset: 0xE236FC VA: 0xE236FC
	private bool m_EnableRaycastTarget; // 0x1D
	[SerializeField] // RVA: 0xE2370C Offset: 0xE2370C VA: 0xE2370C
	private bool m_GetFontFeaturesAtRuntime; // 0x1E
	[SerializeField] // RVA: 0xE2371C Offset: 0xE2371C VA: 0xE2371C
	private int m_missingGlyphCharacter; // 0x20
	[SerializeField] // RVA: 0xE2372C Offset: 0xE2372C VA: 0xE2372C
	private bool m_warningsDisabled; // 0x24
	[SerializeField] // RVA: 0xE2373C Offset: 0xE2373C VA: 0xE2373C
	private TMP_FontAsset m_defaultFontAsset; // 0x28
	[SerializeField] // RVA: 0xE2374C Offset: 0xE2374C VA: 0xE2374C
	private string m_defaultFontAssetPath; // 0x30
	[SerializeField] // RVA: 0xE2375C Offset: 0xE2375C VA: 0xE2375C
	private float m_defaultFontSize; // 0x38
	[SerializeField] // RVA: 0xE2376C Offset: 0xE2376C VA: 0xE2376C
	private float m_defaultAutoSizeMinRatio; // 0x3C
	[SerializeField] // RVA: 0xE2377C Offset: 0xE2377C VA: 0xE2377C
	private float m_defaultAutoSizeMaxRatio; // 0x40
	[SerializeField] // RVA: 0xE2378C Offset: 0xE2378C VA: 0xE2378C
	private Vector2 m_defaultTextMeshProTextContainerSize; // 0x44
	[SerializeField] // RVA: 0xE2379C Offset: 0xE2379C VA: 0xE2379C
	private Vector2 m_defaultTextMeshProUITextContainerSize; // 0x4C
	[SerializeField] // RVA: 0xE237AC Offset: 0xE237AC VA: 0xE237AC
	private bool m_autoSizeTextContainer; // 0x54
	[SerializeField] // RVA: 0xE237BC Offset: 0xE237BC VA: 0xE237BC
	private List<TMP_FontAsset> m_fallbackFontAssets; // 0x58
	[SerializeField] // RVA: 0xE237CC Offset: 0xE237CC VA: 0xE237CC
	private bool m_matchMaterialPreset; // 0x60
	[SerializeField] // RVA: 0xE237DC Offset: 0xE237DC VA: 0xE237DC
	private TMP_SpriteAsset m_defaultSpriteAsset; // 0x68
	[SerializeField] // RVA: 0xE237EC Offset: 0xE237EC VA: 0xE237EC
	private string m_defaultSpriteAssetPath; // 0x70
	[SerializeField] // RVA: 0xE237FC Offset: 0xE237FC VA: 0xE237FC
	private string m_defaultColorGradientPresetsPath; // 0x78
	[SerializeField] // RVA: 0xE2380C Offset: 0xE2380C VA: 0xE2380C
	private bool m_enableEmojiSupport; // 0x80
	[SerializeField] // RVA: 0xE2381C Offset: 0xE2381C VA: 0xE2381C
	private TMP_StyleSheet m_defaultStyleSheet; // 0x88
	[SerializeField] // RVA: 0xE2382C Offset: 0xE2382C VA: 0xE2382C
	private TextAsset m_leadingCharacters; // 0x90
	[SerializeField] // RVA: 0xE2383C Offset: 0xE2383C VA: 0xE2383C
	private TextAsset m_followingCharacters; // 0x98
	[SerializeField] // RVA: 0xE2384C Offset: 0xE2384C VA: 0xE2384C
	private TMP_Settings.LineBreakingTable m_linebreakingRules; // 0xA0

	// Properties
	public static string version { get; }
	public static bool enableWordWrapping { get; }
	public static bool enableKerning { get; }
	public static bool enableExtraPadding { get; }
	public static bool enableTintAllSprites { get; }
	public static bool enableParseEscapeCharacters { get; }
	public static bool enableRaycastTarget { get; }
	public static bool getFontFeaturesAtRuntime { get; }
	public static int missingGlyphCharacter { get; set; }
	public static bool warningsDisabled { get; }
	public static TMP_FontAsset defaultFontAsset { get; }
	public static string defaultFontAssetPath { get; }
	public static float defaultFontSize { get; }
	public static float defaultTextAutoSizingMinRatio { get; }
	public static float defaultTextAutoSizingMaxRatio { get; }
	public static Vector2 defaultTextMeshProTextContainerSize { get; }
	public static Vector2 defaultTextMeshProUITextContainerSize { get; }
	public static bool autoSizeTextContainer { get; }
	public static List<TMP_FontAsset> fallbackFontAssets { get; }
	public static bool matchMaterialPreset { get; }
	public static TMP_SpriteAsset defaultSpriteAsset { get; }
	public static string defaultSpriteAssetPath { get; }
	public static string defaultColorGradientPresetsPath { get; }
	public static bool enableEmojiSupport { get; set; }
	public static TMP_StyleSheet defaultStyleSheet { get; }
	public static TextAsset leadingCharacters { get; }
	public static TextAsset followingCharacters { get; }
	public static TMP_Settings.LineBreakingTable linebreakingRules { get; }
	public static TMP_Settings instance { get; }

	// Methods

	// RVA: 0x15127EC Offset: 0x15127EC VA: 0x15127EC
	public static string get_version() { }

	// RVA: 0x1512834 Offset: 0x1512834 VA: 0x1512834
	public static bool get_enableWordWrapping() { }

	// RVA: 0x151290C Offset: 0x151290C VA: 0x151290C
	public static bool get_enableKerning() { }

	// RVA: 0x151292C Offset: 0x151292C VA: 0x151292C
	public static bool get_enableExtraPadding() { }

	// RVA: 0x151294C Offset: 0x151294C VA: 0x151294C
	public static bool get_enableTintAllSprites() { }

	// RVA: 0x151296C Offset: 0x151296C VA: 0x151296C
	public static bool get_enableParseEscapeCharacters() { }

	// RVA: 0x151298C Offset: 0x151298C VA: 0x151298C
	public static bool get_enableRaycastTarget() { }

	// RVA: 0x15129AC Offset: 0x15129AC VA: 0x15129AC
	public static bool get_getFontFeaturesAtRuntime() { }

	// RVA: 0x15129CC Offset: 0x15129CC VA: 0x15129CC
	public static int get_missingGlyphCharacter() { }

	// RVA: 0x15129EC Offset: 0x15129EC VA: 0x15129EC
	public static void set_missingGlyphCharacter(int value) { }

	// RVA: 0x1512A18 Offset: 0x1512A18 VA: 0x1512A18
	public static bool get_warningsDisabled() { }

	// RVA: 0x1512A38 Offset: 0x1512A38 VA: 0x1512A38
	public static TMP_FontAsset get_defaultFontAsset() { }

	// RVA: 0x1512A58 Offset: 0x1512A58 VA: 0x1512A58
	public static string get_defaultFontAssetPath() { }

	// RVA: 0x1512A78 Offset: 0x1512A78 VA: 0x1512A78
	public static float get_defaultFontSize() { }

	// RVA: 0x1512A98 Offset: 0x1512A98 VA: 0x1512A98
	public static float get_defaultTextAutoSizingMinRatio() { }

	// RVA: 0x1512AB8 Offset: 0x1512AB8 VA: 0x1512AB8
	public static float get_defaultTextAutoSizingMaxRatio() { }

	// RVA: 0x1512AD8 Offset: 0x1512AD8 VA: 0x1512AD8
	public static Vector2 get_defaultTextMeshProTextContainerSize() { }

	// RVA: 0x1512AF8 Offset: 0x1512AF8 VA: 0x1512AF8
	public static Vector2 get_defaultTextMeshProUITextContainerSize() { }

	// RVA: 0x1512B18 Offset: 0x1512B18 VA: 0x1512B18
	public static bool get_autoSizeTextContainer() { }

	// RVA: 0x1512B38 Offset: 0x1512B38 VA: 0x1512B38
	public static List<TMP_FontAsset> get_fallbackFontAssets() { }

	// RVA: 0x1512B58 Offset: 0x1512B58 VA: 0x1512B58
	public static bool get_matchMaterialPreset() { }

	// RVA: 0x1512B78 Offset: 0x1512B78 VA: 0x1512B78
	public static TMP_SpriteAsset get_defaultSpriteAsset() { }

	// RVA: 0x1512B98 Offset: 0x1512B98 VA: 0x1512B98
	public static string get_defaultSpriteAssetPath() { }

	// RVA: 0x1512BB8 Offset: 0x1512BB8 VA: 0x1512BB8
	public static string get_defaultColorGradientPresetsPath() { }

	// RVA: 0x1512BD8 Offset: 0x1512BD8 VA: 0x1512BD8
	public static bool get_enableEmojiSupport() { }

	// RVA: 0x1512BF8 Offset: 0x1512BF8 VA: 0x1512BF8
	public static void set_enableEmojiSupport(bool value) { }

	// RVA: 0x1512C28 Offset: 0x1512C28 VA: 0x1512C28
	public static TMP_StyleSheet get_defaultStyleSheet() { }

	// RVA: 0x1512C48 Offset: 0x1512C48 VA: 0x1512C48
	public static TextAsset get_leadingCharacters() { }

	// RVA: 0x1512C68 Offset: 0x1512C68 VA: 0x1512C68
	public static TextAsset get_followingCharacters() { }

	// RVA: 0x1512C88 Offset: 0x1512C88 VA: 0x1512C88
	public static TMP_Settings.LineBreakingTable get_linebreakingRules() { }

	// RVA: 0x1512854 Offset: 0x1512854 VA: 0x1512854
	public static TMP_Settings get_instance() { }

	// RVA: 0x1512DC8 Offset: 0x1512DC8 VA: 0x1512DC8
	public static TMP_Settings LoadDefaultSettings() { }

	// RVA: 0x1512EBC Offset: 0x1512EBC VA: 0x1512EBC
	public static TMP_Settings GetSettings() { }

	// RVA: 0x1512F48 Offset: 0x1512F48 VA: 0x1512F48
	public static TMP_FontAsset GetFontAsset() { }

	// RVA: 0x1512FDC Offset: 0x1512FDC VA: 0x1512FDC
	public static TMP_SpriteAsset GetSpriteAsset() { }

	// RVA: 0x1513070 Offset: 0x1513070 VA: 0x1513070
	public static TMP_StyleSheet GetStyleSheet() { }

	// RVA: 0x1512CBC Offset: 0x1512CBC VA: 0x1512CBC
	public static void LoadLinebreakingRules() { }

	// RVA: 0x151310C Offset: 0x151310C VA: 0x151310C
	private static Dictionary<int, char> GetCharacters(TextAsset file) { }

	// RVA: 0x151321C Offset: 0x151321C VA: 0x151321C
	public void .ctor() { }
}

// Namespace: 
