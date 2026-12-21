// namespace: System.Globalization
// kind: class
// source: dump.cs lines 69218-69297

public static class CharUnicodeInfo // TypeDefIndex: 681
{
	// Fields
	internal const char HIGH_SURROGATE_START = '\xd800';
	internal const char HIGH_SURROGATE_END = '\xdbff';
	internal const char LOW_SURROGATE_START = '\xdc00';
	internal const char LOW_SURROGATE_END = '\xdfff';
	internal const int UNICODE_CATEGORY_OFFSET = 0;
	internal const int BIDI_CATEGORY_OFFSET = 1;
	internal const int UNICODE_PLANE01_START = 65536;
	private static ushort[] s_pCategoryLevel1Index; // 0x0
	private static byte[] s_pCategoriesValue; // 0x8
	private static ushort[] s_pNumericLevel1Index; // 0x10
	private static byte[] s_pNumericValues; // 0x18
	private static ushort[] s_pDigitValues; // 0x20

	// Methods

	// RVA: 0x212D9BC Offset: 0x212D9BC VA: 0x212D9BC
	internal static int InternalConvertToUtf32(string s, int index) { }

	// RVA: 0x212DA90 Offset: 0x212DA90 VA: 0x212DA90
	internal static int InternalConvertToUtf32(string s, int index, out int charLength) { }

	// RVA: 0x212DB78 Offset: 0x212DB78 VA: 0x212DB78
	internal static bool IsWhiteSpace(string s, int index) { }

	// RVA: 0x212DCF4 Offset: 0x212DCF4 VA: 0x212DCF4
	internal static bool IsWhiteSpace(char c) { }

	// RVA: 0x212DDCC Offset: 0x212DDCC VA: 0x212DDCC
	internal static double InternalGetNumericValue(int ch) { }

	// RVA: 0x212DEAC Offset: 0x212DEAC VA: 0x212DEAC
	internal static ushort InternalGetDigitValues(int ch) { }

	// RVA: 0x212DF90 Offset: 0x212DF90 VA: 0x212DF90
	public static double GetNumericValue(char ch) { }

	// RVA: 0x212DFF4 Offset: 0x212DFF4 VA: 0x212DFF4
	public static double GetNumericValue(string s, int index) { }

	// RVA: 0x212E0F4 Offset: 0x212E0F4 VA: 0x212E0F4
	public static int GetDecimalDigitValue(char ch) { }

	// RVA: 0x212E160 Offset: 0x212E160 VA: 0x212E160
	public static int GetDecimalDigitValue(string s, int index) { }

	// RVA: 0x212E268 Offset: 0x212E268 VA: 0x212E268
	public static int GetDigitValue(char ch) { }

	// RVA: 0x212E2D4 Offset: 0x212E2D4 VA: 0x212E2D4
	public static int GetDigitValue(string s, int index) { }

	// RVA: 0x212DD68 Offset: 0x212DD68 VA: 0x212DD68
	public static UnicodeCategory GetUnicodeCategory(char ch) { }

	// RVA: 0x212DC08 Offset: 0x212DC08 VA: 0x212DC08
	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	// RVA: 0x212E3DC Offset: 0x212E3DC VA: 0x212E3DC
	internal static UnicodeCategory InternalGetUnicodeCategory(int ch) { }

	// RVA: 0x212E4CC Offset: 0x212E4CC VA: 0x212E4CC
	internal static byte InternalGetCategoryValue(int ch, int offset) { }

	// RVA: 0x212E44C Offset: 0x212E44C VA: 0x212E44C
	internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index) { }

	// RVA: 0x212E5C0 Offset: 0x212E5C0 VA: 0x212E5C0
	internal static UnicodeCategory InternalGetUnicodeCategory(string str, int index, out int charLength) { }

	// RVA: 0x212E648 Offset: 0x212E648 VA: 0x212E648
	internal static bool IsCombiningCategory(UnicodeCategory uc) { }

	// RVA: 0x212E6A4 Offset: 0x212E6A4 VA: 0x212E6A4
	private static void .cctor() { }
}

// Namespace: 
