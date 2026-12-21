// namespace: System.Globalization
// kind: class
// source: dump.cs lines 72716-73028

public sealed class NumberFormatInfo : ICloneable, IFormatProvider // TypeDefIndex: 728
{
	// Fields
	private static NumberFormatInfo invariantInfo; // 0x0
	internal int[] numberGroupSizes; // 0x10
	internal int[] currencyGroupSizes; // 0x18
	internal int[] percentGroupSizes; // 0x20
	internal string positiveSign; // 0x28
	internal string negativeSign; // 0x30
	internal string numberDecimalSeparator; // 0x38
	internal string numberGroupSeparator; // 0x40
	internal string currencyGroupSeparator; // 0x48
	internal string currencyDecimalSeparator; // 0x50
	internal string currencySymbol; // 0x58
	internal string ansiCurrencySymbol; // 0x60
	internal string nanSymbol; // 0x68
	internal string positiveInfinitySymbol; // 0x70
	internal string negativeInfinitySymbol; // 0x78
	internal string percentDecimalSeparator; // 0x80
	internal string percentGroupSeparator; // 0x88
	internal string percentSymbol; // 0x90
	internal string perMilleSymbol; // 0x98
	[OptionalFieldAttribute] // RVA: 0xD968AC Offset: 0xD968AC VA: 0xD968AC
	internal string[] nativeDigits; // 0xA0
	[OptionalFieldAttribute] // RVA: 0xD968E4 Offset: 0xD968E4 VA: 0xD968E4
	internal int m_dataItem; // 0xA8
	internal int numberDecimalDigits; // 0xAC
	internal int currencyDecimalDigits; // 0xB0
	internal int currencyPositivePattern; // 0xB4
	internal int currencyNegativePattern; // 0xB8
	internal int numberNegativePattern; // 0xBC
	internal int percentPositivePattern; // 0xC0
	internal int percentNegativePattern; // 0xC4
	internal int percentDecimalDigits; // 0xC8
	[OptionalFieldAttribute] // RVA: 0xD9691C Offset: 0xD9691C VA: 0xD9691C
	internal int digitSubstitution; // 0xCC
	internal bool isReadOnly; // 0xD0
	[OptionalFieldAttribute] // RVA: 0xD96954 Offset: 0xD96954 VA: 0xD96954
	internal bool m_useUserOverride; // 0xD1
	[OptionalFieldAttribute] // RVA: 0xD9698C Offset: 0xD9698C VA: 0xD9698C
	internal bool m_isInvariant; // 0xD2
	[OptionalFieldAttribute] // RVA: 0xD969C4 Offset: 0xD969C4 VA: 0xD969C4
	internal bool validForParseAsNumber; // 0xD3
	[OptionalFieldAttribute] // RVA: 0xD969FC Offset: 0xD969FC VA: 0xD969FC
	internal bool validForParseAsCurrency; // 0xD4
	private const NumberStyles InvalidNumberStyles = -1024;

