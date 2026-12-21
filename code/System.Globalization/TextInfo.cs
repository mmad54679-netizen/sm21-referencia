// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73429-73636

public class TextInfo : ICloneable, IDeserializationCallback // TypeDefIndex: 735
{
	// Fields
	[OptionalFieldAttribute] // RVA: 0xD96ADC Offset: 0xD96ADC VA: 0xD96ADC
	private string m_listSeparator; // 0x10
	[OptionalFieldAttribute] // RVA: 0xD96B14 Offset: 0xD96B14 VA: 0xD96B14
	private bool m_isReadOnly; // 0x18
	[OptionalFieldAttribute] // RVA: 0xD96B4C Offset: 0xD96B4C VA: 0xD96B4C
	private string m_cultureName; // 0x20
	private CultureData m_cultureData; // 0x28
	private string m_textInfoName; // 0x30
	private Nullable<bool> m_IsAsciiCasingSameAsInvariant; // 0x38
	internal static TextInfo s_Invariant; // 0x0
	[OptionalFieldAttribute] // RVA: 0xD96B84 Offset: 0xD96B84 VA: 0xD96B84
	private string customCultureName; // 0x40
	[OptionalFieldAttribute] // RVA: 0xD96BBC Offset: 0xD96BBC VA: 0xD96BBC
	internal int m_nDataItem; // 0x48
	[OptionalFieldAttribute] // RVA: 0xD96BF4 Offset: 0xD96BF4 VA: 0xD96BF4
	internal bool m_useUserOverride; // 0x4C
	[OptionalFieldAttribute] // RVA: 0xD96C2C Offset: 0xD96C2C VA: 0xD96C2C
	internal int m_win32LangID; // 0x50
	private const int wordSeparatorMask = 536672256;

	// Properties
	internal static TextInfo Invariant { get; }
	public virtual int ANSICodePage { get; }
	public virtual int OEMCodePage { get; }
	public virtual int MacCodePage { get; }
	public virtual int EBCDICCodePage { get; }
	[ComVisibleAttribute] // RVA: 0xD9C72C Offset: 0xD9C72C VA: 0xD9C72C
	public int LCID { get; }
	[ComVisibleAttribute] // RVA: 0xD9C740 Offset: 0xD9C740 VA: 0xD9C740
	public string CultureName { get; }
	[ComVisibleAttribute] // RVA: 0xD9C754 Offset: 0xD9C754 VA: 0xD9C754
	public bool IsReadOnly { get; }
	public virtual string ListSeparator { get; set; }
	private bool IsAsciiCasingSameAsInvariant { get; }
	[ComVisibleAttribute] // RVA: 0xD9C768 Offset: 0xD9C768 VA: 0xD9C768
	public bool IsRightToLeft { get; }

	// Methods

	// RVA: 0x2437D30 Offset: 0x2437D30 VA: 0x2437D30
	internal static TextInfo get_Invariant() { }

	// RVA: 0x2437DD8 Offset: 0x2437DD8 VA: 0x2437DD8
	internal void .ctor(CultureData cultureData) { }

	[OnDeserializingAttribute] // RVA: 0xD99D80 Offset: 0xD99D80 VA: 0xD99D80
	// RVA: 0x2437E1C Offset: 0x2437E1C VA: 0x2437E1C
	private void OnDeserializing(StreamingContext ctx) { }

	// RVA: 0x2437E24 Offset: 0x2437E24 VA: 0x2437E24
	private void OnDeserialized() { }

