// namespace: System
// kind: class
// source: dump.cs lines 50563-51038

internal class RuntimeType : TypeInfo, ISerializable, ICloneable // TypeDefIndex: 292
{
	// Fields
	internal static readonly RuntimeType ValueType; // 0x0
	internal static readonly RuntimeType EnumType; // 0x8
	private static readonly RuntimeType ObjectType; // 0x10
	private static readonly RuntimeType StringType; // 0x18
	private static readonly RuntimeType DelegateType; // 0x20
	private static Type[] s_SICtorParamTypes; // 0x28
	private const BindingFlags MemberBindingMask = 255;
	private const BindingFlags InvocationMask = 65280;
	private const BindingFlags BinderNonCreateInstance = 15616;
	private const BindingFlags BinderGetSetProperty = 12288;
	private const BindingFlags BinderSetInvokeProperty = 8448;
	private const BindingFlags BinderGetSetField = 3072;
	private const BindingFlags BinderSetInvokeField = 2304;
	private const BindingFlags BinderNonFieldGetSet = 16773888;
	private const BindingFlags ClassicBindingMask = 61696;
	private static RuntimeType s_typedRef; // 0x30
	private MonoTypeInfo type_info; // 0x18
	internal object GenericCache; // 0x20
	private RuntimeConstructorInfo m_serializationCtor; // 0x28

