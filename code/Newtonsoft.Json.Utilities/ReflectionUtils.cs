// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 381447-381618

internal static class ReflectionUtils // TypeDefIndex: 6852
{
	// Fields
	public static readonly Type[] EmptyTypes; // 0x0

	// Methods

	// RVA: 0x201ABC0 Offset: 0x201ABC0 VA: 0x201ABC0
	private static void .cctor() { }

	[ExtensionAttribute] // RVA: 0xE1B148 Offset: 0xE1B148 VA: 0xE1B148
	// RVA: 0x201AC3C Offset: 0x201AC3C VA: 0x201AC3C
	public static bool IsVirtual(PropertyInfo propertyInfo) { }

	[ExtensionAttribute] // RVA: 0xE1B158 Offset: 0xE1B158 VA: 0xE1B158
	// RVA: 0x201AD28 Offset: 0x201AD28 VA: 0x201AD28
	public static MethodInfo GetBaseDefinition(PropertyInfo propertyInfo) { }

	// RVA: 0x201ADF8 Offset: 0x201ADF8 VA: 0x201ADF8
	public static bool IsPublic(PropertyInfo property) { }

	[NullableContextAttribute] // RVA: 0xE1B168 Offset: 0xE1B168 VA: 0xE1B168
	// RVA: 0x200D774 Offset: 0x200D774 VA: 0x200D774
	public static Type GetObjectType(object v) { }

	// RVA: 0x201AE8C Offset: 0x201AE8C VA: 0x201AE8C
	public static string GetTypeName(Type t, TypeNameAssemblyFormatHandling assemblyFormat, ISerializationBinder binder) { }

	// RVA: 0x201AF78 Offset: 0x201AF78 VA: 0x201AF78
	private static string GetFullyQualifiedTypeName(Type t, ISerializationBinder binder) { }

	// RVA: 0x201B0B0 Offset: 0x201B0B0 VA: 0x201B0B0
	private static string RemoveAssemblyDetails(string fullyQualifiedTypeName) { }

	// RVA: 0x201A338 Offset: 0x201A338 VA: 0x201A338
	public static bool HasDefaultConstructor(Type t, bool nonPublic) { }

	// RVA: 0x201B318 Offset: 0x201B318 VA: 0x201B318
	public static ConstructorInfo GetDefaultConstructor(Type t) { }

	// RVA: 0x201B1F0 Offset: 0x201B1F0 VA: 0x201B1F0
	public static ConstructorInfo GetDefaultConstructor(Type t, bool nonPublic) { }

	// RVA: 0x200D348 Offset: 0x200D348 VA: 0x200D348
	public static bool IsNullable(Type t) { }

	// RVA: 0x200BA48 Offset: 0x200BA48 VA: 0x200BA48
	public static bool IsNullableType(Type t) { }

	// RVA: 0x201B380 Offset: 0x201B380 VA: 0x201B380
	public static Type EnsureNotNullableType(Type t) { }

	// RVA: 0x201B404 Offset: 0x201B404 VA: 0x201B404
	public static Type EnsureNotByRefType(Type t) { }

	// RVA: 0x201B464 Offset: 0x201B464 VA: 0x201B464
	public static bool IsGenericDefinition(Type type, Type genericInterfaceDefinition) { }

