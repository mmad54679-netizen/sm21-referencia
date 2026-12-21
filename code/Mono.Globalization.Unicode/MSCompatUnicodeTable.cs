// namespace: Mono.Globalization.Unicode
// kind: class
// source: dump.cs lines 812-915

internal class MSCompatUnicodeTable // TypeDefIndex: 34
{
	// Fields
	public static int MaxExpansionLength; // 0x0
	private static readonly byte* ignorableFlags; // 0x8
	private static readonly byte* categories; // 0x10
	private static readonly byte* level1; // 0x18
	private static readonly byte* level2; // 0x20
	private static readonly byte* level3; // 0x28
	private static byte* cjkCHScategory; // 0x30
	private static byte* cjkCHTcategory; // 0x38
	private static byte* cjkJAcategory; // 0x40
	private static byte* cjkKOcategory; // 0x48
	private static byte* cjkCHSlv1; // 0x50
	private static byte* cjkCHTlv1; // 0x58
	private static byte* cjkJAlv1; // 0x60
	private static byte* cjkKOlv1; // 0x68
	private static byte* cjkKOlv2; // 0x70
	private static readonly char[] tailoringArr; // 0x78
	private static readonly TailoringInfo[] tailoringInfos; // 0x80
	private static object forLock; // 0x88
	public static readonly bool isReady; // 0x90

	// Properties
	public static bool IsReady { get; }

	// Methods

	// RVA: 0x20ED634 Offset: 0x20ED634 VA: 0x20ED634
	public static TailoringInfo GetTailoringInfo(int lcid) { }

	// RVA: 0x20ED760 Offset: 0x20ED760 VA: 0x20ED760
	public static void BuildTailoringTables(CultureInfo culture, TailoringInfo t, ref Contraction[] contractions, ref Level2Map[] diacriticals) { }

	// RVA: 0x20EDD30 Offset: 0x20EDD30 VA: 0x20EDD30
	private static void SetCJKReferences(string name, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table) { }

	// RVA: 0x20EDFC0 Offset: 0x20EDFC0 VA: 0x20EDFC0
	public static byte Category(int cp) { }

	// RVA: 0x20EE078 Offset: 0x20EE078 VA: 0x20EE078
	public static byte Level1(int cp) { }

	// RVA: 0x20EE130 Offset: 0x20EE130 VA: 0x20EE130
	public static byte Level2(int cp) { }

	// RVA: 0x20EE1E8 Offset: 0x20EE1E8 VA: 0x20EE1E8
	public static byte Level3(int cp) { }

	// RVA: 0x20EE2A0 Offset: 0x20EE2A0 VA: 0x20EE2A0
	public static bool IsSortable(string s) { }

	// RVA: 0x20EE360 Offset: 0x20EE360 VA: 0x20EE360
	public static bool IsSortable(int cp) { }

	// RVA: 0x20EE43C Offset: 0x20EE43C VA: 0x20EE43C
	public static bool IsIgnorable(int cp) { }

	// RVA: 0x20EE4A4 Offset: 0x20EE4A4 VA: 0x20EE4A4
	public static bool IsIgnorable(int cp, byte flag) { }

	// RVA: 0x20EE5CC Offset: 0x20EE5CC VA: 0x20EE5CC
	public static bool IsIgnorableNonSpacing(int cp) { }

	// RVA: 0x20EE634 Offset: 0x20EE634 VA: 0x20EE634
	public static int ToKanaTypeInsensitive(int i) { }

	// RVA: 0x20EE654 Offset: 0x20EE654 VA: 0x20EE654
	public static int ToWidthCompat(int i) { }

	// RVA: 0x20EE7EC Offset: 0x20EE7EC VA: 0x20EE7EC
	public static bool HasSpecialWeight(char c) { }

	// RVA: 0x20EE880 Offset: 0x20EE880 VA: 0x20EE880
	public static bool IsHalfWidthKana(char c) { }

	// RVA: 0x20EE894 Offset: 0x20EE894 VA: 0x20EE894
	public static bool IsHiragana(char c) { }

	// RVA: 0x20EE8AC Offset: 0x20EE8AC VA: 0x20EE8AC
	public static bool IsJapaneseSmallLetter(char c) { }

	// RVA: 0x20EE998 Offset: 0x20EE998 VA: 0x20EE998
	public static bool get_IsReady() { }

	// RVA: 0x20EEA00 Offset: 0x20EEA00 VA: 0x20EEA00
	private static IntPtr GetResource(string name) { }

	// RVA: 0x20EEA7C Offset: 0x20EEA7C VA: 0x20EEA7C
	private static uint UInt32FromBytePtr(byte* raw, uint idx) { }

	// RVA: 0x20EEAAC Offset: 0x20EEAAC VA: 0x20EEAAC
	private static void .cctor() { }

	// RVA: 0x20EEF28 Offset: 0x20EEF28 VA: 0x20EEF28
	public static void FillCJK(string culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table) { }

	// RVA: 0x20EF074 Offset: 0x20EF074 VA: 0x20EF074
	private static void FillCJKCore(string culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer cjkLv2Indexer, ref byte* lv2Table) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD8D0A4 Offset: 0xD8D0A4 VA: 0xD8D0A4
[Serializable]
