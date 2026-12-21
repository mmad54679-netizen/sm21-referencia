// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 205211-205634

internal abstract class XmlBaseConverter : XmlValueConverter // TypeDefIndex: 2389
{
	// Fields
	private XmlSchemaType schemaType; // 0x10
	private XmlTypeCode typeCode; // 0x18
	private Type clrTypeDefault; // 0x20
	protected static readonly Type ICollectionType; // 0x0
	protected static readonly Type IEnumerableType; // 0x8
	protected static readonly Type IListType; // 0x10
	protected static readonly Type ObjectArrayType; // 0x18
	protected static readonly Type StringArrayType; // 0x20
	protected static readonly Type XmlAtomicValueArrayType; // 0x28
	protected static readonly Type DecimalType; // 0x30
	protected static readonly Type Int32Type; // 0x38
	protected static readonly Type Int64Type; // 0x40
	protected static readonly Type StringType; // 0x48
	protected static readonly Type XmlAtomicValueType; // 0x50
	protected static readonly Type ObjectType; // 0x58
	protected static readonly Type ByteType; // 0x60
	protected static readonly Type Int16Type; // 0x68
	protected static readonly Type SByteType; // 0x70
	protected static readonly Type UInt16Type; // 0x78
	protected static readonly Type UInt32Type; // 0x80
	protected static readonly Type UInt64Type; // 0x88
	protected static readonly Type XPathItemType; // 0x90
	protected static readonly Type DoubleType; // 0x98
	protected static readonly Type SingleType; // 0xA0
	protected static readonly Type DateTimeType; // 0xA8
	protected static readonly Type DateTimeOffsetType; // 0xB0
	protected static readonly Type BooleanType; // 0xB8
	protected static readonly Type ByteArrayType; // 0xC0
	protected static readonly Type XmlQualifiedNameType; // 0xC8
	protected static readonly Type UriType; // 0xD0
	protected static readonly Type TimeSpanType; // 0xD8
	protected static readonly Type XPathNavigatorType; // 0xE0

	// Properties
	protected XmlSchemaType SchemaType { get; }
	protected XmlTypeCode TypeCode { get; }
	protected string XmlTypeName { get; }
	protected Type DefaultClrType { get; }

	// Methods

	// RVA: 0x1F1348C Offset: 0x1F1348C VA: 0x1F1348C
	protected void .ctor(XmlSchemaType schemaType) { }

	// RVA: 0x1F0E150 Offset: 0x1F0E150 VA: 0x1F0E150
	protected void .ctor(XmlTypeCode typeCode) { }

	// RVA: 0x1F13580 Offset: 0x1F13580 VA: 0x1F13580
	protected void .ctor(XmlBaseConverter converterAtomic) { }

	// RVA: 0x1F135E0 Offset: 0x1F135E0 VA: 0x1F135E0
	protected void .ctor(XmlBaseConverter converterAtomic, Type clrTypeDefault) { }

	// RVA: 0x1F13630 Offset: 0x1F13630 VA: 0x1F13630 Slot: 7
	public override bool ToBoolean(DateTime value) { }

	// RVA: 0x1F13718 Offset: 0x1F13718 VA: 0x1F13718 Slot: 6
	public override bool ToBoolean(double value) { }

	// RVA: 0x1F13810 Offset: 0x1F13810 VA: 0x1F13810 Slot: 5
	public override bool ToBoolean(int value) { }

	// RVA: 0x1F138F8 Offset: 0x1F138F8 VA: 0x1F138F8 Slot: 4
	public override bool ToBoolean(long value) { }

	// RVA: 0x1F139E0 Offset: 0x1F139E0 VA: 0x1F139E0 Slot: 8
	public override bool ToBoolean(string value) { }

	// RVA: 0x1F13AA8 Offset: 0x1F13AA8 VA: 0x1F13AA8 Slot: 9
	public override bool ToBoolean(object value) { }

	// RVA: 0x1F13B70 Offset: 0x1F13B70 VA: 0x1F13B70 Slot: 33
	public override DateTime ToDateTime(bool value) { }

	// RVA: 0x1F13C58 Offset: 0x1F13C58 VA: 0x1F13C58 Slot: 37
	public override DateTime ToDateTime(DateTimeOffset value) { }

	// RVA: 0x1F13D4C Offset: 0x1F13D4C VA: 0x1F13D4C Slot: 36
	public override DateTime ToDateTime(double value) { }

