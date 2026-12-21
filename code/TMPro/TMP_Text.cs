// namespace: TMPro
// kind: class
// source: dump.cs lines 395109-396295

public abstract class TMP_Text : MaskableGraphic // TypeDefIndex: 7154
{
	// Fields
	[SerializeField] // RVA: 0xE23A4C Offset: 0xE23A4C VA: 0xE23A4C
	[TextAreaAttribute] // RVA: 0xE23A4C Offset: 0xE23A4C VA: 0xE23A4C
	protected string m_text; // 0xC0
	[SerializeField] // RVA: 0xE23A8C Offset: 0xE23A8C VA: 0xE23A8C
	protected bool m_isRightToLeft; // 0xC8
	[SerializeField] // RVA: 0xE23A9C Offset: 0xE23A9C VA: 0xE23A9C
	protected TMP_FontAsset m_fontAsset; // 0xD0
	protected TMP_FontAsset m_currentFontAsset; // 0xD8
	protected bool m_isSDFShader; // 0xE0
	[SerializeField] // RVA: 0xE23AAC Offset: 0xE23AAC VA: 0xE23AAC
	protected Material m_sharedMaterial; // 0xE8
	protected Material m_currentMaterial; // 0xF0
	protected MaterialReference[] m_materialReferences; // 0xF8
	protected Dictionary<int, int> m_materialReferenceIndexLookup; // 0x100
	protected TMP_RichTextTagStack<MaterialReference> m_materialReferenceStack; // 0x108
	protected int m_currentMaterialIndex; // 0x150
	[SerializeField] // RVA: 0xE23ABC Offset: 0xE23ABC VA: 0xE23ABC
	protected Material[] m_fontSharedMaterials; // 0x158
	[SerializeField] // RVA: 0xE23ACC Offset: 0xE23ACC VA: 0xE23ACC
	protected Material m_fontMaterial; // 0x160
	[SerializeField] // RVA: 0xE23ADC Offset: 0xE23ADC VA: 0xE23ADC
	protected Material[] m_fontMaterials; // 0x168
	protected bool m_isMaterialDirty; // 0x170
	[SerializeField] // RVA: 0xE23AEC Offset: 0xE23AEC VA: 0xE23AEC
	protected Color32 m_fontColor32; // 0x174
	[SerializeField] // RVA: 0xE23AFC Offset: 0xE23AFC VA: 0xE23AFC
	protected Color m_fontColor; // 0x178
	protected static Color32 s_colorWhite; // 0x0
	protected Color32 m_underlineColor; // 0x188
	protected Color32 m_strikethroughColor; // 0x18C
	protected Color32 m_highlightColor; // 0x190
	protected Vector4 m_highlightPadding; // 0x194
	[SerializeField] // RVA: 0xE23B0C Offset: 0xE23B0C VA: 0xE23B0C
	protected bool m_enableVertexGradient; // 0x1A4
	[SerializeField] // RVA: 0xE23B1C Offset: 0xE23B1C VA: 0xE23B1C
	protected ColorMode m_colorMode; // 0x1A8
	[SerializeField] // RVA: 0xE23B2C Offset: 0xE23B2C VA: 0xE23B2C
	protected VertexGradient m_fontColorGradient; // 0x1AC
	[SerializeField] // RVA: 0xE23B3C Offset: 0xE23B3C VA: 0xE23B3C
	protected TMP_ColorGradient m_fontColorGradientPreset; // 0x1F0
	[SerializeField] // RVA: 0xE23B4C Offset: 0xE23B4C VA: 0xE23B4C
	protected TMP_SpriteAsset m_spriteAsset; // 0x1F8
	[SerializeField] // RVA: 0xE23B5C Offset: 0xE23B5C VA: 0xE23B5C
	protected bool m_tintAllSprites; // 0x200
	protected bool m_tintSprite; // 0x201
	protected Color32 m_spriteColor; // 0x204
	[SerializeField] // RVA: 0xE23B6C Offset: 0xE23B6C VA: 0xE23B6C
	protected bool m_overrideHtmlColors; // 0x208
	[SerializeField] // RVA: 0xE23B7C Offset: 0xE23B7C VA: 0xE23B7C
	protected Color32 m_faceColor; // 0x20C
	[SerializeField] // RVA: 0xE23B8C Offset: 0xE23B8C VA: 0xE23B8C
	protected Color32 m_outlineColor; // 0x210
	protected float m_outlineWidth; // 0x214
	[SerializeField] // RVA: 0xE23B9C Offset: 0xE23B9C VA: 0xE23B9C
	protected float m_fontSize; // 0x218
	protected float m_currentFontSize; // 0x21C
	[SerializeField] // RVA: 0xE23BAC Offset: 0xE23BAC VA: 0xE23BAC
	protected float m_fontSizeBase; // 0x220
	protected TMP_RichTextTagStack<float> m_sizeStack; // 0x228
	[SerializeField] // RVA: 0xE23BBC Offset: 0xE23BBC VA: 0xE23BBC
	protected FontWeight m_fontWeight; // 0x240
	protected FontWeight m_FontWeightInternal; // 0x244
	protected TMP_RichTextTagStack<FontWeight> m_FontWeightStack; // 0x248
	[SerializeField] // RVA: 0xE23BCC Offset: 0xE23BCC VA: 0xE23BCC
	protected bool m_enableAutoSizing; // 0x260
	protected float m_maxFontSize; // 0x264
	protected float m_minFontSize; // 0x268
	[SerializeField] // RVA: 0xE23BDC Offset: 0xE23BDC VA: 0xE23BDC
	protected float m_fontSizeMin; // 0x26C
	[SerializeField] // RVA: 0xE23BEC Offset: 0xE23BEC VA: 0xE23BEC
	protected float m_fontSizeMax; // 0x270
	[SerializeField] // RVA: 0xE23BFC Offset: 0xE23BFC VA: 0xE23BFC
	protected FontStyles m_fontStyle; // 0x274
	protected FontStyles m_FontStyleInternal; // 0x278
	protected TMP_FontStyleStack m_fontStyleStack; // 0x27C
	protected bool m_isUsingBold; // 0x286
	[SerializeField] // RVA: 0xE23C0C Offset: 0xE23C0C VA: 0xE23C0C
	[FormerlySerializedAsAttribute] // RVA: 0xE23C0C Offset: 0xE23C0C VA: 0xE23C0C
	protected TextAlignmentOptions m_textAlignment; // 0x288
	protected TextAlignmentOptions m_lineJustification; // 0x28C
	protected TMP_RichTextTagStack<TextAlignmentOptions> m_lineJustificationStack; // 0x290
	protected Vector3[] m_textContainerLocalCorners; // 0x2A8
	[SerializeField] // RVA: 0xE23C58 Offset: 0xE23C58 VA: 0xE23C58
	protected float m_characterSpacing; // 0x2B0
	protected float m_cSpacing; // 0x2B4
	protected float m_monoSpacing; // 0x2B8
	[SerializeField] // RVA: 0xE23C68 Offset: 0xE23C68 VA: 0xE23C68
	protected float m_wordSpacing; // 0x2BC
	[SerializeField] // RVA: 0xE23C78 Offset: 0xE23C78 VA: 0xE23C78
	protected float m_lineSpacing; // 0x2C0
	protected float m_lineSpacingDelta; // 0x2C4
	protected float m_lineHeight; // 0x2C8
	[SerializeField] // RVA: 0xE23C88 Offset: 0xE23C88 VA: 0xE23C88
	protected float m_lineSpacingMax; // 0x2CC
	[SerializeField] // RVA: 0xE23C98 Offset: 0xE23C98 VA: 0xE23C98
	protected float m_paragraphSpacing; // 0x2D0
	[SerializeField] // RVA: 0xE23CA8 Offset: 0xE23CA8 VA: 0xE23CA8
	protected float m_charWidthMaxAdj; // 0x2D4
	protected float m_charWidthAdjDelta; // 0x2D8
	[SerializeField] // RVA: 0xE23CB8 Offset: 0xE23CB8 VA: 0xE23CB8
	protected bool m_enableWordWrapping; // 0x2DC
	protected bool m_isCharacterWrappingEnabled; // 0x2DD
	protected bool m_isNonBreakingSpace; // 0x2DE
	protected bool m_isIgnoringAlignment; // 0x2DF
	[SerializeField] // RVA: 0xE23CC8 Offset: 0xE23CC8 VA: 0xE23CC8
	protected float m_wordWrappingRatios; // 0x2E0
	[SerializeField] // RVA: 0xE23CD8 Offset: 0xE23CD8 VA: 0xE23CD8
	protected TextOverflowModes m_overflowMode; // 0x2E4
	[SerializeField] // RVA: 0xE23CE8 Offset: 0xE23CE8 VA: 0xE23CE8
	protected int m_firstOverflowCharacterIndex; // 0x2E8
	[SerializeField] // RVA: 0xE23CF8 Offset: 0xE23CF8 VA: 0xE23CF8
	protected TMP_Text m_linkedTextComponent; // 0x2F0
	[SerializeField] // RVA: 0xE23D08 Offset: 0xE23D08 VA: 0xE23D08
	protected bool m_isLinkedTextComponent; // 0x2F8
	[SerializeField] // RVA: 0xE23D18 Offset: 0xE23D18 VA: 0xE23D18
	protected bool m_isTextTruncated; // 0x2F9
	[SerializeField] // RVA: 0xE23D28 Offset: 0xE23D28 VA: 0xE23D28
	protected bool m_enableKerning; // 0x2FA
	[SerializeField] // RVA: 0xE23D38 Offset: 0xE23D38 VA: 0xE23D38
	protected bool m_enableExtraPadding; // 0x2FB
	[SerializeField] // RVA: 0xE23D48 Offset: 0xE23D48 VA: 0xE23D48
	protected bool checkPaddingRequired; // 0x2FC
	[SerializeField] // RVA: 0xE23D58 Offset: 0xE23D58 VA: 0xE23D58
	protected bool m_isRichText; // 0x2FD
	[SerializeField] // RVA: 0xE23D68 Offset: 0xE23D68 VA: 0xE23D68
	protected bool m_parseCtrlCharacters; // 0x2FE
	protected bool m_isOverlay; // 0x2FF
	[SerializeField] // RVA: 0xE23D78 Offset: 0xE23D78 VA: 0xE23D78
	protected bool m_isOrthographic; // 0x300
	[SerializeField] // RVA: 0xE23D88 Offset: 0xE23D88 VA: 0xE23D88
	protected bool m_isCullingEnabled; // 0x301
	[SerializeField] // RVA: 0xE23D98 Offset: 0xE23D98 VA: 0xE23D98
	protected bool m_ignoreRectMaskCulling; // 0x302
	[SerializeField] // RVA: 0xE23DA8 Offset: 0xE23DA8 VA: 0xE23DA8
	protected bool m_ignoreCulling; // 0x303
	[SerializeField] // RVA: 0xE23DB8 Offset: 0xE23DB8 VA: 0xE23DB8
	protected TextureMappingOptions m_horizontalMapping; // 0x304
	[SerializeField] // RVA: 0xE23DC8 Offset: 0xE23DC8 VA: 0xE23DC8
	protected TextureMappingOptions m_verticalMapping; // 0x308
	[SerializeField] // RVA: 0xE23DD8 Offset: 0xE23DD8 VA: 0xE23DD8
	protected float m_uvLineOffset; // 0x30C
	protected TextRenderFlags m_renderMode; // 0x310
	[SerializeField] // RVA: 0xE23DE8 Offset: 0xE23DE8 VA: 0xE23DE8
	protected VertexSortingOrder m_geometrySortingOrder; // 0x314
	[SerializeField] // RVA: 0xE23DF8 Offset: 0xE23DF8 VA: 0xE23DF8
	protected bool m_VertexBufferAutoSizeReduction; // 0x318
	[SerializeField] // RVA: 0xE23E08 Offset: 0xE23E08 VA: 0xE23E08
	protected int m_firstVisibleCharacter; // 0x31C
	protected int m_maxVisibleCharacters; // 0x320
	protected int m_maxVisibleWords; // 0x324
	protected int m_maxVisibleLines; // 0x328
	[SerializeField] // RVA: 0xE23E18 Offset: 0xE23E18 VA: 0xE23E18
	protected bool m_useMaxVisibleDescender; // 0x32C
	[SerializeField] // RVA: 0xE23E28 Offset: 0xE23E28 VA: 0xE23E28
	protected int m_pageToDisplay; // 0x330
	protected bool m_isNewPage; // 0x334
	[SerializeField] // RVA: 0xE23E38 Offset: 0xE23E38 VA: 0xE23E38
	protected Vector4 m_margin; // 0x338
	protected float m_marginLeft; // 0x348
	protected float m_marginRight; // 0x34C
	protected float m_marginWidth; // 0x350
	protected float m_marginHeight; // 0x354
	protected float m_width; // 0x358
	[SerializeField] // RVA: 0xE23E48 Offset: 0xE23E48 VA: 0xE23E48
	protected TMP_TextInfo m_textInfo; // 0x360
	protected bool m_havePropertiesChanged; // 0x368
	[SerializeField] // RVA: 0xE23E58 Offset: 0xE23E58 VA: 0xE23E58
	protected bool m_isUsingLegacyAnimationComponent; // 0x369
	protected Transform m_transform; // 0x370
	protected RectTransform m_rectTransform; // 0x378
	[CompilerGeneratedAttribute] // RVA: 0xE23E68 Offset: 0xE23E68 VA: 0xE23E68
	private bool <autoSizeTextContainer>k__BackingField; // 0x380
	protected bool m_autoSizeTextContainer; // 0x381
	protected Mesh m_mesh; // 0x388
	[SerializeField] // RVA: 0xE23E78 Offset: 0xE23E78 VA: 0xE23E78
	protected bool m_isVolumetricText; // 0x390
	[SerializeField] // RVA: 0xE23E88 Offset: 0xE23E88 VA: 0xE23E88
	protected TMP_SpriteAnimator m_spriteAnimator; // 0x398
	protected float m_flexibleHeight; // 0x3A0
	protected float m_flexibleWidth; // 0x3A4
	protected float m_minWidth; // 0x3A8
	protected float m_minHeight; // 0x3AC
	protected float m_maxWidth; // 0x3B0
	protected float m_maxHeight; // 0x3B4
	protected LayoutElement m_LayoutElement; // 0x3B8
	protected float m_preferredWidth; // 0x3C0
	protected float m_renderedWidth; // 0x3C4
	protected bool m_isPreferredWidthDirty; // 0x3C8
	protected float m_preferredHeight; // 0x3CC
	protected float m_renderedHeight; // 0x3D0
	protected bool m_isPreferredHeightDirty; // 0x3D4
	protected bool m_isCalculatingPreferredValues; // 0x3D5
	private int m_recursiveCount; // 0x3D8
	protected int m_layoutPriority; // 0x3DC
	protected bool m_isCalculateSizeRequired; // 0x3E0
	protected bool m_isLayoutDirty; // 0x3E1
	protected bool m_verticesAlreadyDirty; // 0x3E2
	protected bool m_layoutAlreadyDirty; // 0x3E3
	protected bool m_isAwake; // 0x3E4
	internal bool m_isWaitingOnResourceLoad; // 0x3E5
	internal bool m_isInputParsingRequired; // 0x3E6
	internal TMP_Text.TextInputSources m_inputSource; // 0x3E8
	protected string old_text; // 0x3F0
	protected float m_fontScale; // 0x3F8
	protected float m_fontScaleMultiplier; // 0x3FC
	protected char[] m_htmlTag; // 0x400
	protected RichTextTagAttribute[] m_xmlAttribute; // 0x408
	protected float[] m_attributeParameterValues; // 0x410
	protected float tag_LineIndent; // 0x418
	protected float tag_Indent; // 0x41C
	protected TMP_RichTextTagStack<float> m_indentStack; // 0x420
	protected bool tag_NoParsing; // 0x438
	protected bool m_isParsingText; // 0x439
	protected Matrix4x4 m_FXMatrix; // 0x43C
	protected bool m_isFXMatrixSet; // 0x47C
	protected TMP_Text.UnicodeChar[] m_TextParsingBuffer; // 0x480
	private TMP_CharacterInfo[] m_internalCharacterInfo; // 0x488
	protected char[] m_input_CharArray; // 0x490
	private int m_charArray_Length; // 0x498
	protected int m_totalCharacterCount; // 0x49C
	protected WordWrapState m_SavedWordWrapState; // 0x4A0
	protected WordWrapState m_SavedLineState; // 0x730
	protected int m_characterCount; // 0x9C0
	protected int m_firstCharacterOfLine; // 0x9C4
	protected int m_firstVisibleCharacterOfLine; // 0x9C8
	protected int m_lastCharacterOfLine; // 0x9CC
	protected int m_lastVisibleCharacterOfLine; // 0x9D0
	protected int m_lineNumber; // 0x9D4
	protected int m_lineVisibleCharacterCount; // 0x9D8
	protected int m_pageNumber; // 0x9DC
	protected float m_maxAscender; // 0x9E0
	protected float m_maxCapHeight; // 0x9E4
	protected float m_maxDescender; // 0x9E8
	protected float m_maxLineAscender; // 0x9EC
	protected float m_maxLineDescender; // 0x9F0
	protected float m_startOfLineAscender; // 0x9F4
	protected float m_lineOffset; // 0x9F8
	protected Extents m_meshExtents; // 0x9FC
	protected Color32 m_htmlColor; // 0xA0C
	protected TMP_RichTextTagStack<Color32> m_colorStack; // 0xA10
	protected TMP_RichTextTagStack<Color32> m_underlineColorStack; // 0xA28
	protected TMP_RichTextTagStack<Color32> m_strikethroughColorStack; // 0xA40
	protected TMP_RichTextTagStack<Color32> m_highlightColorStack; // 0xA58
	protected TMP_ColorGradient m_colorGradientPreset; // 0xA70
	protected TMP_RichTextTagStack<TMP_ColorGradient> m_colorGradientStack; // 0xA78
	protected float m_tabSpacing; // 0xA90
	protected float m_spacing; // 0xA94
	protected TMP_RichTextTagStack<int> m_styleStack; // 0xA98
	protected TMP_RichTextTagStack<int> m_actionStack; // 0xAB0
	protected float m_padding; // 0xAC8
	protected float m_baselineOffset; // 0xACC
	protected TMP_RichTextTagStack<float> m_baselineOffsetStack; // 0xAD0
	protected float m_xAdvance; // 0xAE8
	protected TMP_TextElementType m_textElementType; // 0xAEC
	protected TMP_TextElement m_cached_TextElement; // 0xAF0
	protected TMP_Character m_cached_Underline_Character; // 0xAF8
	protected TMP_Character m_cached_Ellipsis_Character; // 0xB00
	protected TMP_SpriteAsset m_defaultSpriteAsset; // 0xB08
	protected TMP_SpriteAsset m_currentSpriteAsset; // 0xB10
	protected int m_spriteCount; // 0xB18
	protected int m_spriteIndex; // 0xB1C
	protected int m_spriteAnimationID; // 0xB20
	protected bool m_ignoreActiveState; // 0xB24
	private readonly float[] k_Power; // 0xB28
	protected static Vector2 k_LargePositiveVector2; // 0x4
	protected static Vector2 k_LargeNegativeVector2; // 0xC
	protected static float k_LargePositiveFloat; // 0x14
	protected static float k_LargeNegativeFloat; // 0x18
	protected static int k_LargePositiveInt; // 0x1C
	protected static int k_LargeNegativeInt; // 0x20

