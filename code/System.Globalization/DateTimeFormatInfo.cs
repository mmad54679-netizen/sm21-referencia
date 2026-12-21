// namespace: System.Globalization
// kind: class
// source: dump.cs lines 70495-71038

public sealed class DateTimeFormatInfo : ICloneable, IFormatProvider // TypeDefIndex: 699
{
	// Fields
	private static DateTimeFormatInfo invariantInfo; // 0x0
	private CultureData m_cultureData; // 0x10
	[OptionalFieldAttribute] // RVA: 0xD9628C Offset: 0xD9628C VA: 0xD9628C
	internal string m_name; // 0x18
	private string m_langName; // 0x20
	private CompareInfo m_compareInfo; // 0x28
	private CultureInfo m_cultureInfo; // 0x30
	internal string amDesignator; // 0x38
	internal string pmDesignator; // 0x40
	[OptionalFieldAttribute] // RVA: 0xD962C4 Offset: 0xD962C4 VA: 0xD962C4
	internal string dateSeparator; // 0x48
	[OptionalFieldAttribute] // RVA: 0xD962FC Offset: 0xD962FC VA: 0xD962FC
	internal string generalShortTimePattern; // 0x50
	[OptionalFieldAttribute] // RVA: 0xD96334 Offset: 0xD96334 VA: 0xD96334
	internal string generalLongTimePattern; // 0x58
	[OptionalFieldAttribute] // RVA: 0xD9636C Offset: 0xD9636C VA: 0xD9636C
	internal string timeSeparator; // 0x60
	internal string monthDayPattern; // 0x68
	[OptionalFieldAttribute] // RVA: 0xD963A4 Offset: 0xD963A4 VA: 0xD963A4
	internal string dateTimeOffsetPattern; // 0x70
	internal const string rfc1123Pattern = "ddd, dd MMM yyyy HH\':\'mm\':\'ss \'GMT\'";
	internal const string sortableDateTimePattern = "yyyy\'-\'MM\'-\'dd\'T\'HH\':\'mm\':\'ss";
	internal const string universalSortableDateTimePattern = "yyyy\'-\'MM\'-\'dd HH\':\'mm\':\'ss\'Z\'";
	internal Calendar calendar; // 0x78
	internal int firstDayOfWeek; // 0x80
	internal int calendarWeekRule; // 0x84
	[OptionalFieldAttribute] // RVA: 0xD963DC Offset: 0xD963DC VA: 0xD963DC
	internal string fullDateTimePattern; // 0x88
	internal string[] abbreviatedDayNames; // 0x90
	[OptionalFieldAttribute] // RVA: 0xD96414 Offset: 0xD96414 VA: 0xD96414
	internal string[] m_superShortDayNames; // 0x98
	internal string[] dayNames; // 0xA0
	internal string[] abbreviatedMonthNames; // 0xA8
	internal string[] monthNames; // 0xB0
	[OptionalFieldAttribute] // RVA: 0xD9644C Offset: 0xD9644C VA: 0xD9644C
	internal string[] genitiveMonthNames; // 0xB8
	[OptionalFieldAttribute] // RVA: 0xD96484 Offset: 0xD96484 VA: 0xD96484
	internal string[] m_genitiveAbbreviatedMonthNames; // 0xC0
	[OptionalFieldAttribute] // RVA: 0xD964BC Offset: 0xD964BC VA: 0xD964BC
	internal string[] leapYearMonthNames; // 0xC8
	internal string longDatePattern; // 0xD0
	internal string shortDatePattern; // 0xD8
	internal string yearMonthPattern; // 0xE0
	internal string longTimePattern; // 0xE8
	internal string shortTimePattern; // 0xF0
	[OptionalFieldAttribute] // RVA: 0xD964F4 Offset: 0xD964F4 VA: 0xD964F4
	private string[] allYearMonthPatterns; // 0xF8
	internal string[] allShortDatePatterns; // 0x100
	internal string[] allLongDatePatterns; // 0x108
	internal string[] allShortTimePatterns; // 0x110
	internal string[] allLongTimePatterns; // 0x118
	internal string[] m_eraNames; // 0x120
	internal string[] m_abbrevEraNames; // 0x128
	internal string[] m_abbrevEnglishEraNames; // 0x130
	internal int[] optionalCalendars; // 0x138
	private const int DEFAULT_ALL_DATETIMES_SIZE = 132;
	internal bool m_isReadOnly; // 0x140
	[OptionalFieldAttribute] // RVA: 0xD9652C Offset: 0xD9652C VA: 0xD9652C
	internal DateTimeFormatFlags formatFlags; // 0x144
	internal static bool preferExistingTokens; // 0x8
	[OptionalFieldAttribute] // RVA: 0xD96564 Offset: 0xD96564 VA: 0xD96564
	private int CultureID; // 0x148
	[OptionalFieldAttribute] // RVA: 0xD9659C Offset: 0xD9659C VA: 0xD9659C
	private bool m_useUserOverride; // 0x14C
	[OptionalFieldAttribute] // RVA: 0xD965D4 Offset: 0xD965D4 VA: 0xD965D4
	private bool bUseCalendarInfo; // 0x14D
	[OptionalFieldAttribute] // RVA: 0xD9660C Offset: 0xD9660C VA: 0xD9660C
	private int nDataItem; // 0x150
	[OptionalFieldAttribute] // RVA: 0xD96644 Offset: 0xD96644 VA: 0xD96644
	internal bool m_isDefaultCalendar; // 0x154
	[OptionalFieldAttribute] // RVA: 0xD9667C Offset: 0xD9667C VA: 0xD9667C
	private static Hashtable s_calendarNativeNames; // 0x10
	[OptionalFieldAttribute] // RVA: 0xD966B4 Offset: 0xD966B4 VA: 0xD966B4
	internal string[] m_dateWords; // 0x158
	private string m_fullTimeSpanPositivePattern; // 0x160
	private string m_fullTimeSpanNegativePattern; // 0x168
	internal const DateTimeStyles InvalidDateTimeStyles = -256;
	private TokenHashValue[] m_dtfiTokenHash; // 0x170
	private const int TOKEN_HASH_SIZE = 199;
	private const int SECOND_PRIME = 197;
	private const string dateSeparatorOrTimeZoneOffset = "-";
	private const string invariantDateSeparator = "/";
	private const string invariantTimeSeparator = ":";
	internal const string IgnorablePeriod = ".";
	internal const string IgnorableComma = ",";
	internal const string CJKYearSuff = "年";
	internal const string CJKMonthSuff = "月";
	internal const string CJKDaySuff = "日";
	internal const string KoreanYearSuff = "년";
	internal const string KoreanMonthSuff = "월";
	internal const string KoreanDaySuff = "일";
	internal const string KoreanHourSuff = "시";
	internal const string KoreanMinuteSuff = "분";
	internal const string KoreanSecondSuff = "초";
	internal const string CJKHourSuff = "時";
	internal const string ChineseHourSuff = "时";
	internal const string CJKMinuteSuff = "分";
	internal const string CJKSecondSuff = "秒";
	internal const string LocalTimeMark = "T";
	internal const string KoreanLangName = "ko";
	internal const string JapaneseLangName = "ja";
	internal const string EnglishLangName = "en";
	private static DateTimeFormatInfo s_jajpDTFI; // 0x18
	private static DateTimeFormatInfo s_zhtwDTFI; // 0x20

