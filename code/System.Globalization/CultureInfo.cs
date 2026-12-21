// namespace: System.Globalization
// kind: class
// source: dump.cs lines 74776-75106

public class CultureInfo : ICloneable, IFormatProvider // TypeDefIndex: 762
{
	// Fields
	private static CultureInfo invariant_culture_info; // 0x0
	private static object shared_table_lock; // 0x8
	private static CultureInfo default_current_culture; // 0x10
	private bool m_isReadOnly; // 0x10
	private int cultureID; // 0x14
	private int parent_lcid; // 0x18
	private int datetime_index; // 0x1C
	private int number_index; // 0x20
	private int default_calendar_type; // 0x24
	private bool m_useUserOverride; // 0x28
	internal NumberFormatInfo numInfo; // 0x30
	internal DateTimeFormatInfo dateTimeInfo; // 0x38
	private TextInfo textInfo; // 0x40
	internal string m_name; // 0x48
	private string englishname; // 0x50
	private string nativename; // 0x58
	private string iso3lang; // 0x60
	private string iso2lang; // 0x68
	private string win3lang; // 0x70
	private string territory; // 0x78
	private string[] native_calendar_names; // 0x80
	private CompareInfo compareInfo; // 0x88
	private readonly void* textinfo_data; // 0x90
	private int m_dataItem; // 0x98
	private Calendar calendar; // 0xA0
	private CultureInfo parent_culture; // 0xA8
	private bool constructed; // 0xB0
	internal byte[] cached_serialized_form; // 0xB8
	internal CultureData m_cultureData; // 0xC0
	internal bool m_isInherited; // 0xC8
	internal const int InvariantCultureId = 127;
	private const int CalendarTypeBits = 8;
	private const string MSG_READONLY = "This instance is read only";
	private static CultureInfo s_DefaultThreadCurrentUICulture; // 0x18
	private static CultureInfo s_DefaultThreadCurrentCulture; // 0x20
	private static Dictionary<int, CultureInfo> shared_by_number; // 0x28
	private static Dictionary<string, CultureInfo> shared_by_name; // 0x30
	internal static readonly bool IsTaiwanSku; // 0x38

	// Properties
	public static CultureInfo InvariantCulture { get; }
	public static CultureInfo CurrentCulture { get; set; }
	public static CultureInfo CurrentUICulture { get; set; }
	internal string Territory { get; }
	[ComVisibleAttribute] // RVA: 0xD9C7B8 Offset: 0xD9C7B8 VA: 0xD9C7B8
	public CultureTypes CultureTypes { get; }
	[ComVisibleAttribute] // RVA: 0xD9C7CC Offset: 0xD9C7CC VA: 0xD9C7CC
	public string IetfLanguageTag { get; }
	[ComVisibleAttribute] // RVA: 0xD9C7E0 Offset: 0xD9C7E0 VA: 0xD9C7E0
	public virtual int KeyboardLayoutId { get; }
	public virtual int LCID { get; }
	public virtual string Name { get; }
	public virtual string NativeName { get; }
	internal string NativeCalendarName { get; }
	public virtual Calendar Calendar { get; }
	[MonoLimitationAttribute] // RVA: 0xD9C7F4 Offset: 0xD9C7F4 VA: 0xD9C7F4
	public virtual Calendar[] OptionalCalendars { get; }
	public virtual CultureInfo Parent { get; }
	public virtual TextInfo TextInfo { get; }
	public virtual string ThreeLetterISOLanguageName { get; }
	public virtual string ThreeLetterWindowsLanguageName { get; }
	public virtual string TwoLetterISOLanguageName { get; }
	public bool UseUserOverride { get; }
	public virtual CompareInfo CompareInfo { get; }
	public virtual bool IsNeutralCulture { get; }
	public virtual NumberFormatInfo NumberFormat { get; set; }
	public virtual DateTimeFormatInfo DateTimeFormat { get; set; }
	public virtual string DisplayName { get; }
	public virtual string EnglishName { get; }
	public static CultureInfo InstalledUICulture { get; }
	public bool IsReadOnly { get; }
	internal int CalendarType { get; }
	public static CultureInfo DefaultThreadCurrentCulture { get; set; }
	public static CultureInfo DefaultThreadCurrentUICulture { get; set; }
	internal string SortName { get; }
	internal static CultureInfo UserDefaultUICulture { get; }
	internal static CultureInfo UserDefaultCulture { get; }
	internal bool HasInvariantCultureName { get; }

	// Methods