	// Properties
	public string text { get; set; }
	public bool isRightToLeftText { get; set; }
	public TMP_FontAsset font { get; set; }
	public virtual Material fontSharedMaterial { get; set; }
	public virtual Material[] fontSharedMaterials { get; set; }
	public Material fontMaterial { get; set; }
	public virtual Material[] fontMaterials { get; set; }
	public override Color color { get; set; }
	public float alpha { get; set; }
	public bool enableVertexGradient { get; set; }
	public VertexGradient colorGradient { get; set; }
	public TMP_ColorGradient colorGradientPreset { get; set; }
	public TMP_SpriteAsset spriteAsset { get; set; }
	public bool tintAllSprites { get; set; }
	public bool overrideColorTags { get; set; }
	public Color32 faceColor { get; set; }
	public Color32 outlineColor { get; set; }
	public float outlineWidth { get; set; }
	public float fontSize { get; set; }
	public float fontScale { get; }
	public FontWeight fontWeight { get; set; }
	public float pixelsPerUnit { get; }
	public bool enableAutoSizing { get; set; }
	public float fontSizeMin { get; set; }
	public float fontSizeMax { get; set; }
	public FontStyles fontStyle { get; set; }
	public bool isUsingBold { get; }
	public TextAlignmentOptions alignment { get; set; }
	public float characterSpacing { get; set; }
	public float wordSpacing { get; set; }
	public float lineSpacing { get; set; }
	public float lineSpacingAdjustment { get; set; }
	public float paragraphSpacing { get; set; }
	public float characterWidthAdjustment { get; set; }
	public bool enableWordWrapping { get; set; }
	public float wordWrappingRatios { get; set; }
	public TextOverflowModes overflowMode { get; set; }
	public bool isTextOverflowing { get; }
	public int firstOverflowCharacterIndex { get; }
	public TMP_Text linkedTextComponent { get; set; }
	public bool isLinkedTextComponent { get; set; }
	public bool isTextTruncated { get; }
	public bool enableKerning { get; set; }
	public bool extraPadding { get; set; }
	public bool richText { get; set; }
	public bool parseCtrlCharacters { get; set; }
	public bool isOverlay { get; set; }
	public bool isOrthographic { get; set; }
	public bool enableCulling { get; set; }
	public bool ignoreRectMaskCulling { get; set; }
	public bool ignoreVisibility { get; set; }
	public TextureMappingOptions horizontalMapping { get; set; }
	public TextureMappingOptions verticalMapping { get; set; }
	public float mappingUvLineOffset { get; set; }
	public TextRenderFlags renderMode { get; set; }
	public VertexSortingOrder geometrySortingOrder { get; set; }
	public bool vertexBufferAutoSizeReduction { get; set; }
	public int firstVisibleCharacter { get; set; }
	public int maxVisibleCharacters { get; set; }
	public int maxVisibleWords { get; set; }
	public int maxVisibleLines { get; set; }
	public bool useMaxVisibleDescender { get; set; }
	public int pageToDisplay { get; set; }
	public virtual Vector4 margin { get; set; }
	public TMP_TextInfo textInfo { get; }
	public bool havePropertiesChanged { get; set; }
	public bool isUsingLegacyAnimationComponent { get; set; }
	public Transform transform { get; }
	public RectTransform rectTransform { get; }
	public virtual bool autoSizeTextContainer { get; set; }
	public virtual Mesh mesh { get; }
	public bool isVolumetricText { get; set; }
	public Bounds bounds { get; }
	public Bounds textBounds { get; }
	protected TMP_SpriteAnimator spriteAnimator { get; }
	public float flexibleHeight { get; }
	public float flexibleWidth { get; }
	public float minWidth { get; }
	public float minHeight { get; }
	public float maxWidth { get; }
	public float maxHeight { get; }
	protected LayoutElement layoutElement { get; }
	public virtual float preferredWidth { get; }
	public virtual float preferredHeight { get; }
	public virtual float renderedWidth { get; }
	public virtual float renderedHeight { get; }
	public int layoutPriority { get; }

