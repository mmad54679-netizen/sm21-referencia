// namespace: UnityEngine.TextCore.LowLevel
// kind: class
// source: dump.cs lines 296545-296656

public sealed class FontEngine // TypeDefIndex: 4698
{
	// Fields
	private static Glyph[] s_Glyphs; // 0x0
	private static uint[] s_GlyphIndexes_MarshallingArray_A; // 0x8
	private static GlyphMarshallingStruct[] s_GlyphMarshallingStruct_IN; // 0x10
	private static GlyphMarshallingStruct[] s_GlyphMarshallingStruct_OUT; // 0x18
	private static GlyphRect[] s_FreeGlyphRects; // 0x20
	private static GlyphRect[] s_UsedGlyphRects; // 0x28
	private static GlyphPairAdjustmentRecord[] s_PairAdjustmentRecords_MarshallingArray; // 0x30
	private static Dictionary<uint, Glyph> s_GlyphLookupDictionary; // 0x38

	// Methods

	// RVA: 0x2BA5784 Offset: 0x2BA5784 VA: 0x2BA5784
	public static FontEngineError InitializeFontEngine() { }

	[NativeMethodAttribute] // RVA: 0xDE7644 Offset: 0xDE7644 VA: 0xDE7644
	// RVA: 0x2BA57FC Offset: 0x2BA57FC VA: 0x2BA57FC
	private static int InitializeFontEngine_Internal() { }

	// RVA: 0x2BA5830 Offset: 0x2BA5830 VA: 0x2BA5830
	public static FontEngineError LoadFontFace(Font font, int pointSize) { }

	[NativeMethodAttribute] // RVA: 0xDE7688 Offset: 0xDE7688 VA: 0xDE7688
	// RVA: 0x2BA58C4 Offset: 0x2BA58C4 VA: 0x2BA58C4
	private static int LoadFontFace_With_Size_FromFont_Internal(Font font, int pointSize) { }

	// RVA: 0x2BA5914 Offset: 0x2BA5914 VA: 0x2BA5914
	public static FaceInfo GetFaceInfo() { }

	[NativeMethodAttribute] // RVA: 0xDE76CC Offset: 0xDE76CC VA: 0xDE76CC
	// RVA: 0x2BA59C4 Offset: 0x2BA59C4 VA: 0x2BA59C4
	private static int GetFaceInfo_Internal(ref FaceInfo faceInfo) { }

	[NativeMethodAttribute] // RVA: 0xDE7710 Offset: 0xDE7710 VA: 0xDE7710
	// RVA: 0x2BA5A04 Offset: 0x2BA5A04 VA: 0x2BA5A04
	internal static uint GetGlyphIndex(uint unicode) { }

	// RVA: 0x2BA5A44 Offset: 0x2BA5A44 VA: 0x2BA5A44
	public static bool TryGetGlyphWithUnicodeValue(uint unicode, GlyphLoadFlags flags, out Glyph glyph) { }

	[NativeMethodAttribute] // RVA: 0xDE7754 Offset: 0xDE7754 VA: 0xDE7754
	// RVA: 0x2BA5B68 Offset: 0x2BA5B68 VA: 0x2BA5B68
	private static bool TryGetGlyphWithUnicodeValue_Internal(uint unicode, GlyphLoadFlags loadFlags, ref GlyphMarshallingStruct glyphStruct) { }

	// RVA: 0x2BA5BC0 Offset: 0x2BA5BC0 VA: 0x2BA5BC0
	public static bool TryGetGlyphWithIndexValue(uint glyphIndex, GlyphLoadFlags flags, out Glyph glyph) { }

	[NativeMethodAttribute] // RVA: 0xDE7798 Offset: 0xDE7798 VA: 0xDE7798
	// RVA: 0x2BA5CE4 Offset: 0x2BA5CE4 VA: 0x2BA5CE4
	private static bool TryGetGlyphWithIndexValue_Internal(uint glyphIndex, GlyphLoadFlags loadFlags, ref GlyphMarshallingStruct glyphStruct) { }

	// RVA: 0x2BA5D3C Offset: 0x2BA5D3C VA: 0x2BA5D3C
	internal static bool TryPackGlyphInAtlas(Glyph glyph, int padding, GlyphPackingMode packingMode, GlyphRenderMode renderMode, int width, int height, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects) { }

