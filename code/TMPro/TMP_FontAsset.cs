// namespace: TMPro
// kind: class
// source: dump.cs lines 390977-391286

public class TMP_FontAsset : TMP_Asset // TypeDefIndex: 7068
{
	// Fields
	[SerializeField] // RVA: 0xE23010 Offset: 0xE23010 VA: 0xE23010
	private string m_Version; // 0x30
	[SerializeField] // RVA: 0xE23020 Offset: 0xE23020 VA: 0xE23020
	internal string m_SourceFontFileGUID; // 0x38
	[SerializeField] // RVA: 0xE23030 Offset: 0xE23030 VA: 0xE23030
	private Font m_SourceFontFile; // 0x40
	[SerializeField] // RVA: 0xE23040 Offset: 0xE23040 VA: 0xE23040
	private AtlasPopulationMode m_AtlasPopulationMode; // 0x48
	[SerializeField] // RVA: 0xE23050 Offset: 0xE23050 VA: 0xE23050
	private FaceInfo m_FaceInfo; // 0x50
	[SerializeField] // RVA: 0xE23060 Offset: 0xE23060 VA: 0xE23060
	private List<Glyph> m_GlyphTable; // 0xA8
	private Dictionary<uint, Glyph> m_GlyphLookupDictionary; // 0xB0
	[SerializeField] // RVA: 0xE23070 Offset: 0xE23070 VA: 0xE23070
	private List<TMP_Character> m_CharacterTable; // 0xB8
	private Dictionary<uint, TMP_Character> m_CharacterLookupDictionary; // 0xC0
	private Texture2D m_AtlasTexture; // 0xC8
	[SerializeField] // RVA: 0xE23080 Offset: 0xE23080 VA: 0xE23080
	private Texture2D[] m_AtlasTextures; // 0xD0
	[SerializeField] // RVA: 0xE23090 Offset: 0xE23090 VA: 0xE23090
	internal int m_AtlasTextureIndex; // 0xD8
	[SerializeField] // RVA: 0xE230A0 Offset: 0xE230A0 VA: 0xE230A0
	private List<GlyphRect> m_UsedGlyphRects; // 0xE0
	[SerializeField] // RVA: 0xE230B0 Offset: 0xE230B0 VA: 0xE230B0
	private List<GlyphRect> m_FreeGlyphRects; // 0xE8
	[SerializeField] // RVA: 0xE230C0 Offset: 0xE230C0 VA: 0xE230C0
	private FaceInfo_Legacy m_fontInfo; // 0xF0
	[SerializeField] // RVA: 0xE230D0 Offset: 0xE230D0 VA: 0xE230D0
	public Texture2D atlas; // 0xF8
	[SerializeField] // RVA: 0xE230E0 Offset: 0xE230E0 VA: 0xE230E0
	private int m_AtlasWidth; // 0x100
	[SerializeField] // RVA: 0xE230F0 Offset: 0xE230F0 VA: 0xE230F0
	private int m_AtlasHeight; // 0x104
	[SerializeField] // RVA: 0xE23100 Offset: 0xE23100 VA: 0xE23100
	private int m_AtlasPadding; // 0x108
	[SerializeField] // RVA: 0xE23110 Offset: 0xE23110 VA: 0xE23110
	private GlyphRenderMode m_AtlasRenderMode; // 0x10C
	[SerializeField] // RVA: 0xE23120 Offset: 0xE23120 VA: 0xE23120
	internal List<TMP_Glyph> m_glyphInfoList; // 0x110
	[SerializeField] // RVA: 0xE23130 Offset: 0xE23130 VA: 0xE23130
	[FormerlySerializedAsAttribute] // RVA: 0xE23130 Offset: 0xE23130 VA: 0xE23130
	internal KerningTable m_KerningTable; // 0x118
	[SerializeField] // RVA: 0xE2317C Offset: 0xE2317C VA: 0xE2317C
	private TMP_FontFeatureTable m_FontFeatureTable; // 0x120
	[SerializeField] // RVA: 0xE2318C Offset: 0xE2318C VA: 0xE2318C
	private List<TMP_FontAsset> fallbackFontAssets; // 0x128
	[SerializeField] // RVA: 0xE2319C Offset: 0xE2319C VA: 0xE2319C
	public List<TMP_FontAsset> m_FallbackFontAssetTable; // 0x130
	[SerializeField] // RVA: 0xE231AC Offset: 0xE231AC VA: 0xE231AC
	internal FontAssetCreationSettings m_CreationSettings; // 0x138
	[SerializeField] // RVA: 0xE231BC Offset: 0xE231BC VA: 0xE231BC
	private TMP_FontWeightPair[] m_FontWeightTable; // 0x190
	[SerializeField] // RVA: 0xE231CC Offset: 0xE231CC VA: 0xE231CC
	private TMP_FontWeightPair[] fontWeights; // 0x198
	public float normalStyle; // 0x1A0
	public float normalSpacingOffset; // 0x1A4
	public float boldStyle; // 0x1A8
	public float boldSpacing; // 0x1AC
	public byte italicStyle; // 0x1B0
	public byte tabSize; // 0x1B1
	private byte m_oldTabSize; // 0x1B2
	internal bool m_IsFontAssetLookupTablesDirty; // 0x1B3
	private List<Glyph> m_GlyphsToPack; // 0x1B8
	private List<Glyph> m_GlyphsPacked; // 0x1C0
	private List<Glyph> m_GlyphsToRender; // 0x1C8
	private List<uint> m_GlyphIndexList; // 0x1D0
	private List<TMP_Character> m_CharactersToAdd; // 0x1D8
	internal static uint[] s_GlyphIndexArray; // 0x0
	internal static List<uint> s_MissingCharacterList; // 0x8