	// Methods

	// RVA: 0x15187B4 Offset: 0x15187B4 VA: 0x15187B4
	public string get_text() { }

	// RVA: 0x15187BC Offset: 0x15187BC VA: 0x15187BC
	public void set_text(string value) { }

	// RVA: 0x151883C Offset: 0x151883C VA: 0x151883C
	public bool get_isRightToLeftText() { }

	// RVA: 0x1518844 Offset: 0x1518844 VA: 0x1518844
	public void set_isRightToLeftText(bool value) { }

	// RVA: 0x15188B0 Offset: 0x15188B0 VA: 0x15188B0
	public TMP_FontAsset get_font() { }

	// RVA: 0x15188B8 Offset: 0x15188B8 VA: 0x15188B8
	public void set_font(TMP_FontAsset value) { }

	// RVA: 0x1518998 Offset: 0x1518998 VA: 0x1518998 Slot: 65
	public virtual Material get_fontSharedMaterial() { }

	// RVA: 0x15189A0 Offset: 0x15189A0 VA: 0x15189A0 Slot: 66
	public virtual void set_fontSharedMaterial(Material value) { }

	// RVA: 0x1518A7C Offset: 0x1518A7C VA: 0x1518A7C Slot: 67
	public virtual Material[] get_fontSharedMaterials() { }