	// RVA: 0x1F13E44 Offset: 0x1F13E44 VA: 0x1F13E44 Slot: 34
	public override DateTime ToDateTime(int value) { }

	// RVA: 0x1F13F2C Offset: 0x1F13F2C VA: 0x1F13F2C Slot: 35
	public override DateTime ToDateTime(long value) { }

	// RVA: 0x1F14014 Offset: 0x1F14014 VA: 0x1F14014 Slot: 38
	public override DateTime ToDateTime(string value) { }

	// RVA: 0x1F140DC Offset: 0x1F140DC VA: 0x1F140DC Slot: 39
	public override DateTime ToDateTime(object value) { }

	// RVA: 0x1F141A4 Offset: 0x1F141A4 VA: 0x1F141A4 Slot: 40
	public override DateTimeOffset ToDateTimeOffset(DateTime value) { }

	// RVA: 0x1F14290 Offset: 0x1F14290 VA: 0x1F14290 Slot: 41
	public override DateTimeOffset ToDateTimeOffset(string value) { }

	// RVA: 0x1F1435C Offset: 0x1F1435C VA: 0x1F1435C Slot: 42
	public override DateTimeOffset ToDateTimeOffset(object value) { }

	// RVA: 0x1F14428 Offset: 0x1F14428 VA: 0x1F14428 Slot: 22
	public override Decimal ToDecimal(string value) { }

	// RVA: 0x1F144F4 Offset: 0x1F144F4 VA: 0x1F144F4 Slot: 23
	public override Decimal ToDecimal(object value) { }

	// RVA: 0x1F145C0 Offset: 0x1F145C0 VA: 0x1F145C0 Slot: 24
	public override double ToDouble(bool value) { }

	// RVA: 0x1F146A8 Offset: 0x1F146A8 VA: 0x1F146A8 Slot: 27
	public override double ToDouble(DateTime value) { }

	// RVA: 0x1F14790 Offset: 0x1F14790 VA: 0x1F14790 Slot: 25
	public override double ToDouble(int value) { }

	// RVA: 0x1F14878 Offset: 0x1F14878 VA: 0x1F14878 Slot: 26
	public override double ToDouble(long value) { }

	// RVA: 0x1F14960 Offset: 0x1F14960 VA: 0x1F14960 Slot: 28
	public override double ToDouble(string value) { }

	// RVA: 0x1F14A28 Offset: 0x1F14A28 VA: 0x1F14A28 Slot: 29
	public override double ToDouble(object value) { }

	// RVA: 0x1F14AF0 Offset: 0x1F14AF0 VA: 0x1F14AF0 Slot: 10
	public override int ToInt32(bool value) { }

	// RVA: 0x1F14BD8 Offset: 0x1F14BD8 VA: 0x1F14BD8 Slot: 13
	public override int ToInt32(DateTime value) { }

	// RVA: 0x1F14CC0 Offset: 0x1F14CC0 VA: 0x1F14CC0 Slot: 12
	public override int ToInt32(double value) { }

	// RVA: 0x1F14DB8 Offset: 0x1F14DB8 VA: 0x1F14DB8 Slot: 11
	public override int ToInt32(long value) { }

	// RVA: 0x1F14EA0 Offset: 0x1F14EA0 VA: 0x1F14EA0 Slot: 14
	public override int ToInt32(string value) { }

	// RVA: 0x1F14F68 Offset: 0x1F14F68 VA: 0x1F14F68 Slot: 15
	public override int ToInt32(object value) { }

	// RVA: 0x1F15030 Offset: 0x1F15030 VA: 0x1F15030 Slot: 16
	public override long ToInt64(bool value) { }

	// RVA: 0x1F15118 Offset: 0x1F15118 VA: 0x1F15118 Slot: 19
	public override long ToInt64(DateTime value) { }

	// RVA: 0x1F15200 Offset: 0x1F15200 VA: 0x1F15200 Slot: 18
	public override long ToInt64(double value) { }

	// RVA: 0x1F152F8 Offset: 0x1F152F8 VA: 0x1F152F8 Slot: 17
	public override long ToInt64(int value) { }

	// RVA: 0x1F153E0 Offset: 0x1F153E0 VA: 0x1F153E0 Slot: 20
	public override long ToInt64(string value) { }

	// RVA: 0x1F154A8 Offset: 0x1F154A8 VA: 0x1F154A8 Slot: 21
	public override long ToInt64(object value) { }

	// RVA: 0x1F15570 Offset: 0x1F15570 VA: 0x1F15570 Slot: 30
	public override float ToSingle(double value) { }

