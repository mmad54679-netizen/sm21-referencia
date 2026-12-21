// namespace: System.Globalization
// kind: class
// source: dump.cs lines 70104-70383

public class CompareInfo : IDeserializationCallback // TypeDefIndex: 694
{
	// Fields
	private const CompareOptions ValidIndexMaskOffFlags = -32;
	private const CompareOptions ValidCompareMaskOffFlags = -536870944;
	private const CompareOptions ValidHashCodeOfStringMaskOffFlags = -32;
	[OptionalFieldAttribute] // RVA: 0xD96174 Offset: 0xD96174 VA: 0xD96174
	private string m_name; // 0x10
	private string m_sortName; // 0x18
	[OptionalFieldAttribute] // RVA: 0xD961AC Offset: 0xD961AC VA: 0xD961AC
	private int win32LCID; // 0x20
	private int culture; // 0x24
	private const int LINGUISTIC_IGNORECASE = 16;
	private const int NORM_IGNORECASE = 1;
	private const int NORM_IGNOREKANATYPE = 65536;
	private const int LINGUISTIC_IGNOREDIACRITIC = 32;
	private const int NORM_IGNORENONSPACE = 2;
	private const int NORM_IGNORESYMBOLS = 4;
	private const int NORM_IGNOREWIDTH = 131072;
	private const int SORT_STRINGSORT = 4096;
	private const int COMPARE_OPTIONS_ORDINAL = 1073741824;
	internal const int NORM_LINGUISTIC_CASING = 134217728;
	private const int RESERVED_FIND_ASCII_STRING = 536870912;
	private const int SORT_VERSION_WHIDBEY = 4096;
	private const int SORT_VERSION_V4 = 393473;
	[OptionalFieldAttribute] // RVA: 0xD961E4 Offset: 0xD961E4 VA: 0xD961E4
	private SortVersion m_SortVersion; // 0x28
	private SimpleCollator collator; // 0x30
	private static Dictionary<string, SimpleCollator> collators; // 0x0
	private static bool managedCollation; // 0x8
	private static bool managedCollationChecked; // 0x9

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C538 Offset: 0xD9C538 VA: 0xD9C538
	public virtual string Name { get; }
	public int LCID { get; }
	internal static bool IsLegacy20SortingBehaviorRequested { get; }
	private static uint InternalSortVersion { get; }
	public SortVersion Version { get; }
	private static bool UseManagedCollation { get; }

	// Methods

	// RVA: 0x1D07B3C Offset: 0x1D07B3C VA: 0x1D07B3C
	internal void .ctor(CultureInfo culture) { }

	// RVA: 0x1D07B7C Offset: 0x1D07B7C VA: 0x1D07B7C
	public static CompareInfo GetCompareInfo(int culture, Assembly assembly) { }

	// RVA: 0x1D07D5C Offset: 0x1D07D5C VA: 0x1D07D5C
	public static CompareInfo GetCompareInfo(string name, Assembly assembly) { }

	// RVA: 0x1D07CE0 Offset: 0x1D07CE0 VA: 0x1D07CE0
	public static CompareInfo GetCompareInfo(int culture) { }

	// RVA: 0x1D07EC8 Offset: 0x1D07EC8 VA: 0x1D07EC8
	public static CompareInfo GetCompareInfo(string name) { }

	[ComVisibleAttribute] // RVA: 0xD99B74 Offset: 0xD99B74 VA: 0xD99B74
	// RVA: 0x1D08374 Offset: 0x1D08374 VA: 0x1D08374
	public static bool IsSortable(char ch) { }

	[ComVisibleAttribute] // RVA: 0xD99B88 Offset: 0xD99B88 VA: 0xD99B88
	// RVA: 0x1D083A4 Offset: 0x1D083A4 VA: 0x1D083A4
	public static bool IsSortable(string text) { }

	[OnDeserializingAttribute] // RVA: 0xD99B9C Offset: 0xD99B9C VA: 0xD99B9C
	// RVA: 0x1D08464 Offset: 0x1D08464 VA: 0x1D08464
	private void OnDeserializing(StreamingContext ctx) { }

