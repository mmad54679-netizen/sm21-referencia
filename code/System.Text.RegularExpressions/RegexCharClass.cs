// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 211919-212066

internal sealed class RegexCharClass // TypeDefIndex: 2597
{
	// Fields
	private List<RegexCharClass.SingleRange> _rangelist; // 0x10
	private StringBuilder _categories; // 0x18
	private bool _canonical; // 0x20
	private bool _negate; // 0x21
	private RegexCharClass _subtractor; // 0x28
	private static readonly string InternalRegexIgnoreCase; // 0x0
	private static readonly string Space; // 0x8
	private static readonly string NotSpace; // 0x10
	private static readonly string Word; // 0x18
	private static readonly string NotWord; // 0x20
	internal static readonly string SpaceClass; // 0x28
	internal static readonly string NotSpaceClass; // 0x30
	internal static readonly string WordClass; // 0x38
	internal static readonly string NotWordClass; // 0x40
	internal static readonly string DigitClass; // 0x48
	internal static readonly string NotDigitClass; // 0x50
	private static Dictionary<string, string> _definedCategories; // 0x58
	private static readonly string[,] _propTable; // 0x60
	private static readonly RegexCharClass.LowerCaseMapping[] _lcTable; // 0x68

	// Properties
	internal bool CanMerge { get; }
	internal bool Negate { set; }

	// Methods

	// RVA: 0x1FC51D0 Offset: 0x1FC51D0 VA: 0x1FC51D0
	private static void .cctor() { }

	// RVA: 0x1FC98B8 Offset: 0x1FC98B8 VA: 0x1FC98B8
	internal void .ctor() { }

	// RVA: 0x1FC9958 Offset: 0x1FC9958 VA: 0x1FC9958
	private void .ctor(bool negate, List<RegexCharClass.SingleRange> ranges, StringBuilder categories, RegexCharClass subtraction) { }

	// RVA: 0x1FC99B4 Offset: 0x1FC99B4 VA: 0x1FC99B4
	internal bool get_CanMerge() { }

	// RVA: 0x1FC99D4 Offset: 0x1FC99D4 VA: 0x1FC99D4
	internal void set_Negate(bool value) { }

	// RVA: 0x1FC99E0 Offset: 0x1FC99E0 VA: 0x1FC99E0
	internal void AddChar(char c) { }

	// RVA: 0x1FC9AC4 Offset: 0x1FC9AC4 VA: 0x1FC9AC4
	internal void AddCharClass(RegexCharClass cc) { }

	// RVA: 0x1FC9CD0 Offset: 0x1FC9CD0 VA: 0x1FC9CD0
	private void AddSet(string set) { }

	// RVA: 0x1FC9F10 Offset: 0x1FC9F10 VA: 0x1FC9F10
	internal void AddSubtraction(RegexCharClass sub) { }

	// RVA: 0x1FC99E8 Offset: 0x1FC99E8 VA: 0x1FC99E8
	internal void AddRange(char first, char last) { }

	// RVA: 0x1FC9F18 Offset: 0x1FC9F18 VA: 0x1FC9F18
	internal void AddCategoryFromName(string categoryName, bool invert, bool caseInsensitive, string pattern) { }

	// RVA: 0x1FCA42C Offset: 0x1FCA42C VA: 0x1FCA42C
	private void AddCategory(string category) { }

	// RVA: 0x1FCA448 Offset: 0x1FCA448 VA: 0x1FCA448
	internal void AddLowercase(CultureInfo culture) { }

	// RVA: 0x1FCA554 Offset: 0x1FCA554 VA: 0x1FCA554
	private void AddLowercaseRange(char chMin, char chMax, CultureInfo culture) { }

	// RVA: 0x1FCA7B4 Offset: 0x1FCA7B4 VA: 0x1FCA7B4
	internal void AddWord(bool ecma, bool negate) { }

	// RVA: 0x1FCA8B0 Offset: 0x1FCA8B0 VA: 0x1FCA8B0
	internal void AddSpace(bool ecma, bool negate) { }

