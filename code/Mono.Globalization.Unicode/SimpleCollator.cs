// namespace: Mono.Globalization.Unicode
// kind: class
// source: dump.cs lines 975-1149

internal class SimpleCollator // TypeDefIndex: 38
{
	// Fields
	private static bool QuickCheckDisabled; // 0x0
	private static SimpleCollator invariant; // 0x8
	private readonly TextInfo textInfo; // 0x10
	private readonly CodePointIndexer cjkIndexer; // 0x18
	private readonly Contraction[] contractions; // 0x20
	private readonly Level2Map[] level2Maps; // 0x28
	private readonly byte[] unsafeFlags; // 0x30
	private readonly byte* cjkCatTable; // 0x38
	private readonly byte* cjkLv1Table; // 0x40
	private readonly byte* cjkLv2Table; // 0x48
	private readonly CodePointIndexer cjkLv2Indexer; // 0x50
	private readonly int lcid; // 0x58
	private readonly bool frenchSort; // 0x5C
	private const int UnsafeFlagLength = 96;

	// Methods

	// RVA: 0x20EFD50 Offset: 0x20EFD50 VA: 0x20EFD50
	public void .ctor(CultureInfo culture) { }

	// RVA: 0x20F0098 Offset: 0x20F0098 VA: 0x20F0098
	private void SetCJKTable(CultureInfo culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table) { }

	// RVA: 0x20F0180 Offset: 0x20F0180 VA: 0x20F0180
	private static CultureInfo GetNeutralCulture(CultureInfo info) { }

	// RVA: 0x20F01FC Offset: 0x20F01FC VA: 0x20F01FC
	private byte Category(int cp) { }

	// RVA: 0x20F02AC Offset: 0x20F02AC VA: 0x20F02AC
	private byte Level1(int cp) { }

	// RVA: 0x20F035C Offset: 0x20F035C VA: 0x20F035C
	private byte Level2(int cp, SimpleCollator.ExtenderType ext) { }

	// RVA: 0x20F04AC Offset: 0x20F04AC VA: 0x20F04AC
	private static bool IsHalfKana(int cp, CompareOptions opt) { }

	// RVA: 0x20F0534 Offset: 0x20F0534 VA: 0x20F0534
	private Contraction GetContraction(string s, int start, int end) { }

	// RVA: 0x20F0610 Offset: 0x20F0610 VA: 0x20F0610
	private Contraction GetContraction(string s, int start, int end, Contraction[] clist) { }

	// RVA: 0x20F0744 Offset: 0x20F0744 VA: 0x20F0744
	private Contraction GetTailContraction(string s, int start, int end) { }

	// RVA: 0x20F0820 Offset: 0x20F0820 VA: 0x20F0820
	private Contraction GetTailContraction(string s, int start, int end, Contraction[] clist) { }

	// RVA: 0x20F0A34 Offset: 0x20F0A34 VA: 0x20F0A34
	private Contraction GetContraction(char c) { }

	// RVA: 0x20F0AEC Offset: 0x20F0AEC VA: 0x20F0AEC
	private Contraction GetContraction(char c, Contraction[] clist) { }

	// RVA: 0x20F0B70 Offset: 0x20F0B70 VA: 0x20F0B70
	private int FilterOptions(int i, CompareOptions opt) { }

	// RVA: 0x20F0C98 Offset: 0x20F0C98 VA: 0x20F0C98
	private SimpleCollator.ExtenderType GetExtenderType(int i) { }

	// RVA: 0x20F0DA4 Offset: 0x20F0DA4 VA: 0x20F0DA4
	private static byte ToDashTypeValue(SimpleCollator.ExtenderType ext, CompareOptions opt) { }

	// RVA: 0x20F0DC4 Offset: 0x20F0DC4 VA: 0x20F0DC4
	private int FilterExtender(int i, SimpleCollator.ExtenderType ext, CompareOptions opt) { }

	// RVA: 0x20F0FF8 Offset: 0x20F0FF8 VA: 0x20F0FF8
	private static bool IsIgnorable(int i, CompareOptions opt) { }

	// RVA: 0x20F108C Offset: 0x20F108C VA: 0x20F108C
	private bool IsSafe(int i) { }

	// RVA: 0x20F10F8 Offset: 0x20F10F8 VA: 0x20F10F8
	public SortKey GetSortKey(string s, CompareOptions options) { }

	// RVA: 0x20F1118 Offset: 0x20F1118 VA: 0x20F1118
	public SortKey GetSortKey(string s, int start, int length, CompareOptions options) { }

	// RVA: 0x20F13A4 Offset: 0x20F13A4 VA: 0x20F13A4
	private void GetSortKey(string s, int start, int end, SortKeyBuffer buf, CompareOptions opt) { }

	// RVA: 0x20F17A4 Offset: 0x20F17A4 VA: 0x20F17A4
	private void FillSortKeyRaw(int i, SimpleCollator.ExtenderType ext, SortKeyBuffer buf, CompareOptions opt) { }

	// RVA: 0x20F1D58 Offset: 0x20F1D58 VA: 0x20F1D58
	private void FillSurrogateSortKeyRaw(int i, SortKeyBuffer buf) { }

