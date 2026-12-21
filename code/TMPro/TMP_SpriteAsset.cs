// namespace: TMPro
// kind: class
// source: dump.cs lines 394310-394408

public class TMP_SpriteAsset : TMP_Asset // TypeDefIndex: 7134
{
	// Fields
	internal Dictionary<uint, int> m_UnicodeLookup; // 0x30
	internal Dictionary<int, int> m_NameLookup; // 0x38
	internal Dictionary<uint, int> m_GlyphIndexLookup; // 0x40
	[SerializeField] // RVA: 0xE2385C Offset: 0xE2385C VA: 0xE2385C
	private string m_Version; // 0x48
	public Texture spriteSheet; // 0x50
	[SerializeField] // RVA: 0xE2386C Offset: 0xE2386C VA: 0xE2386C
	private List<TMP_SpriteCharacter> m_SpriteCharacterTable; // 0x58
	[SerializeField] // RVA: 0xE2387C Offset: 0xE2387C VA: 0xE2387C
	private List<TMP_SpriteGlyph> m_SpriteGlyphTable; // 0x60
	public List<TMP_Sprite> spriteInfoList; // 0x68
	[SerializeField] // RVA: 0xE2388C Offset: 0xE2388C VA: 0xE2388C
	public List<TMP_SpriteAsset> fallbackSpriteAssets; // 0x70
	internal bool m_IsSpriteAssetLookupTablesDirty; // 0x78
	private static List<int> k_searchedSpriteAssets; // 0x0

	// Properties
	public string version { get; set; }
	public List<TMP_SpriteCharacter> spriteCharacterTable { get; set; }
	public List<TMP_SpriteGlyph> spriteGlyphTable { get; set; }

	// Methods

	// RVA: 0x1513ED0 Offset: 0x1513ED0 VA: 0x1513ED0
	public string get_version() { }

	// RVA: 0x1513ED8 Offset: 0x1513ED8 VA: 0x1513ED8
	internal void set_version(string value) { }

	// RVA: 0x1513E30 Offset: 0x1513E30 VA: 0x1513E30
	public List<TMP_SpriteCharacter> get_spriteCharacterTable() { }

	// RVA: 0x1514290 Offset: 0x1514290 VA: 0x1514290
	internal void set_spriteCharacterTable(List<TMP_SpriteCharacter> value) { }

	// RVA: 0x1514298 Offset: 0x1514298 VA: 0x1514298
	public List<TMP_SpriteGlyph> get_spriteGlyphTable() { }

	// RVA: 0x15142A0 Offset: 0x15142A0 VA: 0x15142A0
	internal void set_spriteGlyphTable(List<TMP_SpriteGlyph> value) { }

	// RVA: 0x15142A8 Offset: 0x15142A8 VA: 0x15142A8
	private void Awake() { }

	// RVA: 0x15146FC Offset: 0x15146FC VA: 0x15146FC
	private Material GetDefaultSpriteMaterial() { }

	// RVA: 0x1513EE0 Offset: 0x1513EE0 VA: 0x1513EE0
	public void UpdateLookupTables() { }

	// RVA: 0x15147E0 Offset: 0x15147E0 VA: 0x15147E0
	public int GetSpriteIndexFromHashcode(int hashCode) { }

	// RVA: 0x1514870 Offset: 0x1514870 VA: 0x1514870
	public int GetSpriteIndexFromUnicode(uint unicode) { }

	// RVA: 0x1514900 Offset: 0x1514900 VA: 0x1514900
	public int GetSpriteIndexFromName(string name) { }

	// RVA: 0x1514990 Offset: 0x1514990 VA: 0x1514990
	public static TMP_SpriteAsset SearchForSpriteByUnicode(TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex) { }

	// RVA: 0x1514BA0 Offset: 0x1514BA0 VA: 0x1514BA0
	private static TMP_SpriteAsset SearchForSpriteByUnicodeInternal(List<TMP_SpriteAsset> spriteAssets, uint unicode, bool includeFallbacks, out int spriteIndex) { }

	// RVA: 0x1514D4C Offset: 0x1514D4C VA: 0x1514D4C
	private static TMP_SpriteAsset SearchForSpriteByUnicodeInternal(TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex) { }

	// RVA: 0x1514E10 Offset: 0x1514E10 VA: 0x1514E10
	public static TMP_SpriteAsset SearchForSpriteByHashCode(TMP_SpriteAsset spriteAsset, int hashCode, bool includeFallbacks, out int spriteIndex) { }

	// RVA: 0x1515020 Offset: 0x1515020 VA: 0x1515020
	private static TMP_SpriteAsset SearchForSpriteByHashCodeInternal(List<TMP_SpriteAsset> spriteAssets, int hashCode, bool searchFallbacks, out int spriteIndex) { }

	// RVA: 0x15151CC Offset: 0x15151CC VA: 0x15151CC
	private static TMP_SpriteAsset SearchForSpriteByHashCodeInternal(TMP_SpriteAsset spriteAsset, int hashCode, bool searchFallbacks, out int spriteIndex) { }

	// RVA: 0x1515290 Offset: 0x1515290 VA: 0x1515290
	public void SortGlyphTable() { }

	// RVA: 0x15153AC Offset: 0x15153AC VA: 0x15153AC
	internal void SortCharacterTable() { }

	// RVA: 0x15154CC Offset: 0x15154CC VA: 0x15154CC
	internal void SortGlyphAndCharacterTables() { }

	// RVA: 0x1514340 Offset: 0x1514340 VA: 0x1514340
	private void UpgradeSpriteAsset() { }

	// RVA: 0x15155EC Offset: 0x15155EC VA: 0x15155EC
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE22EE0 Offset: 0xE22EE0 VA: 0xE22EE0
[Serializable]