	// Properties
	public string version { get; set; }
	public Font sourceFontFile { get; set; }
	public AtlasPopulationMode atlasPopulationMode { get; set; }
	public FaceInfo faceInfo { get; set; }
	public List<Glyph> glyphTable { get; set; }
	public Dictionary<uint, Glyph> glyphLookupTable { get; }
	public List<TMP_Character> characterTable { get; set; }
	public Dictionary<uint, TMP_Character> characterLookupTable { get; }
	public Texture2D atlasTexture { get; }
	public Texture2D[] atlasTextures { get; set; }
	internal List<GlyphRect> usedGlyphRects { get; set; }
	internal List<GlyphRect> freeGlyphRects { get; set; }
	[ObsoleteAttribute] // RVA: 0xE244AC Offset: 0xE244AC VA: 0xE244AC
	public FaceInfo_Legacy fontInfo { get; }
	public int atlasWidth { get; set; }
	public int atlasHeight { get; set; }
	public int atlasPadding { get; set; }
	public GlyphRenderMode atlasRenderMode { get; set; }
	public TMP_FontFeatureTable fontFeatureTable { get; set; }
	public List<TMP_FontAsset> fallbackFontAssetTable { get; set; }
	public FontAssetCreationSettings creationSettings { get; set; }
	public TMP_FontWeightPair[] fontWeightTable { get; set; }

	// Methods

	// RVA: 0x14F91F4 Offset: 0x14F91F4 VA: 0x14F91F4
	public string get_version() { }

	// RVA: 0x14F91FC Offset: 0x14F91FC VA: 0x14F91FC
	internal void set_version(string value) { }

	// RVA: 0x14F9204 Offset: 0x14F9204 VA: 0x14F9204
	public Font get_sourceFontFile() { }

	// RVA: 0x14F920C Offset: 0x14F920C VA: 0x14F920C
	internal void set_sourceFontFile(Font value) { }

	// RVA: 0x14F9214 Offset: 0x14F9214 VA: 0x14F9214
	public AtlasPopulationMode get_atlasPopulationMode() { }

	// RVA: 0x14F921C Offset: 0x14F921C VA: 0x14F921C
	public void set_atlasPopulationMode(AtlasPopulationMode value) { }

	// RVA: 0x14F9224 Offset: 0x14F9224 VA: 0x14F9224
	public FaceInfo get_faceInfo() { }

	// RVA: 0x14F9234 Offset: 0x14F9234 VA: 0x14F9234
	internal void set_faceInfo(FaceInfo value) { }

	// RVA: 0x14F9250 Offset: 0x14F9250 VA: 0x14F9250
	public List<Glyph> get_glyphTable() { }

	// RVA: 0x14F9258 Offset: 0x14F9258 VA: 0x14F9258
	internal void set_glyphTable(List<Glyph> value) { }

	// RVA: 0x14F9260 Offset: 0x14F9260 VA: 0x14F9260
	public Dictionary<uint, Glyph> get_glyphLookupTable() { }

	// RVA: 0x14F9A24 Offset: 0x14F9A24 VA: 0x14F9A24
	public List<TMP_Character> get_characterTable() { }

	// RVA: 0x14F9A2C Offset: 0x14F9A2C VA: 0x14F9A2C
	internal void set_characterTable(List<TMP_Character> value) { }

