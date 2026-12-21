// namespace: System
// kind: class
// source: dump.cs lines 51453-52054

public sealed class String : IComparable, ICloneable, IConvertible, IEnumerable, IComparable<string>, IEnumerable<char>, IEquatable<string> // TypeDefIndex: 301
{
	// Fields
	private int m_stringLength; // 0x10
	private char m_firstChar; // 0x14
	private const int TrimHead = 0;
	private const int TrimTail = 1;
	private const int TrimBoth = 2;
	public static readonly string Empty; // 0x0
	private const int charPtrAlignConst = 1;
	private const int alignConst = 3;

	// Properties
	public char Chars { get; }
	public int Length { get; }

	// Methods

	// RVA: 0x207E318 Offset: 0x207E318 VA: 0x207E318
	public static string Join(string separator, string[] value) { }

	[ComVisibleAttribute] // RVA: 0xD983F0 Offset: 0xD983F0 VA: 0xD983F0
	// RVA: -1 Offset: -1
	public static string Join<T>(string separator, IEnumerable<T> values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19201C0 Offset: 0x19201C0 VA: 0x19201C0
	|-String.Join<object>
	|-String.Join<Type>
	*/

	[ComVisibleAttribute] // RVA: 0xD98404 Offset: 0xD98404 VA: 0xD98404
	// RVA: 0x207E654 Offset: 0x207E654 VA: 0x207E654
	public static string Join(string separator, IEnumerable<string> values) { }

	// RVA: 0x207E3B4 Offset: 0x207E3B4 VA: 0x207E3B4
	public static string Join(string separator, string[] value, int startIndex, int count) { }

	// RVA: 0x207EB2C Offset: 0x207EB2C VA: 0x207EB2C
	private static int CompareOrdinalIgnoreCaseHelper(string strA, string strB) { }

	[ReliabilityContractAttribute] // RVA: 0xD98418 Offset: 0xD98418 VA: 0xD98418
	// RVA: 0x207EC18 Offset: 0x207EC18 VA: 0x207EC18
	private static bool EqualsHelper(string strA, string strB) { }

	// RVA: 0x207ED64 Offset: 0x207ED64 VA: 0x207ED64
	private static int CompareOrdinalHelper(string strA, string strB) { }

	[ReliabilityContractAttribute] // RVA: 0xD98430 Offset: 0xD98430 VA: 0xD98430
	// RVA: 0x207EEF4 Offset: 0x207EEF4 VA: 0x207EEF4 Slot: 0
	public override bool Equals(object obj) { }

	[ReliabilityContractAttribute] // RVA: 0xD98448 Offset: 0xD98448 VA: 0xD98448
	// RVA: 0x2079EF8 Offset: 0x2079EF8 VA: 0x2079EF8 Slot: 26
	public bool Equals(string value) { }

	// RVA: 0x207EFD4 Offset: 0x207EFD4 VA: 0x207EFD4
	public bool Equals(string value, StringComparison comparisonType) { }

	// RVA: 0x207F2D0 Offset: 0x207F2D0 VA: 0x207F2D0
	public static bool Equals(string a, string b) { }

	// RVA: 0x207F30C Offset: 0x207F30C VA: 0x207F30C
	public static bool Equals(string a, string b, StringComparison comparisonType) { }

	// RVA: 0x2074688 Offset: 0x2074688 VA: 0x2074688
	public static bool op_Equality(string a, string b) { }

	// RVA: 0x2076C68 Offset: 0x2076C68 VA: 0x2076C68
	public static bool op_Inequality(string a, string b) { }

	// RVA: 0x2077608 Offset: 0x2077608 VA: 0x2077608
	public char get_Chars(int index) { }

	// RVA: 0x207F5D0 Offset: 0x207F5D0 VA: 0x207F5D0
	public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count) { }

	// RVA: 0x207F7BC Offset: 0x207F7BC VA: 0x207F7BC
	public char[] ToCharArray() { }

	// RVA: 0x207F854 Offset: 0x207F854 VA: 0x207F854
	public static bool IsNullOrEmpty(string value) { }

	// RVA: 0x207F870 Offset: 0x207F870 VA: 0x207F870
	public static bool IsNullOrWhiteSpace(string value) { }