	// Properties
	public static NumberFormatInfo InvariantInfo { get; }
	public int CurrencyDecimalDigits { get; set; }
	public string CurrencyDecimalSeparator { get; set; }
	public bool IsReadOnly { get; }
	public int[] CurrencyGroupSizes { get; set; }
	public int[] NumberGroupSizes { get; set; }
	public int[] PercentGroupSizes { get; set; }
	public string CurrencyGroupSeparator { get; set; }
	public string CurrencySymbol { get; set; }
	public static NumberFormatInfo CurrentInfo { get; }
	public string NaNSymbol { get; set; }
	public int CurrencyNegativePattern { get; set; }
	public int NumberNegativePattern { get; set; }
	public int PercentPositivePattern { get; set; }
	public int PercentNegativePattern { get; set; }
	public string NegativeInfinitySymbol { get; set; }
	public string NegativeSign { get; set; }
	public int NumberDecimalDigits { get; set; }
	public string NumberDecimalSeparator { get; set; }
	public string NumberGroupSeparator { get; set; }
	public int CurrencyPositivePattern { get; set; }
	public string PositiveInfinitySymbol { get; set; }
	public string PositiveSign { get; set; }
	public int PercentDecimalDigits { get; set; }
	public string PercentDecimalSeparator { get; set; }
	public string PercentGroupSeparator { get; set; }
	public string PercentSymbol { get; set; }
	public string PerMilleSymbol { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C6C8 Offset: 0xD9C6C8 VA: 0xD9C6C8
	public string[] NativeDigits { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C6DC Offset: 0xD9C6DC VA: 0xD9C6DC
	public DigitShapes DigitSubstitution { get; set; }

	// Methods

	// RVA: 0x24303FC Offset: 0x24303FC VA: 0x24303FC
	public void .ctor() { }

	[OnSerializingAttribute] // RVA: 0xD99CB0 Offset: 0xD99CB0 VA: 0xD99CB0
	// RVA: 0x2430808 Offset: 0x2430808 VA: 0x2430808
	private void OnSerializing(StreamingContext ctx) { }

	[OnDeserializingAttribute] // RVA: 0xD99CC0 Offset: 0xD99CC0 VA: 0xD99CC0
	// RVA: 0x2430898 Offset: 0x2430898 VA: 0x2430898
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserializedAttribute] // RVA: 0xD99CD0 Offset: 0xD99CD0 VA: 0xD99CD0
	// RVA: 0x243089C Offset: 0x243089C VA: 0x243089C
	private void OnDeserialized(StreamingContext ctx) { }

	// RVA: 0x24308A0 Offset: 0x24308A0 VA: 0x24308A0
	private static void VerifyDecimalSeparator(string decSep, string propertyName) { }

	// RVA: 0x243099C Offset: 0x243099C VA: 0x243099C
	private static void VerifyGroupSeparator(string groupSep, string propertyName) { }

	// RVA: 0x2430A40 Offset: 0x2430A40 VA: 0x2430A40
	private static void VerifyNativeDigits(string[] nativeDig, string propertyName) { }

	// RVA: 0x2430CA4 Offset: 0x2430CA4 VA: 0x2430CA4
	private static void VerifyDigitSubstitution(DigitShapes digitSub, string propertyName) { }

	// RVA: 0x2430404 Offset: 0x2430404 VA: 0x2430404
	internal void .ctor(CultureData cultureData) { }

	// RVA: 0x2430D4C Offset: 0x2430D4C VA: 0x2430D4C
	private void VerifyWritable() { }

	// RVA: 0x242C5B0 Offset: 0x242C5B0 VA: 0x242C5B0
	public static NumberFormatInfo get_InvariantInfo() { }

	// RVA: 0x2430EB0 Offset: 0x2430EB0 VA: 0x2430EB0
	public static NumberFormatInfo GetInstance(IFormatProvider formatProvider) { }

	// RVA: 0x2431140 Offset: 0x2431140 VA: 0x2431140 Slot: 4
	public object Clone() { }

	// RVA: 0x24311B4 Offset: 0x24311B4 VA: 0x24311B4
	public int get_CurrencyDecimalDigits() { }

	// RVA: 0x24311BC Offset: 0x24311BC VA: 0x24311BC
	public void set_CurrencyDecimalDigits(int value) { }

	// RVA: 0x24312FC Offset: 0x24312FC VA: 0x24312FC
	public string get_CurrencyDecimalSeparator() { }

	// RVA: 0x2431304 Offset: 0x2431304 VA: 0x2431304
	public void set_CurrencyDecimalSeparator(string value) { }

	// RVA: 0x2431370 Offset: 0x2431370 VA: 0x2431370
	public bool get_IsReadOnly() { }

	// RVA: 0x2431378 Offset: 0x2431378 VA: 0x2431378
	internal static void CheckGroupSize(string propName, int[] groupSize) { }

	// RVA: 0x2431478 Offset: 0x2431478 VA: 0x2431478
	public int[] get_CurrencyGroupSizes() { }

	// RVA: 0x24314F8 Offset: 0x24314F8 VA: 0x24314F8
	public void set_CurrencyGroupSizes(int[] value) { }

	// RVA: 0x2431604 Offset: 0x2431604 VA: 0x2431604
	public int[] get_NumberGroupSizes() { }

	// RVA: 0x2431684 Offset: 0x2431684 VA: 0x2431684
	public void set_NumberGroupSizes(int[] value) { }

	// RVA: 0x2431790 Offset: 0x2431790 VA: 0x2431790
	public int[] get_PercentGroupSizes() { }

	// RVA: 0x2431810 Offset: 0x2431810 VA: 0x2431810
	public void set_PercentGroupSizes(int[] value) { }

	// RVA: 0x243191C Offset: 0x243191C VA: 0x243191C
	public string get_CurrencyGroupSeparator() { }

	// RVA: 0x2431924 Offset: 0x2431924 VA: 0x2431924
	public void set_CurrencyGroupSeparator(string value) { }

	// RVA: 0x2431990 Offset: 0x2431990 VA: 0x2431990
	public string get_CurrencySymbol() { }

	// RVA: 0x2431998 Offset: 0x2431998 VA: 0x2431998
	public void set_CurrencySymbol(string value) { }

	// RVA: 0x2431054 Offset: 0x2431054 VA: 0x2431054
	public static NumberFormatInfo get_CurrentInfo() { }

	// RVA: 0x2431A50 Offset: 0x2431A50 VA: 0x2431A50
	public string get_NaNSymbol() { }

	// RVA: 0x2431A58 Offset: 0x2431A58 VA: 0x2431A58
	public void set_NaNSymbol(string value) { }

	// RVA: 0x2431B10 Offset: 0x2431B10 VA: 0x2431B10
	public int get_CurrencyNegativePattern() { }

	// RVA: 0x2431B18 Offset: 0x2431B18 VA: 0x2431B18
	public void set_CurrencyNegativePattern(int value) { }

	// RVA: 0x2431C58 Offset: 0x2431C58 VA: 0x2431C58
	public int get_NumberNegativePattern() { }

	// RVA: 0x2431C60 Offset: 0x2431C60 VA: 0x2431C60
	public void set_NumberNegativePattern(int value) { }

	// RVA: 0x2431DA0 Offset: 0x2431DA0 VA: 0x2431DA0
	public int get_PercentPositivePattern() { }

	// RVA: 0x2431DA8 Offset: 0x2431DA8 VA: 0x2431DA8
	public void set_PercentPositivePattern(int value) { }

	// RVA: 0x2431EE8 Offset: 0x2431EE8 VA: 0x2431EE8
	public int get_PercentNegativePattern() { }

	// RVA: 0x2431EF0 Offset: 0x2431EF0 VA: 0x2431EF0
	public void set_PercentNegativePattern(int value) { }

	// RVA: 0x2432030 Offset: 0x2432030 VA: 0x2432030
	public string get_NegativeInfinitySymbol() { }

	// RVA: 0x2432038 Offset: 0x2432038 VA: 0x2432038
	public void set_NegativeInfinitySymbol(string value) { }

	// RVA: 0x24320F0 Offset: 0x24320F0 VA: 0x24320F0
	public string get_NegativeSign() { }

	// RVA: 0x24320F8 Offset: 0x24320F8 VA: 0x24320F8
	public void set_NegativeSign(string value) { }

	// RVA: 0x24321B0 Offset: 0x24321B0 VA: 0x24321B0
	public int get_NumberDecimalDigits() { }

	// RVA: 0x24321B8 Offset: 0x24321B8 VA: 0x24321B8
	public void set_NumberDecimalDigits(int value) { }

	// RVA: 0x24322F8 Offset: 0x24322F8 VA: 0x24322F8
	public string get_NumberDecimalSeparator() { }

	// RVA: 0x2432300 Offset: 0x2432300 VA: 0x2432300
	public void set_NumberDecimalSeparator(string value) { }

	// RVA: 0x243236C Offset: 0x243236C VA: 0x243236C
	public string get_NumberGroupSeparator() { }

	// RVA: 0x2432374 Offset: 0x2432374 VA: 0x2432374
	public void set_NumberGroupSeparator(string value) { }

	// RVA: 0x24323E0 Offset: 0x24323E0 VA: 0x24323E0
	public int get_CurrencyPositivePattern() { }

	// RVA: 0x24323E8 Offset: 0x24323E8 VA: 0x24323E8
	public void set_CurrencyPositivePattern(int value) { }

	// RVA: 0x2432528 Offset: 0x2432528 VA: 0x2432528
	public string get_PositiveInfinitySymbol() { }

	// RVA: 0x2432530 Offset: 0x2432530 VA: 0x2432530
	public void set_PositiveInfinitySymbol(string value) { }

	// RVA: 0x24325E8 Offset: 0x24325E8 VA: 0x24325E8
	public string get_PositiveSign() { }

	// RVA: 0x24325F0 Offset: 0x24325F0 VA: 0x24325F0
	public void set_PositiveSign(string value) { }

	// RVA: 0x24326A8 Offset: 0x24326A8 VA: 0x24326A8
	public int get_PercentDecimalDigits() { }

	// RVA: 0x24326B0 Offset: 0x24326B0 VA: 0x24326B0
	public void set_PercentDecimalDigits(int value) { }

	// RVA: 0x24327F0 Offset: 0x24327F0 VA: 0x24327F0
	public string get_PercentDecimalSeparator() { }

	// RVA: 0x24327F8 Offset: 0x24327F8 VA: 0x24327F8
	public void set_PercentDecimalSeparator(string value) { }

	// RVA: 0x2432864 Offset: 0x2432864 VA: 0x2432864
	public string get_PercentGroupSeparator() { }

	// RVA: 0x243286C Offset: 0x243286C VA: 0x243286C
	public void set_PercentGroupSeparator(string value) { }

	// RVA: 0x24328D8 Offset: 0x24328D8 VA: 0x24328D8
	public string get_PercentSymbol() { }

	// RVA: 0x24328E0 Offset: 0x24328E0 VA: 0x24328E0
	public void set_PercentSymbol(string value) { }

	// RVA: 0x2432998 Offset: 0x2432998 VA: 0x2432998
	public string get_PerMilleSymbol() { }

	// RVA: 0x24329A0 Offset: 0x24329A0 VA: 0x24329A0
	public void set_PerMilleSymbol(string value) { }

	// RVA: 0x2432A58 Offset: 0x2432A58 VA: 0x2432A58
	public string[] get_NativeDigits() { }

	// RVA: 0x2432AD8 Offset: 0x2432AD8 VA: 0x2432AD8
	public void set_NativeDigits(string[] value) { }

	// RVA: 0x2432B44 Offset: 0x2432B44 VA: 0x2432B44
	public DigitShapes get_DigitSubstitution() { }

	// RVA: 0x2432B4C Offset: 0x2432B4C VA: 0x2432B4C
	public void set_DigitSubstitution(DigitShapes value) { }

	// RVA: 0x2432BB8 Offset: 0x2432BB8 VA: 0x2432BB8 Slot: 5
	public object GetFormat(Type formatType) { }

	// RVA: 0x2430DE4 Offset: 0x2430DE4 VA: 0x2430DE4
	public static NumberFormatInfo ReadOnly(NumberFormatInfo nfi) { }

	// RVA: 0x2432C54 Offset: 0x2432C54 VA: 0x2432C54
	internal static void ValidateParseStyleInteger(NumberStyles style) { }

	// RVA: 0x2432D48 Offset: 0x2432D48 VA: 0x2432D48
	internal static void ValidateParseStyleFloatingPoint(NumberStyles style) { }
}

// Namespace: System.Globalization
[FlagsAttribute] // RVA: 0xD902EC Offset: 0xD902EC VA: 0xD902EC
[ComVisibleAttribute] // RVA: 0xD902EC Offset: 0xD902EC VA: 0xD902EC
[Serializable]