	// RVA: 0x1518A8C Offset: 0x1518A8C VA: 0x1518A8C Slot: 68
	public virtual void set_fontSharedMaterials(Material[] value) { }

	// RVA: 0x1518AE8 Offset: 0x1518AE8 VA: 0x1518AE8
	public Material get_fontMaterial() { }

	// RVA: 0x1518AFC Offset: 0x1518AFC VA: 0x1518AFC
	public void set_fontMaterial(Material value) { }

	// RVA: 0x1518C0C Offset: 0x1518C0C VA: 0x1518C0C Slot: 69
	public virtual Material[] get_fontMaterials() { }

	// RVA: 0x1518C20 Offset: 0x1518C20 VA: 0x1518C20 Slot: 70
	public virtual void set_fontMaterials(Material[] value) { }

	// RVA: 0x1518C7C Offset: 0x1518C7C VA: 0x1518C7C Slot: 22
	public override Color get_color() { }

	// RVA: 0x1518C90 Offset: 0x1518C90 VA: 0x1518C90 Slot: 23
	public override void set_color(Color value) { }

	// RVA: 0x1518D38 Offset: 0x1518D38 VA: 0x1518D38
	public float get_alpha() { }

	// RVA: 0x1518D40 Offset: 0x1518D40 VA: 0x1518D40
	public void set_alpha(float value) { }

	// RVA: 0x1518D6C Offset: 0x1518D6C VA: 0x1518D6C
	public bool get_enableVertexGradient() { }

	// RVA: 0x1518D74 Offset: 0x1518D74 VA: 0x1518D74
	public void set_enableVertexGradient(bool value) { }

	// RVA: 0x1518DAC Offset: 0x1518DAC VA: 0x1518DAC
	public VertexGradient get_colorGradient() { }

	// RVA: 0x1518DD8 Offset: 0x1518DD8 VA: 0x1518DD8
	public void set_colorGradient(VertexGradient value) { }

	// RVA: 0x1518E18 Offset: 0x1518E18 VA: 0x1518E18
	public TMP_ColorGradient get_colorGradientPreset() { }

	// RVA: 0x1518E20 Offset: 0x1518E20 VA: 0x1518E20
	public void set_colorGradientPreset(TMP_ColorGradient value) { }

	// RVA: 0x1518E3C Offset: 0x1518E3C VA: 0x1518E3C
	public TMP_SpriteAsset get_spriteAsset() { }

	// RVA: 0x1518E44 Offset: 0x1518E44 VA: 0x1518E44
	public void set_spriteAsset(TMP_SpriteAsset value) { }

	// RVA: 0x1518E94 Offset: 0x1518E94 VA: 0x1518E94
	public bool get_tintAllSprites() { }

	// RVA: 0x1518E9C Offset: 0x1518E9C VA: 0x1518E9C
	public void set_tintAllSprites(bool value) { }

	// RVA: 0x1518ED4 Offset: 0x1518ED4 VA: 0x1518ED4
	public bool get_overrideColorTags() { }

	// RVA: 0x1518EDC Offset: 0x1518EDC VA: 0x1518EDC
	public void set_overrideColorTags(bool value) { }

	// RVA: 0x1518F14 Offset: 0x1518F14 VA: 0x1518F14
	public Color32 get_faceColor() { }

	// RVA: 0x1518FF0 Offset: 0x1518FF0 VA: 0x1518FF0
	public void set_faceColor(Color32 value) { }

	// RVA: 0x1519088 Offset: 0x1519088 VA: 0x1519088
	public Color32 get_outlineColor() { }

	// RVA: 0x1519164 Offset: 0x1519164 VA: 0x1519164
	public void set_outlineColor(Color32 value) { }

	// RVA: 0x15191E8 Offset: 0x15191E8 VA: 0x15191E8
	public float get_outlineWidth() { }

	// RVA: 0x15192B8 Offset: 0x15192B8 VA: 0x15192B8
	public void set_outlineWidth(float value) { }

	// RVA: 0x151931C Offset: 0x151931C VA: 0x151931C
	public float get_fontSize() { }

	// RVA: 0x1519324 Offset: 0x1519324 VA: 0x1519324
	public void set_fontSize(float value) { }

	// RVA: 0x1519390 Offset: 0x1519390 VA: 0x1519390
	public float get_fontScale() { }

	// RVA: 0x1519398 Offset: 0x1519398 VA: 0x1519398
	public FontWeight get_fontWeight() { }

	// RVA: 0x15193A0 Offset: 0x15193A0 VA: 0x15193A0
	public void set_fontWeight(FontWeight value) { }

	// RVA: 0x1519400 Offset: 0x1519400 VA: 0x1519400
	public float get_pixelsPerUnit() { }

	// RVA: 0x1519590 Offset: 0x1519590 VA: 0x1519590
	public bool get_enableAutoSizing() { }

	// RVA: 0x1519598 Offset: 0x1519598 VA: 0x1519598
	public void set_enableAutoSizing(bool value) { }

	// RVA: 0x15195F4 Offset: 0x15195F4 VA: 0x15195F4
	public float get_fontSizeMin() { }

	// RVA: 0x15195FC Offset: 0x15195FC VA: 0x15195FC
	public void set_fontSizeMin(float value) { }

	// RVA: 0x151964C Offset: 0x151964C VA: 0x151964C
	public float get_fontSizeMax() { }

	// RVA: 0x1519654 Offset: 0x1519654 VA: 0x1519654
	public void set_fontSizeMax(float value) { }

	// RVA: 0x15196A4 Offset: 0x15196A4 VA: 0x15196A4
	public FontStyles get_fontStyle() { }

	// RVA: 0x15196AC Offset: 0x15196AC VA: 0x15196AC
	public void set_fontStyle(FontStyles value) { }

	// RVA: 0x151970C Offset: 0x151970C VA: 0x151970C
	public bool get_isUsingBold() { }

	// RVA: 0x1519714 Offset: 0x1519714 VA: 0x1519714
	public TextAlignmentOptions get_alignment() { }

	// RVA: 0x151971C Offset: 0x151971C VA: 0x151971C
	public void set_alignment(TextAlignmentOptions value) { }

	// RVA: 0x1519748 Offset: 0x1519748 VA: 0x1519748
	public float get_characterSpacing() { }

	// RVA: 0x1519750 Offset: 0x1519750 VA: 0x1519750
	public void set_characterSpacing(float value) { }

	// RVA: 0x15197AC Offset: 0x15197AC VA: 0x15197AC
	public float get_wordSpacing() { }

	// RVA: 0x15197B4 Offset: 0x15197B4 VA: 0x15197B4
	public void set_wordSpacing(float value) { }

	// RVA: 0x1519810 Offset: 0x1519810 VA: 0x1519810
	public float get_lineSpacing() { }

	// RVA: 0x1519818 Offset: 0x1519818 VA: 0x1519818
	public void set_lineSpacing(float value) { }

	// RVA: 0x1519874 Offset: 0x1519874 VA: 0x1519874
	public float get_lineSpacingAdjustment() { }

	// RVA: 0x151987C Offset: 0x151987C VA: 0x151987C
	public void set_lineSpacingAdjustment(float value) { }

	// RVA: 0x15198D8 Offset: 0x15198D8 VA: 0x15198D8
	public float get_paragraphSpacing() { }

	// RVA: 0x15198E0 Offset: 0x15198E0 VA: 0x15198E0
	public void set_paragraphSpacing(float value) { }

	// RVA: 0x151993C Offset: 0x151993C VA: 0x151993C
	public float get_characterWidthAdjustment() { }