	// Properties
	private string CultureName { get; }
	private CultureInfo Culture { get; }
	private string LanguageName { get; }
	public static DateTimeFormatInfo InvariantInfo { get; }
	public static DateTimeFormatInfo CurrentInfo { get; }
	public string AMDesignator { get; set; }
	public Calendar Calendar { get; set; }
	private int[] OptionalCalendars { get; }
	internal string[] EraNames { get; }
	internal string[] AbbreviatedEraNames { get; }
	internal string[] AbbreviatedEnglishEraNames { get; }
	public string DateSeparator { get; set; }
	public DayOfWeek FirstDayOfWeek { get; set; }
	public CalendarWeekRule CalendarWeekRule { get; set; }
	public string FullDateTimePattern { get; set; }
	public string LongDatePattern { get; set; }
	public string LongTimePattern { get; set; }
	public string MonthDayPattern { get; set; }
	public string PMDesignator { get; set; }
	public string RFC1123Pattern { get; }
	public string ShortDatePattern { get; set; }
	public string ShortTimePattern { get; set; }
	public string SortableDateTimePattern { get; }
	internal string GeneralShortTimePattern { get; }
	internal string GeneralLongTimePattern { get; }
	internal string DateTimeOffsetPattern { get; }
	public string TimeSeparator { get; set; }
	public string UniversalSortableDateTimePattern { get; }
	public string YearMonthPattern { get; set; }
	public string[] AbbreviatedDayNames { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C54C Offset: 0xD9C54C VA: 0xD9C54C
	public string[] ShortestDayNames { get; set; }
	public string[] DayNames { get; set; }
	public string[] AbbreviatedMonthNames { get; set; }
	public string[] MonthNames { get; set; }
	internal bool HasSpacesInMonthNames { get; }
	internal bool HasSpacesInDayNames { get; }
	private string[] AllYearMonthPatterns { get; }
	private string[] AllShortDatePatterns { get; }
	private string[] AllShortTimePatterns { get; }
	private string[] AllLongDatePatterns { get; }
	private string[] AllLongTimePatterns { get; }
	private string[] UnclonedYearMonthPatterns { get; }
	private string[] UnclonedShortDatePatterns { get; }
	private string[] UnclonedLongDatePatterns { get; }
	private string[] UnclonedShortTimePatterns { get; }
	private string[] UnclonedLongTimePatterns { get; }
	public bool IsReadOnly { get; }
	[ComVisibleAttribute] // RVA: 0xD9C560 Offset: 0xD9C560 VA: 0xD9C560
	public string NativeCalendarName { get; }
	[ComVisibleAttribute] // RVA: 0xD9C574 Offset: 0xD9C574 VA: 0xD9C574
	public string[] AbbreviatedMonthGenitiveNames { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C588 Offset: 0xD9C588 VA: 0xD9C588
	public string[] MonthGenitiveNames { get; set; }
	internal string FullTimeSpanPositivePattern { get; }
	internal string FullTimeSpanNegativePattern { get; }
	internal CompareInfo CompareInfo { get; }
	internal DateTimeFormatFlags FormatFlags { get; }
	internal bool HasForceTwoDigitYears { get; }
	internal bool HasYearMonthAdjustment { get; }

	// Methods

	// RVA: 0x1D126C8 Offset: 0x1D126C8 VA: 0x1D126C8
	private static bool InitPreferExistingTokens() { }

	// RVA: 0x1D126D0 Offset: 0x1D126D0 VA: 0x1D126D0
	private string get_CultureName() { }

	// RVA: 0x1D126FC Offset: 0x1D126FC VA: 0x1D126FC
	private CultureInfo get_Culture() { }

	// RVA: 0x1D1278C Offset: 0x1D1278C VA: 0x1D1278C
	private string get_LanguageName() { }

	// RVA: 0x1D127B8 Offset: 0x1D127B8 VA: 0x1D127B8
	private string[] internalGetAbbreviatedDayOfWeekNames() { }

	// RVA: 0x1D12814 Offset: 0x1D12814 VA: 0x1D12814
	private string[] internalGetSuperShortDayNames() { }

	// RVA: 0x1D12870 Offset: 0x1D12870 VA: 0x1D12870
	private string[] internalGetDayOfWeekNames() { }

	// RVA: 0x1D128CC Offset: 0x1D128CC VA: 0x1D128CC
	private string[] internalGetAbbreviatedMonthNames() { }

	// RVA: 0x1D12928 Offset: 0x1D12928 VA: 0x1D12928
	private string[] internalGetMonthNames() { }

	// RVA: 0x1D12984 Offset: 0x1D12984 VA: 0x1D12984
	public void .ctor() { }

	// RVA: 0x1D0EA74 Offset: 0x1D0EA74 VA: 0x1D0EA74
	internal void .ctor(CultureData cultureData, Calendar cal) { }

	// RVA: 0x1D12CBC Offset: 0x1D12CBC VA: 0x1D12CBC
	private void InitializeOverridableProperties(CultureData cultureData, int calendarID) { }

	[OnDeserializedAttribute] // RVA: 0xD99BCC Offset: 0xD99BCC VA: 0xD99BCC
	// RVA: 0x1D12DE8 Offset: 0x1D12DE8 VA: 0x1D12DE8
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializingAttribute] // RVA: 0xD99BDC Offset: 0xD99BDC VA: 0xD99BDC
	// RVA: 0x1D13524 Offset: 0x1D13524 VA: 0x1D13524
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x1D13A80 Offset: 0x1D13A80 VA: 0x1D13A80
	public static DateTimeFormatInfo get_InvariantInfo() { }

	// RVA: 0x1D13B70 Offset: 0x1D13B70 VA: 0x1D13B70
	public static DateTimeFormatInfo get_CurrentInfo() { }

	// RVA: 0x1D13C5C Offset: 0x1D13C5C VA: 0x1D13C5C
	public static DateTimeFormatInfo GetInstance(IFormatProvider provider) { }

	// RVA: 0x1D13E08 Offset: 0x1D13E08 VA: 0x1D13E08 Slot: 5
	public object GetFormat(Type formatType) { }

	// RVA: 0x1D0E17C Offset: 0x1D0E17C VA: 0x1D0E17C Slot: 4
	public object Clone() { }

	// RVA: 0x1D13EA4 Offset: 0x1D13EA4 VA: 0x1D13EA4
	public string get_AMDesignator() { }

	// RVA: 0x1D13EAC Offset: 0x1D13EAC VA: 0x1D13EAC
	public void set_AMDesignator(string value) { }

	// RVA: 0x1D13FC0 Offset: 0x1D13FC0 VA: 0x1D13FC0
	public Calendar get_Calendar() { }

	// RVA: 0x1D12A54 Offset: 0x1D12A54 VA: 0x1D12A54
	public void set_Calendar(Calendar value) { }

	// RVA: 0x1D13FC8 Offset: 0x1D13FC8 VA: 0x1D13FC8
	private int[] get_OptionalCalendars() { }

	// RVA: 0x1D14000 Offset: 0x1D14000 VA: 0x1D14000
	public int GetEra(string eraName) { }

	// RVA: 0x1D14208 Offset: 0x1D14208 VA: 0x1D14208
	internal string[] get_EraNames() { }

	// RVA: 0x1D1431C Offset: 0x1D1431C VA: 0x1D1431C
	public string GetEraName(int era) { }

	// RVA: 0x1D14264 Offset: 0x1D14264 VA: 0x1D14264
	internal string[] get_AbbreviatedEraNames() { }

	// RVA: 0x1D1442C Offset: 0x1D1442C VA: 0x1D1442C
	public string GetAbbreviatedEraName(int era) { }

	// RVA: 0x1D142C0 Offset: 0x1D142C0 VA: 0x1D142C0
	internal string[] get_AbbreviatedEnglishEraNames() { }

	// RVA: 0x1D14554 Offset: 0x1D14554 VA: 0x1D14554
	public string get_DateSeparator() { }

	// RVA: 0x1D1455C Offset: 0x1D1455C VA: 0x1D1455C
	public void set_DateSeparator(string value) { }

	// RVA: 0x1D14660 Offset: 0x1D14660 VA: 0x1D14660
	public DayOfWeek get_FirstDayOfWeek() { }

	// RVA: 0x1D14668 Offset: 0x1D14668 VA: 0x1D14668
	public void set_FirstDayOfWeek(DayOfWeek value) { }

	// RVA: 0x1D147FC Offset: 0x1D147FC VA: 0x1D147FC
	public CalendarWeekRule get_CalendarWeekRule() { }

	// RVA: 0x1D14804 Offset: 0x1D14804 VA: 0x1D14804
	public void set_CalendarWeekRule(CalendarWeekRule value) { }

	// RVA: 0x1D149A0 Offset: 0x1D149A0 VA: 0x1D149A0
	public string get_FullDateTimePattern() { }

	// RVA: 0x1D14A1C Offset: 0x1D14A1C VA: 0x1D14A1C
	public void set_FullDateTimePattern(string value) { }

	// RVA: 0x1D136AC Offset: 0x1D136AC VA: 0x1D136AC
	public string get_LongDatePattern() { }

	// RVA: 0x1D12FF4 Offset: 0x1D12FF4 VA: 0x1D12FF4
	public void set_LongDatePattern(string value) { }

	// RVA: 0x1D1365C Offset: 0x1D1365C VA: 0x1D1365C
	public string get_LongTimePattern() { }

	// RVA: 0x1D1330C Offset: 0x1D1330C VA: 0x1D1330C
	public void set_LongTimePattern(string value) { }

	// RVA: 0x1D14BB0 Offset: 0x1D14BB0 VA: 0x1D14BB0
	public string get_MonthDayPattern() { }

	// RVA: 0x1D14C0C Offset: 0x1D14C0C VA: 0x1D14C0C
	public void set_MonthDayPattern(string value) { }

	// RVA: 0x1D14D04 Offset: 0x1D14D04 VA: 0x1D14D04
	public string get_PMDesignator() { }

	// RVA: 0x1D14D0C Offset: 0x1D14D0C VA: 0x1D14D0C
	public void set_PMDesignator(string value) { }

	// RVA: 0x1D14E10 Offset: 0x1D14E10 VA: 0x1D14E10
	public string get_RFC1123Pattern() { }

	// RVA: 0x1D1374C Offset: 0x1D1374C VA: 0x1D1374C
	public string get_ShortDatePattern() { }

	// RVA: 0x1D130FC Offset: 0x1D130FC VA: 0x1D130FC
	public void set_ShortDatePattern(string value) { }

	// RVA: 0x1D136FC Offset: 0x1D136FC VA: 0x1D136FC
	public string get_ShortTimePattern() { }

	// RVA: 0x1D1341C Offset: 0x1D1341C VA: 0x1D1341C
	public void set_ShortTimePattern(string value) { }

	// RVA: 0x1D14EF4 Offset: 0x1D14EF4 VA: 0x1D14EF4
	public string get_SortableDateTimePattern() { }

	// RVA: 0x1D14F3C Offset: 0x1D14F3C VA: 0x1D14F3C
	internal string get_GeneralShortTimePattern() { }

	// RVA: 0x1D14FB8 Offset: 0x1D14FB8 VA: 0x1D14FB8
	internal string get_GeneralLongTimePattern() { }

	// RVA: 0x1D15034 Offset: 0x1D15034 VA: 0x1D15034
	internal string get_DateTimeOffsetPattern() { }

	// RVA: 0x1D151C4 Offset: 0x1D151C4 VA: 0x1D151C4
	public string get_TimeSeparator() { }

	// RVA: 0x1D151CC Offset: 0x1D151CC VA: 0x1D151CC
	public void set_TimeSeparator(string value) { }

	// RVA: 0x1D152D0 Offset: 0x1D152D0 VA: 0x1D152D0
	public string get_UniversalSortableDateTimePattern() { }

	// RVA: 0x1D1379C Offset: 0x1D1379C VA: 0x1D1379C
	public string get_YearMonthPattern() { }

	// RVA: 0x1D13208 Offset: 0x1D13208 VA: 0x1D13208
	public void set_YearMonthPattern(string value) { }

	// RVA: 0x1D15374 Offset: 0x1D15374 VA: 0x1D15374
	private static void CheckNullValue(string[] values, int length) { }

	// RVA: 0x1D15460 Offset: 0x1D15460 VA: 0x1D15460
	public string[] get_AbbreviatedDayNames() { }

	// RVA: 0x1D154E4 Offset: 0x1D154E4 VA: 0x1D154E4
	public void set_AbbreviatedDayNames(string[] value) { }

	// RVA: 0x1D156D4 Offset: 0x1D156D4 VA: 0x1D156D4
	public string[] get_ShortestDayNames() { }

	// RVA: 0x1D15758 Offset: 0x1D15758 VA: 0x1D15758
	public void set_ShortestDayNames(string[] value) { }

	// RVA: 0x1D1593C Offset: 0x1D1593C VA: 0x1D1593C
	public string[] get_DayNames() { }

	// RVA: 0x1D159C0 Offset: 0x1D159C0 VA: 0x1D159C0
	public void set_DayNames(string[] value) { }

	// RVA: 0x1D15BB0 Offset: 0x1D15BB0 VA: 0x1D15BB0
	public string[] get_AbbreviatedMonthNames() { }

	// RVA: 0x1D15C34 Offset: 0x1D15C34 VA: 0x1D15C34
	public void set_AbbreviatedMonthNames(string[] value) { }

	// RVA: 0x1D15E28 Offset: 0x1D15E28 VA: 0x1D15E28
	public string[] get_MonthNames() { }

	// RVA: 0x1D15EAC Offset: 0x1D15EAC VA: 0x1D15EAC
	public void set_MonthNames(string[] value) { }

	// RVA: 0x1D160A0 Offset: 0x1D160A0 VA: 0x1D160A0
	internal bool get_HasSpacesInMonthNames() { }

	// RVA: 0x1D1621C Offset: 0x1D1621C VA: 0x1D1621C
	internal bool get_HasSpacesInDayNames() { }

	// RVA: 0x1D16234 Offset: 0x1D16234 VA: 0x1D16234
	internal string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated) { }

