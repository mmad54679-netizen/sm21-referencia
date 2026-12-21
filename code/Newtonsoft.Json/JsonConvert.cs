// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 376099-376223

public static class JsonConvert // TypeDefIndex: 6743
{
	// Fields
	[NullableAttribute] // RVA: 0xE15934 Offset: 0xE15934 VA: 0xE15934
	[CompilerGeneratedAttribute] // RVA: 0xE15934 Offset: 0xE15934 VA: 0xE15934
	private static Func<JsonSerializerSettings> <DefaultSettings>k__BackingField; // 0x0
	public static readonly string True; // 0x8
	public static readonly string False; // 0x10
	public static readonly string Null; // 0x18
	public static readonly string Undefined; // 0x20
	public static readonly string PositiveInfinity; // 0x28
	public static readonly string NegativeInfinity; // 0x30
	public static readonly string NaN; // 0x38

	// Properties
	[NullableAttribute] // RVA: 0xE2155C Offset: 0xE2155C VA: 0xE2155C
	public static Func<JsonSerializerSettings> DefaultSettings { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1A458 Offset: 0xE1A458 VA: 0xE1A458
	// RVA: 0x1A546A8 Offset: 0x1A546A8 VA: 0x1A546A8
	public static Func<JsonSerializerSettings> get_DefaultSettings() { }

	// RVA: 0x1A54710 Offset: 0x1A54710 VA: 0x1A54710
	public static string ToString(bool value) { }

	// RVA: 0x1A547A4 Offset: 0x1A547A4 VA: 0x1A547A4
	public static string ToString(char value) { }

	// RVA: 0x1A548A4 Offset: 0x1A548A4 VA: 0x1A548A4
	internal static string ToString(float value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	// RVA: 0x1A54AB0 Offset: 0x1A54AB0 VA: 0x1A54AB0
	private static string EnsureFloatFormat(double value, string text, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	// RVA: 0x1A54BF4 Offset: 0x1A54BF4 VA: 0x1A54BF4
	internal static string ToString(double value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	// RVA: 0x1A54994 Offset: 0x1A54994 VA: 0x1A54994
	private static string EnsureDecimalPlace(double value, string text) { }

	// RVA: 0x1A54CE0 Offset: 0x1A54CE0 VA: 0x1A54CE0
	private static string EnsureDecimalPlace(string text) { }

	// RVA: 0x1A54D64 Offset: 0x1A54D64 VA: 0x1A54D64
	public static string ToString(Decimal value) { }

	// RVA: 0x1A5483C Offset: 0x1A5483C VA: 0x1A5483C
	public static string ToString(string value) { }

	// RVA: 0x1A54E18 Offset: 0x1A54E18 VA: 0x1A54E18
	public static string ToString(string value, char delimiter) { }

	// RVA: 0x1A54E90 Offset: 0x1A54E90 VA: 0x1A54E90
	public static string ToString(string value, char delimiter, StringEscapeHandling stringEscapeHandling) { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1A468 Offset: 0xE1A468 VA: 0xE1A468
	// RVA: 0x1A54F70 Offset: 0x1A54F70 VA: 0x1A54F70
	public static string SerializeObject(object value) { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1A478 Offset: 0xE1A478 VA: 0xE1A478
	// RVA: 0x1A55068 Offset: 0x1A55068 VA: 0x1A55068
	public static string SerializeObject(object value, Formatting formatting) { }

	[NullableContextAttribute] // RVA: 0xE1A488 Offset: 0xE1A488 VA: 0xE1A488
	[DebuggerStepThroughAttribute] // RVA: 0xE1A488 Offset: 0xE1A488 VA: 0xE1A488
	// RVA: 0x1A54FDC Offset: 0x1A54FDC VA: 0x1A54FDC
	public static string SerializeObject(object value, Type type, JsonSerializerSettings settings) { }

	[NullableContextAttribute] // RVA: 0xE1A4C4 Offset: 0xE1A4C4 VA: 0xE1A4C4
	[DebuggerStepThroughAttribute] // RVA: 0xE1A4C4 Offset: 0xE1A4C4 VA: 0xE1A4C4
	// RVA: 0x1A550E0 Offset: 0x1A550E0 VA: 0x1A550E0
	public static string SerializeObject(object value, Formatting formatting, JsonSerializerSettings settings) { }

	[NullableContextAttribute] // RVA: 0xE1A500 Offset: 0xE1A500 VA: 0xE1A500
	[DebuggerStepThroughAttribute] // RVA: 0xE1A500 Offset: 0xE1A500 VA: 0xE1A500
	// RVA: 0x1A55390 Offset: 0x1A55390 VA: 0x1A55390
	public static string SerializeObject(object value, Type type, Formatting formatting, JsonSerializerSettings settings) { }

	// RVA: 0x1A55198 Offset: 0x1A55198 VA: 0x1A55198
	private static string SerializeObjectInternal(object value, Type type, JsonSerializer jsonSerializer) { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1A53C Offset: 0xE1A53C VA: 0xE1A53C
	// RVA: 0x1A55440 Offset: 0x1A55440 VA: 0x1A55440
	public static object DeserializeObject(string value) { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1A54C Offset: 0xE1A54C VA: 0xE1A54C
	// RVA: -1 Offset: -1
	public static T DeserializeObject<T>(string value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175A578 Offset: 0x175A578 VA: 0x175A578
	|-JsonConvert.DeserializeObject<CustomerData>
	|-JsonConvert.DeserializeObject<InitialSupportData>
	|-JsonConvert.DeserializeObject<MetaDataContainer>
	|-JsonConvert.DeserializeObject<List<SignedUrlPassBack>>
	|-JsonConvert.DeserializeObject<object>
	*/

	[DebuggerStepThroughAttribute] // RVA: 0xE1A55C Offset: 0xE1A55C VA: 0xE1A55C
	// RVA: -1 Offset: -1
	public static T DeserializeObject<T>(string value, JsonSerializerSettings settings) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175A5F8 Offset: 0x175A5F8 VA: 0x175A5F8
	|-JsonConvert.DeserializeObject<ClubObjectivesList>
	|-JsonConvert.DeserializeObject<ManagerTraitList>
	|-JsonConvert.DeserializeObject<NewsFeedController.InfoData>
	|-JsonConvert.DeserializeObject<List<ChallengeData>>
	|-JsonConvert.DeserializeObject<UserManagerLevels>
	|-JsonConvert.DeserializeObject<object>
	*/

	[NullableContextAttribute] // RVA: 0xE1A56C Offset: 0xE1A56C VA: 0xE1A56C
	// RVA: 0x1A554AC Offset: 0x1A554AC VA: 0x1A554AC
	public static object DeserializeObject(string value, Type type, JsonSerializerSettings settings) { }

	// RVA: 0x1A556B8 Offset: 0x1A556B8 VA: 0x1A556B8
	private static void .cctor() { }
}

// Namespace: Newtonsoft.Json
[NullableAttribute] // RVA: 0xE12C78 Offset: 0xE12C78 VA: 0xE12C78
[NullableContextAttribute] // RVA: 0xE12C78 Offset: 0xE12C78 VA: 0xE12C78
