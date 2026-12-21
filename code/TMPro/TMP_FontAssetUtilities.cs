// namespace: TMPro
// kind: class
// source: dump.cs lines 391621-391659

public class TMP_FontAssetUtilities // TypeDefIndex: 7083
{
	// Fields
	private static readonly TMP_FontAssetUtilities s_Instance; // 0x0
	private static List<int> k_SearchedFontAssets; // 0x8
	private static bool k_IsFontEngineInitialized; // 0x10

	// Properties
	public static TMP_FontAssetUtilities instance { get; }

	// Methods

	// RVA: 0x14FE700 Offset: 0x14FE700 VA: 0x14FE700
	private static void .cctor() { }

	// RVA: 0x14FE76C Offset: 0x14FE76C VA: 0x14FE76C
	public static TMP_FontAssetUtilities get_instance() { }

	// RVA: 0x14FE7D4 Offset: 0x14FE7D4 VA: 0x14FE7D4
	public static TMP_Character GetCharacterFromFontAsset(uint unicode, TMP_FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface, out TMP_FontAsset fontAsset) { }

	// RVA: 0x14FE944 Offset: 0x14FE944 VA: 0x14FE944
	private static TMP_Character GetCharacterFromFontAsset_Internal(uint unicode, TMP_FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface, out TMP_FontAsset fontAsset) { }

	// RVA: 0x14FED50 Offset: 0x14FED50 VA: 0x14FED50
	public static TMP_Character GetCharacterFromFontAssets(uint unicode, List<TMP_FontAsset> fontAssets, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface, out TMP_FontAsset fontAsset) { }

	// RVA: 0x14FEF78 Offset: 0x14FEF78 VA: 0x14FEF78
	private static bool TryGetCharacterFromFontFile(uint unicode, TMP_FontAsset fontAsset, out TMP_Character character) { }

	// RVA: 0x14FF184 Offset: 0x14FF184 VA: 0x14FF184
	public static bool TryGetGlyphFromFontFile(uint glyphIndex, TMP_FontAsset fontAsset, out Glyph glyph) { }

	// RVA: 0x14FE764 Offset: 0x14FE764 VA: 0x14FE764
	public void .ctor() { }
}

// Namespace: TMPro
[Serializable]