	// RVA: 0x1D16414 Offset: 0x1D16414 VA: 0x1D16414
	private string[] internalGetGenitiveMonthNames(bool abbreviated) { }

	// RVA: 0x1D164B4 Offset: 0x1D164B4 VA: 0x1D164B4
	internal string[] internalGetLeapYearMonthNames() { }

	// RVA: 0x1D16510 Offset: 0x1D16510 VA: 0x1D16510
	public string GetAbbreviatedDayName(DayOfWeek dayofweek) { }

	[ComVisibleAttribute] // RVA: 0xD99BEC Offset: 0xD99BEC VA: 0xD99BEC
	// RVA: 0x1D16688 Offset: 0x1D16688 VA: 0x1D16688
	public string GetShortestDayName(DayOfWeek dayOfWeek) { }

	// RVA: 0x1D16800 Offset: 0x1D16800 VA: 0x1D16800
	private static string[] GetCombinedPatterns(string[] patterns1, string[] patterns2, string connectString) { }

	// RVA: 0x1D16990 Offset: 0x1D16990 VA: 0x1D16990
	public string[] GetAllDateTimePatterns() { }

	// RVA: 0x1D16B10 Offset: 0x1D16B10 VA: 0x1D16B10
	public string[] GetAllDateTimePatterns(char format) { }