	// RVA: 0x1519944 Offset: 0x1519944 VA: 0x1519944
	public void set_characterWidthAdjustment(float value) { }

	// RVA: 0x15199A0 Offset: 0x15199A0 VA: 0x15199A0
	public bool get_enableWordWrapping() { }

	// RVA: 0x15199A8 Offset: 0x15199A8 VA: 0x15199A8
	public void set_enableWordWrapping(bool value) { }

	// RVA: 0x1519A14 Offset: 0x1519A14 VA: 0x1519A14
	public float get_wordWrappingRatios() { }

	// RVA: 0x1519A1C Offset: 0x1519A1C VA: 0x1519A1C
	public void set_wordWrappingRatios(float value) { }

	// RVA: 0x1519A78 Offset: 0x1519A78 VA: 0x1519A78
	public TextOverflowModes get_overflowMode() { }

	// RVA: 0x1519A80 Offset: 0x1519A80 VA: 0x1519A80
	public void set_overflowMode(TextOverflowModes value) { }

	// RVA: 0x1519ADC Offset: 0x1519ADC VA: 0x1519ADC
	public bool get_isTextOverflowing() { }

	// RVA: 0x1519AEC Offset: 0x1519AEC VA: 0x1519AEC
	public int get_firstOverflowCharacterIndex() { }

	// RVA: 0x1519AF4 Offset: 0x1519AF4 VA: 0x1519AF4
	public TMP_Text get_linkedTextComponent() { }

	// RVA: 0x1519AFC Offset: 0x1519AFC VA: 0x1519AFC
	public void set_linkedTextComponent(TMP_Text value) { }

	// RVA: 0x1519D50 Offset: 0x1519D50 VA: 0x1519D50
	public bool get_isLinkedTextComponent() { }

	// RVA: 0x1519CF4 Offset: 0x1519CF4 VA: 0x1519CF4
	public void set_isLinkedTextComponent(bool value) { }

	// RVA: 0x1519D58 Offset: 0x1519D58 VA: 0x1519D58
	public bool get_isTextTruncated() { }

	// RVA: 0x1519D60 Offset: 0x1519D60 VA: 0x1519D60
	public bool get_enableKerning() { }

	// RVA: 0x1519D68 Offset: 0x1519D68 VA: 0x1519D68
	public void set_enableKerning(bool value) { }

	// RVA: 0x1519DD0 Offset: 0x1519DD0 VA: 0x1519DD0
	public bool get_extraPadding() { }

	// RVA: 0x1519DD8 Offset: 0x1519DD8 VA: 0x1519DD8
	public void set_extraPadding(bool value) { }

	// RVA: 0x1519E3C Offset: 0x1519E3C VA: 0x1519E3C
	public bool get_richText() { }

	// RVA: 0x1519E44 Offset: 0x1519E44 VA: 0x1519E44
	public void set_richText(bool value) { }

	// RVA: 0x1519EB0 Offset: 0x1519EB0 VA: 0x1519EB0
	public bool get_parseCtrlCharacters() { }

	// RVA: 0x1519EB8 Offset: 0x1519EB8 VA: 0x1519EB8
	public void set_parseCtrlCharacters(bool value) { }

	// RVA: 0x1519F24 Offset: 0x1519F24 VA: 0x1519F24
	public bool get_isOverlay() { }

	// RVA: 0x1519F2C Offset: 0x1519F2C VA: 0x1519F2C
	public void set_isOverlay(bool value) { }

	// RVA: 0x1519F90 Offset: 0x1519F90 VA: 0x1519F90
	public bool get_isOrthographic() { }

	// RVA: 0x1519F98 Offset: 0x1519F98 VA: 0x1519F98
	public void set_isOrthographic(bool value) { }

	// RVA: 0x1519FD0 Offset: 0x1519FD0 VA: 0x1519FD0
	public bool get_enableCulling() { }

	// RVA: 0x1519FD8 Offset: 0x1519FD8 VA: 0x1519FD8
	public void set_enableCulling(bool value) { }

	// RVA: 0x151A028 Offset: 0x151A028 VA: 0x151A028
	public bool get_ignoreRectMaskCulling() { }

	// RVA: 0x151A030 Offset: 0x151A030 VA: 0x151A030
	public void set_ignoreRectMaskCulling(bool value) { }

	// RVA: 0x151A058 Offset: 0x151A058 VA: 0x151A058
	public bool get_ignoreVisibility() { }

	// RVA: 0x151A060 Offset: 0x151A060 VA: 0x151A060
	public void set_ignoreVisibility(bool value) { }

	// RVA: 0x151A088 Offset: 0x151A088 VA: 0x151A088
	public TextureMappingOptions get_horizontalMapping() { }

	// RVA: 0x151A090 Offset: 0x151A090 VA: 0x151A090
	public void set_horizontalMapping(TextureMappingOptions value) { }

	// RVA: 0x151A0BC Offset: 0x151A0BC VA: 0x151A0BC
	public TextureMappingOptions get_verticalMapping() { }

	// RVA: 0x151A0C4 Offset: 0x151A0C4 VA: 0x151A0C4
	public void set_verticalMapping(TextureMappingOptions value) { }

	// RVA: 0x151A0F0 Offset: 0x151A0F0 VA: 0x151A0F0
	public float get_mappingUvLineOffset() { }

	// RVA: 0x151A0F8 Offset: 0x151A0F8 VA: 0x151A0F8
	public void set_mappingUvLineOffset(float value) { }

	// RVA: 0x151A124 Offset: 0x151A124 VA: 0x151A124
	public TextRenderFlags get_renderMode() { }

	// RVA: 0x151A12C Offset: 0x151A12C VA: 0x151A12C
	public void set_renderMode(TextRenderFlags value) { }

	// RVA: 0x151A148 Offset: 0x151A148 VA: 0x151A148
	public VertexSortingOrder get_geometrySortingOrder() { }

	// RVA: 0x151A150 Offset: 0x151A150 VA: 0x151A150
	public void set_geometrySortingOrder(VertexSortingOrder value) { }

	// RVA: 0x151A16C Offset: 0x151A16C VA: 0x151A16C
	public bool get_vertexBufferAutoSizeReduction() { }

	// RVA: 0x151A174 Offset: 0x151A174 VA: 0x151A174
	public void set_vertexBufferAutoSizeReduction(bool value) { }

	// RVA: 0x151A194 Offset: 0x151A194 VA: 0x151A194
	public int get_firstVisibleCharacter() { }

	// RVA: 0x151A19C Offset: 0x151A19C VA: 0x151A19C
	public void set_firstVisibleCharacter(int value) { }

	// RVA: 0x151A1C8 Offset: 0x151A1C8 VA: 0x151A1C8
	public int get_maxVisibleCharacters() { }

	// RVA: 0x151A1D0 Offset: 0x151A1D0 VA: 0x151A1D0
	public void set_maxVisibleCharacters(int value) { }

	// RVA: 0x151A1FC Offset: 0x151A1FC VA: 0x151A1FC
	public int get_maxVisibleWords() { }

	// RVA: 0x151A204 Offset: 0x151A204 VA: 0x151A204
	public void set_maxVisibleWords(int value) { }

	// RVA: 0x151A230 Offset: 0x151A230 VA: 0x151A230
	public int get_maxVisibleLines() { }

	// RVA: 0x151A238 Offset: 0x151A238 VA: 0x151A238
	public void set_maxVisibleLines(int value) { }

	// RVA: 0x151A268 Offset: 0x151A268 VA: 0x151A268
	public bool get_useMaxVisibleDescender() { }

	// RVA: 0x151A270 Offset: 0x151A270 VA: 0x151A270
	public void set_useMaxVisibleDescender(bool value) { }

	// RVA: 0x151A2A4 Offset: 0x151A2A4 VA: 0x151A2A4
	public int get_pageToDisplay() { }

	// RVA: 0x151A2AC Offset: 0x151A2AC VA: 0x151A2AC
	public void set_pageToDisplay(int value) { }

	// RVA: 0x151A2D8 Offset: 0x151A2D8 VA: 0x151A2D8 Slot: 71
	public virtual Vector4 get_margin() { }