	// RVA: 0x200A9CC Offset: 0x200A9CC VA: 0x200A9CC
	public static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition) { }

	// RVA: 0x201B524 Offset: 0x201B524 VA: 0x201B524
	public static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition, out Type implementingType) { }

	// RVA: 0x201B7A8 Offset: 0x201B7A8 VA: 0x201B7A8
	public static bool InheritsGenericDefinition(Type type, Type genericClassDefinition) { }

	// RVA: 0x201B82C Offset: 0x201B82C VA: 0x201B82C
	public static bool InheritsGenericDefinition(Type type, Type genericClassDefinition, out Type implementingType) { }

	// RVA: 0x201B978 Offset: 0x201B978 VA: 0x201B978
	private static bool InheritsGenericDefinitionInternal(Type currentType, Type genericClassDefinition, out Type implementingType) { }

	// RVA: 0x201BA8C Offset: 0x201BA8C VA: 0x201BA8C
	public static Type GetCollectionItemType(Type type) { }

	[NullableContextAttribute] // RVA: 0xE1B17C Offset: 0xE1B17C VA: 0xE1B17C
	// RVA: 0x201BCB0 Offset: 0x201BCB0 VA: 0x201BCB0
	public static void GetDictionaryKeyValueTypes(Type dictionaryType, out Type keyType, out Type valueType) { }

	// RVA: 0x201A71C Offset: 0x201A71C VA: 0x201A71C
	public static Type GetMemberUnderlyingType(MemberInfo member) { }

	// RVA: 0x201BED4 Offset: 0x201BED4 VA: 0x201BED4
	public static bool IsByRefLikeType(Type type) { }

	// RVA: 0x201C4D0 Offset: 0x201C4D0 VA: 0x201C4D0
	public static bool IsIndexedProperty(PropertyInfo property) { }

	// RVA: 0x2006DA4 Offset: 0x2006DA4 VA: 0x2006DA4
	public static object GetMemberValue(MemberInfo member, object target) { }

	// RVA: 0x2006804 Offset: 0x2006804 VA: 0x2006804
	public static void SetMemberValue(MemberInfo member, object target, object value) { }

	// RVA: 0x201A428 Offset: 0x201A428 VA: 0x201A428
	public static bool CanReadMemberValue(MemberInfo member, bool nonPublic) { }

	// RVA: 0x201A588 Offset: 0x201A588 VA: 0x201A588
	public static bool CanSetMemberValue(MemberInfo member, bool nonPublic, bool canSetReadOnly) { }

	// RVA: 0x201C554 Offset: 0x201C554 VA: 0x201C554
	public static List<MemberInfo> GetFieldsAndProperties(Type type, BindingFlags bindingAttr) { }

	// RVA: 0x201D160 Offset: 0x201D160 VA: 0x201D160
	private static bool IsOverridenGenericMember(MemberInfo memberInfo, BindingFlags bindingAttr) { }

	// RVA: -1 Offset: -1
	public static T GetAttribute<T>(object attributeProvider) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175B958 Offset: 0x175B958 VA: 0x175B958
	|-ReflectionUtils.GetAttribute<JsonExtensionDataAttribute>
	|-ReflectionUtils.GetAttribute<object>
	*/

	// RVA: -1 Offset: -1
	public static T GetAttribute<T>(object attributeProvider, bool inherit) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175B9D8 Offset: 0x175B9D8 VA: 0x175B9D8
	|-ReflectionUtils.GetAttribute<NonSerializedAttribute>
	|-ReflectionUtils.GetAttribute<object>
	|-ReflectionUtils.GetAttribute<SerializableAttribute>
	*/

	// RVA: -1 Offset: -1
	public static T[] GetAttributes<T>(object attributeProvider, bool inherit) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F53D84 Offset: 0x1F53D84 VA: 0x1F53D84
	|-ReflectionUtils.GetAttributes<object>
	*/

	// RVA: 0x201BFEC Offset: 0x201BFEC VA: 0x201BFEC
	public static Attribute[] GetAttributes(object attributeProvider, Type attributeType, bool inherit) { }

	// RVA: 0x201D340 Offset: 0x201D340 VA: 0x201D340
	public static StructMultiKey<string, string> SplitFullyQualifiedTypeName(string fullyQualifiedTypeName) { }

	// RVA: 0x201D428 Offset: 0x201D428 VA: 0x201D428
	private static Nullable<int> GetAssemblyDelimiterIndex(string fullyQualifiedTypeName) { }

	// RVA: 0x201D6C8 Offset: 0x201D6C8 VA: 0x201D6C8
	public static MemberInfo GetMemberInfoFromType(Type targetType, MemberInfo memberInfo) { }

	// RVA: 0x201CDA0 Offset: 0x201CDA0 VA: 0x201CDA0
	public static IEnumerable<FieldInfo> GetFields(Type targetType, BindingFlags bindingAttr) { }

	// RVA: 0x201D8FC Offset: 0x201D8FC VA: 0x201D8FC
	private static void GetChildPrivateFields(IList<MemberInfo> initialFields, Type targetType, BindingFlags bindingAttr) { }

	// RVA: 0x201CE94 Offset: 0x201CE94 VA: 0x201CE94
	public static IEnumerable<PropertyInfo> GetProperties(Type targetType, BindingFlags bindingAttr) { }

	[ExtensionAttribute] // RVA: 0xE1B190 Offset: 0xE1B190 VA: 0xE1B190
	// RVA: 0x201DAC4 Offset: 0x201DAC4 VA: 0x201DAC4
	public static BindingFlags RemoveFlag(BindingFlags bindingAttr, BindingFlags flag) { }

	// RVA: 0x201DAD4 Offset: 0x201DAD4 VA: 0x201DAD4
	private static void GetChildPrivateProperties(IList<PropertyInfo> initialProperties, Type targetType, BindingFlags bindingAttr) { }

	// RVA: 0x201E068 Offset: 0x201E068 VA: 0x201E068
	public static bool IsMethodOverridden(Type currentType, Type methodDeclaringType, string method) { }

	// RVA: 0x201E154 Offset: 0x201E154 VA: 0x201E154
	public static object GetDefaultValue(Type type) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE13BC0 Offset: 0xE13BC0 VA: 0xE13BC0
[Serializable]
