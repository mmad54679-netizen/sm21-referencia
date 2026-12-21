// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 384708-384818

internal static class JsonTypeReflector // TypeDefIndex: 6919
{
	// Fields
	private static Nullable<bool> _fullyTrusted; // 0x0
	[NullableAttribute] // RVA: 0xE18A24 Offset: 0xE18A24 VA: 0xE18A24
	private static readonly ThreadSafeStore<Type, Func<object[], object>> CreatorCache; // 0x8
	[NullableAttribute] // RVA: 0xE18A9C Offset: 0xE18A9C VA: 0xE18A9C
	private static readonly ThreadSafeStore<Type, Type> AssociatedMetadataTypesCache; // 0x10
	[NullableAttribute] // RVA: 0xE18B10 Offset: 0xE18B10 VA: 0xE18B10
	private static ReflectionObject _metadataTypeAttributeReflectionObject; // 0x18

	// Properties
	public static bool FullyTrusted { get; }
	public static ReflectionDelegateFactory ReflectionDelegateFactory { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static T GetCachedAttribute<T>(object attributeProvider) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175B8C0 Offset: 0x175B8C0 VA: 0x175B8C0
	|-JsonTypeReflector.GetCachedAttribute<JsonContainerAttribute>
	|-JsonTypeReflector.GetCachedAttribute<JsonConverterAttribute>
	|-JsonTypeReflector.GetCachedAttribute<JsonObjectAttribute>
	|-JsonTypeReflector.GetCachedAttribute<object>
	*/

	// RVA: 0x1E3DDAC Offset: 0x1E3DDAC VA: 0x1E3DDAC
	public static bool CanTypeDescriptorConvertString(Type type, out TypeConverter typeConverter) { }

	// RVA: 0x1E40130 Offset: 0x1E40130 VA: 0x1E40130
	public static DataContractAttribute GetDataContractAttribute(Type type) { }

	// RVA: 0x1E401F4 Offset: 0x1E401F4 VA: 0x1E401F4
	public static DataMemberAttribute GetDataMemberAttribute(MemberInfo memberInfo) { }

	// RVA: 0x1E40494 Offset: 0x1E40494 VA: 0x1E40494
	public static MemberSerialization GetObjectMemberSerialization(Type objectType, bool ignoreSerializableAttribute) { }

	// RVA: 0x1E40600 Offset: 0x1E40600 VA: 0x1E40600
	public static JsonConverter GetJsonConverter(object attributeProvider) { }

	// RVA: 0x1E40710 Offset: 0x1E40710 VA: 0x1E40710
	public static JsonConverter CreateJsonConverterInstance(Type converterType, object[] args) { }

	// RVA: 0x1E407F8 Offset: 0x1E407F8 VA: 0x1E407F8
	public static NamingStrategy CreateNamingStrategyInstance(Type namingStrategyType, object[] args) { }

	// RVA: 0x1E408E0 Offset: 0x1E408E0 VA: 0x1E408E0
	public static NamingStrategy GetContainerNamingStrategy(JsonContainerAttribute containerAttribute) { }

	// RVA: 0x1E409AC Offset: 0x1E409AC VA: 0x1E409AC
	private static Func<object[], object> GetCreator(Type type) { }

	// RVA: 0x1E40AF8 Offset: 0x1E40AF8 VA: 0x1E40AF8
	private static Type GetAssociatedMetadataType(Type type) { }

	// RVA: 0x1E40B7C Offset: 0x1E40B7C VA: 0x1E40B7C
	private static Type GetAssociateMetadataTypeFromAttribute(Type type) { }

	// RVA: -1 Offset: -1
	private static T GetAttribute<T>(Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175B6F0 Offset: 0x175B6F0 VA: 0x175B6F0
	|-JsonTypeReflector.GetAttribute<object>
	*/

	// RVA: -1 Offset: -1
	private static T GetAttribute<T>(MemberInfo memberInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175B42C Offset: 0x175B42C VA: 0x175B42C
	|-JsonTypeReflector.GetAttribute<object>
	*/

	// RVA: 0x1E40DD8 Offset: 0x1E40DD8 VA: 0x1E40DD8
	public static bool IsNonSerializable(object provider) { }

	// RVA: 0x1E40580 Offset: 0x1E40580 VA: 0x1E40580
	public static bool IsSerializable(object provider) { }

	// RVA: -1 Offset: -1
	public static T GetAttribute<T>(object provider) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175B308 Offset: 0x175B308 VA: 0x175B308
	|-JsonTypeReflector.GetAttribute<JsonContainerAttribute>
	|-JsonTypeReflector.GetAttribute<JsonExtensionDataAttribute>
	|-JsonTypeReflector.GetAttribute<JsonIgnoreAttribute>
	|-JsonTypeReflector.GetAttribute<JsonPropertyAttribute>
	|-JsonTypeReflector.GetAttribute<JsonRequiredAttribute>
	|-JsonTypeReflector.GetAttribute<DefaultValueAttribute>
	|-JsonTypeReflector.GetAttribute<object>
	|-JsonTypeReflector.GetAttribute<DataMemberAttribute>
	|-JsonTypeReflector.GetAttribute<IgnoreDataMemberAttribute>
	*/

	// RVA: 0x1E2CD34 Offset: 0x1E2CD34 VA: 0x1E2CD34
	public static bool get_FullyTrusted() { }

	// RVA: 0x1E2AA98 Offset: 0x1E2AA98 VA: 0x1E2AA98
	public static ReflectionDelegateFactory get_ReflectionDelegateFactory() { }

	// RVA: 0x1E40E58 Offset: 0x1E40E58 VA: 0x1E40E58
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE14560 Offset: 0xE14560 VA: 0xE14560