	// RVA: 0x1D16E58 Offset: 0x1D16E58 VA: 0x1D16E58
	public string GetDayName(DayOfWeek dayofweek) { }

	// RVA: 0x1D16FD0 Offset: 0x1D16FD0 VA: 0x1D16FD0
	public string GetAbbreviatedMonthName(int month) { }

	// RVA: 0x1D17150 Offset: 0x1D17150 VA: 0x1D17150
	public string GetMonthName(int month) { }

	// RVA: 0x1D172D0 Offset: 0x1D172D0 VA: 0x1D172D0
	private static string[] GetMergedPatterns(string[] patterns, string defaultPattern) { }

	// RVA: 0x1D139FC Offset: 0x1D139FC VA: 0x1D139FC
	private string[] get_AllYearMonthPatterns() { }

	// RVA: 0x1D13978 Offset: 0x1D13978 VA: 0x1D13978
	private string[] get_AllShortDatePatterns() { }

	// RVA: 0x1D138F4 Offset: 0x1D138F4 VA: 0x1D138F4
	private string[] get_AllShortTimePatterns() { }

	// RVA: 0x1D13870 Offset: 0x1D13870 VA: 0x1D13870
	private string[] get_AllLongDatePatterns() { }

	// RVA: 0x1D137EC Offset: 0x1D137EC VA: 0x1D137EC
	private string[] get_AllLongTimePatterns() { }