	[ReliabilityContractAttribute] // RVA: 0xD98460 Offset: 0xD98460 VA: 0xD98460
	// RVA: 0x207F92C Offset: 0x207F92C VA: 0x207F92C Slot: 2
	public override int GetHashCode() { }

	[ReliabilityContractAttribute] // RVA: 0xD98478 Offset: 0xD98478 VA: 0xD98478
	// RVA: 0x207F9A4 Offset: 0x207F9A4 VA: 0x207F9A4
	internal int GetLegacyNonRandomizedHashCode() { }

	// RVA: 0x207FA1C Offset: 0x207FA1C VA: 0x207FA1C
	public string[] Split(char[] separator) { }

	[ComVisibleAttribute] // RVA: 0xD98490 Offset: 0xD98490 VA: 0xD98490
	// RVA: 0x207FC88 Offset: 0x207FC88 VA: 0x207FC88
	public string[] Split(char[] separator, StringSplitOptions options) { }

	[ComVisibleAttribute] // RVA: 0xD984A4 Offset: 0xD984A4 VA: 0xD984A4
	// RVA: 0x207FC94 Offset: 0x207FC94 VA: 0x207FC94
	public string[] Split(char[] separator, int count, StringSplitOptions options) { }

	[ComVisibleAttribute] // RVA: 0xD984B8 Offset: 0xD984B8 VA: 0xD984B8
	// RVA: 0x207FA28 Offset: 0x207FA28 VA: 0x207FA28
	internal string[] SplitInternal(char[] separator, int count, StringSplitOptions options) { }

	[ComVisibleAttribute] // RVA: 0xD984CC Offset: 0xD984CC VA: 0xD984CC
	// RVA: 0x2080370 Offset: 0x2080370 VA: 0x2080370
	public string[] Split(string[] separator, StringSplitOptions options) { }

	[ComVisibleAttribute] // RVA: 0xD984E0 Offset: 0xD984E0 VA: 0xD984E0
	// RVA: 0x208037C Offset: 0x208037C VA: 0x208037C
	public string[] Split(string[] separator, int count, StringSplitOptions options) { }

	// RVA: 0x208014C Offset: 0x208014C VA: 0x208014C
	private string[] InternalSplitKeepEmptyEntries(int[] sepList, int[] lengthList, int numReplaces, int count) { }

	// RVA: 0x207FE64 Offset: 0x207FE64 VA: 0x207FE64
	private string[] InternalSplitOmitEmptyEntries(int[] sepList, int[] lengthList, int numReplaces, int count) { }

	// RVA: 0x207FC98 Offset: 0x207FC98 VA: 0x207FC98
	private int MakeSeparatorList(char[] separator, ref int[] sepList) { }

	// RVA: 0x2080610 Offset: 0x2080610 VA: 0x2080610
	private int MakeSeparatorList(string[] separators, ref int[] sepList, ref int[] lengthList) { }

	// RVA: 0x20807B4 Offset: 0x20807B4 VA: 0x20807B4
	public string Substring(int startIndex) { }

	// RVA: 0x2074880 Offset: 0x2074880 VA: 0x2074880
	public string Substring(int startIndex, int length) { }

	// RVA: 0x20807EC Offset: 0x20807EC VA: 0x20807EC
	private string InternalSubString(int startIndex, int length) { }

	// RVA: 0x2080848 Offset: 0x2080848 VA: 0x2080848
	public string Trim(char[] trimChars) { }

	// RVA: 0x2080B14 Offset: 0x2080B14 VA: 0x2080B14
	public string TrimStart(char[] trimChars) { }

	// RVA: 0x2080B30 Offset: 0x2080B30 VA: 0x2080B30
	public string TrimEnd(char[] trimChars) { }

	[CLSCompliantAttribute] // RVA: 0xD984F4 Offset: 0xD984F4 VA: 0xD984F4
	// RVA: 0x2080B4C Offset: 0x2080B4C VA: 0x2080B4C
	public void .ctor(char* value) { }

	[CLSCompliantAttribute] // RVA: 0xD98508 Offset: 0xD98508 VA: 0xD98508
	// RVA: 0x2080B50 Offset: 0x2080B50 VA: 0x2080B50
	public void .ctor(char* value, int startIndex, int length) { }

	[CLSCompliantAttribute] // RVA: 0xD9851C Offset: 0xD9851C VA: 0xD9851C
	// RVA: 0x2080B54 Offset: 0x2080B54 VA: 0x2080B54
	public void .ctor(sbyte* value) { }