	// RVA: 0x1D0C238 Offset: 0x1D0C238 VA: 0x1D0C238
	public static CultureInfo get_InvariantCulture() { }

	// RVA: 0x1D0C2A8 Offset: 0x1D0C2A8 VA: 0x1D0C2A8
	public static CultureInfo get_CurrentCulture() { }

	// RVA: 0x1D0C2CC Offset: 0x1D0C2CC VA: 0x1D0C2CC
	public static void set_CurrentCulture(CultureInfo value) { }

	// RVA: 0x1D0C300 Offset: 0x1D0C300 VA: 0x1D0C300
	public static CultureInfo get_CurrentUICulture() { }

	// RVA: 0x1D0C324 Offset: 0x1D0C324 VA: 0x1D0C324
	public static void set_CurrentUICulture(CultureInfo value) { }

	// RVA: 0x1D0C358 Offset: 0x1D0C358 VA: 0x1D0C358
	internal static CultureInfo ConstructCurrentCulture() { }

	// RVA: 0x1D0C79C Offset: 0x1D0C79C VA: 0x1D0C79C
	internal static CultureInfo ConstructCurrentUICulture() { }

	// RVA: 0x1D0C7F8 Offset: 0x1D0C7F8 VA: 0x1D0C7F8
	internal string get_Territory() { }

	// RVA: 0x1D0C800 Offset: 0x1D0C800 VA: 0x1D0C800
	public CultureTypes get_CultureTypes() { }

	[ComVisibleAttribute] // RVA: 0xD99E14 Offset: 0xD99E14 VA: 0xD99E14
	// RVA: 0x1D0CD60 Offset: 0x1D0CD60 VA: 0x1D0CD60
	public CultureInfo GetConsoleFallbackUICulture() { }

	// RVA: 0x1D0D4A0 Offset: 0x1D0D4A0 VA: 0x1D0D4A0
	public string get_IetfLanguageTag() { }

	// RVA: 0x1D0D558 Offset: 0x1D0D558 VA: 0x1D0D558 Slot: 6
	public virtual int get_KeyboardLayoutId() { }

	// RVA: 0x1D0D600 Offset: 0x1D0D600 VA: 0x1D0D600 Slot: 7
	public virtual int get_LCID() { }

	// RVA: 0x1D0D608 Offset: 0x1D0D608 VA: 0x1D0D608 Slot: 8
	public virtual string get_Name() { }

	// RVA: 0x1D0D610 Offset: 0x1D0D610 VA: 0x1D0D610 Slot: 9
	public virtual string get_NativeName() { }

	// RVA: 0x1D0D678 Offset: 0x1D0D678 VA: 0x1D0D678
	internal string get_NativeCalendarName() { }

	// RVA: 0x1D0D6E8 Offset: 0x1D0D6E8 VA: 0x1D0D6E8 Slot: 10
	public virtual Calendar get_Calendar() { }

	// RVA: 0x1D0D978 Offset: 0x1D0D978 VA: 0x1D0D978 Slot: 11
	public virtual Calendar[] get_OptionalCalendars() { }

	// RVA: 0x1D0DA2C Offset: 0x1D0DA2C VA: 0x1D0DA2C Slot: 12
	public virtual CultureInfo get_Parent() { }

	// RVA: 0x1D0DC78 Offset: 0x1D0DC78 VA: 0x1D0DC78 Slot: 13
	public virtual TextInfo get_TextInfo() { }

	// RVA: 0x1D0DDE4 Offset: 0x1D0DDE4 VA: 0x1D0DDE4 Slot: 14
	public virtual string get_ThreeLetterISOLanguageName() { }

	// RVA: 0x1D0DE20 Offset: 0x1D0DE20 VA: 0x1D0DE20 Slot: 15
	public virtual string get_ThreeLetterWindowsLanguageName() { }

	// RVA: 0x1D0DE5C Offset: 0x1D0DE5C VA: 0x1D0DE5C Slot: 16
	public virtual string get_TwoLetterISOLanguageName() { }

	// RVA: 0x1D0DE98 Offset: 0x1D0DE98 VA: 0x1D0DE98
	public bool get_UseUserOverride() { }

	// RVA: 0x1D0DEA0 Offset: 0x1D0DEA0 VA: 0x1D0DEA0
	public void ClearCachedData() { }

	// RVA: 0x1D0DFF4 Offset: 0x1D0DFF4 VA: 0x1D0DFF4 Slot: 17
	public virtual object Clone() { }

	// RVA: 0x1D0E254 Offset: 0x1D0E254 VA: 0x1D0E254 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x1D0CB04 Offset: 0x1D0CB04 VA: 0x1D0CB04
	public static CultureInfo[] GetCultures(CultureTypes types) { }

