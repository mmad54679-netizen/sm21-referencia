// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 386978-387130

public class JValue : JToken, IEquatable<JValue>, IFormattable, IComparable, IComparable<JValue>, IConvertible // TypeDefIndex: 6953
{
	// Fields
	private JTokenType _valueType; // 0x30
	[NullableAttribute] // RVA: 0xE1909C Offset: 0xE1909C VA: 0xE1909C
	private object _value; // 0x38

	// Properties
	public override bool HasValues { get; }
	public override JTokenType Type { get; }
	[NullableAttribute] // RVA: 0xE22558 Offset: 0xE22558 VA: 0xE22558
	public object Value { get; }

	// Methods

	[NullableContextAttribute] // RVA: 0xE1CC68 Offset: 0xE1CC68 VA: 0xE1CC68
	// RVA: 0x1AC6894 Offset: 0x1AC6894 VA: 0x1AC6894
	internal void .ctor(object value, JTokenType type) { }

	// RVA: 0x1AC6918 Offset: 0x1AC6918 VA: 0x1AC6918
	public void .ctor(JValue other) { }

	[NullableContextAttribute] // RVA: 0xE1CC7C Offset: 0xE1CC7C VA: 0xE1CC7C
	// RVA: 0x1AC69AC Offset: 0x1AC69AC VA: 0x1AC69AC
	public void .ctor(string value) { }

	[NullableContextAttribute] // RVA: 0xE1CC90 Offset: 0xE1CC90 VA: 0xE1CC90
	// RVA: 0x1AC590C Offset: 0x1AC590C VA: 0x1AC590C
	public void .ctor(object value) { }

	// RVA: 0x1AC6D70 Offset: 0x1AC6D70 VA: 0x1AC6D70 Slot: 13
	public override bool get_HasValues() { }

	// RVA: 0x1AC6D78 Offset: 0x1AC6D78 VA: 0x1AC6D78
	private static int CompareBigInteger(BigInteger i1, object i2) { }

	[NullableContextAttribute] // RVA: 0xE1CCA4 Offset: 0xE1CCA4 VA: 0xE1CCA4
	// RVA: 0x1AC6FC0 Offset: 0x1AC6FC0 VA: 0x1AC6FC0
	internal static int Compare(JTokenType valueType, object objA, object objB) { }

	// RVA: 0x1AC7938 Offset: 0x1AC7938 VA: 0x1AC7938
	private static int CompareFloat(object objA, object objB) { }

	// RVA: 0x1AC7A40 Offset: 0x1AC7A40 VA: 0x1AC7A40 Slot: 11
	internal override JToken CloneToken() { }

	// RVA: 0x1AC5BEC Offset: 0x1AC5BEC VA: 0x1AC5BEC
	public static JValue CreateComment(string value) { }

	// RVA: 0x1AC59D8 Offset: 0x1AC59D8 VA: 0x1AC59D8
	public static JValue CreateNull() { }

	// RVA: 0x1AC7AA0 Offset: 0x1AC7AA0 VA: 0x1AC7AA0
	public static JValue CreateUndefined() { }

	[NullableContextAttribute] // RVA: 0xE1CCB8 Offset: 0xE1CCB8 VA: 0xE1CCB8
	// RVA: 0x1AC69B4 Offset: 0x1AC69B4 VA: 0x1AC69B4
	private static JTokenType GetValueType(Nullable<JTokenType> current, object value) { }

	// RVA: 0x1AC7B00 Offset: 0x1AC7B00 VA: 0x1AC7B00
	private static JTokenType GetStringValueType(Nullable<JTokenType> current) { }

	// RVA: 0x1AC7B74 Offset: 0x1AC7B74 VA: 0x1AC7B74 Slot: 12
	public override JTokenType get_Type() { }

	[NullableContextAttribute] // RVA: 0xE1CCCC Offset: 0xE1CCCC VA: 0xE1CCCC
	// RVA: 0x1AC7B7C Offset: 0x1AC7B7C VA: 0x1AC7B7C
	public object get_Value() { }

	// RVA: 0x1AC7B84 Offset: 0x1AC7B84 VA: 0x1AC7B84 Slot: 18
	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	// RVA: 0x1AC8308 Offset: 0x1AC8308 VA: 0x1AC8308
	private static bool ValuesEquals(JValue v1, JValue v2) { }

	// RVA: 0x1AC8368 Offset: 0x1AC8368 VA: 0x1AC8368 Slot: 20
	public bool Equals(JValue other) { }

	// RVA: 0x1AC8378 Offset: 0x1AC8378 VA: 0x1AC8378 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1AC8418 Offset: 0x1AC8418 VA: 0x1AC8418 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1AC8430 Offset: 0x1AC8430 VA: 0x1AC8430 Slot: 3
	public override string ToString() { }

	// RVA: 0x1AC84A0 Offset: 0x1AC84A0 VA: 0x1AC84A0 Slot: 39
	public string ToString(IFormatProvider formatProvider) { }

	// RVA: 0x1AC84AC Offset: 0x1AC84AC VA: 0x1AC84AC Slot: 21
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x1AC85D8 Offset: 0x1AC85D8 VA: 0x1AC85D8 Slot: 19
	protected override DynamicMetaObject GetMetaObject(Expression parameter) { }

	// RVA: 0x1AC86C0 Offset: 0x1AC86C0 VA: 0x1AC86C0 Slot: 22
	private int System.IComparable.CompareTo(object obj) { }

	// RVA: 0x1AC8780 Offset: 0x1AC8780 VA: 0x1AC8780 Slot: 23
	public int CompareTo(JValue obj) { }

	// RVA: 0x1AC87B0 Offset: 0x1AC87B0 VA: 0x1AC87B0 Slot: 24
	private TypeCode System.IConvertible.GetTypeCode() { }

	// RVA: 0x1AC887C Offset: 0x1AC887C VA: 0x1AC887C Slot: 25
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x1AC88E4 Offset: 0x1AC88E4 VA: 0x1AC88E4 Slot: 26
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x1AC894C Offset: 0x1AC894C VA: 0x1AC894C Slot: 27
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x1AC89B4 Offset: 0x1AC89B4 VA: 0x1AC89B4 Slot: 28
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x1AC8A1C Offset: 0x1AC8A1C VA: 0x1AC8A1C Slot: 29
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x1AC8A84 Offset: 0x1AC8A84 VA: 0x1AC8A84 Slot: 30
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x1AC8AEC Offset: 0x1AC8AEC VA: 0x1AC8AEC Slot: 31
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x1AC8B54 Offset: 0x1AC8B54 VA: 0x1AC8B54 Slot: 32
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x1AC8BBC Offset: 0x1AC8BBC VA: 0x1AC8BBC Slot: 33
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x1AC8C24 Offset: 0x1AC8C24 VA: 0x1AC8C24 Slot: 34
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x1AC8C8C Offset: 0x1AC8C8C VA: 0x1AC8C8C Slot: 35
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x1AC8CF4 Offset: 0x1AC8CF4 VA: 0x1AC8CF4 Slot: 36
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x1AC8D5C Offset: 0x1AC8D5C VA: 0x1AC8D5C Slot: 37
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x1AC8DC4 Offset: 0x1AC8DC4 VA: 0x1AC8DC4 Slot: 38
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x1AC8E2C Offset: 0x1AC8E2C VA: 0x1AC8E2C Slot: 40
	private object System.IConvertible.ToType(Type conversionType, IFormatProvider provider) { }
}

// Namespace: 
[NullableAttribute] // RVA: 0xE14CAC Offset: 0xE14CAC VA: 0xE14CAC