	// RVA: 0x1FCA9AC Offset: 0x1FCA9AC VA: 0x1FCA9AC
	internal void AddDigit(bool ecma, bool negate, string pattern) { }

	// RVA: 0x1FCAA5C Offset: 0x1FCAA5C VA: 0x1FCAA5C
	internal static char SingletonChar(string set) { }

	// RVA: 0x1FCAA78 Offset: 0x1FCAA78 VA: 0x1FCAA78
	internal static bool IsMergeable(string charClass) { }

	// RVA: 0x1FCABBC Offset: 0x1FCABBC VA: 0x1FCABBC
	internal static bool IsEmpty(string charClass) { }

	// RVA: 0x1FCAC84 Offset: 0x1FCAC84 VA: 0x1FCAC84
	internal static bool IsSingleton(string set) { }

	// RVA: 0x1FCADA0 Offset: 0x1FCADA0 VA: 0x1FCADA0
	internal static bool IsSingletonInverse(string set) { }

	// RVA: 0x1FCAB58 Offset: 0x1FCAB58 VA: 0x1FCAB58
	private static bool IsSubtraction(string charClass) { }

	// RVA: 0x1FCAB2C Offset: 0x1FCAB2C VA: 0x1FCAB2C
	internal static bool IsNegated(string set) { }

	// RVA: 0x1FCAEC0 Offset: 0x1FCAEC0 VA: 0x1FCAEC0
	internal static bool IsECMAWordChar(char ch) { }

	// RVA: 0x1FCAFA8 Offset: 0x1FCAFA8 VA: 0x1FCAFA8
	internal static bool IsWordChar(char ch) { }

	// RVA: 0x1FCAF30 Offset: 0x1FCAF30 VA: 0x1FCAF30
	internal static bool CharInClass(char ch, string set) { }

	// RVA: 0x1FCB03C Offset: 0x1FCB03C VA: 0x1FCB03C
	internal static bool CharInClassRecursive(char ch, string set, int start) { }

	// RVA: 0x1FCB184 Offset: 0x1FCB184 VA: 0x1FCB184
	private static bool CharInClassInternal(char ch, string set, int start, int mySetLength, int myCategoryLength) { }

	// RVA: 0x1FCB2A4 Offset: 0x1FCB2A4 VA: 0x1FCB2A4
	private static bool CharInCategory(char ch, string set, int start, int mySetLength, int myCategoryLength) { }

	// RVA: 0x1FCB45C Offset: 0x1FCB45C VA: 0x1FCB45C
	private static bool CharInCategoryGroup(char ch, UnicodeCategory chcategory, string category, ref int i) { }

	// RVA: 0x1FC97C8 Offset: 0x1FC97C8 VA: 0x1FC97C8
	private static string NegateCategory(string category) { }

	// RVA: 0x1FCB530 Offset: 0x1FCB530 VA: 0x1FCB530
	internal static RegexCharClass Parse(string charClass) { }

	// RVA: 0x1FCB598 Offset: 0x1FCB598 VA: 0x1FCB598
	private static RegexCharClass ParseRecursive(string charClass, int start) { }

	// RVA: 0x1FC9C08 Offset: 0x1FC9C08 VA: 0x1FC9C08
	private int RangeCount() { }

	// RVA: 0x1FCB7D0 Offset: 0x1FCB7D0 VA: 0x1FCB7D0
	internal string ToStringClass() { }

	// RVA: 0x1FC9C58 Offset: 0x1FC9C58 VA: 0x1FC9C58
	private RegexCharClass.SingleRange GetRangeAt(int i) { }

	// RVA: 0x1FCB990 Offset: 0x1FCB990 VA: 0x1FCB990
	private void Canonicalize() { }

	// RVA: 0x1FCA120 Offset: 0x1FCA120 VA: 0x1FCA120
	private static string SetFromProperty(string capname, bool invert, string pattern) { }
}

// Namespace: 