	// RVA: 0x1D0E324 Offset: 0x1D0E324 VA: 0x1D0E324
	private CultureInfo.Data GetTextInfoData() { }

	// RVA: 0x1D0E3D8 Offset: 0x1D0E3D8 VA: 0x1D0E3D8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1D0E3E4 Offset: 0x1D0E3E4 VA: 0x1D0E3E4
	public static CultureInfo ReadOnly(CultureInfo ci) { }

	// RVA: 0x1D0E680 Offset: 0x1D0E680 VA: 0x1D0E680 Slot: 3
	public override string ToString() { }

	// RVA: 0x1D0E688 Offset: 0x1D0E688 VA: 0x1D0E688 Slot: 18
	public virtual CompareInfo get_CompareInfo() { }

	// RVA: 0x1D0E7A0 Offset: 0x1D0E7A0 VA: 0x1D0E7A0 Slot: 19
	public virtual bool get_IsNeutralCulture() { }

	// RVA: 0x1D0E7F4 Offset: 0x1D0E7F4 VA: 0x1D0E7F4
	private void CheckNeutral() { }

	// RVA: 0x1D0E7F8 Offset: 0x1D0E7F8 VA: 0x1D0E7F8 Slot: 20
	public virtual NumberFormatInfo get_NumberFormat() { }

	// RVA: 0x1D0E898 Offset: 0x1D0E898 VA: 0x1D0E898 Slot: 21
	public virtual void set_NumberFormat(NumberFormatInfo value) { }

	// RVA: 0x1D0E97C Offset: 0x1D0E97C VA: 0x1D0E97C Slot: 22
	public virtual DateTimeFormatInfo get_DateTimeFormat() { }

	// RVA: 0x1D0EAC4 Offset: 0x1D0EAC4 VA: 0x1D0EAC4 Slot: 23
	public virtual void set_DateTimeFormat(DateTimeFormatInfo value) { }

	// RVA: 0x1D0EBA8 Offset: 0x1D0EBA8 VA: 0x1D0EBA8 Slot: 24
	public virtual string get_DisplayName() { }

	// RVA: 0x1D0EBB8 Offset: 0x1D0EBB8 VA: 0x1D0EBB8 Slot: 25
	public virtual string get_EnglishName() { }

	// RVA: 0x1D0EBF4 Offset: 0x1D0EBF4 VA: 0x1D0EBF4
	public static CultureInfo get_InstalledUICulture() { }

	// RVA: 0x1D0EC50 Offset: 0x1D0EC50 VA: 0x1D0EC50
	public bool get_IsReadOnly() { }

	// RVA: 0x1D0EC58 Offset: 0x1D0EC58 VA: 0x1D0EC58 Slot: 26
	public virtual object GetFormat(Type formatType) { }

	// RVA: 0x1D0D64C Offset: 0x1D0D64C VA: 0x1D0D64C
	private void Construct() { }

	// RVA: 0x1D0ED60 Offset: 0x1D0ED60 VA: 0x1D0ED60
	private bool construct_internal_locale_from_lcid(int lcid) { }

	// RVA: 0x1D0ED64 Offset: 0x1D0ED64 VA: 0x1D0ED64
	private bool construct_internal_locale_from_name(string name) { }

	// RVA: 0x1D0C500 Offset: 0x1D0C500 VA: 0x1D0C500
	private static string get_current_locale_name() { }

	// RVA: 0x1D0E314 Offset: 0x1D0E314 VA: 0x1D0E314
	private static CultureInfo[] internal_get_cultures(bool neutral, bool specific, bool installed) { }

	// RVA: 0x1D0ED68 Offset: 0x1D0ED68 VA: 0x1D0ED68
	private void ConstructInvariant(bool read_only) { }

	// RVA: 0x1D0DD60 Offset: 0x1D0DD60 VA: 0x1D0DD60
	private TextInfo CreateTextInfo(bool readOnly) { }

	// RVA: 0x1D0DC6C Offset: 0x1D0DC6C VA: 0x1D0DC6C
	public void .ctor(int culture) { }

	// RVA: 0x1D0EE80 Offset: 0x1D0EE80 VA: 0x1D0EE80
	public void .ctor(int culture, bool useUserOverride) { }

	// RVA: 0x1D0EE8C Offset: 0x1D0EE8C VA: 0x1D0EE8C
	private void .ctor(int culture, bool useUserOverride, bool read_only) { }