	[NativeMethodAttribute] // RVA: 0xDE77DC Offset: 0xDE77DC VA: 0xDE77DC
	// RVA: 0x2BA623C Offset: 0x2BA623C VA: 0x2BA623C
	private static bool TryPackGlyphInAtlas_Internal(ref GlyphMarshallingStruct glyph, int padding, GlyphPackingMode packingMode, GlyphRenderMode renderMode, int width, int height, [Out] GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, [Out] GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount) { }

	// RVA: 0x2BA62E0 Offset: 0x2BA62E0 VA: 0x2BA62E0
	internal static FontEngineError RenderGlyphsToTexture(List<Glyph> glyphs, int padding, GlyphRenderMode renderMode, Texture2D texture) { }

	[NativeMethodAttribute] // RVA: 0xDE7820 Offset: 0xDE7820 VA: 0xDE7820
	// RVA: 0x2BA654C Offset: 0x2BA654C VA: 0x2BA654C
	private static int RenderGlyphsToTexture_Internal(GlyphMarshallingStruct[] glyphs, int glyphCount, int padding, GlyphRenderMode renderMode, Texture2D texture) { }

	// RVA: 0x2BA65BC Offset: 0x2BA65BC VA: 0x2BA65BC
	internal static bool TryAddGlyphToTexture(uint glyphIndex, int padding, GlyphPackingMode packingMode, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects, GlyphRenderMode renderMode, Texture2D texture, out Glyph glyph) { }

	[NativeMethodAttribute] // RVA: 0xDE7864 Offset: 0xDE7864 VA: 0xDE7864
	// RVA: 0x2BA6AC0 Offset: 0x2BA6AC0 VA: 0x2BA6AC0
	private static bool TryAddGlyphToTexture_Internal(uint glyphIndex, int padding, GlyphPackingMode packingMode, [Out] GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, [Out] GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, Texture2D texture, out GlyphMarshallingStruct glyph) { }

	// RVA: 0x2BA6B64 Offset: 0x2BA6B64 VA: 0x2BA6B64
	internal static bool TryAddGlyphsToTexture(List<uint> glyphIndexes, int padding, GlyphPackingMode packingMode, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects, GlyphRenderMode renderMode, Texture2D texture, out Glyph[] glyphs) { }

	[NativeMethodAttribute] // RVA: 0xDE78A8 Offset: 0xDE78A8 VA: 0xDE78A8
	// RVA: 0x2BA749C Offset: 0x2BA749C VA: 0x2BA749C
	private static bool TryAddGlyphsToTexture_Internal(uint[] glyphIndex, int padding, GlyphPackingMode packingMode, [Out] GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, [Out] GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, Texture2D texture, [Out] GlyphMarshallingStruct[] glyphs, ref int glyphCount) { }

	// RVA: 0x2BA7550 Offset: 0x2BA7550 VA: 0x2BA7550
	internal static GlyphPairAdjustmentRecord[] GetGlyphPairAdjustmentTable(uint[] glyphIndexes) { }

	[NativeMethodAttribute] // RVA: 0xDE78EC Offset: 0xDE78EC VA: 0xDE78EC
	// RVA: 0x2BA76B8 Offset: 0x2BA76B8 VA: 0x2BA76B8
	private static int PopulatePairAdjustmentRecordMarshallingArray_from_GlyphIndexes(uint[] glyphIndexes, out int recordCount) { }

	[NativeMethodAttribute] // RVA: 0xDE7930 Offset: 0xDE7930 VA: 0xDE7930
	// RVA: 0x2BA7708 Offset: 0x2BA7708 VA: 0x2BA7708
	private static int GetGlyphPairAdjustmentRecordsFromMarshallingArray([Out] GlyphPairAdjustmentRecord[] glyphPairAdjustmentRecords) { }

	// RVA: -1 Offset: -1
	private static void SetMarshallingArraySize<T>(ref T[] marshallingArray, int recordCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193D574 Offset: 0x193D574 VA: 0x193D574
	|-FontEngine.SetMarshallingArraySize<object>
	|
	|-RVA: 0x193D65C Offset: 0x193D65C VA: 0x193D65C
	|-FontEngine.SetMarshallingArraySize<GlyphPairAdjustmentRecord>
	*/

	[NativeMethodAttribute] // RVA: 0xDE7974 Offset: 0xDE7974 VA: 0xDE7974
	// RVA: 0x2BA7748 Offset: 0x2BA7748 VA: 0x2BA7748
	internal static void ResetAtlasTexture(Texture2D texture) { }

	// RVA: 0x2BA7788 Offset: 0x2BA7788 VA: 0x2BA7788
	private static void .cctor() { }
}

// Namespace: UnityEngine.TextCore.LowLevel