	// RVA: 0x14F9A34 Offset: 0x14F9A34 VA: 0x14F9A34
	public Dictionary<uint, TMP_Character> get_characterLookupTable() { }

	// RVA: 0x14F9A64 Offset: 0x14F9A64 VA: 0x14F9A64
	public Texture2D get_atlasTexture() { }

	// RVA: 0x14F9B0C Offset: 0x14F9B0C VA: 0x14F9B0C
	public Texture2D[] get_atlasTextures() { }

	// RVA: 0x14F9B14 Offset: 0x14F9B14 VA: 0x14F9B14
	public void set_atlasTextures(Texture2D[] value) { }

	// RVA: 0x14F9B1C Offset: 0x14F9B1C VA: 0x14F9B1C
	internal List<GlyphRect> get_usedGlyphRects() { }

	// RVA: 0x14F9B24 Offset: 0x14F9B24 VA: 0x14F9B24
	internal void set_usedGlyphRects(List<GlyphRect> value) { }

	// RVA: 0x14F9B2C Offset: 0x14F9B2C VA: 0x14F9B2C
	internal List<GlyphRect> get_freeGlyphRects() { }

	// RVA: 0x14F9B34 Offset: 0x14F9B34 VA: 0x14F9B34
	internal void set_freeGlyphRects(List<GlyphRect> value) { }

	// RVA: 0x14F9B3C Offset: 0x14F9B3C VA: 0x14F9B3C
	public FaceInfo_Legacy get_fontInfo() { }

	// RVA: 0x14F9B44 Offset: 0x14F9B44 VA: 0x14F9B44
	public int get_atlasWidth() { }

	// RVA: 0x14F9B4C Offset: 0x14F9B4C VA: 0x14F9B4C
	internal void set_atlasWidth(int value) { }

	// RVA: 0x14F9B54 Offset: 0x14F9B54 VA: 0x14F9B54
	public int get_atlasHeight() { }

	// RVA: 0x14F9B5C Offset: 0x14F9B5C VA: 0x14F9B5C
	internal void set_atlasHeight(int value) { }

	// RVA: 0x14F9B64 Offset: 0x14F9B64 VA: 0x14F9B64
	public int get_atlasPadding() { }

	// RVA: 0x14F9B6C Offset: 0x14F9B6C VA: 0x14F9B6C
	internal void set_atlasPadding(int value) { }

	// RVA: 0x14F9B74 Offset: 0x14F9B74 VA: 0x14F9B74
	public GlyphRenderMode get_atlasRenderMode() { }

	// RVA: 0x14F9B7C Offset: 0x14F9B7C VA: 0x14F9B7C
	internal void set_atlasRenderMode(GlyphRenderMode value) { }

	// RVA: 0x14F9B84 Offset: 0x14F9B84 VA: 0x14F9B84
	public TMP_FontFeatureTable get_fontFeatureTable() { }

	// RVA: 0x14F9B8C Offset: 0x14F9B8C VA: 0x14F9B8C
	internal void set_fontFeatureTable(TMP_FontFeatureTable value) { }

	// RVA: 0x14F9B94 Offset: 0x14F9B94 VA: 0x14F9B94
	public List<TMP_FontAsset> get_fallbackFontAssetTable() { }

	// RVA: 0x14F9B9C Offset: 0x14F9B9C VA: 0x14F9B9C
	public void set_fallbackFontAssetTable(List<TMP_FontAsset> value) { }

	// RVA: 0x14F9BA4 Offset: 0x14F9BA4 VA: 0x14F9BA4
	public FontAssetCreationSettings get_creationSettings() { }

	// RVA: 0x14F9BB4 Offset: 0x14F9BB4 VA: 0x14F9BB4
	public void set_creationSettings(FontAssetCreationSettings value) { }

	// RVA: 0x14F9BD0 Offset: 0x14F9BD0 VA: 0x14F9BD0
	public TMP_FontWeightPair[] get_fontWeightTable() { }

	// RVA: 0x14F9BD8 Offset: 0x14F9BD8 VA: 0x14F9BD8
	internal void set_fontWeightTable(TMP_FontWeightPair[] value) { }

	// RVA: 0x14F9BE0 Offset: 0x14F9BE0 VA: 0x14F9BE0
	public static TMP_FontAsset CreateFontAsset(Font font) { }

	// RVA: 0x14F9C5C Offset: 0x14F9C5C VA: 0x14F9C5C
	public static TMP_FontAsset CreateFontAsset(Font font, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode = 1) { }

	// RVA: 0x14FA028 Offset: 0x14FA028 VA: 0x14FA028
	private void Awake() { }