	// RVA: 0x20F1EA8 Offset: 0x20F1EA8 VA: 0x20F1EA8
	internal int Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options) { }

	// RVA: 0x20F176C Offset: 0x20F176C VA: 0x20F176C
	private void ClearBuffer(byte* buffer, int size) { }

	// RVA: 0x20F1F68 Offset: 0x20F1F68 VA: 0x20F1F68
	private int CompareInternal(string s1, int idx1, int len1, string s2, int idx2, int len2, out bool targetConsumed, out bool sourceConsumed, bool skipHeadingExtenders, bool immediateBreakup, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F341C Offset: 0x20F341C VA: 0x20F341C
	private int CompareFlagPair(bool b1, bool b2) { }

	// RVA: 0x20F343C Offset: 0x20F343C VA: 0x20F343C
	public bool IsPrefix(string src, string target, CompareOptions opt) { }

	// RVA: 0x20F345C Offset: 0x20F345C VA: 0x20F345C
	public bool IsPrefix(string s, string target, int start, int length, CompareOptions opt) { }

	// RVA: 0x20F3510 Offset: 0x20F3510 VA: 0x20F3510
	private bool IsPrefix(string s, string target, int start, int length, bool skipHeadingExtenders, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F357C Offset: 0x20F357C VA: 0x20F357C
	public bool IsSuffix(string src, string target, CompareOptions opt) { }

	// RVA: 0x20F359C Offset: 0x20F359C VA: 0x20F359C
	public bool IsSuffix(string s, string target, int start, int length, CompareOptions opt) { }

	// RVA: 0x20F3814 Offset: 0x20F3814 VA: 0x20F3814
	private int QuickIndexOf(string s, string target, int start, int length, out bool testWasUnable) { }

	// RVA: 0x20F3988 Offset: 0x20F3988 VA: 0x20F3988
	public int IndexOf(string s, string target, int start, int length, CompareOptions opt) { }

	// RVA: 0x20F4048 Offset: 0x20F4048 VA: 0x20F4048
	private int IndexOfOrdinal(string s, string target, int start, int length) { }

	// RVA: 0x20F4124 Offset: 0x20F4124 VA: 0x20F4124
	public int IndexOf(string s, char target, int start, int length, CompareOptions opt) { }

	// RVA: 0x20F45A0 Offset: 0x20F45A0 VA: 0x20F45A0
	private int IndexOfOrdinal(string s, char target, int start, int length) { }

	// RVA: 0x20F4500 Offset: 0x20F4500 VA: 0x20F4500
	private int IndexOfSortKey(string s, int start, int length, byte* sortkey, char target, int ti, bool noLv4, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F3B74 Offset: 0x20F3B74 VA: 0x20F3B74
	private int IndexOf(string s, string target, int start, int length, byte* targetSortKey, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F3638 Offset: 0x20F3638 VA: 0x20F3638
	public int LastIndexOf(string s, string target, int start, int length, CompareOptions opt) { }

	// RVA: 0x20F47D0 Offset: 0x20F47D0 VA: 0x20F47D0
	private int LastIndexOfOrdinal(string s, string target, int start, int length) { }

	// RVA: 0x20F4E4C Offset: 0x20F4E4C VA: 0x20F4E4C
	public int LastIndexOf(string s, char target, int start, int length, CompareOptions opt) { }

	// RVA: 0x20F529C Offset: 0x20F529C VA: 0x20F529C
	private int LastIndexOfSortKey(string s, int start, int orgStart, int length, byte* sortkey, int ti, bool noLv4, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F4900 Offset: 0x20F4900 VA: 0x20F4900
	private int LastIndexOf(string s, string target, int start, int length, byte* targetSortKey, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F4610 Offset: 0x20F4610 VA: 0x20F4610
	private bool MatchesForward(string s, ref int idx, int end, int ti, byte* sortkey, bool noLv4, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F5514 Offset: 0x20F5514 VA: 0x20F5514
	private bool MatchesForwardCore(string s, ref int idx, int end, int ti, byte* sortkey, bool noLv4, SimpleCollator.ExtenderType ext, ref Contraction ct, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F5884 Offset: 0x20F5884 VA: 0x20F5884
	private bool MatchesPrimitive(CompareOptions opt, byte* source, int si, SimpleCollator.ExtenderType ext, byte* target, int ti, bool noLv4) { }

	// RVA: 0x20F534C Offset: 0x20F534C VA: 0x20F534C
	private bool MatchesBackward(string s, ref int idx, int end, int orgStart, int ti, byte* sortkey, bool noLv4, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F5AE0 Offset: 0x20F5AE0 VA: 0x20F5AE0
	private bool MatchesBackwardCore(string s, ref int idx, int end, int orgStart, int ti, byte* sortkey, bool noLv4, SimpleCollator.ExtenderType ext, ref Contraction ct, ref SimpleCollator.Context ctx) { }

	// RVA: 0x20F5FC0 Offset: 0x20F5FC0 VA: 0x20F5FC0
	private static void .cctor() { }
}

// Namespace: 