	[CLSCompliantAttribute] // RVA: 0xD98530 Offset: 0xD98530 VA: 0xD98530
	// RVA: 0x2080B58 Offset: 0x2080B58 VA: 0x2080B58
	public void .ctor(sbyte* value, int startIndex, int length) { }

	[CLSCompliantAttribute] // RVA: 0xD98544 Offset: 0xD98544 VA: 0xD98544
	// RVA: 0x2080B5C Offset: 0x2080B5C VA: 0x2080B5C
	public void .ctor(sbyte* value, int startIndex, int length, Encoding enc) { }

	// RVA: 0x2080B60 Offset: 0x2080B60 VA: 0x2080B60
	internal static string CreateStringFromEncoding(byte* bytes, int byteLength, Encoding encoding) { }

	// RVA: 0x2080C38 Offset: 0x2080C38 VA: 0x2080C38
	public string Normalize(NormalizationForm normalizationForm) { }

	// RVA: 0x207EB28 Offset: 0x207EB28 VA: 0x207EB28
	internal static string FastAllocateString(int length) { }

	// RVA: 0x2080D10 Offset: 0x2080D10 VA: 0x2080D10
	private static void FillStringChecked(string dest, int destPos, string src) { }

	// RVA: 0x2080DC4 Offset: 0x2080DC4 VA: 0x2080DC4
	public void .ctor(char[] value, int startIndex, int length) { }

	// RVA: 0x2080DC8 Offset: 0x2080DC8 VA: 0x2080DC8
	public void .ctor(char[] value) { }

	// RVA: 0x207F7B0 Offset: 0x207F7B0 VA: 0x207F7B0
	internal static void wstrcpy(char* dmem, char* smem, int charCount) { }

	// RVA: 0x2080DCC Offset: 0x2080DCC VA: 0x2080DCC
	private string CtorCharArray(char[] value) { }

	// RVA: 0x2080E70 Offset: 0x2080E70 VA: 0x2080E70
	private string CtorCharArrayStartLength(char[] value, int startIndex, int length) { }

	// RVA: 0x2081020 Offset: 0x2081020 VA: 0x2081020
	private static int wcslen(char* ptr) { }

	// RVA: 0x2081098 Offset: 0x2081098 VA: 0x2081098
	private string CtorCharPtr(char* ptr) { }

	// RVA: 0x208124C Offset: 0x208124C VA: 0x208124C
	private string CtorCharPtrStartLength(char* ptr, int startIndex, int length) { }

	// RVA: 0x208147C Offset: 0x208147C VA: 0x208147C
	public void .ctor(char c, int count) { }

	// RVA: 0x2081480 Offset: 0x2081480 VA: 0x2081480
	public static int Compare(string strA, string strB) { }

	// RVA: 0x2081524 Offset: 0x2081524 VA: 0x2081524
	public static int Compare(string strA, string strB, bool ignoreCase) { }

	// RVA: 0x207BC10 Offset: 0x207BC10 VA: 0x207BC10
	public static int Compare(string strA, string strB, StringComparison comparisonType) { }

	// RVA: 0x2081614 Offset: 0x2081614 VA: 0x2081614
	public static int Compare(string strA, string strB, CultureInfo culture, CompareOptions options) { }

	// RVA: 0x20816E0 Offset: 0x20816E0 VA: 0x20816E0
	public static int Compare(string strA, string strB, bool ignoreCase, CultureInfo culture) { }

	// RVA: 0x20817AC Offset: 0x20817AC VA: 0x20817AC
	public static int Compare(string strA, int indexA, string strB, int indexB, int length, CultureInfo culture, CompareOptions options) { }

	// RVA: 0x207C75C Offset: 0x207C75C VA: 0x207C75C
	public static int Compare(string strA, int indexA, string strB, int indexB, int length, StringComparison comparisonType) { }

	// RVA: 0x2081A4C Offset: 0x2081A4C VA: 0x2081A4C Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x2081B24 Offset: 0x2081B24 VA: 0x2081B24 Slot: 24
	public int CompareTo(string strB) { }

	// RVA: 0x2081BE0 Offset: 0x2081BE0 VA: 0x2081BE0
	public static int CompareOrdinal(string strA, string strB) { }