	// RVA: 0x14FAA0C Offset: 0x14FAA0C VA: 0x14FAA0C
	internal void InitializeDictionaryLookupTables() { }

	// RVA: 0x14F9290 Offset: 0x14F9290 VA: 0x14F9290
	public void ReadFontAssetDefinition() { }

	// RVA: 0x14FB024 Offset: 0x14FB024 VA: 0x14FB024
	internal void SortCharacterTable() { }

	// RVA: 0x14FB144 Offset: 0x14FB144 VA: 0x14FB144
	internal void SortGlyphTable() { }

	// RVA: 0x14FB264 Offset: 0x14FB264 VA: 0x14FB264
	internal void SortGlyphAndCharacterTables() { }

	// RVA: 0x14FB288 Offset: 0x14FB288 VA: 0x14FB288
	public bool HasCharacter(int character) { }

	// RVA: 0x14FB2FC Offset: 0x14FB2FC VA: 0x14FB2FC
	public bool HasCharacter(char character) { }

	// RVA: 0x14FB370 Offset: 0x14FB370 VA: 0x14FB370
	public bool HasCharacter(char character, bool searchFallbacks) { }

	// RVA: 0x14FBD04 Offset: 0x14FBD04 VA: 0x14FBD04
	private bool HasCharacter_Internal(char character, bool searchFallbacks) { }

	// RVA: 0x14FBE6C Offset: 0x14FBE6C VA: 0x14FBE6C
	public bool HasCharacters(string text, out List<char> missingCharacters) { }

	// RVA: 0x14FBFA8 Offset: 0x14FBFA8 VA: 0x14FBFA8
	public bool HasCharacters(string text) { }

	// RVA: 0x14FC06C Offset: 0x14FC06C VA: 0x14FC06C
	public static string GetCharacters(TMP_FontAsset fontAsset) { }

	// RVA: 0x14FC14C Offset: 0x14FC14C VA: 0x14FC14C
	public static int[] GetCharactersArray(TMP_FontAsset fontAsset) { }

	// RVA: 0x14FC234 Offset: 0x14FC234 VA: 0x14FC234
	public bool TryAddCharacters(uint[] unicodes) { }

	// RVA: 0x14FC25C Offset: 0x14FC25C VA: 0x14FC25C
	public bool TryAddCharacters(uint[] unicodes, out uint[] missingUnicodes) { }

	// RVA: 0x14FC960 Offset: 0x14FC960 VA: 0x14FC960
	public bool TryAddCharacters(string characters) { }

	// RVA: 0x14FC988 Offset: 0x14FC988 VA: 0x14FC988
	public bool TryAddCharacters(string characters, out string missingCharacters) { }

	// RVA: 0x14FCFC8 Offset: 0x14FCFC8 VA: 0x14FCFC8
	internal bool TryAddCharacter_Internal(uint unicode) { }

	// RVA: 0x14FD2E0 Offset: 0x14FD2E0 VA: 0x14FD2E0
	internal TMP_Character AddCharacter_Internal(uint unicode, Glyph glyph) { }

	// RVA: 0x14FB740 Offset: 0x14FB740 VA: 0x14FB740
	internal bool TryAddCharacterInternal(uint unicode, out TMP_Character character) { }

	// RVA: 0x14FDCB8 Offset: 0x14FDCB8 VA: 0x14FDCB8
	internal uint GetGlyphIndex(uint unicode) { }

	// RVA: 0x14FD5F8 Offset: 0x14FD5F8 VA: 0x14FD5F8
	internal void UpdateAtlasTexture() { }

	// RVA: 0x14FD8B8 Offset: 0x14FD8B8 VA: 0x14FD8B8
	internal void UpdateGlyphAdjustmentRecords(uint unicode, uint glyphIndex) { }

	// RVA: 0x14FDED8 Offset: 0x14FDED8 VA: 0x14FDED8
	public void ClearFontAssetData(bool setAtlasSizeToZero = False) { }

	// RVA: 0x14FA0C0 Offset: 0x14FA0C0 VA: 0x14FA0C0
	private void UpgradeFontAsset() { }

	// RVA: 0x14FADB8 Offset: 0x14FADB8 VA: 0x14FADB8
	private void UpgradeGlyphAdjustmentTableToFontFeatureTable() { }

	// RVA: 0x14FE434 Offset: 0x14FE434 VA: 0x14FE434
	public void .ctor() { }

	// RVA: 0x14FE5C8 Offset: 0x14FE5C8 VA: 0x14FE5C8
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE22E00 Offset: 0xE22E00 VA: 0xE22E00
[Serializable]