	// Properties
	public override Module Module { get; }
	public override Assembly Assembly { get; }
	public override RuntimeTypeHandle TypeHandle { get; }
	public override Type BaseType { get; }
	public override Type UnderlyingSystemType { get; }
	public override bool IsEnum { get; }
	public override GenericParameterAttributes GenericParameterAttributes { get; }
	internal override bool IsSzArray { get; }
	public override bool IsGenericTypeDefinition { get; }
	public override bool IsGenericParameter { get; }
	public override int GenericParameterPosition { get; }
	public override bool IsGenericType { get; }
	public override bool IsConstructedGenericType { get; }
	public override MemberTypes MemberType { get; }
	public override Type ReflectedType { get; }
	public override int MetadataToken { get; }
	public override bool ContainsGenericParameters { get; }
	public override MethodBase DeclaringMethod { get; }
	public override string AssemblyQualifiedName { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override string Namespace { get; }
	public override string FullName { get; }
	public override bool IsSZArray { get; }

	// Methods

	// RVA: 0x1EC2638 Offset: 0x1EC2638 VA: 0x1EC2638
	private static void ThrowIfTypeNeverValidGenericArgument(RuntimeType type) { }

	// RVA: 0x1EC2798 Offset: 0x1EC2798 VA: 0x1EC2798
	internal static void SanityCheckGenericArguments(RuntimeType[] genericArguments, RuntimeType[] genericParamters) { }

	// RVA: 0x1EC29C8 Offset: 0x1EC29C8 VA: 0x1EC29C8
	private static void SplitName(string fullname, out string name, out string ns) { }

	// RVA: 0x1EC2AB0 Offset: 0x1EC2AB0 VA: 0x1EC2AB0
	private static void FilterHelper(BindingFlags bindingFlags, ref string name, bool allowPrefixLookup, out bool prefixLookup, out bool ignoreCase, out RuntimeType.MemberListType listType) { }

	// RVA: 0x1EC2BDC Offset: 0x1EC2BDC VA: 0x1EC2BDC
	private static void FilterHelper(BindingFlags bindingFlags, ref string name, out bool ignoreCase, out RuntimeType.MemberListType listType) { }

	// RVA: 0x1EC2C78 Offset: 0x1EC2C78 VA: 0x1EC2C78
	private static bool FilterApplyPrefixLookup(MemberInfo memberInfo, string name, bool ignoreCase) { }

	// RVA: 0x1EC2CDC Offset: 0x1EC2CDC VA: 0x1EC2CDC
	private static bool FilterApplyBase(MemberInfo memberInfo, BindingFlags bindingFlags, bool isPublic, bool isNonProtectedInternal, bool isStatic, string name, bool prefixLookup) { }

	// RVA: 0x1EC2EC8 Offset: 0x1EC2EC8 VA: 0x1EC2EC8
	private static bool FilterApplyType(Type type, BindingFlags bindingFlags, string name, bool prefixLookup, string ns) { }

	// RVA: 0x1EC2FF8 Offset: 0x1EC2FF8 VA: 0x1EC2FF8
	private static bool FilterApplyMethodInfo(RuntimeMethodInfo method, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	// RVA: 0x1EC332C Offset: 0x1EC332C VA: 0x1EC332C
	private static bool FilterApplyConstructorInfo(RuntimeConstructorInfo constructor, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	// RVA: 0x1EC3098 Offset: 0x1EC3098 VA: 0x1EC3098
	private static bool FilterApplyMethodBase(MethodBase methodBase, BindingFlags methodFlags, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	// RVA: 0x1EC33CC Offset: 0x1EC33CC VA: 0x1EC33CC
	internal void .ctor() { }

	// RVA: 0x1EC343C Offset: 0x1EC343C VA: 0x1EC343C
	internal bool IsSpecialSerializableType() { }

	// RVA: 0x1EC3724 Offset: 0x1EC3724 VA: 0x1EC3724
	private RuntimeType.ListBuilder<MethodInfo> GetMethodCandidates(string name, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, bool allowPrefixLookup) { }

	// RVA: 0x1EC3B94 Offset: 0x1EC3B94 VA: 0x1EC3B94
	private RuntimeType.ListBuilder<ConstructorInfo> GetConstructorCandidates(string name, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, bool allowPrefixLookup) { }

	// RVA: 0x1EC4018 Offset: 0x1EC4018 VA: 0x1EC4018
	private RuntimeType.ListBuilder<PropertyInfo> GetPropertyCandidates(string name, BindingFlags bindingAttr, Type[] types, bool allowPrefixLookup) { }

	// RVA: 0x1EC44B4 Offset: 0x1EC44B4 VA: 0x1EC44B4
	private RuntimeType.ListBuilder<EventInfo> GetEventCandidates(string name, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	// RVA: 0x1EC4914 Offset: 0x1EC4914 VA: 0x1EC4914
	private RuntimeType.ListBuilder<FieldInfo> GetFieldCandidates(string name, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	// RVA: 0x1EC4D74 Offset: 0x1EC4D74 VA: 0x1EC4D74
	private RuntimeType.ListBuilder<Type> GetNestedTypeCandidates(string fullname, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	// RVA: 0x1EC525C Offset: 0x1EC525C VA: 0x1EC525C Slot: 43
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[ComVisibleAttribute] // RVA: 0xD98304 Offset: 0xD98304 VA: 0xD98304
	// RVA: 0x1EC52EC Offset: 0x1EC52EC VA: 0x1EC52EC Slot: 36
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x1EC538C Offset: 0x1EC538C VA: 0x1EC538C Slot: 57
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x1EC5418 Offset: 0x1EC5418 VA: 0x1EC5418 Slot: 47
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x1EC54A0 Offset: 0x1EC54A0 VA: 0x1EC54A0 Slot: 63
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x1EC56E4 Offset: 0x1EC56E4 VA: 0x1EC56E4 Slot: 41
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConv, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x1EC5940 Offset: 0x1EC5940 VA: 0x1EC5940 Slot: 34
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x1EC5B30 Offset: 0x1EC5B30 VA: 0x1EC5B30 Slot: 56
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x1EC5D8C Offset: 0x1EC5D8C VA: 0x1EC5D8C Slot: 50
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x1EC5F64 Offset: 0x1EC5F64 VA: 0x1EC5F64 Slot: 44
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x1EC625C Offset: 0x1EC625C VA: 0x1EC625C Slot: 59
	public override Type GetNestedType(string fullname, BindingFlags bindingAttr) { }

	// RVA: 0x1EC6474 Offset: 0x1EC6474 VA: 0x1EC6474 Slot: 62
	public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	// RVA: 0x1EC6878 Offset: 0x1EC6878 VA: 0x1EC6878 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x1EC687C Offset: 0x1EC687C VA: 0x1EC687C
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x1EC6884 Offset: 0x1EC6884 VA: 0x1EC6884 Slot: 24
	public override Assembly get_Assembly() { }

	// RVA: 0x1EC6888 Offset: 0x1EC6888 VA: 0x1EC6888
	internal RuntimeAssembly GetRuntimeAssembly() { }

	// RVA: 0x1EC6890 Offset: 0x1EC6890 VA: 0x1EC6890 Slot: 25
	public override RuntimeTypeHandle get_TypeHandle() { }

	// RVA: 0x1EC68C4 Offset: 0x1EC68C4 VA: 0x1EC68C4 Slot: 120
	public override bool IsInstanceOfType(object o) { }

	[ComVisibleAttribute] // RVA: 0xD98318 Offset: 0xD98318 VA: 0xD98318
	// RVA: 0x1EC68CC Offset: 0x1EC68CC VA: 0x1EC68CC Slot: 119
	public override bool IsSubclassOf(Type type) { }

	// RVA: 0x1EC6A58 Offset: 0x1EC6A58 VA: 0x1EC6A58 Slot: 121
	public override bool IsAssignableFrom(Type c) { }

	// RVA: 0x1EC6B58 Offset: 0x1EC6B58 VA: 0x1EC6B58 Slot: 122
	public override bool IsEquivalentTo(Type other) { }

	// RVA: 0x1EC6C0C Offset: 0x1EC6C0C VA: 0x1EC6C0C Slot: 30
	public override Type get_BaseType() { }

	// RVA: 0x1EC3520 Offset: 0x1EC3520 VA: 0x1EC3520
	private RuntimeType GetBaseType() { }

	// RVA: 0x1EC6C18 Offset: 0x1EC6C18 VA: 0x1EC6C18 Slot: 118
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x1EC6C1C Offset: 0x1EC6C1C VA: 0x1EC6C1C Slot: 99
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x1EC6C24 Offset: 0x1EC6C24 VA: 0x1EC6C24 Slot: 106
	protected override bool IsContextfulImpl() { }

	// RVA: 0x1EC6CB8 Offset: 0x1EC6CB8 VA: 0x1EC6CB8 Slot: 101
	protected override bool IsByRefImpl() { }

	// RVA: 0x1EC6CC0 Offset: 0x1EC6CC0 VA: 0x1EC6CC0 Slot: 103
	protected override bool IsPrimitiveImpl() { }

	// RVA: 0x1EC6CC8 Offset: 0x1EC6CC8 VA: 0x1EC6CC8 Slot: 102
	protected override bool IsPointerImpl() { }

	// RVA: 0x1EC6CD0 Offset: 0x1EC6CD0 VA: 0x1EC6CD0 Slot: 104
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x1EC6CE4 Offset: 0x1EC6CE4 VA: 0x1EC6CE4 Slot: 98
	protected override bool IsValueTypeImpl() { }

	// RVA: 0x1EC6E0C Offset: 0x1EC6E0C VA: 0x1EC6E0C Slot: 80
	public override bool get_IsEnum() { }

	// RVA: 0x1EC6E90 Offset: 0x1EC6E90 VA: 0x1EC6E90 Slot: 112
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x1EC6ED8 Offset: 0x1EC6ED8 VA: 0x1EC6ED8 Slot: 65
	public override GenericParameterAttributes get_GenericParameterAttributes() { }

	// RVA: 0x1EC6FC8 Offset: 0x1EC6FC8 VA: 0x1EC6FC8 Slot: 83
	internal override bool get_IsSzArray() { }

	// RVA: 0x1EC701C Offset: 0x1EC701C VA: 0x1EC701C Slot: 100
	protected override bool IsArrayImpl() { }

	// RVA: 0x1EC7024 Offset: 0x1EC7024 VA: 0x1EC7024 Slot: 29
	public override int GetArrayRank() { }

	// RVA: 0x1EC70D4 Offset: 0x1EC70D4 VA: 0x1EC70D4 Slot: 108
	public override Type GetElementType() { }

	// RVA: 0x1EC70DC Offset: 0x1EC70DC VA: 0x1EC70DC Slot: 113
	public override string[] GetEnumNames() { }

	// RVA: 0x1EC71F8 Offset: 0x1EC71F8 VA: 0x1EC71F8 Slot: 114
	public override Array GetEnumValues() { }

	// RVA: 0x1EC73C0 Offset: 0x1EC73C0 VA: 0x1EC73C0 Slot: 115
	public override Type GetEnumUnderlyingType() { }

	// RVA: 0x1EC749C Offset: 0x1EC749C VA: 0x1EC749C Slot: 116
	public override bool IsEnumDefined(object value) { }

	// RVA: 0x1EC79D4 Offset: 0x1EC79D4 VA: 0x1EC79D4 Slot: 117
	public override string GetEnumName(object value) { }

	// RVA: 0x1EC7BC4 Offset: 0x1EC7BC4 VA: 0x1EC7BC4
	internal RuntimeType[] GetGenericArgumentsInternal() { }

	// RVA: 0x1EC7C44 Offset: 0x1EC7C44 VA: 0x1EC7C44 Slot: 109
	public override Type[] GetGenericArguments() { }

	// RVA: 0x1EC7CC0 Offset: 0x1EC7CC0 VA: 0x1EC7CC0 Slot: 105
	public override Type MakeGenericType(Type[] instantiation) { }

	// RVA: 0x1EC8108 Offset: 0x1EC8108 VA: 0x1EC8108 Slot: 85
	public override bool get_IsGenericTypeDefinition() { }

	// RVA: 0x1EC8110 Offset: 0x1EC8110 VA: 0x1EC8110 Slot: 87
	public override bool get_IsGenericParameter() { }

	// RVA: 0x1EC8114 Offset: 0x1EC8114 VA: 0x1EC8114 Slot: 88
	public override int get_GenericParameterPosition() { }

	// RVA: 0x1EC81C4 Offset: 0x1EC81C4 VA: 0x1EC81C4 Slot: 111
	public override Type GetGenericTypeDefinition() { }

	// RVA: 0x1EC8274 Offset: 0x1EC8274 VA: 0x1EC8274 Slot: 84
	public override bool get_IsGenericType() { }

	// RVA: 0x1EC827C Offset: 0x1EC827C VA: 0x1EC827C Slot: 86
	public override bool get_IsConstructedGenericType() { }

	[DebuggerHiddenAttribute] // RVA: 0xD9832C Offset: 0xD9832C VA: 0xD9832C
	[DebuggerStepThroughAttribute] // RVA: 0xD9832C Offset: 0xD9832C VA: 0xD9832C
	// RVA: 0x1EC82D0 Offset: 0x1EC82D0 VA: 0x1EC82D0 Slot: 23
	public override object InvokeMember(string name, BindingFlags bindingFlags, Binder binder, object target, object[] providedArgs, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParams) { }

	// RVA: 0x1EC9350 Offset: 0x1EC9350 VA: 0x1EC9350 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1EBDE30 Offset: 0x1EBDE30 VA: 0x1EBDE30
	public static bool op_Equality(RuntimeType left, RuntimeType right) { }

	// RVA: 0x1EC3718 Offset: 0x1EC3718 VA: 0x1EC3718
	public static bool op_Inequality(RuntimeType left, RuntimeType right) { }

	// RVA: 0x1EC935C Offset: 0x1EC935C VA: 0x1EC935C Slot: 131
	public object Clone() { }

	// RVA: 0x1EC9360 Offset: 0x1EC9360 VA: 0x1EC9360 Slot: 130
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EC93F8 Offset: 0x1EC93F8 VA: 0x1EC93F8 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x1EC94A4 Offset: 0x1EC94A4 VA: 0x1EC94A4 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x1EC9630 Offset: 0x1EC9630 VA: 0x1EC9630 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x1EC97BC Offset: 0x1EC97BC VA: 0x1EC97BC Slot: 14
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x1EC97C4 Offset: 0x1EC97C4 VA: 0x1EC97C4 Slot: 123
	internal override string FormatTypeName(bool serialization) { }

	// RVA: 0x1EC99F8 Offset: 0x1EC99F8 VA: 0x1EC99F8 Slot: 7
	public override MemberTypes get_MemberType() { }

	// RVA: 0x1EC9A44 Offset: 0x1EC9A44 VA: 0x1EC9A44 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x1EC9A50 Offset: 0x1EC9A50 VA: 0x1EC9A50 Slot: 15
	public override int get_MetadataToken() { }

	// RVA: 0x1EC9A58 Offset: 0x1EC9A58 VA: 0x1EC9A58
	private void CreateInstanceCheckThis() { }

	// RVA: 0x1EC9C68 Offset: 0x1EC9C68 VA: 0x1EC9C68
	internal object CreateInstanceImpl(BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes, ref StackCrawlMark stackMark) { }

	[DebuggerHiddenAttribute] // RVA: 0xD98364 Offset: 0xD98364 VA: 0xD98364
	[DebuggerStepThroughAttribute] // RVA: 0xD98364 Offset: 0xD98364 VA: 0xD98364
	// RVA: 0x1ECA580 Offset: 0x1ECA580 VA: 0x1ECA580
	internal object CreateInstanceDefaultCtor(bool publicOnly, bool skipCheckThis, bool fillCache, ref StackCrawlMark stackMark) { }

	// RVA: 0x1ECA6D8 Offset: 0x1ECA6D8 VA: 0x1ECA6D8
	internal MonoCMethod GetDefaultConstructor() { }

	// RVA: 0x1EC9270 Offset: 0x1EC9270 VA: 0x1EC9270
	private string GetDefaultMemberName() { }

	// RVA: 0x1EBC0D0 Offset: 0x1EBC0D0 VA: 0x1EBC0D0
	internal RuntimeConstructorInfo GetSerializationCtor() { }

	// RVA: 0x1ECA6A0 Offset: 0x1ECA6A0 VA: 0x1ECA6A0
	internal object CreateInstanceSlow(bool publicOnly, bool skipCheckThis, bool fillCache, ref StackCrawlMark stackMark) { }

	// RVA: 0x1ECA86C Offset: 0x1ECA86C VA: 0x1ECA86C
	private object CreateInstanceMono(bool nonPublic) { }

	// RVA: 0x1ECAB68 Offset: 0x1ECAB68 VA: 0x1ECAB68
	internal object CheckValue(object value, Binder binder, CultureInfo culture, BindingFlags invokeAttr) { }

	// RVA: 0x1ECACF0 Offset: 0x1ECACF0 VA: 0x1ECACF0
	private object TryConvertToType(object value, ref bool failed) { }

	// RVA: 0x1ECAF58 Offset: 0x1ECAF58 VA: 0x1ECAF58
	private static object IsConvertibleToPrimitiveType(object value, Type targetType) { }

	// RVA: 0x1EC9968 Offset: 0x1EC9968 VA: 0x1EC9968
	private string GetCachedName(TypeNameKind kind) { }

	// RVA: 0x1ECB97C Offset: 0x1ECB97C VA: 0x1ECB97C
	private Type make_array_type(int rank) { }

	// RVA: 0x1ECB980 Offset: 0x1ECB980 VA: 0x1ECB980 Slot: 20
	public override Type MakeArrayType() { }

	// RVA: 0x1ECB988 Offset: 0x1ECB988 VA: 0x1ECB988 Slot: 21
	public override Type MakeArrayType(int rank) { }

	// RVA: 0x1ECBA18 Offset: 0x1ECBA18 VA: 0x1ECBA18
	private Type make_byref_type() { }

	// RVA: 0x1ECBA1C Offset: 0x1ECBA1C VA: 0x1ECBA1C Slot: 19
	public override Type MakeByRefType() { }

	// RVA: 0x1ECBAAC Offset: 0x1ECBAAC VA: 0x1ECBAAC
	private static Type MakePointerType(Type type) { }

	// RVA: 0x1ECBAB0 Offset: 0x1ECBAB0 VA: 0x1ECBAB0 Slot: 18
	public override Type MakePointerType() { }

	// RVA: 0x1ECBB14 Offset: 0x1ECBB14 VA: 0x1ECBB14 Slot: 89
	public override bool get_ContainsGenericParameters() { }

	// RVA: 0x1ECBC28 Offset: 0x1ECBC28 VA: 0x1ECBC28 Slot: 90
	public override Type[] GetGenericParameterConstraints() { }

	// RVA: 0x1ECBD34 Offset: 0x1ECBD34 VA: 0x1ECBD34
	internal static object CreateInstanceForAnotherGenericParameter(Type genericType, RuntimeType genericArgument) { }

	// RVA: 0x1EC8104 Offset: 0x1EC8104 VA: 0x1EC8104
	private static Type MakeGenericType(Type gt, Type[] types) { }

	// RVA: 0x1ECBE50 Offset: 0x1ECBE50 VA: 0x1ECBE50
	internal IntPtr GetMethodsByName_native(IntPtr namePtr, BindingFlags bindingAttr, bool ignoreCase) { }

	// RVA: 0x1EC390C Offset: 0x1EC390C VA: 0x1EC390C
	internal RuntimeMethodInfo[] GetMethodsByName(string name, BindingFlags bindingAttr, bool ignoreCase, RuntimeType reflectedType) { }

	// RVA: 0x1ECBE58 Offset: 0x1ECBE58 VA: 0x1ECBE58
	private IntPtr GetPropertiesByName_native(IntPtr name, BindingFlags bindingAttr, bool icase) { }

	// RVA: 0x1ECBE60 Offset: 0x1ECBE60 VA: 0x1ECBE60
	private IntPtr GetConstructors_native(BindingFlags bindingAttr) { }

	// RVA: 0x1EC3E14 Offset: 0x1EC3E14 VA: 0x1EC3E14
	private RuntimeConstructorInfo[] GetConstructors_internal(BindingFlags bindingAttr, RuntimeType reflectedType) { }

	// RVA: 0x1EC422C Offset: 0x1EC422C VA: 0x1EC422C
	private RuntimePropertyInfo[] GetPropertiesByName(string name, BindingFlags bindingAttr, bool icase, RuntimeType reflectedType) { }

	// RVA: 0x1ECBE64 Offset: 0x1ECBE64 VA: 0x1ECBE64 Slot: 22
	protected override TypeCode GetTypeCodeImpl() { }

	// RVA: 0x1ECBEC8 Offset: 0x1ECBEC8 VA: 0x1ECBEC8
	private static TypeCode GetTypeCodeImplInternal(Type type) { }

	// RVA: 0x1ECBECC Offset: 0x1ECBECC VA: 0x1ECBECC Slot: 3
	public override string ToString() { }

	// RVA: 0x1ECA578 Offset: 0x1ECA578 VA: 0x1ECA578
	private bool IsGenericCOMObjectImpl() { }

	// RVA: 0x1ECAB64 Offset: 0x1ECAB64 VA: 0x1ECAB64
	private static object CreateInstanceInternal(Type type) { }

	// RVA: 0x1ECBEE4 Offset: 0x1ECBEE4 VA: 0x1ECBEE4 Slot: 17
	public override MethodBase get_DeclaringMethod() { }

	// RVA: 0x1ECBED8 Offset: 0x1ECBED8 VA: 0x1ECBED8
	internal string getFullName(bool full_name, bool assembly_qualified) { }

	// RVA: 0x1EC7C3C Offset: 0x1EC7C3C VA: 0x1EC7C3C
	private Type[] GetGenericArgumentsInternal(bool runtimeArray) { }

	// RVA: 0x1EC6F84 Offset: 0x1EC6F84 VA: 0x1EC6F84
	private GenericParameterAttributes GetGenericParameterAttributes() { }

	// RVA: 0x1EC81C0 Offset: 0x1EC81C0 VA: 0x1EC81C0
	private int GetGenericParameterPosition() { }

	// RVA: 0x1ECBEE8 Offset: 0x1ECBEE8 VA: 0x1ECBEE8
	private IntPtr GetEvents_native(IntPtr name, BindingFlags bindingAttr) { }

	// RVA: 0x1ECBEEC Offset: 0x1ECBEEC VA: 0x1ECBEEC
	private IntPtr GetFields_native(IntPtr name, BindingFlags bindingAttr) { }

	// RVA: 0x1EC4AF4 Offset: 0x1EC4AF4 VA: 0x1EC4AF4
	private RuntimeFieldInfo[] GetFields_internal(string name, BindingFlags bindingAttr, RuntimeType reflectedType) { }

	// RVA: 0x1EC4694 Offset: 0x1EC4694 VA: 0x1EC4694
	private RuntimeEventInfo[] GetEvents_internal(string name, BindingFlags bindingAttr, RuntimeType reflectedType) { }

	// RVA: 0x1ECBEF0 Offset: 0x1ECBEF0 VA: 0x1ECBEF0 Slot: 48
	public override Type[] GetInterfaces() { }

	// RVA: 0x1ECBEF4 Offset: 0x1ECBEF4 VA: 0x1ECBEF4
	private IntPtr GetNestedTypes_native(IntPtr name, BindingFlags bindingAttr) { }

	// RVA: 0x1EC4F38 Offset: 0x1EC4F38 VA: 0x1EC4F38
	private RuntimeType[] GetNestedTypes_internal(string displayName, BindingFlags bindingAttr) { }

	// RVA: 0x1ECBEF8 Offset: 0x1ECBEF8 VA: 0x1ECBEF8 Slot: 28
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x1ECBF04 Offset: 0x1ECBF04 VA: 0x1ECBF04 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x1ECBF08 Offset: 0x1ECBF08 VA: 0x1ECBF08 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1ECBF0C Offset: 0x1ECBF0C VA: 0x1ECBF0C Slot: 27
	public override string get_Namespace() { }

	// RVA: 0x1ECBF10 Offset: 0x1ECBF10 VA: 0x1ECBF10 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1ECC000 Offset: 0x1ECC000 VA: 0x1ECC000 Slot: 26
	public override string get_FullName() { }

	// RVA: 0x1ECC0DC Offset: 0x1ECC0DC VA: 0x1ECC0DC Slot: 126
	public override bool get_IsSZArray() { }

	// RVA: 0x1ECC140 Offset: 0x1ECC140 VA: 0x1ECC140
	private static void .cctor() { }
}

// Namespace: 