	// RVA: 0x151A2EC Offset: 0x151A2EC VA: 0x151A2EC Slot: 72
	public virtual void set_margin(Vector4 value) { }

	// RVA: 0x151A410 Offset: 0x151A410 VA: 0x151A410
	public TMP_TextInfo get_textInfo() { }

	// RVA: 0x151A418 Offset: 0x151A418 VA: 0x151A418
	public bool get_havePropertiesChanged() { }

	// RVA: 0x1517080 Offset: 0x1517080 VA: 0x1517080
	public void set_havePropertiesChanged(bool value) { }

	// RVA: 0x151A420 Offset: 0x151A420 VA: 0x151A420
	public bool get_isUsingLegacyAnimationComponent() { }

	// RVA: 0x151A428 Offset: 0x151A428 VA: 0x151A428
	public void set_isUsingLegacyAnimationComponent(bool value) { }

	// RVA: 0x1517BA4 Offset: 0x1517BA4 VA: 0x1517BA4
	public Transform get_transform() { }

	// RVA: 0x1517C3C Offset: 0x1517C3C VA: 0x1517C3C
	public RectTransform get_rectTransform() { }

	[CompilerGeneratedAttribute] // RVA: 0xE2421C Offset: 0xE2421C VA: 0xE2421C
	// RVA: 0x151A434 Offset: 0x151A434 VA: 0x151A434 Slot: 73
	public virtual bool get_autoSizeTextContainer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE2422C Offset: 0xE2422C VA: 0xE2422C
	// RVA: 0x151A43C Offset: 0x151A43C VA: 0x151A43C Slot: 74
	public virtual void set_autoSizeTextContainer(bool value) { }

	// RVA: 0x151A448 Offset: 0x151A448 VA: 0x151A448 Slot: 75
	public virtual Mesh get_mesh() { }

	// RVA: 0x151A450 Offset: 0x151A450 VA: 0x151A450
	public bool get_isVolumetricText() { }

	// RVA: 0x151A458 Offset: 0x151A458 VA: 0x151A458
	public void set_isVolumetricText(bool value) { }

	// RVA: 0x151A4DC Offset: 0x151A4DC VA: 0x151A4DC
	public Bounds get_bounds() { }

	// RVA: 0x151A58C Offset: 0x151A58C VA: 0x151A58C
	public Bounds get_textBounds() { }

	// RVA: 0x151A864 Offset: 0x151A864 VA: 0x151A864
	protected TMP_SpriteAnimator get_spriteAnimator() { }

	// RVA: 0x151A958 Offset: 0x151A958 VA: 0x151A958 Slot: 76
	public float get_flexibleHeight() { }

	// RVA: 0x151A960 Offset: 0x151A960 VA: 0x151A960 Slot: 77
	public float get_flexibleWidth() { }

	// RVA: 0x151A968 Offset: 0x151A968 VA: 0x151A968 Slot: 78
	public float get_minWidth() { }

	// RVA: 0x151A970 Offset: 0x151A970 VA: 0x151A970 Slot: 79
	public float get_minHeight() { }

	// RVA: 0x151A978 Offset: 0x151A978 VA: 0x151A978
	public float get_maxWidth() { }

	// RVA: 0x151A980 Offset: 0x151A980 VA: 0x151A980
	public float get_maxHeight() { }

	// RVA: 0x151A988 Offset: 0x151A988 VA: 0x151A988
	protected LayoutElement get_layoutElement() { }

	// RVA: 0x151AA20 Offset: 0x151AA20 VA: 0x151AA20 Slot: 80
	public virtual float get_preferredWidth() { }

	// RVA: 0x151AB94 Offset: 0x151AB94 VA: 0x151AB94 Slot: 81
	public virtual float get_preferredHeight() { }

	// RVA: 0x151AD50 Offset: 0x151AD50 VA: 0x151AD50 Slot: 82
	public virtual float get_renderedWidth() { }

	// RVA: 0x151AD58 Offset: 0x151AD58 VA: 0x151AD58 Slot: 83
	public virtual float get_renderedHeight() { }

	// RVA: 0x151AD88 Offset: 0x151AD88 VA: 0x151AD88 Slot: 84
	public int get_layoutPriority() { }

	// RVA: 0x151AD90 Offset: 0x151AD90 VA: 0x151AD90 Slot: 85
	protected virtual void LoadFontAsset() { }

	// RVA: 0x151AD94 Offset: 0x151AD94 VA: 0x151AD94 Slot: 86
	protected virtual void SetSharedMaterial(Material mat) { }

	// RVA: 0x151AD98 Offset: 0x151AD98 VA: 0x151AD98 Slot: 87
	protected virtual Material GetMaterial(Material mat) { }

	// RVA: 0x151ADA0 Offset: 0x151ADA0 VA: 0x151ADA0 Slot: 88
	protected virtual void SetFontBaseMaterial(Material mat) { }

	// RVA: 0x151ADA4 Offset: 0x151ADA4 VA: 0x151ADA4 Slot: 89
	protected virtual Material[] GetSharedMaterials() { }

	// RVA: 0x151ADAC Offset: 0x151ADAC VA: 0x151ADAC Slot: 90
	protected virtual void SetSharedMaterials(Material[] materials) { }

	// RVA: 0x151ADB0 Offset: 0x151ADB0 VA: 0x151ADB0 Slot: 91
	protected virtual Material[] GetMaterials(Material[] mats) { }

	// RVA: 0x151ADB8 Offset: 0x151ADB8 VA: 0x151ADB8 Slot: 92
	protected virtual Material CreateMaterialInstance(Material source) { }

	// RVA: 0x151AE74 Offset: 0x151AE74 VA: 0x151AE74
	protected void SetVertexColorGradient(TMP_ColorGradient gradient) { }

	// RVA: 0x151AF4C Offset: 0x151AF4C VA: 0x151AF4C
	protected void SetTextSortingOrder(VertexSortingOrder order) { }

	// RVA: 0x151AF50 Offset: 0x151AF50 VA: 0x151AF50
	protected void SetTextSortingOrder(int[] order) { }

	// RVA: 0x151AF54 Offset: 0x151AF54 VA: 0x151AF54 Slot: 93
	protected virtual void SetFaceColor(Color32 color) { }

	// RVA: 0x151AF58 Offset: 0x151AF58 VA: 0x151AF58 Slot: 94
	protected virtual void SetOutlineColor(Color32 color) { }

	// RVA: 0x151AF5C Offset: 0x151AF5C VA: 0x151AF5C Slot: 95
	protected virtual void SetOutlineThickness(float thickness) { }

	// RVA: 0x151AF60 Offset: 0x151AF60 VA: 0x151AF60 Slot: 96
	protected virtual void SetShaderDepth() { }

	// RVA: 0x151AF64 Offset: 0x151AF64 VA: 0x151AF64 Slot: 97
	protected virtual void SetCulling() { }

	// RVA: 0x151AF68 Offset: 0x151AF68 VA: 0x151AF68 Slot: 98
	protected virtual float GetPaddingForMaterial() { }

	// RVA: 0x151AF70 Offset: 0x151AF70 VA: 0x151AF70 Slot: 99
	protected virtual float GetPaddingForMaterial(Material mat) { }

	// RVA: 0x151AF78 Offset: 0x151AF78 VA: 0x151AF78 Slot: 100
	protected virtual Vector3[] GetTextContainerLocalCorners() { }

	// RVA: 0x151AF80 Offset: 0x151AF80 VA: 0x151AF80 Slot: 101
	public virtual void ForceMeshUpdate() { }

	// RVA: 0x151AF84 Offset: 0x151AF84 VA: 0x151AF84 Slot: 102
	public virtual void ForceMeshUpdate(bool ignoreActiveState) { }

	// RVA: 0x151AF88 Offset: 0x151AF88 VA: 0x151AF88
	internal void SetTextInternal(string text) { }

	// RVA: 0x151AFCC Offset: 0x151AFCC VA: 0x151AFCC Slot: 103
	public virtual void UpdateGeometry(Mesh mesh, int index) { }

	// RVA: 0x151AFD0 Offset: 0x151AFD0 VA: 0x151AFD0 Slot: 104
	public virtual void UpdateVertexData(TMP_VertexDataUpdateFlags flags) { }