	// RVA: 0x1D0DC60 Offset: 0x1D0DC60 VA: 0x1D0DC60
	public void .ctor(string name) { }

	// RVA: 0x1D0B6B0 Offset: 0x1D0B6B0 VA: 0x1D0B6B0
	public void .ctor(string name, bool useUserOverride) { }

	// RVA: 0x1D0F10C Offset: 0x1D0F10C VA: 0x1D0F10C
	private void .ctor(string name, bool useUserOverride, bool read_only) { }

	// RVA: 0x1D0F3E8 Offset: 0x1D0F3E8 VA: 0x1D0F3E8
	private void .ctor() { }

	// RVA: 0x1D0F414 Offset: 0x1D0F414 VA: 0x1D0F414
	private static void insert_into_shared_tables(CultureInfo c) { }

	// RVA: 0x1D07F8C Offset: 0x1D07F8C VA: 0x1D07F8C
	public static CultureInfo GetCultureInfo(int culture) { }

	// RVA: 0x1D08188 Offset: 0x1D08188 VA: 0x1D08188
	public static CultureInfo GetCultureInfo(string name) { }

	[MonoTODOAttribute] // RVA: 0xD99E28 Offset: 0xD99E28 VA: 0xD99E28
	// RVA: 0x1D0F56C Offset: 0x1D0F56C VA: 0x1D0F56C
	public static CultureInfo GetCultureInfo(string name, string altName) { }

	// RVA: 0x1D0F620 Offset: 0x1D0F620 VA: 0x1D0F620
	public static CultureInfo GetCultureInfoByIetfLanguageTag(string name) { }

	// RVA: 0x1D0F710 Offset: 0x1D0F710 VA: 0x1D0F710
	internal static CultureInfo CreateCulture(string name, bool reference) { }

	// RVA: 0x1D0C504 Offset: 0x1D0C504 VA: 0x1D0C504
	public static CultureInfo CreateSpecificCulture(string name) { }

	// RVA: 0x1D0F794 Offset: 0x1D0F794 VA: 0x1D0F794
	private static CultureInfo CreateSpecificCultureFromNeutral(string name) { }

	// RVA: 0x1D0E33C Offset: 0x1D0E33C VA: 0x1D0E33C
	internal int get_CalendarType() { }

	// RVA: 0x1D0D77C Offset: 0x1D0D77C VA: 0x1D0D77C
	private static Calendar CreateCalendar(int calendarType) { }

	// RVA: 0x1D0F34C Offset: 0x1D0F34C VA: 0x1D0F34C
	private static Exception CreateNotFoundException(string name) { }

	// RVA: 0x1D11830 Offset: 0x1D11830 VA: 0x1D11830
	public static CultureInfo get_DefaultThreadCurrentCulture() { }

	// RVA: 0x1D118A0 Offset: 0x1D118A0 VA: 0x1D118A0
	public static void set_DefaultThreadCurrentCulture(CultureInfo value) { }

	// RVA: 0x1D11910 Offset: 0x1D11910 VA: 0x1D11910
	public static CultureInfo get_DefaultThreadCurrentUICulture() { }

	// RVA: 0x1D11980 Offset: 0x1D11980 VA: 0x1D11980
	public static void set_DefaultThreadCurrentUICulture(CultureInfo value) { }

	// RVA: 0x1D119F0 Offset: 0x1D119F0 VA: 0x1D119F0
	internal string get_SortName() { }

	// RVA: 0x1D119F8 Offset: 0x1D119F8 VA: 0x1D119F8
	internal static CultureInfo get_UserDefaultUICulture() { }

	// RVA: 0x1D11A54 Offset: 0x1D11A54 VA: 0x1D11A54
	internal static CultureInfo get_UserDefaultCulture() { }

	// RVA: 0x1D11AB0 Offset: 0x1D11AB0 VA: 0x1D11AB0
	internal static void CheckDomainSafetyObject(object obj, object container) { }

	// RVA: 0x1D11C50 Offset: 0x1D11C50 VA: 0x1D11C50
	internal bool get_HasInvariantCultureName() { }

	// RVA: 0x1D11CEC Offset: 0x1D11CEC VA: 0x1D11CEC
	internal static bool VerifyCultureName(string cultureName, bool throwException) { }

	// RVA: 0x1D11E60 Offset: 0x1D11E60 VA: 0x1D11E60
	internal static bool VerifyCultureName(CultureInfo culture, bool throwException) { }

	// RVA: 0x1D11F10 Offset: 0x1D11F10 VA: 0x1D11F10
	private static void .cctor() { }
}

// Namespace: 