	// RVA: 0x1F15668 Offset: 0x1F15668 VA: 0x1F15668 Slot: 31
	public override float ToSingle(string value) { }

	// RVA: 0x1F15730 Offset: 0x1F15730 VA: 0x1F15730 Slot: 32
	public override float ToSingle(object value) { }

	// RVA: 0x1F157F8 Offset: 0x1F157F8 VA: 0x1F157F8 Slot: 43
	public override string ToString(bool value) { }

	// RVA: 0x1F158CC Offset: 0x1F158CC VA: 0x1F158CC Slot: 49
	public override string ToString(DateTime value) { }

	// RVA: 0x1F159A0 Offset: 0x1F159A0 VA: 0x1F159A0 Slot: 50
	public override string ToString(DateTimeOffset value) { }

	// RVA: 0x1F15A80 Offset: 0x1F15A80 VA: 0x1F15A80 Slot: 46
	public override string ToString(Decimal value) { }

	// RVA: 0x1F15B60 Offset: 0x1F15B60 VA: 0x1F15B60 Slot: 48
	public override string ToString(double value) { }

	// RVA: 0x1F15C44 Offset: 0x1F15C44 VA: 0x1F15C44 Slot: 44
	public override string ToString(int value) { }

	// RVA: 0x1F15D18 Offset: 0x1F15D18 VA: 0x1F15D18 Slot: 45
	public override string ToString(long value) { }

	// RVA: 0x1F15DEC Offset: 0x1F15DEC VA: 0x1F15DEC Slot: 47
	public override string ToString(float value) { }

	// RVA: 0x1F15ED0 Offset: 0x1F15ED0 VA: 0x1F15ED0 Slot: 52
	public override string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F15F88 Offset: 0x1F15F88 VA: 0x1F15F88 Slot: 51
	public override string ToString(object value) { }

	// RVA: 0x1F15F9C Offset: 0x1F15F9C VA: 0x1F15F9C Slot: 53
	public override object ChangeType(bool value, Type destinationType) { }

	// RVA: 0x1F1602C Offset: 0x1F1602C VA: 0x1F1602C Slot: 58
	public override object ChangeType(DateTime value, Type destinationType) { }

	// RVA: 0x1F160BC Offset: 0x1F160BC VA: 0x1F160BC Slot: 56
	public override object ChangeType(Decimal value, Type destinationType) { }

	// RVA: 0x1F16158 Offset: 0x1F16158 VA: 0x1F16158 Slot: 57
	public override object ChangeType(double value, Type destinationType) { }

	// RVA: 0x1F161F0 Offset: 0x1F161F0 VA: 0x1F161F0 Slot: 54
	public override object ChangeType(int value, Type destinationType) { }

	// RVA: 0x1F16280 Offset: 0x1F16280 VA: 0x1F16280 Slot: 55
	public override object ChangeType(long value, Type destinationType) { }

	// RVA: 0x1F16310 Offset: 0x1F16310 VA: 0x1F16310 Slot: 59
	public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F16320 Offset: 0x1F16320 VA: 0x1F16320 Slot: 60
	public override object ChangeType(object value, Type destinationType) { }

	// RVA: 0x1F16334 Offset: 0x1F16334 VA: 0x1F16334
	protected XmlSchemaType get_SchemaType() { }

	// RVA: 0x1F1633C Offset: 0x1F1633C VA: 0x1F1633C
	protected XmlTypeCode get_TypeCode() { }

	// RVA: 0x1F16344 Offset: 0x1F16344 VA: 0x1F16344
	protected string get_XmlTypeName() { }

	// RVA: 0x1F1651C Offset: 0x1F1651C VA: 0x1F1651C
	protected Type get_DefaultClrType() { }

	// RVA: 0x1F11C6C Offset: 0x1F11C6C VA: 0x1F11C6C
	protected static bool IsDerivedFrom(Type derivedType, Type baseType) { }

