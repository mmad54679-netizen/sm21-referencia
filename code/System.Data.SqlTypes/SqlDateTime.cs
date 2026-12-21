// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 329466-329591

public struct SqlDateTime : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5449
{
	// Fields
	private bool m_fNotNull; // 0x0
	private int m_day; // 0x4
	private int m_time; // 0x8
	private static readonly double s_SQLTicksPerMillisecond; // 0x0
	public static readonly int SQLTicksPerSecond; // 0x8
	public static readonly int SQLTicksPerMinute; // 0xC
	public static readonly int SQLTicksPerHour; // 0x10
	private static readonly int s_SQLTicksPerDay; // 0x14
	private static readonly long s_ticksPerSecond; // 0x18
	private static readonly DateTime s_SQLBaseDate; // 0x20
	private static readonly long s_SQLBaseDateTicks; // 0x28
	private static readonly int s_minYear; // 0x30
	private static readonly int s_maxYear; // 0x34
	private static readonly int s_minDay; // 0x38
	private static readonly int s_maxDay; // 0x3C
	private static readonly int s_minTime; // 0x40
	private static readonly int s_maxTime; // 0x44
	private static readonly int s_dayBase; // 0x48
	private static readonly int[] s_daysToMonth365; // 0x50
	private static readonly int[] s_daysToMonth366; // 0x58
	private static readonly DateTime s_minDateTime; // 0x60
	private static readonly DateTime s_maxDateTime; // 0x68
	private static readonly TimeSpan s_minTimeSpan; // 0x70
	private static readonly TimeSpan s_maxTimeSpan; // 0x78
	private static readonly string s_ISO8601_DateTimeFormat; // 0x80
	private static readonly string[] s_dateTimeFormats; // 0x88
	public static readonly SqlDateTime MinValue; // 0x90
	public static readonly SqlDateTime MaxValue; // 0x9C
	public static readonly SqlDateTime Null; // 0xA8

	// Properties
	public bool IsNull { get; }
	public DateTime Value { get; }
	public int DayTicks { get; }
	public int TimeTicks { get; }

	// Methods

	// RVA: 0xF407A4 Offset: 0xF407A4 VA: 0xF407A4
	private void .ctor(bool fNull) { }

	// RVA: 0xF407B0 Offset: 0xF407B0 VA: 0xF407B0
	public void .ctor(DateTime value) { }

	// RVA: 0xF407B8 Offset: 0xF407B8 VA: 0xF407B8
	public void .ctor(int dayTicks, int timeTicks) { }

	// RVA: 0xF407C0 Offset: 0xF407C0 VA: 0xF407C0 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0x1B78E1C Offset: 0x1B78E1C VA: 0x1B78E1C
	private static TimeSpan ToTimeSpan(SqlDateTime value) { }

	// RVA: 0x1B78EC4 Offset: 0x1B78EC4 VA: 0x1B78EC4
	private static DateTime ToDateTime(SqlDateTime value) { }

	// RVA: 0x1B78F60 Offset: 0x1B78F60 VA: 0x1B78F60
	private static SqlDateTime FromTimeSpan(TimeSpan value) { }

	// RVA: 0x1B78BCC Offset: 0x1B78BCC VA: 0x1B78BCC
	private static SqlDateTime FromDateTime(DateTime value) { }

	// RVA: 0xF407D0 Offset: 0xF407D0 VA: 0xF407D0
	public DateTime get_Value() { }

	// RVA: 0xF407D8 Offset: 0xF407D8 VA: 0xF407D8
	public int get_DayTicks() { }

	// RVA: 0xF407E0 Offset: 0xF407E0 VA: 0xF407E0
	public int get_TimeTicks() { }

	// RVA: 0x1B79300 Offset: 0x1B79300 VA: 0x1B79300
	public static SqlDateTime op_Implicit(DateTime value) { }

	// RVA: 0xF407E8 Offset: 0xF407E8 VA: 0xF407E8 Slot: 3
	public override string ToString() { }

	// RVA: 0x1B79404 Offset: 0x1B79404 VA: 0x1B79404
	public static SqlBoolean op_Equality(SqlDateTime x, SqlDateTime y) { }

	// RVA: 0x1B794BC Offset: 0x1B794BC VA: 0x1B794BC
	public static SqlBoolean op_LessThan(SqlDateTime x, SqlDateTime y) { }

	// RVA: 0x1B79580 Offset: 0x1B79580 VA: 0x1B79580
	public static SqlBoolean op_GreaterThan(SqlDateTime x, SqlDateTime y) { }

	// RVA: 0x1B79644 Offset: 0x1B79644 VA: 0x1B79644
	public static SqlBoolean LessThan(SqlDateTime x, SqlDateTime y) { }

	// RVA: 0x1B796D8 Offset: 0x1B796D8 VA: 0x1B796D8
	public static SqlBoolean GreaterThan(SqlDateTime x, SqlDateTime y) { }

	// RVA: 0xF407F0 Offset: 0xF407F0 VA: 0xF407F0 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF407F8 Offset: 0xF407F8 VA: 0xF407F8
	public int CompareTo(SqlDateTime value) { }

	// RVA: 0xF40804 Offset: 0xF40804 VA: 0xF40804 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF4080C Offset: 0xF4080C VA: 0xF4080C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF40814 Offset: 0xF40814 VA: 0xF40814 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF4081C Offset: 0xF4081C VA: 0xF4081C Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF40824 Offset: 0xF40824 VA: 0xF40824 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1B79E14 Offset: 0x1B79E14 VA: 0x1B79E14
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1B79E88 Offset: 0x1B79E88 VA: 0x1B79E88
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8EAC Offset: 0xDF8EAC VA: 0xDF8EAC
[Serializable]
