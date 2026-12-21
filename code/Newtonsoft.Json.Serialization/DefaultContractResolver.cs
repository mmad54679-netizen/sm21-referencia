// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 382198-382425

public class DefaultContractResolver : IContractResolver // TypeDefIndex: 6869
{
	// Fields
	private static readonly IContractResolver _instance; // 0x0
	private static readonly string[] BlacklistedTypeNames; // 0x8
	private static readonly JsonConverter[] BuiltInConverters; // 0x10
	private readonly DefaultJsonNameTable _nameTable; // 0x10
	private readonly ThreadSafeStore<Type, JsonContract> _contractCache; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE172E8 Offset: 0xE172E8 VA: 0xE172E8
	private BindingFlags <DefaultMembersSearchFlags>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE172F8 Offset: 0xE172F8 VA: 0xE172F8
	private bool <SerializeCompilerGeneratedMembers>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE17308 Offset: 0xE17308 VA: 0xE17308
	private bool <IgnoreSerializableInterface>k__BackingField; // 0x25
	[CompilerGeneratedAttribute] // RVA: 0xE17318 Offset: 0xE17318 VA: 0xE17318
	private bool <IgnoreSerializableAttribute>k__BackingField; // 0x26
	[CompilerGeneratedAttribute] // RVA: 0xE17328 Offset: 0xE17328 VA: 0xE17328
	private bool <IgnoreIsSpecifiedMembers>k__BackingField; // 0x27
	[CompilerGeneratedAttribute] // RVA: 0xE17338 Offset: 0xE17338 VA: 0xE17338
	private bool <IgnoreShouldSerializeMembers>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE17348 Offset: 0xE17348 VA: 0xE17348
	[NullableAttribute] // RVA: 0xE17348 Offset: 0xE17348 VA: 0xE17348
	private NamingStrategy <NamingStrategy>k__BackingField; // 0x30

	// Properties
	internal static IContractResolver Instance { get; }
	[ObsoleteAttribute] // RVA: 0xE21C60 Offset: 0xE21C60 VA: 0xE21C60
	public BindingFlags DefaultMembersSearchFlags { get; set; }
	public bool SerializeCompilerGeneratedMembers { get; }
	public bool IgnoreSerializableInterface { get; }
	public bool IgnoreSerializableAttribute { get; set; }
	public bool IgnoreIsSpecifiedMembers { get; }
	public bool IgnoreShouldSerializeMembers { get; }
	[NullableAttribute] // RVA: 0xE21C98 Offset: 0xE21C98 VA: 0xE21C98
	public NamingStrategy NamingStrategy { get; }

	// Methods