	[OnDeserializedAttribute] // RVA: 0xD99D90 Offset: 0xD99D90 VA: 0xD99D90
	// RVA: 0x2437F1C Offset: 0x2437F1C VA: 0x2437F1C
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializingAttribute] // RVA: 0xD99DA0 Offset: 0xD99DA0 VA: 0xD99DA0
	// RVA: 0x2437F20 Offset: 0x2437F20 VA: 0x2437F20
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x2437FB0 Offset: 0x2437FB0 VA: 0x2437FB0
	internal static int GetHashCodeOrdinalIgnoreCase(string s) { }

	// RVA: 0x2437FBC Offset: 0x2437FBC VA: 0x2437FBC
	internal static int GetHashCodeOrdinalIgnoreCase(string s, bool forceRandomizedHashing, long additionalEntropy) { }

	// RVA: 0x24380E8 Offset: 0x24380E8 VA: 0x24380E8
	internal static int CompareOrdinalIgnoreCase(string str1, string str2) { }

	// RVA: 0x24382DC Offset: 0x24382DC VA: 0x24382DC
	internal static int CompareOrdinalIgnoreCaseEx(string strA, int indexA, string strB, int indexB, int lengthA, int lengthB) { }

	// RVA: 0x24382E0 Offset: 0x24382E0 VA: 0x24382E0
	internal static int IndexOfStringOrdinalIgnoreCase(string source, string value, int startIndex, int count) { }

	// RVA: 0x2438388 Offset: 0x2438388 VA: 0x2438388
	internal static int LastIndexOfStringOrdinalIgnoreCase(string source, string value, int startIndex, int count) { }

	// RVA: 0x243841C Offset: 0x243841C VA: 0x243841C Slot: 6
	public virtual int get_ANSICodePage() { }

	// RVA: 0x2438438 Offset: 0x2438438 VA: 0x2438438 Slot: 7
	public virtual int get_OEMCodePage() { }

	// RVA: 0x2438454 Offset: 0x2438454 VA: 0x2438454 Slot: 8
	public virtual int get_MacCodePage() { }

	// RVA: 0x2438470 Offset: 0x2438470 VA: 0x2438470 Slot: 9
	public virtual int get_EBCDICCodePage() { }

	// RVA: 0x243848C Offset: 0x243848C VA: 0x243848C
	public int get_LCID() { }

	// RVA: 0x243850C Offset: 0x243850C VA: 0x243850C
	public string get_CultureName() { }

	// RVA: 0x2438514 Offset: 0x2438514 VA: 0x2438514
	public bool get_IsReadOnly() { }

	[ComVisibleAttribute] // RVA: 0xD99DB0 Offset: 0xD99DB0 VA: 0xD99DB0
	// RVA: 0x243851C Offset: 0x243851C VA: 0x243851C Slot: 10
	public virtual object Clone() { }

	[ComVisibleAttribute] // RVA: 0xD99DC4 Offset: 0xD99DC4 VA: 0xD99DC4
	// RVA: 0x24385AC Offset: 0x24385AC VA: 0x24385AC
	public static TextInfo ReadOnly(TextInfo textInfo) { }

	// RVA: 0x2438694 Offset: 0x2438694 VA: 0x2438694
	private void VerifyWritable() { }

	// RVA: 0x243872C Offset: 0x243872C VA: 0x243872C
	internal void SetReadOnlyState(bool readOnly) { }

	// RVA: 0x2438738 Offset: 0x2438738 VA: 0x2438738 Slot: 11
	public virtual string get_ListSeparator() { }

	[ComVisibleAttribute] // RVA: 0xD99DD8 Offset: 0xD99DD8 VA: 0xD99DD8
	// RVA: 0x2438764 Offset: 0x2438764 VA: 0x2438764 Slot: 12
	public virtual void set_ListSeparator(string value) { }

	// RVA: 0x243881C Offset: 0x243881C VA: 0x243881C Slot: 13
	public virtual char ToLower(char c) { }

	// RVA: 0x2438E78 Offset: 0x2438E78 VA: 0x2438E78 Slot: 14
	public virtual string ToLower(string str) { }

	// RVA: 0x2438978 Offset: 0x2438978 VA: 0x2438978
	private static char ToLowerAsciiInvariant(char c) { }

	// RVA: 0x2438FFC Offset: 0x2438FFC VA: 0x2438FFC Slot: 15
	public virtual char ToUpper(char c) { }

	// RVA: 0x2439570 Offset: 0x2439570 VA: 0x2439570 Slot: 16
	public virtual string ToUpper(string str) { }

	// RVA: 0x2439064 Offset: 0x2439064 VA: 0x2439064
	private static char ToUpperAsciiInvariant(char c) { }

	// RVA: 0x2438884 Offset: 0x2438884 VA: 0x2438884
	private static bool IsAscii(char c) { }

	// RVA: 0x2438894 Offset: 0x2438894 VA: 0x2438894
	private bool get_IsAsciiCasingSameAsInvariant() { }

	// RVA: 0x24396F4 Offset: 0x24396F4 VA: 0x24396F4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x24397A8 Offset: 0x24397A8 VA: 0x24397A8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x24397C8 Offset: 0x24397C8 VA: 0x24397C8 Slot: 3
	public override string ToString() { }

	// RVA: 0x2439828 Offset: 0x2439828 VA: 0x2439828
	public string ToTitleCase(string str) { }

	// RVA: 0x2439D40 Offset: 0x2439D40 VA: 0x2439D40
	private static int AddNonLetter(ref StringBuilder result, ref string input, int inputIndex, int charLen) { }

	// RVA: 0x2439BB0 Offset: 0x2439BB0 VA: 0x2439BB0
	private int AddTitlecaseLetter(ref StringBuilder result, ref string input, int inputIndex, int charLen) { }

	// RVA: 0x2439D24 Offset: 0x2439D24 VA: 0x2439D24
	private static bool IsWordSeparator(UnicodeCategory category) { }

	// RVA: 0x2439D08 Offset: 0x2439D08 VA: 0x2439D08
	private static bool IsLetterCategory(UnicodeCategory uc) { }

	// RVA: 0x2439DE0 Offset: 0x2439DE0 VA: 0x2439DE0
	public bool get_IsRightToLeft() { }

	// RVA: 0x2439DFC Offset: 0x2439DFC VA: 0x2439DFC Slot: 5
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x2439E00 Offset: 0x2439E00 VA: 0x2439E00
	internal int GetCaseInsensitiveHashCode(string str) { }

	// RVA: 0x2437FEC Offset: 0x2437FEC VA: 0x2437FEC
	internal int GetCaseInsensitiveHashCode(string str, bool forceRandomizedHashing, long additionalEntropy) { }

	// RVA: 0x2439E08 Offset: 0x2439E08 VA: 0x2439E08
	private int GetInvariantCaseInsensitiveHashCode(string str) { }

	// RVA: 0x2439604 Offset: 0x2439604 VA: 0x2439604
	private string ToUpperInternal(string str) { }

	// RVA: 0x2438F0C Offset: 0x2438F0C VA: 0x2438F0C
	private string ToLowerInternal(string str) { }

	// RVA: 0x2439080 Offset: 0x2439080 VA: 0x2439080
	private char ToUpperInternal(char c) { }

	// RVA: 0x2438994 Offset: 0x2438994 VA: 0x2438994
	private char ToLowerInternal(char c) { }

	// RVA: 0x2438118 Offset: 0x2438118 VA: 0x2438118
	private static int InternalCompareStringOrdinalIgnoreCase(string strA, int indexA, string strB, int indexB, int lenA, int lenB) { }

	// RVA: 0x2439F50 Offset: 0x2439F50 VA: 0x2439F50
	internal void .ctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90378 Offset: 0xD90378 VA: 0xD90378
[Serializable]