	// RVA: 0x1D0846C Offset: 0x1D0846C VA: 0x1D0846C
	private void OnDeserialized() { }

	[OnDeserializedAttribute] // RVA: 0xD99BAC Offset: 0xD99BAC VA: 0xD99BAC
	// RVA: 0x1D08528 Offset: 0x1D08528 VA: 0x1D08528
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializingAttribute] // RVA: 0xD99BBC Offset: 0xD99BBC VA: 0xD99BBC
	// RVA: 0x1D0852C Offset: 0x1D0852C VA: 0x1D0852C
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x1D085C4 Offset: 0x1D085C4 VA: 0x1D085C4 Slot: 4
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x1D085C8 Offset: 0x1D085C8 VA: 0x1D085C8 Slot: 5
	public virtual string get_Name() { }

	// RVA: 0x1D08650 Offset: 0x1D08650 VA: 0x1D08650
	internal static int GetNativeCompareFlags(CompareOptions options) { }

	// RVA: 0x1D0868C Offset: 0x1D0868C VA: 0x1D0868C Slot: 6
	public virtual int Compare(string string1, string string2) { }

	// RVA: 0x1D0869C Offset: 0x1D0869C VA: 0x1D0869C Slot: 7
	public virtual int Compare(string string1, string string2, CompareOptions options) { }

	// RVA: 0x1D088D0 Offset: 0x1D088D0 VA: 0x1D088D0 Slot: 8
	public virtual int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2) { }

	// RVA: 0x1D088FC Offset: 0x1D088FC VA: 0x1D088FC Slot: 9
	public virtual int Compare(string string1, int offset1, string string2, int offset2, CompareOptions options) { }

	// RVA: 0x1D08960 Offset: 0x1D08960 VA: 0x1D08960 Slot: 10
	public virtual int Compare(string string1, int offset1, string string2, int offset2) { }

	// RVA: 0x1D08970 Offset: 0x1D08970 VA: 0x1D08970 Slot: 11
	public virtual int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2, CompareOptions options) { }

	// RVA: 0x1D08C98 Offset: 0x1D08C98 VA: 0x1D08C98
	private static int CompareOrdinal(string string1, int offset1, int length1, string string2, int offset2, int length2) { }

	// RVA: 0x1D08CEC Offset: 0x1D08CEC VA: 0x1D08CEC Slot: 12
	public virtual bool IsPrefix(string source, string prefix, CompareOptions options) { }

	// RVA: 0x1D09288 Offset: 0x1D09288 VA: 0x1D09288 Slot: 13
	public virtual bool IsPrefix(string source, string prefix) { }

	// RVA: 0x1D09298 Offset: 0x1D09298 VA: 0x1D09298 Slot: 14
	public virtual bool IsSuffix(string source, string suffix, CompareOptions options) { }

	// RVA: 0x1D094C4 Offset: 0x1D094C4 VA: 0x1D094C4 Slot: 15
	public virtual bool IsSuffix(string source, string suffix) { }

	// RVA: 0x1D094D8 Offset: 0x1D094D8 VA: 0x1D094D8 Slot: 16
	public virtual int IndexOf(string source, char value) { }

	// RVA: 0x1D0958C Offset: 0x1D0958C VA: 0x1D0958C Slot: 17
	public virtual int IndexOf(string source, string value) { }

	// RVA: 0x1D09640 Offset: 0x1D09640 VA: 0x1D09640 Slot: 18
	public virtual int IndexOf(string source, char value, CompareOptions options) { }

	// RVA: 0x1D09700 Offset: 0x1D09700 VA: 0x1D09700 Slot: 19
	public virtual int IndexOf(string source, string value, CompareOptions options) { }

	// RVA: 0x1D097C0 Offset: 0x1D097C0 VA: 0x1D097C0 Slot: 20
	public virtual int IndexOf(string source, char value, int startIndex) { }

	// RVA: 0x1D09884 Offset: 0x1D09884 VA: 0x1D09884 Slot: 21
	public virtual int IndexOf(string source, string value, int startIndex) { }

	// RVA: 0x1D09948 Offset: 0x1D09948 VA: 0x1D09948 Slot: 22
	public virtual int IndexOf(string source, char value, int startIndex, CompareOptions options) { }

	// RVA: 0x1D09A10 Offset: 0x1D09A10 VA: 0x1D09A10 Slot: 23
	public virtual int IndexOf(string source, string value, int startIndex, CompareOptions options) { }

	// RVA: 0x1D09AD8 Offset: 0x1D09AD8 VA: 0x1D09AD8 Slot: 24
	public virtual int IndexOf(string source, char value, int startIndex, int count) { }

	// RVA: 0x1D09AEC Offset: 0x1D09AEC VA: 0x1D09AEC Slot: 25
	public virtual int IndexOf(string source, string value, int startIndex, int count) { }

	// RVA: 0x1D09B00 Offset: 0x1D09B00 VA: 0x1D09B00 Slot: 26
	public virtual int IndexOf(string source, char value, int startIndex, int count, CompareOptions options) { }

	// RVA: 0x1D09E10 Offset: 0x1D09E10 VA: 0x1D09E10 Slot: 27
	public virtual int IndexOf(string source, string value, int startIndex, int count, CompareOptions options) { }

	// RVA: 0x1D0A154 Offset: 0x1D0A154 VA: 0x1D0A154 Slot: 28
	public virtual int LastIndexOf(string source, char value) { }

	// RVA: 0x1D0A208 Offset: 0x1D0A208 VA: 0x1D0A208 Slot: 29
	public virtual int LastIndexOf(string source, string value) { }

	// RVA: 0x1D0A2BC Offset: 0x1D0A2BC VA: 0x1D0A2BC Slot: 30
	public virtual int LastIndexOf(string source, char value, CompareOptions options) { }

	// RVA: 0x1D0A37C Offset: 0x1D0A37C VA: 0x1D0A37C Slot: 31
	public virtual int LastIndexOf(string source, string value, CompareOptions options) { }

	// RVA: 0x1D0A43C Offset: 0x1D0A43C VA: 0x1D0A43C Slot: 32
	public virtual int LastIndexOf(string source, char value, int startIndex) { }

	// RVA: 0x1D0A454 Offset: 0x1D0A454 VA: 0x1D0A454 Slot: 33
	public virtual int LastIndexOf(string source, string value, int startIndex) { }

	// RVA: 0x1D0A46C Offset: 0x1D0A46C VA: 0x1D0A46C Slot: 34
	public virtual int LastIndexOf(string source, char value, int startIndex, CompareOptions options) { }

	// RVA: 0x1D0A484 Offset: 0x1D0A484 VA: 0x1D0A484 Slot: 35
	public virtual int LastIndexOf(string source, string value, int startIndex, CompareOptions options) { }

	// RVA: 0x1D0A49C Offset: 0x1D0A49C VA: 0x1D0A49C Slot: 36
	public virtual int LastIndexOf(string source, char value, int startIndex, int count) { }

	// RVA: 0x1D0A4B0 Offset: 0x1D0A4B0 VA: 0x1D0A4B0 Slot: 37
	public virtual int LastIndexOf(string source, string value, int startIndex, int count) { }

	// RVA: 0x1D0A4C4 Offset: 0x1D0A4C4 VA: 0x1D0A4C4 Slot: 38
	public virtual int LastIndexOf(string source, char value, int startIndex, int count, CompareOptions options) { }

	// RVA: 0x1D0A72C Offset: 0x1D0A72C VA: 0x1D0A72C Slot: 39
	public virtual int LastIndexOf(string source, string value, int startIndex, int count, CompareOptions options) { }

	// RVA: 0x1D0A9D8 Offset: 0x1D0A9D8 VA: 0x1D0A9D8 Slot: 40
	public virtual SortKey GetSortKey(string source, CompareOptions options) { }

	// RVA: 0x1D0AB00 Offset: 0x1D0AB00 VA: 0x1D0AB00 Slot: 41
	public virtual SortKey GetSortKey(string source) { }

	// RVA: 0x1D0A9DC Offset: 0x1D0A9DC VA: 0x1D0A9DC
	private SortKey CreateSortKey(string source, CompareOptions options) { }

	// RVA: 0x1D0ABDC Offset: 0x1D0ABDC VA: 0x1D0ABDC Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x1D0ACB0 Offset: 0x1D0ACB0 VA: 0x1D0ACB0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1D0ACDC Offset: 0x1D0ACDC VA: 0x1D0ACDC Slot: 42
	public virtual int GetHashCode(string source, CompareOptions options) { }

	// RVA: 0x1D0AF04 Offset: 0x1D0AF04 VA: 0x1D0AF04
	internal int GetHashCodeOfString(string source, CompareOptions options) { }

	// RVA: 0x1D0ADC8 Offset: 0x1D0ADC8 VA: 0x1D0ADC8
	internal int GetHashCodeOfString(string source, CompareOptions options, bool forceRandomizedHashing, long additionalEntropy) { }

	// RVA: 0x1D0AF0C Offset: 0x1D0AF0C VA: 0x1D0AF0C Slot: 3
	public override string ToString() { }

	// RVA: 0x1D0AF74 Offset: 0x1D0AF74 VA: 0x1D0AF74
	public int get_LCID() { }

	// RVA: 0x1D0B004 Offset: 0x1D0B004 VA: 0x1D0B004
	internal static bool get_IsLegacy20SortingBehaviorRequested() { }

	// RVA: 0x1D0B00C Offset: 0x1D0B00C VA: 0x1D0B00C
	private static uint get_InternalSortVersion() { }

	// RVA: 0x1D0B018 Offset: 0x1D0B018 VA: 0x1D0B018
	public SortVersion get_Version() { }

	// RVA: 0x1D08F1C Offset: 0x1D08F1C VA: 0x1D08F1C
	private static bool get_UseManagedCollation() { }

	// RVA: 0x1D09034 Offset: 0x1D09034 VA: 0x1D09034
	private SimpleCollator GetCollator() { }

	// RVA: 0x1D0AB08 Offset: 0x1D0AB08 VA: 0x1D0AB08
	private SortKey CreateSortKeyCore(string source, CompareOptions options) { }

	// RVA: 0x1D09D2C Offset: 0x1D09D2C VA: 0x1D09D2C
	private int internal_index_switch(string s, int sindex, int count, char c, CompareOptions opt, bool first) { }

	// RVA: 0x1D0A070 Offset: 0x1D0A070 VA: 0x1D0A070
	private int internal_index_switch(string s1, int sindex, int count, string s2, CompareOptions opt, bool first) { }

	// RVA: 0x1D08820 Offset: 0x1D08820 VA: 0x1D08820
	private int internal_compare_switch(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	// RVA: 0x1D0B1D8 Offset: 0x1D0B1D8 VA: 0x1D0B1D8
	private int internal_compare_managed(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	// RVA: 0x1D0B0D4 Offset: 0x1D0B0D4 VA: 0x1D0B0D4
	private int internal_index_managed(string s, int sindex, int count, char c, CompareOptions opt, bool first) { }

	// RVA: 0x1D0B158 Offset: 0x1D0B158 VA: 0x1D0B158
	private int internal_index_managed(string s1, int sindex, int count, string s2, CompareOptions opt, bool first) { }

	// RVA: 0x1D0B0C8 Offset: 0x1D0B0C8 VA: 0x1D0B0C8
	private void assign_sortkey(object key, string source, CompareOptions options) { }

	// RVA: 0x1D0B1D4 Offset: 0x1D0B1D4 VA: 0x1D0B1D4
	private int internal_compare(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	// RVA: 0x1D0B0CC Offset: 0x1D0B0CC VA: 0x1D0B0CC
	private int internal_index(string source, int sindex, int count, char value, CompareOptions options, bool first) { }

	// RVA: 0x1D0B150 Offset: 0x1D0B150 VA: 0x1D0B150
	private int internal_index(string source, int sindex, int count, string value, CompareOptions options, bool first) { }

	// RVA: 0x1D0B250 Offset: 0x1D0B250 VA: 0x1D0B250
	internal void .ctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90150 Offset: 0xD90150 VA: 0xD90150
[Serializable]