	// RVA: 0x151AFD4 Offset: 0x151AFD4 VA: 0x151AFD4 Slot: 105
	public virtual void UpdateVertexData() { }

	// RVA: 0x151AFD8 Offset: 0x151AFD8 VA: 0x151AFD8 Slot: 106
	public virtual void SetVertices(Vector3[] vertices) { }

	// RVA: 0x151AFDC Offset: 0x151AFDC VA: 0x151AFDC Slot: 107
	public virtual void UpdateMeshPadding() { }

	// RVA: 0x151AFE0 Offset: 0x151AFE0 VA: 0x151AFE0 Slot: 47
	public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	// RVA: 0x151B074 Offset: 0x151B074 VA: 0x151B074 Slot: 49
	public override void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	// RVA: 0x151B0CC Offset: 0x151B0CC VA: 0x151B0CC Slot: 108
	protected virtual void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	// RVA: 0x151B0D0 Offset: 0x151B0D0 VA: 0x151B0D0 Slot: 109
	protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	// RVA: 0x151B0D4 Offset: 0x151B0D4 VA: 0x151B0D4
	protected void ParseInputText() { }

	// RVA: 0x151BE40 Offset: 0x151BE40 VA: 0x151BE40
	public void SetText(string text) { }

	// RVA: 0x151BE48 Offset: 0x151BE48 VA: 0x151BE48
	public void SetText(string text, bool syncTextInputBox) { }

	// RVA: 0x151BEA8 Offset: 0x151BEA8 VA: 0x151BEA8
	public void SetText(string text, float arg0) { }

	// RVA: 0x151C0AC Offset: 0x151C0AC VA: 0x151C0AC
	public void SetText(string text, float arg0, float arg1) { }

	// RVA: 0x151BEB8 Offset: 0x151BEB8 VA: 0x151BEB8
	public void SetText(string text, float arg0, float arg1, float arg2) { }

	// RVA: 0x151C278 Offset: 0x151C278 VA: 0x151C278
	public void SetText(StringBuilder text) { }

	// RVA: 0x151C9FC Offset: 0x151C9FC VA: 0x151C9FC
	public void SetCharArray(char[] sourceText) { }

	// RVA: 0x151D400 Offset: 0x151D400 VA: 0x151D400
	public void SetCharArray(char[] sourceText, int start, int length) { }

	// RVA: 0x151D808 Offset: 0x151D808 VA: 0x151D808
	public void SetCharArray(int[] sourceText, int start, int length) { }

	// RVA: 0x151BA48 Offset: 0x151BA48 VA: 0x151BA48
	protected void SetTextArrayToCharArray(char[] sourceText, ref TMP_Text.UnicodeChar[] charBuffer) { }

	// RVA: 0x151B144 Offset: 0x151B144 VA: 0x151B144
	protected void StringToCharArray(string sourceText, ref TMP_Text.UnicodeChar[] charBuffer) { }

	// RVA: 0x151C2D8 Offset: 0x151C2D8 VA: 0x151C2D8
	protected void StringBuilderToIntArray(StringBuilder sourceText, ref TMP_Text.UnicodeChar[] charBuffer) { }

