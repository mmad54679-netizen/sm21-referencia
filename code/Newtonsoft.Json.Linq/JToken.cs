// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 386369-386724

public abstract class JToken : IEnumerable<JToken>, IEnumerable, IJsonLineInfo, ICloneable, IDynamicMetaObjectProvider // TypeDefIndex: 6947
{
	// Fields
	[NullableAttribute] // RVA: 0xE18FFC Offset: 0xE18FFC VA: 0xE18FFC
	private static JTokenEqualityComparer _equalityComparer; // 0x0
	[NullableAttribute] // RVA: 0xE19010 Offset: 0xE19010 VA: 0xE19010
	private JContainer _parent; // 0x10
	[NullableAttribute] // RVA: 0xE19024 Offset: 0xE19024 VA: 0xE19024
	private JToken _previous; // 0x18
	[NullableAttribute] // RVA: 0xE19038 Offset: 0xE19038 VA: 0xE19038
	private JToken _next; // 0x20
	[NullableAttribute] // RVA: 0xE1904C Offset: 0xE1904C VA: 0xE1904C
	private object _annotations; // 0x28
	private static readonly JTokenType[] BooleanTypes; // 0x8
	private static readonly JTokenType[] NumberTypes; // 0x10
	private static readonly JTokenType[] BigIntegerTypes; // 0x18
	private static readonly JTokenType[] StringTypes; // 0x20
	private static readonly JTokenType[] GuidTypes; // 0x28
	private static readonly JTokenType[] TimeSpanTypes; // 0x30
	private static readonly JTokenType[] UriTypes; // 0x38
	private static readonly JTokenType[] CharTypes; // 0x40
	private static readonly JTokenType[] DateTimeTypes; // 0x48
	private static readonly JTokenType[] BytesTypes; // 0x50

	// Properties
	[NullableAttribute] // RVA: 0xE224CC Offset: 0xE224CC VA: 0xE224CC
	public JContainer Parent { get; set; }
	public JToken Root { get; }
	public abstract JTokenType Type { get; }
	public abstract bool HasValues { get; }
	[NullableAttribute] // RVA: 0xE224E0 Offset: 0xE224E0 VA: 0xE224E0
	public JToken Next { get; set; }
	[NullableAttribute] // RVA: 0xE224F4 Offset: 0xE224F4 VA: 0xE224F4
	public JToken Previous { get; set; }
	public string Path { get; }
	[NullableAttribute] // RVA: 0xE22508 Offset: 0xE22508 VA: 0xE22508
	public virtual JToken Item { get; }
	[NullableAttribute] // RVA: 0xE2251C Offset: 0xE2251C VA: 0xE2251C
	public virtual JToken First { get; }
	[NullableAttribute] // RVA: 0xE22530 Offset: 0xE22530 VA: 0xE22530
	public virtual JToken Last { get; }
	private int Newtonsoft.Json.IJsonLineInfo.LineNumber { get; }
	private int Newtonsoft.Json.IJsonLineInfo.LinePosition { get; }

	// Methods

	[DebuggerStepThroughAttribute] // RVA: 0xE1C834 Offset: 0xE1C834 VA: 0xE1C834
	[NullableContextAttribute] // RVA: 0xE1C834 Offset: 0xE1C834 VA: 0xE1C834
	// RVA: 0x1CBCB40 Offset: 0x1CBCB40 VA: 0x1CBCB40
	public JContainer get_Parent() { }

	[NullableContextAttribute] // RVA: 0xE1C870 Offset: 0xE1C870 VA: 0xE1C870
	// RVA: 0x1CBCB48 Offset: 0x1CBCB48 VA: 0x1CBCB48
	internal void set_Parent(JContainer value) { }

	// RVA: 0x1CB5CC4 Offset: 0x1CB5CC4 VA: 0x1CB5CC4
	public JToken get_Root() { }

	// RVA: -1 Offset: -1 Slot: 11
	internal abstract JToken CloneToken();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract JTokenType get_Type();

	// RVA: -1 Offset: -1 Slot: 13
	public abstract bool get_HasValues();