	// RVA: 0x20807C0 Offset: 0x20807C0 VA: 0x20807C0
	public static int CompareOrdinal(string strA, int indexA, string strB, int indexB, int length) { }

	// RVA: 0x2081C28 Offset: 0x2081C28 VA: 0x2081C28
	public bool Contains(string value) { }

	// RVA: 0x2081C60 Offset: 0x2081C60 VA: 0x2081C60
	public bool EndsWith(string value) { }

	[ComVisibleAttribute] // RVA: 0xD98558 Offset: 0xD98558 VA: 0xD98558
	// RVA: 0x2079FB8 Offset: 0x2079FB8 VA: 0x2079FB8
	public bool EndsWith(string value, StringComparison comparisonType) { }

	// RVA: 0x2081C68 Offset: 0x2081C68 VA: 0x2081C68
	internal bool EndsWith(char value) { }

	// RVA: 0x2081CAC Offset: 0x2081CAC VA: 0x2081CAC
	public int IndexOf(char value) { }

	// RVA: 0x2081E00 Offset: 0x2081E00 VA: 0x2081E00
	public int IndexOf(char value, int startIndex) { }

	// RVA: 0x20791A4 Offset: 0x20791A4 VA: 0x20791A4
	public int IndexOfAny(char[] anyOf) { }

	// RVA: 0x2081F24 Offset: 0x2081F24 VA: 0x2081F24
	public int IndexOfAny(char[] anyOf, int startIndex) { }

	// RVA: 0x2074860 Offset: 0x2074860 VA: 0x2074860
	public int IndexOf(string value) { }

	// RVA: 0x2074870 Offset: 0x2074870 VA: 0x2074870
	public int IndexOf(string value, int startIndex) { }

	// RVA: 0x2081C50 Offset: 0x2081C50 VA: 0x2081C50
	public int IndexOf(string value, StringComparison comparisonType) { }

	// RVA: 0x2081F30 Offset: 0x2081F30 VA: 0x2081F30
	public int IndexOf(string value, int startIndex, StringComparison comparisonType) { }