	// RVA: 0x151E514 Offset: 0x151E514 VA: 0x151E514
	private bool ReplaceOpeningStyleTag(ref string sourceText, int srcIndex, out int srcOffset, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x151DD44 Offset: 0x151DD44 VA: 0x151DD44
	private bool ReplaceOpeningStyleTag(ref int[] sourceText, int srcIndex, out int srcOffset, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x151CF30 Offset: 0x151CF30 VA: 0x151CF30
	private bool ReplaceOpeningStyleTag(ref char[] sourceText, int srcIndex, out int srcOffset, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x151ECE8 Offset: 0x151ECE8 VA: 0x151ECE8
	private bool ReplaceOpeningStyleTag(ref StringBuilder sourceText, int srcIndex, out int srcOffset, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x151E784 Offset: 0x151E784 VA: 0x151E784
	private bool ReplaceClosingStyleTag(ref string sourceText, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x151DFB4 Offset: 0x151DFB4 VA: 0x151DFB4
	private bool ReplaceClosingStyleTag(ref int[] sourceText, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x151D1A0 Offset: 0x151D1A0 VA: 0x151D1A0
	private bool ReplaceClosingStyleTag(ref char[] sourceText, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x151EF58 Offset: 0x151EF58 VA: 0x151EF58
	private bool ReplaceClosingStyleTag(ref StringBuilder sourceText, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex) { }

	// RVA: 0x151E40C Offset: 0x151E40C VA: 0x151E40C
	private bool IsTagName(ref string text, string tag, int index) { }

	// RVA: 0x151CE00 Offset: 0x151CE00 VA: 0x151CE00
	private bool IsTagName(ref char[] text, string tag, int index) { }

	// RVA: 0x151DC14 Offset: 0x151DC14 VA: 0x151DC14
	private bool IsTagName(ref int[] text, string tag, int index) { }

	// RVA: 0x151EBDC Offset: 0x151EBDC VA: 0x151EBDC
	private bool IsTagName(ref StringBuilder text, string tag, int index) { }

	// RVA: 0x151F1B8 Offset: 0x151F1B8 VA: 0x151F1B8
	private int GetTagHashCode(ref string text, int index, out int closeIndex) { }

	// RVA: 0x151F2F0 Offset: 0x151F2F0 VA: 0x151F2F0
	private int GetTagHashCode(ref char[] text, int index, out int closeIndex) { }

	// RVA: 0x151F270 Offset: 0x151F270 VA: 0x151F270
	private int GetTagHashCode(ref int[] text, int index, out int closeIndex) { }

	// RVA: 0x151F370 Offset: 0x151F370 VA: 0x151F370
	private int GetTagHashCode(ref StringBuilder text, int index, out int closeIndex) { }

	// RVA: -1 Offset: -1
	private void ResizeInternalArray<T>(ref T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1933ABC Offset: 0x1933ABC VA: 0x1933ABC
	|-TMP_Text.ResizeInternalArray<object>
	|
	|-RVA: 0x1933B58 Offset: 0x1933B58 VA: 0x1933B58
	|-TMP_Text.ResizeInternalArray<TMP_Text.UnicodeChar>
	*/

	// RVA: 0x151C0B8 Offset: 0x151C0B8 VA: 0x151C0B8
	protected void AddFloatToCharArray(double number, ref int index, int precision) { }

	// RVA: 0x151F434 Offset: 0x151F434 VA: 0x151F434
	protected void AddIntToCharArray(double number, ref int index, int precision) { }

	// RVA: 0x151F5A0 Offset: 0x151F5A0 VA: 0x151F5A0 Slot: 110
	protected virtual int SetArraySizes(TMP_Text.UnicodeChar[] chars) { }

	// RVA: 0x151F5A8 Offset: 0x151F5A8 VA: 0x151F5A8 Slot: 111
	protected virtual void GenerateTextMesh() { }

	// RVA: 0x151F5AC Offset: 0x151F5AC VA: 0x151F5AC
	public Vector2 GetPreferredValues() { }

	// RVA: 0x151F628 Offset: 0x151F628 VA: 0x151F628
	public Vector2 GetPreferredValues(float width, float height) { }

	// RVA: 0x151F818 Offset: 0x151F818 VA: 0x151F818
	public Vector2 GetPreferredValues(string text) { }

	// RVA: 0x151F998 Offset: 0x151F998 VA: 0x151F998
	public Vector2 GetPreferredValues(string text, float width, float height) { }

	// RVA: 0x151AA58 Offset: 0x151AA58 VA: 0x151AA58
	protected float GetPreferredWidth() { }

	// RVA: 0x151F754 Offset: 0x151F754 VA: 0x151F754
	protected float GetPreferredWidth(Vector2 margin) { }

	// RVA: 0x151ABCC Offset: 0x151ABCC VA: 0x151ABCC
	protected float GetPreferredHeight() { }

	// RVA: 0x151F7AC Offset: 0x151F7AC VA: 0x151F7AC
	protected float GetPreferredHeight(Vector2 margin) { }

	// RVA: 0x151FACC Offset: 0x151FACC VA: 0x151FACC
	public Vector2 GetRenderedValues() { }

	// RVA: 0x151FB94 Offset: 0x151FB94 VA: 0x151FB94
	public Vector2 GetRenderedValues(bool onlyVisibleCharacters) { }

	// RVA: 0x151AD54 Offset: 0x151AD54 VA: 0x151AD54
	protected float GetRenderedWidth() { }

	// RVA: 0x151FF78 Offset: 0x151FF78 VA: 0x151FF78
	protected float GetRenderedWidth(bool onlyVisibleCharacters) { }

	// RVA: 0x151AD70 Offset: 0x151AD70 VA: 0x151AD70
	protected float GetRenderedHeight() { }

	// RVA: 0x151FF80 Offset: 0x151FF80 VA: 0x151FF80
	protected float GetRenderedHeight(bool onlyVisibleCharacters) { }

	// RVA: 0x151FF9C Offset: 0x151FF9C VA: 0x151FF9C Slot: 112
	protected virtual Vector2 CalculatePreferredValues(float defaultFontSize, Vector2 marginSize, bool ignoreTextAutoSizing) { }

	// RVA: 0x1526A98 Offset: 0x1526A98 VA: 0x1526A98 Slot: 113
	protected virtual Bounds GetCompoundBounds() { }

	// RVA: 0x151A5A4 Offset: 0x151A5A4 VA: 0x151A5A4
	protected Bounds GetTextBounds() { }

	// RVA: 0x151FC6C Offset: 0x151FC6C VA: 0x151FC6C
	protected Bounds GetTextBounds(bool onlyVisibleCharacters) { }

	// RVA: 0x1526AA4 Offset: 0x1526AA4 VA: 0x1526AA4 Slot: 114
	protected virtual void AdjustLineOffset(int startIndex, int endIndex, float offset) { }

	// RVA: 0x1526AA8 Offset: 0x1526AA8 VA: 0x1526AA8
	protected void ResizeLineExtents(int size) { }

	// RVA: 0x1526C8C Offset: 0x1526C8C VA: 0x1526C8C Slot: 115
	public virtual TMP_TextInfo GetTextInfo(string text) { }

	// RVA: 0x1526C94 Offset: 0x1526C94 VA: 0x1526C94 Slot: 116
	public virtual void ComputeMarginSize() { }

	// RVA: 0x1521DFC Offset: 0x1521DFC VA: 0x1521DFC
	protected void SaveWordWrappingState(ref WordWrapState state, int index, int count) { }

	// RVA: 0x15267C8 Offset: 0x15267C8 VA: 0x15267C8
	protected int RestoreWordWrappingState(ref WordWrapState state) { }

	// RVA: 0x1526C98 Offset: 0x1526C98 VA: 0x1526C98 Slot: 117
	protected virtual void SaveGlyphVertexInfo(float padding, float style_padding, Color32 vertexColor) { }

	// RVA: 0x1527698 Offset: 0x1527698 VA: 0x1527698 Slot: 118
	protected virtual void SaveSpriteVertexInfo(Color32 vertexColor) { }

	// RVA: 0x1527EC8 Offset: 0x1527EC8 VA: 0x1527EC8 Slot: 119
	protected virtual void FillCharacterVertexBuffers(int i, int index_X4) { }

	// RVA: 0x1528534 Offset: 0x1528534 VA: 0x1528534 Slot: 120
	protected virtual void FillCharacterVertexBuffers(int i, int index_X4, bool isVolumetric) { }

	// RVA: 0x1529310 Offset: 0x1529310 VA: 0x1529310 Slot: 121
	protected virtual void FillSpriteVertexBuffers(int i, int index_X4) { }

	// RVA: 0x152997C Offset: 0x152997C VA: 0x152997C Slot: 122
	protected virtual void DrawUnderlineMesh(Vector3 start, Vector3 end, ref int index, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor) { }

	// RVA: 0x152AB20 Offset: 0x152AB20 VA: 0x152AB20 Slot: 123
	protected virtual void DrawTextHighlight(Vector3 start, Vector3 end, ref int index, Color32 highlightColor) { }

	// RVA: 0x152B07C Offset: 0x152B07C VA: 0x152B07C
	protected void LoadDefaultSettings() { }

	// RVA: 0x152B240 Offset: 0x152B240 VA: 0x152B240
	protected void GetSpecialCharacters(TMP_FontAsset fontAsset) { }

	// RVA: 0x152B49C Offset: 0x152B49C VA: 0x152B49C
	protected void ReplaceTagWithCharacter(int[] chars, int insertionIndex, int tagLength, char c) { }

	// RVA: 0x152B520 Offset: 0x152B520 VA: 0x152B520
	protected TMP_FontAsset GetFontAssetForWeight(int fontWeight) { }

	// RVA: 0x152B5A4 Offset: 0x152B5A4 VA: 0x152B5A4 Slot: 124
	protected virtual void SetActiveSubMeshes(bool state) { }

	// RVA: 0x152B5A8 Offset: 0x152B5A8 VA: 0x152B5A8 Slot: 125
	protected virtual void ClearSubMeshObjects() { }

	// RVA: 0x152B5AC Offset: 0x152B5AC VA: 0x152B5AC Slot: 126
	public virtual void ClearMesh() { }

	// RVA: 0x152B5B0 Offset: 0x152B5B0 VA: 0x152B5B0 Slot: 127
	public virtual void ClearMesh(bool uploadGeometry) { }

	// RVA: 0x152B5B4 Offset: 0x152B5B4 VA: 0x152B5B4 Slot: 128
	public virtual string GetParsedText() { }

	// RVA: 0x152AAE8 Offset: 0x152AAE8 VA: 0x152AAE8
	protected Vector2 PackUV(float x, float y, float scale) { }

	// RVA: 0x152B6B4 Offset: 0x152B6B4 VA: 0x152B6B4
	protected float PackUV(float x, float y) { }

	// RVA: 0x152B6EC Offset: 0x152B6EC VA: 0x152B6EC Slot: 129
	internal virtual void InternalUpdate() { }

	// RVA: 0x152B6F0 Offset: 0x152B6F0 VA: 0x152B6F0
	protected int HexToInt(char hex) { }

	// RVA: 0x151E358 Offset: 0x151E358 VA: 0x151E358
	protected int GetUTF16(string text, int i) { }

	// RVA: 0x151EB28 Offset: 0x151EB28 VA: 0x151EB28
	protected int GetUTF16(StringBuilder text, int i) { }

	// RVA: 0x151E214 Offset: 0x151E214 VA: 0x151E214
	protected int GetUTF32(string text, int i) { }

	// RVA: 0x151E9E4 Offset: 0x151E9E4 VA: 0x151E9E4
	protected int GetUTF32(StringBuilder text, int i) { }

	// RVA: 0x152B71C Offset: 0x152B71C VA: 0x152B71C
	protected Color32 HexCharsToColor(char[] hexChars, int tagCount) { }

	// RVA: 0x152BB74 Offset: 0x152BB74 VA: 0x152BB74
	protected Color32 HexCharsToColor(char[] hexChars, int startIndex, int length) { }

	// RVA: 0x152BDF0 Offset: 0x152BDF0 VA: 0x152BDF0
	private int GetAttributeParameters(char[] chars, int startIndex, int length, ref float[] parameters) { }

	// RVA: 0x152C01C Offset: 0x152C01C VA: 0x152C01C
	protected float ConvertToFloat(char[] chars, int startIndex, int length) { }

	// RVA: 0x152BEB0 Offset: 0x152BEB0 VA: 0x152BEB0
	protected float ConvertToFloat(char[] chars, int startIndex, int length, out int lastIndex) { }

	// RVA: 0x1522098 Offset: 0x1522098 VA: 0x1522098
	protected bool ValidateHtmlTag(TMP_Text.UnicodeChar[] chars, int startIndex, out int endIndex) { }

	// RVA: 0x152C040 Offset: 0x152C040 VA: 0x152C040
	protected void .ctor() { }

	// RVA: 0x152C6C0 Offset: 0x152C6C0 VA: 0x152C6C0
	private static void .cctor() { }
}

// Namespace: 
