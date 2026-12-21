// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 383558-383704

public class JsonObjectContract : JsonContainerContract // TypeDefIndex: 6905
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE18300 Offset: 0xE18300 VA: 0xE18300
	private MemberSerialization <MemberSerialization>k__BackingField; // 0xBC
	[CompilerGeneratedAttribute] // RVA: 0xE18310 Offset: 0xE18310 VA: 0xE18310
	private Nullable<MissingMemberHandling> <MissingMemberHandling>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE18320 Offset: 0xE18320 VA: 0xE18320
	private Nullable<Required> <ItemRequired>k__BackingField; // 0xC8
	[CompilerGeneratedAttribute] // RVA: 0xE18330 Offset: 0xE18330 VA: 0xE18330
	private Nullable<NullValueHandling> <ItemNullValueHandling>k__BackingField; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xE18340 Offset: 0xE18340 VA: 0xE18340
	[NullableAttribute] // RVA: 0xE18340 Offset: 0xE18340 VA: 0xE18340
	private readonly JsonPropertyCollection <Properties>k__BackingField; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xE1837C Offset: 0xE1837C VA: 0xE1837C
	private ExtensionDataSetter <ExtensionDataSetter>k__BackingField; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xE1838C Offset: 0xE1838C VA: 0xE1838C
	private ExtensionDataGetter <ExtensionDataGetter>k__BackingField; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xE1839C Offset: 0xE1839C VA: 0xE1839C
	[NullableAttribute] // RVA: 0xE1839C Offset: 0xE1839C VA: 0xE1839C
	private Func<string, string> <ExtensionDataNameResolver>k__BackingField; // 0xF0
	internal bool ExtensionDataIsJToken; // 0xF8
	private Nullable<bool> _hasRequiredOrDefaultValueProperties; // 0xF9
	[NullableAttribute] // RVA: 0xE18420 Offset: 0xE18420 VA: 0xE18420
	private ObjectConstructor<object> _overrideCreator; // 0x100
	[NullableAttribute] // RVA: 0xE1848C Offset: 0xE1848C VA: 0xE1848C
	private ObjectConstructor<object> _parameterizedCreator; // 0x108
	private JsonPropertyCollection _creatorParameters; // 0x110
	private Type _extensionDataValueType; // 0x118

	// Properties
	public MemberSerialization MemberSerialization { get; set; }
	public Nullable<MissingMemberHandling> MissingMemberHandling { get; set; }
	public Nullable<Required> ItemRequired { get; set; }
	public Nullable<NullValueHandling> ItemNullValueHandling { get; set; }
	[NullableAttribute] // RVA: 0xE22044 Offset: 0xE22044 VA: 0xE22044
	public JsonPropertyCollection Properties { get; }
	[NullableAttribute] // RVA: 0xE22058 Offset: 0xE22058 VA: 0xE22058
	public JsonPropertyCollection CreatorParameters { get; }
	[NullableAttribute] // RVA: 0xE2206C Offset: 0xE2206C VA: 0xE2206C
	public ObjectConstructor<object> OverrideCreator { get; set; }
	[NullableAttribute] // RVA: 0xE220D8 Offset: 0xE220D8 VA: 0xE220D8
	internal ObjectConstructor<object> ParameterizedCreator { get; set; }
	public ExtensionDataSetter ExtensionDataSetter { get; set; }
	public ExtensionDataGetter ExtensionDataGetter { get; set; }
	public Type ExtensionDataValueType { set; }
	[NullableAttribute] // RVA: 0xE22144 Offset: 0xE22144 VA: 0xE22144
	public Func<string, string> ExtensionDataNameResolver { get; set; }
	internal bool HasRequiredOrDefaultValueProperties { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1BB1C Offset: 0xE1BB1C VA: 0xE1BB1C
	// RVA: 0x1E2C614 Offset: 0x1E2C614 VA: 0x1E2C614
	public MemberSerialization get_MemberSerialization() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BB2C Offset: 0xE1BB2C VA: 0xE1BB2C
	// RVA: 0x1E2C61C Offset: 0x1E2C61C VA: 0x1E2C61C
	public void set_MemberSerialization(MemberSerialization value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BB3C Offset: 0xE1BB3C VA: 0xE1BB3C
	// RVA: 0x1E2C624 Offset: 0x1E2C624 VA: 0x1E2C624
	public Nullable<MissingMemberHandling> get_MissingMemberHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BB4C Offset: 0xE1BB4C VA: 0xE1BB4C
	// RVA: 0x1E2C62C Offset: 0x1E2C62C VA: 0x1E2C62C
	public void set_MissingMemberHandling(Nullable<MissingMemberHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BB5C Offset: 0xE1BB5C VA: 0xE1BB5C
	// RVA: 0x1E2C634 Offset: 0x1E2C634 VA: 0x1E2C634
	public Nullable<Required> get_ItemRequired() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BB6C Offset: 0xE1BB6C VA: 0xE1BB6C
	// RVA: 0x1E2C63C Offset: 0x1E2C63C VA: 0x1E2C63C
	public void set_ItemRequired(Nullable<Required> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BB7C Offset: 0xE1BB7C VA: 0xE1BB7C
	// RVA: 0x1E2C644 Offset: 0x1E2C644 VA: 0x1E2C644
	public Nullable<NullValueHandling> get_ItemNullValueHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BB8C Offset: 0xE1BB8C VA: 0xE1BB8C
	// RVA: 0x1E2C64C Offset: 0x1E2C64C VA: 0x1E2C64C
	public void set_ItemNullValueHandling(Nullable<NullValueHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BB9C Offset: 0xE1BB9C VA: 0xE1BB9C
	[NullableContextAttribute] // RVA: 0xE1BB9C Offset: 0xE1BB9C VA: 0xE1BB9C
	// RVA: 0x1E2C654 Offset: 0x1E2C654 VA: 0x1E2C654
	public JsonPropertyCollection get_Properties() { }

	[NullableContextAttribute] // RVA: 0xE1BBD8 Offset: 0xE1BBD8 VA: 0xE1BBD8
	// RVA: 0x1E2C65C Offset: 0x1E2C65C VA: 0x1E2C65C
	public JsonPropertyCollection get_CreatorParameters() { }

	// RVA: 0x1E2C6D4 Offset: 0x1E2C6D4 VA: 0x1E2C6D4
	public ObjectConstructor<object> get_OverrideCreator() { }

	// RVA: 0x1E2C6DC Offset: 0x1E2C6DC VA: 0x1E2C6DC
	public void set_OverrideCreator(ObjectConstructor<object> value) { }

	// RVA: 0x1E2C6E4 Offset: 0x1E2C6E4 VA: 0x1E2C6E4
	internal ObjectConstructor<object> get_ParameterizedCreator() { }

	// RVA: 0x1E2C6EC Offset: 0x1E2C6EC VA: 0x1E2C6EC
	internal void set_ParameterizedCreator(ObjectConstructor<object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BBEC Offset: 0xE1BBEC VA: 0xE1BBEC
	// RVA: 0x1E2C6F4 Offset: 0x1E2C6F4 VA: 0x1E2C6F4
	public ExtensionDataSetter get_ExtensionDataSetter() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BBFC Offset: 0xE1BBFC VA: 0xE1BBFC
	// RVA: 0x1E2C6FC Offset: 0x1E2C6FC VA: 0x1E2C6FC
	public void set_ExtensionDataSetter(ExtensionDataSetter value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BC0C Offset: 0xE1BC0C VA: 0xE1BC0C
	// RVA: 0x1E2C704 Offset: 0x1E2C704 VA: 0x1E2C704
	public ExtensionDataGetter get_ExtensionDataGetter() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BC1C Offset: 0xE1BC1C VA: 0xE1BC1C
	// RVA: 0x1E2C70C Offset: 0x1E2C70C VA: 0x1E2C70C
	public void set_ExtensionDataGetter(ExtensionDataGetter value) { }

	// RVA: 0x1E2C714 Offset: 0x1E2C714 VA: 0x1E2C714
	public void set_ExtensionDataValueType(Type value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BC2C Offset: 0xE1BC2C VA: 0xE1BC2C
	// RVA: 0x1E2C7F4 Offset: 0x1E2C7F4 VA: 0x1E2C7F4
	public Func<string, string> get_ExtensionDataNameResolver() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BC3C Offset: 0xE1BC3C VA: 0xE1BC3C
	// RVA: 0x1E2C7FC Offset: 0x1E2C7FC VA: 0x1E2C7FC
	public void set_ExtensionDataNameResolver(Func<string, string> value) { }

	// RVA: 0x1E2C804 Offset: 0x1E2C804 VA: 0x1E2C804
	internal bool get_HasRequiredOrDefaultValueProperties() { }

	[NullableContextAttribute] // RVA: 0xE1BC4C Offset: 0xE1BC4C VA: 0xE1BC4C
	// RVA: 0x1E2CB94 Offset: 0x1E2CB94 VA: 0x1E2CB94
	public void .ctor(Type underlyingType) { }

	[NullableContextAttribute] // RVA: 0xE1BC60 Offset: 0xE1BC60 VA: 0xE1BC60
	// RVA: 0x1E2CC1C Offset: 0x1E2CC1C VA: 0x1E2CC1C
	internal object GetUninitializedObject() { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableContextAttribute] // RVA: 0xE14290 Offset: 0xE14290 VA: 0xE14290
[NullableAttribute] // RVA: 0xE14290 Offset: 0xE14290 VA: 0xE14290