	// RVA: 0x1D15318 Offset: 0x1D15318 VA: 0x1D15318
	private string[] get_UnclonedYearMonthPatterns() { }

	// RVA: 0x1D14E58 Offset: 0x1D14E58 VA: 0x1D14E58
	private string[] get_UnclonedShortDatePatterns() { }

	// RVA: 0x1D14B14 Offset: 0x1D14B14 VA: 0x1D14B14
	private string[] get_UnclonedLongDatePatterns() { }

	// RVA: 0x1D14EB4 Offset: 0x1D14EB4 VA: 0x1D14EB4
	private string[] get_UnclonedShortTimePatterns() { }

	// RVA: 0x1D14B70 Offset: 0x1D14B70 VA: 0x1D14B70
	private string[] get_UnclonedLongTimePatterns() { }

	// RVA: 0x1D0E574 Offset: 0x1D0E574 VA: 0x1D0E574
	public static DateTimeFormatInfo ReadOnly(DateTimeFormatInfo dtfi) { }

	// RVA: 0x1D174DC Offset: 0x1D174DC VA: 0x1D174DC
	public bool get_IsReadOnly() { }

	// RVA: 0x1D174E4 Offset: 0x1D174E4 VA: 0x1D174E4
	public string get_NativeCalendarName() { }