	// RVA: 0x2081F40 Offset: 0x2081F40 VA: 0x2081F40
	public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType) { }

	// RVA: 0x20822F8 Offset: 0x20822F8 VA: 0x20822F8
	public int LastIndexOf(char value) { }

	// RVA: 0x208244C Offset: 0x208244C VA: 0x208244C
	public int LastIndexOf(char value, int startIndex) { }

	// RVA: 0x2082454 Offset: 0x2082454 VA: 0x2082454
	public int LastIndexOfAny(char[] anyOf) { }

	// RVA: 0x20825C4 Offset: 0x20825C4 VA: 0x20825C4
	public int LastIndexOfAny(char[] anyOf, int startIndex) { }

	// RVA: 0x20825CC Offset: 0x20825CC VA: 0x20825CC
	public int LastIndexOf(string value) { }

	// RVA: 0x2082A04 Offset: 0x2082A04 VA: 0x2082A04
	public int LastIndexOf(string value, StringComparison comparisonType) { }

	// RVA: 0x20825DC Offset: 0x20825DC VA: 0x20825DC
	public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType) { }

	// RVA: 0x2082A14 Offset: 0x2082A14 VA: 0x2082A14
	public string PadLeft(int totalWidth, char paddingChar) { }

	// RVA: 0x2082B6C Offset: 0x2082B6C VA: 0x2082B6C
	public string PadRight(int totalWidth, char paddingChar) { }

	// RVA: 0x2082B74 Offset: 0x2082B74 VA: 0x2082B74
	public bool StartsWith(string value) { }

	[ComVisibleAttribute] // RVA: 0xD9856C Offset: 0xD9856C VA: 0xD9856C
	// RVA: 0x2082C0C Offset: 0x2082C0C VA: 0x2082C0C
	public bool StartsWith(string value, StringComparison comparisonType) { }

	// RVA: 0x2082EB0 Offset: 0x2082EB0 VA: 0x2082EB0
	public string ToLower() { }

	// RVA: 0x2082F20 Offset: 0x2082F20 VA: 0x2082F20
	public string ToLower(CultureInfo culture) { }

	// RVA: 0x2082FD8 Offset: 0x2082FD8 VA: 0x2082FD8
	public string ToLowerInvariant() { }

	// RVA: 0x2083048 Offset: 0x2083048 VA: 0x2083048
	public string ToUpper() { }

	// RVA: 0x20830B8 Offset: 0x20830B8 VA: 0x20830B8
	public string ToUpper(CultureInfo culture) { }

	// RVA: 0x2083170 Offset: 0x2083170 VA: 0x2083170
	public string ToUpperInvariant() { }

	// RVA: 0x20831E0 Offset: 0x20831E0 VA: 0x20831E0 Slot: 3
	public override string ToString() { }

	// RVA: 0x20831E4 Offset: 0x20831E4 VA: 0x20831E4 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x20831E8 Offset: 0x20831E8 VA: 0x20831E8 Slot: 5
	public object Clone() { }

	// RVA: 0x20831EC Offset: 0x20831EC VA: 0x20831EC
	private static bool IsBOMWhitespace(char c) { }

	// RVA: 0x207D70C Offset: 0x207D70C VA: 0x207D70C
	public string Trim() { }

	// RVA: 0x2080864 Offset: 0x2080864 VA: 0x2080864
	private string TrimHelper(int trimType) { }

	// RVA: 0x20809C8 Offset: 0x20809C8 VA: 0x20809C8
	private string TrimHelper(char[] trimChars, int trimType) { }

	// RVA: 0x20831F4 Offset: 0x20831F4 VA: 0x20831F4
	private string CreateTrimmedString(int start, int end) { }

	// RVA: 0x208328C Offset: 0x208328C VA: 0x208328C
	public string Insert(int startIndex, string value) { }

	// RVA: 0x20833EC Offset: 0x20833EC VA: 0x20833EC
	public string Replace(char oldChar, char newChar) { }

	// RVA: 0x20834E0 Offset: 0x20834E0 VA: 0x20834E0
	public string Replace(string oldValue, string newValue) { }

	// RVA: 0x2083680 Offset: 0x2083680 VA: 0x2083680
	public string Remove(int startIndex, int count) { }

	// RVA: 0x2083800 Offset: 0x2083800 VA: 0x2083800
	public string Remove(int startIndex) { }

	// RVA: 0x2074810 Offset: 0x2074810 VA: 0x2074810
	public static string Format(string format, object arg0) { }

	// RVA: 0x207D048 Offset: 0x207D048 VA: 0x207D048
	public static string Format(string format, object arg0, object arg1) { }

	// RVA: 0x20839B8 Offset: 0x20839B8 VA: 0x20839B8
	public static string Format(string format, object arg0, object arg1, object arg2) { }

	// RVA: 0x2083A08 Offset: 0x2083A08 VA: 0x2083A08
	public static string Format(string format, object[] args) { }

	// RVA: 0x2083AE0 Offset: 0x2083AE0 VA: 0x2083AE0
	public static string Format(IFormatProvider provider, string format, object arg0) { }

	// RVA: 0x2083B38 Offset: 0x2083B38 VA: 0x2083B38
	public static string Format(IFormatProvider provider, string format, object arg0, object arg1) { }

	// RVA: 0x2083B94 Offset: 0x2083B94 VA: 0x2083B94
	public static string Format(IFormatProvider provider, string format, object arg0, object arg1, object arg2) { }

	// RVA: 0x2083BF4 Offset: 0x2083BF4 VA: 0x2083BF4
	public static string Format(IFormatProvider provider, string format, object[] args) { }

	// RVA: 0x20838D0 Offset: 0x20838D0 VA: 0x20838D0
	private static string FormatHelper(IFormatProvider provider, string format, ParamsArray args) { }

	// RVA: 0x2083CD0 Offset: 0x2083CD0 VA: 0x2083CD0
	public static string Copy(string str) { }

	// RVA: 0x2083D88 Offset: 0x2083D88 VA: 0x2083D88
	public static string Concat(object arg0) { }

	// RVA: 0x2083DF8 Offset: 0x2083DF8 VA: 0x2083DF8
	public static string Concat(object arg0, object arg1) { }

	// RVA: 0x2083EBC Offset: 0x2083EBC VA: 0x2083EBC
	public static string Concat(object arg0, object arg1, object arg2) { }

	// RVA: 0x2083FBC Offset: 0x2083FBC VA: 0x2083FBC
	public static string Concat(object[] args) { }

	// RVA: 0x2078D80 Offset: 0x2078D80 VA: 0x2078D80
	public static string Concat(string str0, string str1) { }

	// RVA: 0x207841C Offset: 0x207841C VA: 0x207841C
	public static string Concat(string str0, string str1, string str2) { }

	// RVA: 0x2084250 Offset: 0x2084250 VA: 0x2084250
	public static string Concat(string str0, string str1, string str2, string str3) { }

	// RVA: 0x20841A8 Offset: 0x20841A8 VA: 0x20841A8
	private static string ConcatArray(string[] values, int totalLength) { }

	// RVA: 0x20843BC Offset: 0x20843BC VA: 0x20843BC
	public static string Concat(string[] values) { }

	// RVA: 0x2084550 Offset: 0x2084550 VA: 0x2084550 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0x2084558 Offset: 0x2084558 VA: 0x2084558 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x20845D0 Offset: 0x20845D0 VA: 0x20845D0 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x2084648 Offset: 0x2084648 VA: 0x2084648 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x20846C0 Offset: 0x20846C0 VA: 0x20846C0 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x2084738 Offset: 0x2084738 VA: 0x2084738 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x20847B0 Offset: 0x20847B0 VA: 0x20847B0 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x2084828 Offset: 0x2084828 VA: 0x2084828 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x20848A0 Offset: 0x20848A0 VA: 0x20848A0 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x2084918 Offset: 0x2084918 VA: 0x2084918 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x2084990 Offset: 0x2084990 VA: 0x2084990 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x2084A08 Offset: 0x2084A08 VA: 0x2084A08 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x2084A80 Offset: 0x2084A80 VA: 0x2084A80 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x2084AF8 Offset: 0x2084AF8 VA: 0x2084AF8 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x2084B70 Offset: 0x2084B70 VA: 0x2084B70 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x2084BE8 Offset: 0x2084BE8 VA: 0x2084BE8 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x2084C68 Offset: 0x2084C68 VA: 0x2084C68 Slot: 25
	private IEnumerator<char> System.Collections.Generic.IEnumerable<System.Char>.GetEnumerator() { }

	// RVA: 0x2084CCC Offset: 0x2084CCC VA: 0x2084CCC Slot: 23
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x2084D30 Offset: 0x2084D30 VA: 0x2084D30
	public int get_Length() { }

	// RVA: 0x2084D38 Offset: 0x2084D38 VA: 0x2084D38
	internal static int CompareOrdinalUnchecked(string strA, int indexA, int lenA, string strB, int indexB, int lenB) { }

	// RVA: 0x2081CB8 Offset: 0x2081CB8 VA: 0x2081CB8
	public int IndexOf(char value, int startIndex, int count) { }

	// RVA: 0x2084EBC Offset: 0x2084EBC VA: 0x2084EBC
	internal int IndexOfUnchecked(char value, int startIndex, int count) { }

	// RVA: 0x2085078 Offset: 0x2085078 VA: 0x2085078
	internal int IndexOfUnchecked(string value, int startIndex, int count) { }

	// RVA: 0x2081E0C Offset: 0x2081E0C VA: 0x2081E0C
	public int IndexOfAny(char[] anyOf, int startIndex, int count) { }

	// RVA: 0x2085198 Offset: 0x2085198 VA: 0x2085198
	private int IndexOfAnyUnchecked(char[] anyOf, int startIndex, int count) { }

	// RVA: 0x2082304 Offset: 0x2082304 VA: 0x2082304
	public int LastIndexOf(char value, int startIndex, int count) { }

	// RVA: 0x2085288 Offset: 0x2085288 VA: 0x2085288
	internal int LastIndexOfUnchecked(char value, int startIndex, int count) { }

	// RVA: 0x2082460 Offset: 0x2082460 VA: 0x2082460
	public int LastIndexOfAny(char[] anyOf, int startIndex, int count) { }

	// RVA: 0x208544C Offset: 0x208544C VA: 0x208544C
	private int LastIndexOfAnyUnchecked(char[] anyOf, int startIndex, int count) { }

	// RVA: 0x20818D8 Offset: 0x20818D8 VA: 0x20818D8
	internal static int nativeCompareOrdinalEx(string strA, int indexA, string strB, int indexB, int count) { }

	// RVA: 0x20833F0 Offset: 0x20833F0 VA: 0x20833F0
	private string ReplaceInternal(char oldChar, char newChar) { }

	// RVA: 0x208357C Offset: 0x208357C VA: 0x208357C
	internal string ReplaceInternal(string oldValue, string newValue) { }

	// RVA: 0x2085538 Offset: 0x2085538 VA: 0x2085538
	private string ReplaceUnchecked(string oldValue, string newValue) { }

	// RVA: 0x20858C4 Offset: 0x20858C4 VA: 0x20858C4
	private string ReplaceFallback(string oldValue, string newValue, int testedCount) { }

	// RVA: 0x2082A1C Offset: 0x2082A1C VA: 0x2082A1C
	private string PadHelper(int totalWidth, char paddingChar, bool isRightPadded) { }

	// RVA: 0x2085A18 Offset: 0x2085A18 VA: 0x2085A18
	internal bool StartsWithOrdinalUnchecked(string value) { }

	// RVA: 0x207F290 Offset: 0x207F290 VA: 0x207F290
	internal bool IsAscii() { }

	// RVA: 0x20854F0 Offset: 0x20854F0 VA: 0x20854F0
	internal static void CharCopy(char* dest, char* src, int count) { }

	// RVA: 0x2085A64 Offset: 0x2085A64 VA: 0x2085A64
	private static void memset(byte* dest, int val, int len) { }

	// RVA: 0x2085B20 Offset: 0x2085B20 VA: 0x2085B20
	private static void memcpy(byte* dest, byte* src, int size) { }

	// RVA: 0x2085B28 Offset: 0x2085B28 VA: 0x2085B28
	internal static void bzero(byte* dest, int len) { }

	// RVA: 0x2085B34 Offset: 0x2085B34 VA: 0x2085B34
	internal static void bzero_aligned_1(byte* dest, int len) { }

	// RVA: 0x2085B3C Offset: 0x2085B3C VA: 0x2085B3C
	internal static void bzero_aligned_2(byte* dest, int len) { }

	// RVA: 0x2085B44 Offset: 0x2085B44 VA: 0x2085B44
	internal static void bzero_aligned_4(byte* dest, int len) { }

	// RVA: 0x2085B4C Offset: 0x2085B4C VA: 0x2085B4C
	internal static void bzero_aligned_8(byte* dest, int len) { }

	// RVA: 0x2085B54 Offset: 0x2085B54 VA: 0x2085B54
	internal static void memcpy_aligned_1(byte* dest, byte* src, int size) { }

	// RVA: 0x2085B60 Offset: 0x2085B60 VA: 0x2085B60
	internal static void memcpy_aligned_2(byte* dest, byte* src, int size) { }

	// RVA: 0x2085B6C Offset: 0x2085B6C VA: 0x2085B6C
	internal static void memcpy_aligned_4(byte* dest, byte* src, int size) { }

	// RVA: 0x2085B78 Offset: 0x2085B78 VA: 0x2085B78
	internal static void memcpy_aligned_8(byte* dest, byte* src, int size) { }

	// RVA: 0x2085B84 Offset: 0x2085B84 VA: 0x2085B84
	private string CreateString(sbyte* value) { }

	// RVA: 0x2085EEC Offset: 0x2085EEC VA: 0x2085EEC
	private string CreateString(sbyte* value, int startIndex, int length) { }

	// RVA: 0x2085EF4 Offset: 0x2085EF4 VA: 0x2085EF4
	private string CreateString(char* value) { }

	// RVA: 0x2085EF8 Offset: 0x2085EF8 VA: 0x2085EF8
	private string CreateString(char* value, int startIndex, int length) { }

	// RVA: 0x207CEE0 Offset: 0x207CEE0 VA: 0x207CEE0
	private string CreateString(char[] val, int startIndex, int length) { }

	// RVA: 0x2085EFC Offset: 0x2085EFC VA: 0x2085EFC
	private string CreateString(char[] val) { }

	// RVA: 0x207C550 Offset: 0x207C550 VA: 0x207C550
	private string CreateString(char c, int count) { }

	// RVA: 0x2085C18 Offset: 0x2085C18 VA: 0x2085C18
	private string CreateString(sbyte* value, int startIndex, int length, Encoding enc) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E264 Offset: 0xD8E264 VA: 0xD8E264
[FlagsAttribute] // RVA: 0xD8E264 Offset: 0xD8E264 VA: 0xD8E264