	// RVA: 0x1AD1EB4 Offset: 0x1AD1EB4 VA: 0x1AD1EB4
	internal static IContractResolver get_Instance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B508 Offset: 0xE1B508 VA: 0xE1B508
	// RVA: 0x1AD1F1C Offset: 0x1AD1F1C VA: 0x1AD1F1C
	public BindingFlags get_DefaultMembersSearchFlags() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B518 Offset: 0xE1B518 VA: 0xE1B518
	// RVA: 0x1AD1F24 Offset: 0x1AD1F24 VA: 0x1AD1F24
	public void set_DefaultMembersSearchFlags(BindingFlags value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B528 Offset: 0xE1B528 VA: 0xE1B528
	// RVA: 0x1AD1F2C Offset: 0x1AD1F2C VA: 0x1AD1F2C
	public bool get_SerializeCompilerGeneratedMembers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B538 Offset: 0xE1B538 VA: 0xE1B538
	// RVA: 0x1AD1F34 Offset: 0x1AD1F34 VA: 0x1AD1F34
	public bool get_IgnoreSerializableInterface() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B548 Offset: 0xE1B548 VA: 0xE1B548
	// RVA: 0x1AD1F3C Offset: 0x1AD1F3C VA: 0x1AD1F3C
	public bool get_IgnoreSerializableAttribute() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B558 Offset: 0xE1B558 VA: 0xE1B558
	// RVA: 0x1AD1F44 Offset: 0x1AD1F44 VA: 0x1AD1F44
	public void set_IgnoreSerializableAttribute(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B568 Offset: 0xE1B568 VA: 0xE1B568
	// RVA: 0x1AD1F50 Offset: 0x1AD1F50 VA: 0x1AD1F50
	public bool get_IgnoreIsSpecifiedMembers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B578 Offset: 0xE1B578 VA: 0xE1B578
	// RVA: 0x1AD1F58 Offset: 0x1AD1F58 VA: 0x1AD1F58
	public bool get_IgnoreShouldSerializeMembers() { }

	[NullableContextAttribute] // RVA: 0xE1B588 Offset: 0xE1B588 VA: 0xE1B588
	[CompilerGeneratedAttribute] // RVA: 0xE1B588 Offset: 0xE1B588 VA: 0xE1B588
	// RVA: 0x1AD1F60 Offset: 0x1AD1F60 VA: 0x1AD1F60
	public NamingStrategy get_NamingStrategy() { }

	// RVA: 0x1AD1F68 Offset: 0x1AD1F68 VA: 0x1AD1F68
	public void .ctor() { }

	// RVA: 0x1AD2050 Offset: 0x1AD2050 VA: 0x1AD2050 Slot: 5
	public virtual JsonContract ResolveContract(Type type) { }

	// RVA: 0x1AD20D0 Offset: 0x1AD20D0 VA: 0x1AD20D0
	private static bool FilterMembers(MemberInfo member) { }

	// RVA: 0x1AD2228 Offset: 0x1AD2228 VA: 0x1AD2228 Slot: 6
	protected virtual List<MemberInfo> GetSerializableMembers(Type objectType) { }

	// RVA: 0x1AD2CA8 Offset: 0x1AD2CA8 VA: 0x1AD2CA8
	private bool ShouldSerializeEntityMember(MemberInfo memberInfo) { }

	// RVA: 0x1AD2DA0 Offset: 0x1AD2DA0 VA: 0x1AD2DA0 Slot: 7
	protected virtual JsonObjectContract CreateObjectContract(Type objectType) { }

	// RVA: 0x1AD46DC Offset: 0x1AD46DC VA: 0x1AD46DC
	private static void ThrowUnableToSerializeError(object o, StreamingContext context) { }

	// RVA: 0x1AD3D5C Offset: 0x1AD3D5C VA: 0x1AD3D5C
	private MemberInfo GetExtensionDataMemberForType(Type type) { }

	// RVA: 0x1AD3F08 Offset: 0x1AD3F08 VA: 0x1AD3F08
	private static void SetExtensionDataDelegates(JsonObjectContract contract, MemberInfo member) { }

	// RVA: 0x1AD357C Offset: 0x1AD357C VA: 0x1AD357C
	private ConstructorInfo GetAttributeConstructor(Type objectType) { }

	// RVA: 0x1AD3A88 Offset: 0x1AD3A88 VA: 0x1AD3A88
	private ConstructorInfo GetImmutableConstructor(Type objectType, JsonPropertyCollection memberProperties) { }

	// RVA: 0x1AD3A3C Offset: 0x1AD3A3C VA: 0x1AD3A3C
	private ConstructorInfo GetParameterizedConstructor(Type objectType) { }

	// RVA: 0x1AD49D8 Offset: 0x1AD49D8 VA: 0x1AD49D8 Slot: 8
	protected virtual IList<JsonProperty> CreateConstructorParameters(ConstructorInfo constructor, JsonPropertyCollection memberProperties) { }

	// RVA: 0x1AD4920 Offset: 0x1AD4920 VA: 0x1AD4920
	private JsonProperty MatchProperty(JsonPropertyCollection properties, string name, Type type) { }

	// RVA: 0x1AD4B6C Offset: 0x1AD4B6C VA: 0x1AD4B6C Slot: 9
	protected virtual JsonProperty CreatePropertyFromConstructorParameter(JsonProperty matchingMemberProperty, ParameterInfo parameterInfo) { }

	// RVA: 0x1AD5430 Offset: 0x1AD5430 VA: 0x1AD5430 Slot: 10
	protected virtual JsonConverter ResolveContractConverter(Type objectType) { }

	// RVA: 0x1AD5498 Offset: 0x1AD5498 VA: 0x1AD5498
	private Func<object> GetDefaultCreator(Type createdType) { }

	// RVA: 0x1AD3338 Offset: 0x1AD3338 VA: 0x1AD3338
	private void InitializeContract(JsonContract contract) { }

	// RVA: 0x1AD553C Offset: 0x1AD553C VA: 0x1AD553C
	private void ResolveCallbackMethods(JsonContract contract, Type t) { }

	// RVA: 0x1AD5698 Offset: 0x1AD5698 VA: 0x1AD5698
	private void GetCallbackMethodsForType(Type type, out List<SerializationCallback> onSerializing, out List<SerializationCallback> onSerialized, out List<SerializationCallback> onDeserializing, out List<SerializationCallback> onDeserialized, out List<SerializationErrorCallback> onError) { }

	// RVA: 0x1AD66CC Offset: 0x1AD66CC VA: 0x1AD66CC
	private static bool IsConcurrentOrObservableCollection(Type t) { }

	// RVA: 0x1AD5ECC Offset: 0x1AD5ECC VA: 0x1AD5ECC
	private static bool ShouldSkipDeserialized(Type t) { }

	// RVA: 0x1AD5E00 Offset: 0x1AD5E00 VA: 0x1AD5E00
	private static bool ShouldSkipSerializing(Type t) { }

	// RVA: 0x1AD47AC Offset: 0x1AD47AC VA: 0x1AD47AC
	private List<Type> GetClassHierarchyForType(Type type) { }

	// RVA: 0x1AD67E8 Offset: 0x1AD67E8 VA: 0x1AD67E8 Slot: 11
	protected virtual JsonDictionaryContract CreateDictionaryContract(Type objectType) { }

	// RVA: 0x1AD6D1C Offset: 0x1AD6D1C VA: 0x1AD6D1C Slot: 12
	protected virtual JsonArrayContract CreateArrayContract(Type objectType) { }

	// RVA: 0x1AD7EB0 Offset: 0x1AD7EB0 VA: 0x1AD7EB0 Slot: 13
	protected virtual JsonPrimitiveContract CreatePrimitiveContract(Type objectType) { }

	// RVA: 0x1AD7F2C Offset: 0x1AD7F2C VA: 0x1AD7F2C Slot: 14
	protected virtual JsonLinqContract CreateLinqContract(Type objectType) { }

	// RVA: 0x1AD7FA8 Offset: 0x1AD7FA8 VA: 0x1AD7FA8 Slot: 15
	protected virtual JsonISerializableContract CreateISerializableContract(Type objectType) { }

	// RVA: 0x1AD81AC Offset: 0x1AD81AC VA: 0x1AD81AC Slot: 16
	protected virtual JsonDynamicContract CreateDynamicContract(Type objectType) { }

	// RVA: 0x1AD83A4 Offset: 0x1AD83A4 VA: 0x1AD83A4 Slot: 17
	protected virtual JsonStringContract CreateStringContract(Type objectType) { }

	// RVA: 0x1AD8420 Offset: 0x1AD8420 VA: 0x1AD8420 Slot: 18
	protected virtual JsonContract CreateContract(Type objectType) { }

	// RVA: 0x1AD8818 Offset: 0x1AD8818 VA: 0x1AD8818
	internal static bool IsJsonPrimitiveType(Type t) { }

	// RVA: 0x1AD89B4 Offset: 0x1AD89B4 VA: 0x1AD89B4
	internal static bool IsIConvertible(Type t) { }

	// RVA: 0x1AD888C Offset: 0x1AD888C VA: 0x1AD888C
	internal static bool CanConvertToString(Type type) { }

	// RVA: 0x1AD5F98 Offset: 0x1AD5F98 VA: 0x1AD5F98
	private static bool IsValidCallback(MethodInfo method, ParameterInfo[] parameters, Type attributeType, MethodInfo currentCallback, ref Type prevAttributeType) { }

	// RVA: 0x1AD8B34 Offset: 0x1AD8B34 VA: 0x1AD8B34
	internal static string GetClrTypeFullName(Type type) { }

	// RVA: 0x1AD8C3C Offset: 0x1AD8C3C VA: 0x1AD8C3C Slot: 19
	protected virtual IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization) { }

	// RVA: 0x1AD8FD4 Offset: 0x1AD8FD4 VA: 0x1AD8FD4 Slot: 20
	internal virtual DefaultJsonNameTable GetNameTable() { }

	// RVA: 0x1AD8FDC Offset: 0x1AD8FDC VA: 0x1AD8FDC Slot: 21
	protected virtual IValueProvider CreateMemberValueProvider(MemberInfo member) { }

	// RVA: 0x1AD9040 Offset: 0x1AD9040 VA: 0x1AD9040 Slot: 22
	protected virtual JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization) { }