	[ComVisibleAttribute] // RVA: 0xD99C00 Offset: 0xD99C00 VA: 0xD99C00
	// RVA: 0x1D17534 Offset: 0x1D17534 VA: 0x1D17534
	public void SetAllDateTimePatterns(string[] patterns, char format) { }

	// RVA: 0x1D177DC Offset: 0x1D177DC VA: 0x1D177DC
	public string[] get_AbbreviatedMonthGenitiveNames() { }

	// RVA: 0x1D17864 Offset: 0x1D17864 VA: 0x1D17864
	public void set_AbbreviatedMonthGenitiveNames(string[] value) { }

	// RVA: 0x1D17A58 Offset: 0x1D17A58 VA: 0x1D17A58
	public string[] get_MonthGenitiveNames() { }

	// RVA: 0x1D17AE0 Offset: 0x1D17AE0 VA: 0x1D17AE0
	public void set_MonthGenitiveNames(string[] value) { }

	// RVA: 0x1D17CD4 Offset: 0x1D17CD4 VA: 0x1D17CD4
	internal string get_FullTimeSpanPositivePattern() { }

	// RVA: 0x1D17D94 Offset: 0x1D17D94 VA: 0x1D17D94
	internal string get_FullTimeSpanNegativePattern() { }

	// RVA: 0x1D17E04 Offset: 0x1D17E04 VA: 0x1D17E04
	internal CompareInfo get_CompareInfo() { }