	[NullableContextAttribute] // RVA: 0xE1C884 Offset: 0xE1C884 VA: 0xE1C884
	// RVA: 0x1CBCB50 Offset: 0x1CBCB50 VA: 0x1CBCB50
	public JToken get_Next() { }

	[NullableContextAttribute] // RVA: 0xE1C898 Offset: 0xE1C898 VA: 0xE1C898
	// RVA: 0x1CBCB58 Offset: 0x1CBCB58 VA: 0x1CBCB58
	internal void set_Next(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C8AC Offset: 0xE1C8AC VA: 0xE1C8AC
	// RVA: 0x1CBCB60 Offset: 0x1CBCB60 VA: 0x1CBCB60
	public JToken get_Previous() { }

	[NullableContextAttribute] // RVA: 0xE1C8C0 Offset: 0xE1C8C0 VA: 0xE1C8C0
	// RVA: 0x1CBCB68 Offset: 0x1CBCB68 VA: 0x1CBCB68
	internal void set_Previous(JToken value) { }

	// RVA: 0x1CBCB70 Offset: 0x1CBCB70 VA: 0x1CBCB70
	public string get_Path() { }

	// RVA: 0x1CB51CC Offset: 0x1CB51CC VA: 0x1CB51CC
	internal void .ctor() { }

	// RVA: 0x1CBCE10 Offset: 0x1CBCE10 VA: 0x1CBCE10 Slot: 14
	public virtual JToken get_Item(object key) { }

	[NullableContextAttribute] // RVA: 0xE1C8D4 Offset: 0xE1C8D4 VA: 0xE1C8D4
	// RVA: 0x1CBCED8 Offset: 0x1CBCED8 VA: 0x1CBCED8 Slot: 15
	public virtual JToken get_First() { }

	[NullableContextAttribute] // RVA: 0xE1C8E8 Offset: 0xE1C8E8 VA: 0xE1C8E8
	// RVA: 0x1CBCFA0 Offset: 0x1CBCFA0 VA: 0x1CBCFA0 Slot: 16
	public virtual JToken get_Last() { }

	// RVA: 0x1CBD068 Offset: 0x1CBD068 VA: 0x1CBD068 Slot: 17
	public virtual JEnumerable<JToken> Children() { }

	// RVA: 0x1CB9D08 Offset: 0x1CB9D08 VA: 0x1CB9D08
	public void Remove() { }

	// RVA: 0x1CB8030 Offset: 0x1CB8030 VA: 0x1CB8030
	public void Replace(JToken value) { }

	// RVA: -1 Offset: -1 Slot: 18
	public abstract void WriteTo(JsonWriter writer, JsonConverter[] converters);

	// RVA: 0x1CBD0D0 Offset: 0x1CBD0D0 VA: 0x1CBD0D0 Slot: 3
	public override string ToString() { }

	// RVA: 0x1CBD1AC Offset: 0x1CBD1AC VA: 0x1CBD1AC
	public string ToString(Formatting formatting, JsonConverter[] converters) { }

	// RVA: 0x1CBD370 Offset: 0x1CBD370 VA: 0x1CBD370
	private static JValue EnsureValue(JToken value) { }

	// RVA: 0x1CBD474 Offset: 0x1CBD474 VA: 0x1CBD474
	private static string GetType(JToken token) { }

	// RVA: 0x1CBD574 Offset: 0x1CBD574 VA: 0x1CBD574
	private static bool ValidateToken(JToken o, JTokenType[] validTypes, bool nullable) { }

	// RVA: 0x1CBD63C Offset: 0x1CBD63C VA: 0x1CBD63C
	public static bool op_Explicit(JToken value) { }

	// RVA: 0x1CBD888 Offset: 0x1CBD888 VA: 0x1CBD888
	public static DateTimeOffset op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C8FC Offset: 0xE1C8FC VA: 0xE1C8FC
	// RVA: 0x1CBDB08 Offset: 0x1CBDB08 VA: 0x1CBDB08
	public static Nullable<bool> op_Explicit(JToken value) { }

	// RVA: 0x1CBDD7C Offset: 0x1CBDD7C VA: 0x1CBDD7C
	public static long op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C910 Offset: 0xE1C910 VA: 0xE1C910
	// RVA: 0x1CBDF94 Offset: 0x1CBDF94 VA: 0x1CBDF94
	public static Nullable<DateTime> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C924 Offset: 0xE1C924 VA: 0xE1C924
	// RVA: 0x1CBE1C4 Offset: 0x1CBE1C4 VA: 0x1CBE1C4
	public static Nullable<DateTimeOffset> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C938 Offset: 0xE1C938 VA: 0xE1C938
	// RVA: 0x1CBE4B0 Offset: 0x1CBE4B0 VA: 0x1CBE4B0
	public static Nullable<Decimal> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C94C Offset: 0xE1C94C VA: 0xE1C94C
	// RVA: 0x1CBE70C Offset: 0x1CBE70C VA: 0x1CBE70C
	public static Nullable<double> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C960 Offset: 0xE1C960 VA: 0xE1C960
	// RVA: 0x1CBE950 Offset: 0x1CBE950 VA: 0x1CBE950
	public static Nullable<char> op_Explicit(JToken value) { }

	// RVA: 0x1CBEB90 Offset: 0x1CBEB90 VA: 0x1CBEB90
	public static int op_Explicit(JToken value) { }

	// RVA: 0x1CBEDA8 Offset: 0x1CBEDA8 VA: 0x1CBEDA8
	public static short op_Explicit(JToken value) { }

	[CLSCompliantAttribute] // RVA: 0xE1C974 Offset: 0xE1C974 VA: 0xE1C974
	// RVA: 0x1CBEFC0 Offset: 0x1CBEFC0 VA: 0x1CBEFC0
	public static ushort op_Explicit(JToken value) { }

	[CLSCompliantAttribute] // RVA: 0xE1C988 Offset: 0xE1C988 VA: 0xE1C988
	// RVA: 0x1CBF1D8 Offset: 0x1CBF1D8 VA: 0x1CBF1D8
	public static char op_Explicit(JToken value) { }

	// RVA: 0x1CBF3F0 Offset: 0x1CBF3F0 VA: 0x1CBF3F0
	public static byte op_Explicit(JToken value) { }

	[CLSCompliantAttribute] // RVA: 0xE1C99C Offset: 0xE1C99C VA: 0xE1C99C
	// RVA: 0x1CBF608 Offset: 0x1CBF608 VA: 0x1CBF608
	public static sbyte op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C9B0 Offset: 0xE1C9B0 VA: 0xE1C9B0
	// RVA: 0x1CBF820 Offset: 0x1CBF820 VA: 0x1CBF820
	public static Nullable<int> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C9C4 Offset: 0xE1C9C4 VA: 0xE1C9C4
	// RVA: 0x1CBFA60 Offset: 0x1CBFA60 VA: 0x1CBFA60
	public static Nullable<short> op_Explicit(JToken value) { }

	[CLSCompliantAttribute] // RVA: 0xE1C9D8 Offset: 0xE1C9D8 VA: 0xE1C9D8
	[NullableContextAttribute] // RVA: 0xE1C9D8 Offset: 0xE1C9D8 VA: 0xE1C9D8
	// RVA: 0x1CBFCA0 Offset: 0x1CBFCA0 VA: 0x1CBFCA0
	public static Nullable<ushort> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1CA18 Offset: 0xE1CA18 VA: 0xE1CA18
	// RVA: 0x1CBFEE0 Offset: 0x1CBFEE0 VA: 0x1CBFEE0
	public static Nullable<byte> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1CA2C Offset: 0xE1CA2C VA: 0xE1CA2C
	[CLSCompliantAttribute] // RVA: 0xE1CA2C Offset: 0xE1CA2C VA: 0xE1CA2C
	// RVA: 0x1CC0120 Offset: 0x1CC0120 VA: 0x1CC0120
	public static Nullable<sbyte> op_Explicit(JToken value) { }

	// RVA: 0x1CC0360 Offset: 0x1CC0360 VA: 0x1CC0360
	public static DateTime op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1CA6C Offset: 0xE1CA6C VA: 0xE1CA6C
	// RVA: 0x1CC0564 Offset: 0x1CC0564 VA: 0x1CC0564
	public static Nullable<long> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1CA80 Offset: 0xE1CA80 VA: 0xE1CA80
	// RVA: 0x1CC07AC Offset: 0x1CC07AC VA: 0x1CC07AC
	public static Nullable<float> op_Explicit(JToken value) { }

	// RVA: 0x1CC09E8 Offset: 0x1CC09E8 VA: 0x1CC09E8
	public static Decimal op_Explicit(JToken value) { }

	[CLSCompliantAttribute] // RVA: 0xE1CA94 Offset: 0xE1CA94 VA: 0xE1CA94
	[NullableContextAttribute] // RVA: 0xE1CA94 Offset: 0xE1CA94 VA: 0xE1CA94
	// RVA: 0x1CC0C00 Offset: 0x1CC0C00 VA: 0x1CC0C00
	public static Nullable<uint> op_Explicit(JToken value) { }

	[CLSCompliantAttribute] // RVA: 0xE1CAD4 Offset: 0xE1CAD4 VA: 0xE1CAD4
	[NullableContextAttribute] // RVA: 0xE1CAD4 Offset: 0xE1CAD4 VA: 0xE1CAD4
	// RVA: 0x1CC0E40 Offset: 0x1CC0E40 VA: 0x1CC0E40
	public static Nullable<ulong> op_Explicit(JToken value) { }

	// RVA: 0x1CC1088 Offset: 0x1CC1088 VA: 0x1CC1088
	public static double op_Explicit(JToken value) { }

	// RVA: 0x1CC12A0 Offset: 0x1CC12A0 VA: 0x1CC12A0
	public static float op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1CB14 Offset: 0xE1CB14 VA: 0xE1CB14
	// RVA: 0x1CC14B8 Offset: 0x1CC14B8 VA: 0x1CC14B8
	public static string op_Explicit(JToken value) { }

	[CLSCompliantAttribute] // RVA: 0xE1CB28 Offset: 0xE1CB28 VA: 0xE1CB28
	// RVA: 0x1CC1744 Offset: 0x1CC1744 VA: 0x1CC1744
	public static uint op_Explicit(JToken value) { }

	[CLSCompliantAttribute] // RVA: 0xE1CB3C Offset: 0xE1CB3C VA: 0xE1CB3C
	// RVA: 0x1CC195C Offset: 0x1CC195C VA: 0x1CC195C
	public static ulong op_Explicit(JToken value) { }

	// RVA: 0x1CC1B74 Offset: 0x1CC1B74 VA: 0x1CC1B74
	public static Guid op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1CB50 Offset: 0xE1CB50 VA: 0xE1CB50
	// RVA: 0x1CC1DB0 Offset: 0x1CC1DB0 VA: 0x1CC1DB0
	public static Nullable<Guid> op_Explicit(JToken value) { }

	// RVA: 0x1CC201C Offset: 0x1CC201C VA: 0x1CC201C
	public static TimeSpan op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1CB64 Offset: 0xE1CB64 VA: 0xE1CB64
	// RVA: 0x1CC2240 Offset: 0x1CC2240 VA: 0x1CC2240
	public static Nullable<TimeSpan> op_Explicit(JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1CB78 Offset: 0xE1CB78 VA: 0xE1CB78
	// RVA: 0x1CC2490 Offset: 0x1CC2490 VA: 0x1CC2490
	public static Uri op_Explicit(JToken value) { }

	// RVA: 0x1CC26AC Offset: 0x1CC26AC VA: 0x1CC26AC
	private static BigInteger ToBigInteger(JToken value) { }

	// RVA: 0x1CC2830 Offset: 0x1CC2830 VA: 0x1CC2830
	private static Nullable<BigInteger> ToBigIntegerNullable(JToken value) { }

	// RVA: 0x1CC2A00 Offset: 0x1CC2A00 VA: 0x1CC2A00
	public static JToken op_Implicit(string value) { }

	// RVA: 0x1CC2A64 Offset: 0x1CC2A64 VA: 0x1CC2A64 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1CC2B08 Offset: 0x1CC2B08 VA: 0x1CC2B08 Slot: 4
	private IEnumerator<JToken> System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JToken>.GetEnumerator() { }

	// RVA: 0x1CC2B80 Offset: 0x1CC2B80 VA: 0x1CC2B80
	public JsonReader CreateReader() { }

	// RVA: -1 Offset: -1
	public T ToObject<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175AA40 Offset: 0x175AA40 VA: 0x175AA40
	|-JToken.ToObject<JProperty>
	|-JToken.ToObject<List<FacilityLevel>>
	|-JToken.ToObject<List<MessageTemplate>>
	|-JToken.ToObject<object>
	*/

	// RVA: 0x1CC2BE4 Offset: 0x1CC2BE4 VA: 0x1CC2BE4
	public object ToObject(Type objectType) { }

	// RVA: 0x1CC37B4 Offset: 0x1CC37B4 VA: 0x1CC37B4
	public object ToObject(Type objectType, JsonSerializer jsonSerializer) { }

	// RVA: 0x1CC3908 Offset: 0x1CC3908 VA: 0x1CC3908
	public static JToken ReadFrom(JsonReader reader) { }

	// RVA: 0x1CC3970 Offset: 0x1CC3970 VA: 0x1CC3970
	public static JToken ReadFrom(JsonReader reader, JsonLoadSettings settings) { }

	[NullableContextAttribute] // RVA: 0xE1CB8C Offset: 0xE1CB8C VA: 0xE1CB8C
	// RVA: 0x1CB42E4 Offset: 0x1CB42E4 VA: 0x1CB42E4
	internal void SetLineInfo(IJsonLineInfo lineInfo, JsonLoadSettings settings) { }

	// RVA: 0x1CC3C2C Offset: 0x1CC3C2C VA: 0x1CC3C2C
	internal void SetLineInfo(int lineNumber, int linePosition) { }

	// RVA: 0x1CC3EC0 Offset: 0x1CC3EC0 VA: 0x1CC3EC0 Slot: 6
	private bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	// RVA: 0x1CC3F1C Offset: 0x1CC3F1C VA: 0x1CC3F1C Slot: 7
	private int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	// RVA: 0x1CC3F78 Offset: 0x1CC3F78 VA: 0x1CC3F78 Slot: 8
	private int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	// RVA: 0x1CC3FD4 Offset: 0x1CC3FD4 VA: 0x1CC3FD4
	public JToken SelectToken(string path) { }

	// RVA: 0x1CC3FDC Offset: 0x1CC3FDC VA: 0x1CC3FDC
	public JToken SelectToken(string path, bool errorWhenNoMatch) { }

	// RVA: 0x1CC42B8 Offset: 0x1CC42B8 VA: 0x1CC42B8 Slot: 19
	protected virtual DynamicMetaObject GetMetaObject(Expression parameter) { }

	// RVA: 0x1CC435C Offset: 0x1CC435C VA: 0x1CC435C Slot: 10
	private DynamicMetaObject System.Dynamic.IDynamicMetaObjectProvider.GetMetaObject(Expression parameter) { }

	// RVA: 0x1CC436C Offset: 0x1CC436C VA: 0x1CC436C Slot: 9
	private object System.ICloneable.Clone() { }

	// RVA: 0x1CC4378 Offset: 0x1CC4378 VA: 0x1CC4378
	public JToken DeepClone() { }

	// RVA: 0x1CC3CA8 Offset: 0x1CC3CA8 VA: 0x1CC3CA8
	public void AddAnnotation(object annotation) { }

	// RVA: -1 Offset: -1
	public T Annotation<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175A8C0 Offset: 0x175A8C0 VA: 0x175A8C0
	|-JToken.Annotation<JToken.LineInfoAnnotation>
	|-JToken.Annotation<object>
	*/

	// RVA: 0x1CC4384 Offset: 0x1CC4384 VA: 0x1CC4384
	private static void .cctor() { }
}

// Namespace: 
[NullableContextAttribute] // RVA: 0xE14B98 Offset: 0xE14B98 VA: 0xE14B98