	// RVA: 0x1F11FC8 Offset: 0x1F11FC8 VA: 0x1F11FC8
	protected Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType) { }

	// RVA: 0x1F16430 Offset: 0x1F16430 VA: 0x1F16430
	protected static string QNameToString(XmlQualifiedName name) { }

	// RVA: 0x1F16524 Offset: 0x1F16524 VA: 0x1F16524 Slot: 62
	protected virtual object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F16598 Offset: 0x1F16598 VA: 0x1F16598
	protected static byte[] StringToBase64Binary(string value) { }

	// RVA: 0x1F16634 Offset: 0x1F16634 VA: 0x1F16634
	protected static DateTime StringToDate(string value) { }

	// RVA: 0x1F166C0 Offset: 0x1F166C0 VA: 0x1F166C0
	protected static DateTime StringToDateTime(string value) { }

	// RVA: 0x1F1674C Offset: 0x1F1674C VA: 0x1F1674C
	protected static TimeSpan StringToDayTimeDuration(string value) { }

	// RVA: 0x1F167B0 Offset: 0x1F167B0 VA: 0x1F167B0
	protected static TimeSpan StringToDuration(string value) { }

	// RVA: 0x1F16814 Offset: 0x1F16814 VA: 0x1F16814
	protected static DateTime StringToGDay(string value) { }

	// RVA: 0x1F168A0 Offset: 0x1F168A0 VA: 0x1F168A0
	protected static DateTime StringToGMonth(string value) { }

	// RVA: 0x1F1692C Offset: 0x1F1692C VA: 0x1F1692C
	protected static DateTime StringToGMonthDay(string value) { }

	// RVA: 0x1F169B8 Offset: 0x1F169B8 VA: 0x1F169B8
	protected static DateTime StringToGYear(string value) { }

	// RVA: 0x1F16A44 Offset: 0x1F16A44 VA: 0x1F16A44
	protected static DateTime StringToGYearMonth(string value) { }

	// RVA: 0x1F16AD0 Offset: 0x1F16AD0 VA: 0x1F16AD0
	protected static DateTimeOffset StringToDateOffset(string value) { }

	// RVA: 0x1F16B5C Offset: 0x1F16B5C VA: 0x1F16B5C
	protected static DateTimeOffset StringToDateTimeOffset(string value) { }

	// RVA: 0x1F16BE8 Offset: 0x1F16BE8 VA: 0x1F16BE8
	protected static DateTimeOffset StringToGDayOffset(string value) { }

	// RVA: 0x1F16C74 Offset: 0x1F16C74 VA: 0x1F16C74
	protected static DateTimeOffset StringToGMonthOffset(string value) { }

	// RVA: 0x1F16D00 Offset: 0x1F16D00 VA: 0x1F16D00
	protected static DateTimeOffset StringToGMonthDayOffset(string value) { }

	// RVA: 0x1F16D8C Offset: 0x1F16D8C VA: 0x1F16D8C
	protected static DateTimeOffset StringToGYearOffset(string value) { }

	// RVA: 0x1F16E18 Offset: 0x1F16E18 VA: 0x1F16E18
	protected static DateTimeOffset StringToGYearMonthOffset(string value) { }

	// RVA: 0x1F16EA4 Offset: 0x1F16EA4 VA: 0x1F16EA4
	protected static byte[] StringToHexBinary(string value) { }

	// RVA: 0x1F16FE4 Offset: 0x1F16FE4 VA: 0x1F16FE4
	protected static XmlQualifiedName StringToQName(string value, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F172A0 Offset: 0x1F172A0 VA: 0x1F172A0
	protected static DateTime StringToTime(string value) { }

	// RVA: 0x1F1732C Offset: 0x1F1732C VA: 0x1F1732C
	protected static DateTimeOffset StringToTimeOffset(string value) { }

	// RVA: 0x1F173B8 Offset: 0x1F173B8 VA: 0x1F173B8
	protected static TimeSpan StringToYearMonthDuration(string value) { }

	// RVA: 0x1F1741C Offset: 0x1F1741C VA: 0x1F1741C
	protected static string AnyUriToString(Uri value) { }

	// RVA: 0x1F17434 Offset: 0x1F17434 VA: 0x1F17434
	protected static string Base64BinaryToString(byte[] value) { }

	// RVA: 0x1F1749C Offset: 0x1F1749C VA: 0x1F1749C
	protected static string DateToString(DateTime value) { }

	// RVA: 0x1F174E4 Offset: 0x1F174E4 VA: 0x1F174E4
	protected static string DateTimeToString(DateTime value) { }

	// RVA: 0x1F1752C Offset: 0x1F1752C VA: 0x1F1752C
	protected static string DayTimeDurationToString(TimeSpan value) { }

	// RVA: 0x1F17590 Offset: 0x1F17590 VA: 0x1F17590
	protected static string DurationToString(TimeSpan value) { }

	// RVA: 0x1F175F4 Offset: 0x1F175F4 VA: 0x1F175F4
	protected static string GDayToString(DateTime value) { }

	// RVA: 0x1F1763C Offset: 0x1F1763C VA: 0x1F1763C
	protected static string GMonthToString(DateTime value) { }

	// RVA: 0x1F17684 Offset: 0x1F17684 VA: 0x1F17684
	protected static string GMonthDayToString(DateTime value) { }

	// RVA: 0x1F176CC Offset: 0x1F176CC VA: 0x1F176CC
	protected static string GYearToString(DateTime value) { }

	// RVA: 0x1F17714 Offset: 0x1F17714 VA: 0x1F17714
	protected static string GYearMonthToString(DateTime value) { }

	// RVA: 0x1F1775C Offset: 0x1F1775C VA: 0x1F1775C
	protected static string DateOffsetToString(DateTimeOffset value) { }

	// RVA: 0x1F177A8 Offset: 0x1F177A8 VA: 0x1F177A8
	protected static string DateTimeOffsetToString(DateTimeOffset value) { }

	// RVA: 0x1F177F4 Offset: 0x1F177F4 VA: 0x1F177F4
	protected static string GDayOffsetToString(DateTimeOffset value) { }

	// RVA: 0x1F17840 Offset: 0x1F17840 VA: 0x1F17840
	protected static string GMonthOffsetToString(DateTimeOffset value) { }

	// RVA: 0x1F1788C Offset: 0x1F1788C VA: 0x1F1788C
	protected static string GMonthDayOffsetToString(DateTimeOffset value) { }

	// RVA: 0x1F178D8 Offset: 0x1F178D8 VA: 0x1F178D8
	protected static string GYearOffsetToString(DateTimeOffset value) { }

	// RVA: 0x1F17924 Offset: 0x1F17924 VA: 0x1F17924
	protected static string GYearMonthOffsetToString(DateTimeOffset value) { }

	// RVA: 0x1F17970 Offset: 0x1F17970 VA: 0x1F17970
	protected static string QNameToString(XmlQualifiedName qname, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F17B80 Offset: 0x1F17B80 VA: 0x1F17B80
	protected static string TimeToString(DateTime value) { }

	// RVA: 0x1F17BC8 Offset: 0x1F17BC8 VA: 0x1F17BC8
	protected static string TimeOffsetToString(DateTimeOffset value) { }

	// RVA: 0x1F17C14 Offset: 0x1F17C14 VA: 0x1F17C14
	protected static string YearMonthDurationToString(TimeSpan value) { }

	// RVA: 0x1F17C78 Offset: 0x1F17C78 VA: 0x1F17C78
	internal static DateTime DateTimeOffsetToDateTime(DateTimeOffset value) { }

	// RVA: 0x1F17CA0 Offset: 0x1F17CA0 VA: 0x1F17CA0
	internal static int DecimalToInt32(Decimal value) { }

	// RVA: 0x1F17EA0 Offset: 0x1F17EA0 VA: 0x1F17EA0
	protected static long DecimalToInt64(Decimal value) { }

	// RVA: 0x1F180A0 Offset: 0x1F180A0 VA: 0x1F180A0
	protected static ulong DecimalToUInt64(Decimal value) { }

	// RVA: 0x1F18294 Offset: 0x1F18294 VA: 0x1F18294
	protected static byte Int32ToByte(int value) { }

	// RVA: 0x1F183DC Offset: 0x1F183DC VA: 0x1F183DC
	protected static short Int32ToInt16(int value) { }

	// RVA: 0x1F18528 Offset: 0x1F18528 VA: 0x1F18528
	protected static sbyte Int32ToSByte(int value) { }

	// RVA: 0x1F18674 Offset: 0x1F18674 VA: 0x1F18674
	protected static ushort Int32ToUInt16(int value) { }

	// RVA: 0x1F187BC Offset: 0x1F187BC VA: 0x1F187BC
	protected static int Int64ToInt32(long value) { }

	// RVA: 0x1F18908 Offset: 0x1F18908 VA: 0x1F18908
	protected static uint Int64ToUInt32(long value) { }

	// RVA: 0x1F18A50 Offset: 0x1F18A50 VA: 0x1F18A50
	protected static DateTime UntypedAtomicToDateTime(string value) { }

	// RVA: 0x1F18ADC Offset: 0x1F18ADC VA: 0x1F18ADC
	protected static DateTimeOffset UntypedAtomicToDateTimeOffset(string value) { }

	// RVA: 0x1F18B68 Offset: 0x1F18B68 VA: 0x1F18B68
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