	// RVA: 0x1D17E6C Offset: 0x1D17E6C VA: 0x1D17E6C
	internal static void ValidateStyles(DateTimeStyles style, string parameterName) { }

	// RVA: 0x1D160B8 Offset: 0x1D160B8 VA: 0x1D160B8
	internal DateTimeFormatFlags get_FormatFlags() { }

	// RVA: 0x1D18084 Offset: 0x1D18084 VA: 0x1D18084
	internal bool get_HasForceTwoDigitYears() { }

	// RVA: 0x1D180B8 Offset: 0x1D180B8 VA: 0x1D180B8
	internal bool get_HasYearMonthAdjustment() { }

	// RVA: 0x1D180D0 Offset: 0x1D180D0 VA: 0x1D180D0
	internal bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName) { }

	// RVA: 0x1D181F4 Offset: 0x1D181F4 VA: 0x1D181F4
	internal static DateTimeFormatInfo GetJapaneseCalendarDTFI() { }

	// RVA: 0x1D18318 Offset: 0x1D18318 VA: 0x1D18318
	internal static DateTimeFormatInfo GetTaiwanCalendarDTFI() { }

	// RVA: 0x1D13FB0 Offset: 0x1D13FB0 VA: 0x1D13FB0
	private void ClearTokenHashTable() { }

	// RVA: 0x1D1843C Offset: 0x1D1843C VA: 0x1D1843C
	internal TokenHashValue[] CreateTokenHashTable() { }

	// RVA: 0x1D1984C Offset: 0x1D1984C VA: 0x1D1984C
	private void AddMonthNames(TokenHashValue[] temp, string monthPostfix) { }

	// RVA: 0x1D19908 Offset: 0x1D19908 VA: 0x1D19908
	private static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number) { }

	// RVA: 0x1D19A74 Offset: 0x1D19A74 VA: 0x1D19A74
	private static bool IsHebrewChar(char ch) { }

	// RVA: 0x1D19A88 Offset: 0x1D19A88 VA: 0x1D19A88
	internal bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str) { }

	// RVA: 0x1D19E9C Offset: 0x1D19E9C VA: 0x1D19E9C
	private void InsertAtCurrentHashNode(TokenHashValue[] hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe) { }

	// RVA: 0x1D19150 Offset: 0x1D19150 VA: 0x1D19150
	private void InsertHash(TokenHashValue[] hashTable, string str, TokenType tokenType, int tokenValue) { }

	// RVA: 0x1D1A088 Offset: 0x1D1A088 VA: 0x1D1A088
	private static void .cctor() { }
}

// Namespace: System.Globalization