	// RVA: 0x1AD4DA4 Offset: 0x1AD4DA4 VA: 0x1AD4DA4
	private void SetPropertySettingsFromAttributes(JsonProperty property, object attributeProvider, string name, Type declaringType, MemberSerialization memberSerialization, out bool allowNonPublicAccess) { }

	// RVA: 0x1AD923C Offset: 0x1AD923C VA: 0x1AD923C
	private Predicate<object> CreateShouldSerializeTest(MemberInfo member) { }

	// RVA: 0x1AD945C Offset: 0x1AD945C VA: 0x1AD945C
	private void SetIsSpecifiedActions(JsonProperty property, MemberInfo member, bool allowNonPublicAccess) { }

	// RVA: 0x1AD972C Offset: 0x1AD972C VA: 0x1AD972C Slot: 23
	protected virtual string ResolvePropertyName(string propertyName) { }

	// RVA: 0x1AD974C Offset: 0x1AD974C VA: 0x1AD974C Slot: 24
	protected virtual string ResolveExtensionDataName(string extensionDataName) { }

	// RVA: 0x1AD9768 Offset: 0x1AD9768 VA: 0x1AD9768 Slot: 25
	protected virtual string ResolveDictionaryKey(string dictionaryKey) { }

	// RVA: 0x1AD9794 Offset: 0x1AD9794 VA: 0x1AD9794
	public string GetResolvedPropertyName(string propertyName) { }

	// RVA: 0x1AD97A4 Offset: 0x1AD97A4 VA: 0x1AD97A4
	private static void .cctor() { }
}

// Namespace: 
[NullableContextAttribute] // RVA: 0xE13E94 Offset: 0xE13E94 VA: 0xE13E94
