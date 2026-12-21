// namespace: System
// kind: class
// source: dump.cs lines 53036-53536

public abstract class Type : MemberInfo, _Type // TypeDefIndex: 322
{
	// Fields
	public static readonly MemberFilter FilterAttribute; // 0x0
	public static readonly MemberFilter FilterName; // 0x8
	public static readonly MemberFilter FilterNameIgnoreCase; // 0x10
	public static readonly object Missing; // 0x18
	public static readonly char Delimiter; // 0x20
	public static readonly Type[] EmptyTypes; // 0x28
	private static Binder defaultBinder; // 0x30
	private const BindingFlags DefaultLookup = 28;
	internal const BindingFlags DeclaredOnlyLookup = 62;
	internal RuntimeTypeHandle _impl; // 0x10

	// Properties
	public override MemberTypes MemberType { get; }
	public override Type DeclaringType { get; }
	public virtual MethodBase DeclaringMethod { get; }
	public override Type ReflectedType { get; }
	public static Binder DefaultBinder { get; }
	public abstract override Module Module { get; }
	public abstract Assembly Assembly { get; }
	public virtual RuntimeTypeHandle TypeHandle { get; }
	public abstract string FullName { get; }
	public abstract string Namespace { get; }
	public abstract string AssemblyQualifiedName { get; }
	public abstract Type BaseType { get; }
	public bool IsNested { get; }
	public TypeAttributes Attributes { get; }
	public virtual GenericParameterAttributes GenericParameterAttributes { get; }
	public bool IsVisible { get; }
	public bool IsNotPublic { get; }
	public bool IsPublic { get; }
	public bool IsNestedPublic { get; }
	public bool IsNestedPrivate { get; }
	public bool IsNestedFamily { get; }
	public bool IsNestedAssembly { get; }
	public bool IsNestedFamANDAssem { get; }
	public bool IsNestedFamORAssem { get; }
	public bool IsExplicitLayout { get; }
	public bool IsClass { get; }
	public bool IsInterface { get; }
	public bool IsValueType { get; }
	public bool IsAbstract { get; }
	public bool IsSealed { get; }
	public virtual bool IsEnum { get; }
	public virtual bool IsSerializable { get; }
	public bool IsArray { get; }
	internal virtual bool IsSzArray { get; }
	public virtual bool IsGenericType { get; }
	public virtual bool IsGenericTypeDefinition { get; }
	public virtual bool IsConstructedGenericType { get; }
	public virtual bool IsGenericParameter { get; }
	public virtual int GenericParameterPosition { get; }
	public virtual bool ContainsGenericParameters { get; }
	public bool IsByRef { get; }
	public bool IsPointer { get; }
	public bool IsPrimitive { get; }
	public bool IsCOMObject { get; }
	public bool HasElementType { get; }
	public bool IsContextful { get; }
	public bool IsMarshalByRef { get; }
	public virtual Type[] GenericTypeArguments { get; }
	public abstract Type UnderlyingSystemType { get; }
	public virtual bool IsSZArray { get; }

	// Methods

	// RVA: 0x284BA9C Offset: 0x284BA9C VA: 0x284BA9C
	protected void .ctor() { }

	// RVA: 0x284BAA4 Offset: 0x284BAA4 VA: 0x284BAA4 Slot: 7
	public override MemberTypes get_MemberType() { }

	// RVA: 0x284BAAC Offset: 0x284BAAC VA: 0x284BAAC Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x284BAB4 Offset: 0x284BAB4 VA: 0x284BAB4 Slot: 17
	public virtual MethodBase get_DeclaringMethod() { }

	// RVA: 0x284BABC Offset: 0x284BABC VA: 0x284BABC Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x284BAC4 Offset: 0x284BAC4 VA: 0x284BAC4
	public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError) { }

	// RVA: 0x284BB1C Offset: 0x284BB1C VA: 0x284BB1C Slot: 18
	public virtual Type MakePointerType() { }

	// RVA: 0x284BB7C Offset: 0x284BB7C VA: 0x284BB7C Slot: 19
	public virtual Type MakeByRefType() { }

	// RVA: 0x284BBDC Offset: 0x284BBDC VA: 0x284BBDC Slot: 20
	public virtual Type MakeArrayType() { }

	// RVA: 0x284BC3C Offset: 0x284BC3C VA: 0x284BC3C Slot: 21
	public virtual Type MakeArrayType(int rank) { }

	// RVA: 0x284BC9C Offset: 0x284BC9C VA: 0x284BC9C
	public static TypeCode GetTypeCode(Type type) { }

	// RVA: 0x284BD30 Offset: 0x284BD30 VA: 0x284BD30 Slot: 22
	protected virtual TypeCode GetTypeCodeImpl() { }

	// RVA: 0x284BE50 Offset: 0x284BE50 VA: 0x284BE50
	public static Binder get_DefaultBinder() { }

	// RVA: 0x284BEF8 Offset: 0x284BEF8 VA: 0x284BEF8
	private static void CreateBinder() { }

	// RVA: -1 Offset: -1 Slot: 23
	public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

	// RVA: -1 Offset: -1 Slot: 16
	public abstract override Module get_Module();

	// RVA: -1 Offset: -1 Slot: 24
	public abstract Assembly get_Assembly();

	// RVA: 0x284BFB8 Offset: 0x284BFB8 VA: 0x284BFB8 Slot: 25
	public virtual RuntimeTypeHandle get_TypeHandle() { }

	// RVA: 0x284C018 Offset: 0x284C018 VA: 0x284C018
	public static RuntimeTypeHandle GetTypeHandle(object o) { }

	// RVA: -1 Offset: -1 Slot: 26
	public abstract string get_FullName();

	// RVA: -1 Offset: -1 Slot: 27
	public abstract string get_Namespace();

	// RVA: -1 Offset: -1 Slot: 28
	public abstract string get_AssemblyQualifiedName();

	// RVA: 0x284C120 Offset: 0x284C120 VA: 0x284C120 Slot: 29
	public virtual int GetArrayRank() { }

	// RVA: -1 Offset: -1 Slot: 30
	public abstract Type get_BaseType();

	[ComVisibleAttribute] // RVA: 0xD98580 Offset: 0xD98580 VA: 0xD98580
	// RVA: 0x284C1A0 Offset: 0x284C1A0 VA: 0x284C1A0 Slot: 31
	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisibleAttribute] // RVA: 0xD98594 Offset: 0xD98594 VA: 0xD98594
	// RVA: 0x284C2D8 Offset: 0x284C2D8 VA: 0x284C2D8 Slot: 32
	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisibleAttribute] // RVA: 0xD985A8 Offset: 0xD985A8 VA: 0xD985A8
	// RVA: 0x284C40C Offset: 0x284C40C VA: 0x284C40C Slot: 33
	public ConstructorInfo GetConstructor(Type[] types) { }

	// RVA: -1 Offset: -1 Slot: 34
	protected abstract ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

	[ComVisibleAttribute] // RVA: 0xD985BC Offset: 0xD985BC VA: 0xD985BC
	// RVA: 0x284C420 Offset: 0x284C420 VA: 0x284C420 Slot: 35
	public ConstructorInfo[] GetConstructors() { }

	[ComVisibleAttribute] // RVA: 0xD985D0 Offset: 0xD985D0 VA: 0xD985D0
	// RVA: -1 Offset: -1 Slot: 36
	public abstract ConstructorInfo[] GetConstructors(BindingFlags bindingAttr);

	// RVA: 0x284C434 Offset: 0x284C434 VA: 0x284C434 Slot: 37
	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x284C590 Offset: 0x284C590 VA: 0x284C590 Slot: 38
	public MethodInfo GetMethod(string name, Type[] types) { }

	// RVA: 0x284C6D8 Offset: 0x284C6D8 VA: 0x284C6D8 Slot: 39
	public MethodInfo GetMethod(string name, BindingFlags bindingAttr) { }

	// RVA: 0x284C790 Offset: 0x284C790 VA: 0x284C790 Slot: 40
	public MethodInfo GetMethod(string name) { }

	// RVA: -1 Offset: -1 Slot: 41
	protected abstract MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

	// RVA: 0x284C844 Offset: 0x284C844 VA: 0x284C844 Slot: 42
	public MethodInfo[] GetMethods() { }

	// RVA: -1 Offset: -1 Slot: 43
	public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr);

	// RVA: -1 Offset: -1 Slot: 44
	public abstract FieldInfo GetField(string name, BindingFlags bindingAttr);

	// RVA: 0x284C858 Offset: 0x284C858 VA: 0x284C858 Slot: 45
	public FieldInfo GetField(string name) { }

	// RVA: 0x284C86C Offset: 0x284C86C VA: 0x284C86C Slot: 46
	public FieldInfo[] GetFields() { }

	// RVA: -1 Offset: -1 Slot: 47
	public abstract FieldInfo[] GetFields(BindingFlags bindingAttr);

	// RVA: -1 Offset: -1 Slot: 48
	public abstract Type[] GetInterfaces();

	// RVA: 0x284C880 Offset: 0x284C880 VA: 0x284C880 Slot: 49
	public EventInfo GetEvent(string name) { }

	// RVA: -1 Offset: -1 Slot: 50
	public abstract EventInfo GetEvent(string name, BindingFlags bindingAttr);

	// RVA: 0x284C894 Offset: 0x284C894 VA: 0x284C894 Slot: 51
	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x284C98C Offset: 0x284C98C VA: 0x284C98C Slot: 52
	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr) { }

	// RVA: 0x284CA44 Offset: 0x284CA44 VA: 0x284CA44 Slot: 53
	public PropertyInfo GetProperty(string name, Type returnType, Type[] types) { }

	// RVA: 0x284CB28 Offset: 0x284CB28 VA: 0x284CB28 Slot: 54
	public PropertyInfo GetProperty(string name, Type returnType) { }

	// RVA: 0x284CC20 Offset: 0x284CC20 VA: 0x284CC20 Slot: 55
	public PropertyInfo GetProperty(string name) { }

	// RVA: -1 Offset: -1 Slot: 56
	protected abstract PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

	// RVA: -1 Offset: -1 Slot: 57
	public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr);

	// RVA: 0x284CCD4 Offset: 0x284CCD4 VA: 0x284CCD4 Slot: 58
	public PropertyInfo[] GetProperties() { }

	// RVA: -1 Offset: -1 Slot: 59
	public abstract Type GetNestedType(string name, BindingFlags bindingAttr);

	// RVA: 0x284CCE8 Offset: 0x284CCE8 VA: 0x284CCE8 Slot: 60
	public MemberInfo[] GetMember(string name) { }

	// RVA: 0x284CCFC Offset: 0x284CCFC VA: 0x284CCFC Slot: 61
	public virtual MemberInfo[] GetMember(string name, BindingFlags bindingAttr) { }

	// RVA: 0x284CD14 Offset: 0x284CD14 VA: 0x284CD14 Slot: 62
	public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	// RVA: -1 Offset: -1 Slot: 63
	public abstract MemberInfo[] GetMembers(BindingFlags bindingAttr);

	// RVA: 0x284CD94 Offset: 0x284CD94 VA: 0x284CD94
	public bool get_IsNested() { }

	// RVA: 0x284CE14 Offset: 0x284CE14 VA: 0x284CE14 Slot: 64
	public TypeAttributes get_Attributes() { }

	// RVA: 0x284CE24 Offset: 0x284CE24 VA: 0x284CE24 Slot: 65
	public virtual GenericParameterAttributes get_GenericParameterAttributes() { }

	// RVA: 0x284CE84 Offset: 0x284CE84 VA: 0x284CE84
	public bool get_IsVisible() { }

	// RVA: 0x284D060 Offset: 0x284D060 VA: 0x284D060 Slot: 66
	public bool get_IsNotPublic() { }

	// RVA: 0x284D034 Offset: 0x284D034 VA: 0x284D034 Slot: 67
	public bool get_IsPublic() { }

	// RVA: 0x284D008 Offset: 0x284D008 VA: 0x284D008 Slot: 68
	public bool get_IsNestedPublic() { }

	// RVA: 0x284D088 Offset: 0x284D088 VA: 0x284D088 Slot: 69
	public bool get_IsNestedPrivate() { }

	// RVA: 0x284D0B4 Offset: 0x284D0B4 VA: 0x284D0B4 Slot: 70
	public bool get_IsNestedFamily() { }

	// RVA: 0x284D0E0 Offset: 0x284D0E0 VA: 0x284D0E0 Slot: 71
	public bool get_IsNestedAssembly() { }

	// RVA: 0x284D10C Offset: 0x284D10C VA: 0x284D10C Slot: 72
	public bool get_IsNestedFamANDAssem() { }

	// RVA: 0x284D138 Offset: 0x284D138 VA: 0x284D138 Slot: 73
	public bool get_IsNestedFamORAssem() { }

	// RVA: 0x284D164 Offset: 0x284D164 VA: 0x284D164 Slot: 74
	public bool get_IsExplicitLayout() { }

	// RVA: 0x284D190 Offset: 0x284D190 VA: 0x284D190 Slot: 75
	public bool get_IsClass() { }

	// RVA: 0x284D1F4 Offset: 0x284D1F4 VA: 0x284D1F4 Slot: 76
	public bool get_IsInterface() { }

	// RVA: 0x284D1E4 Offset: 0x284D1E4 VA: 0x284D1E4 Slot: 77
	public bool get_IsValueType() { }

	// RVA: 0x284D2C8 Offset: 0x284D2C8 VA: 0x284D2C8 Slot: 78
	public bool get_IsAbstract() { }

	// RVA: 0x284D2EC Offset: 0x284D2EC VA: 0x284D2EC Slot: 79
	public bool get_IsSealed() { }

	// RVA: 0x284D310 Offset: 0x284D310 VA: 0x284D310 Slot: 80
	public virtual bool get_IsEnum() { }

	// RVA: 0x284D38C Offset: 0x284D38C VA: 0x284D38C Slot: 81
	public virtual bool get_IsSerializable() { }

	// RVA: 0x284D48C Offset: 0x284D48C VA: 0x284D48C Slot: 82
	public bool get_IsArray() { }

	// RVA: 0x284D49C Offset: 0x284D49C VA: 0x284D49C Slot: 83
	internal virtual bool get_IsSzArray() { }

	// RVA: 0x284D4A4 Offset: 0x284D4A4 VA: 0x284D4A4 Slot: 84
	public virtual bool get_IsGenericType() { }

	// RVA: 0x284D4AC Offset: 0x284D4AC VA: 0x284D4AC Slot: 85
	public virtual bool get_IsGenericTypeDefinition() { }

	// RVA: 0x284D4B4 Offset: 0x284D4B4 VA: 0x284D4B4 Slot: 86
	public virtual bool get_IsConstructedGenericType() { }

	// RVA: 0x284D514 Offset: 0x284D514 VA: 0x284D514 Slot: 87
	public virtual bool get_IsGenericParameter() { }

	// RVA: 0x284D51C Offset: 0x284D51C VA: 0x284D51C Slot: 88
	public virtual int get_GenericParameterPosition() { }

	// RVA: 0x284D59C Offset: 0x284D59C VA: 0x284D59C Slot: 89
	public virtual bool get_ContainsGenericParameters() { }

	// RVA: 0x284D6FC Offset: 0x284D6FC VA: 0x284D6FC Slot: 90
	public virtual Type[] GetGenericParameterConstraints() { }

	// RVA: 0x284D7C8 Offset: 0x284D7C8 VA: 0x284D7C8 Slot: 91
	public bool get_IsByRef() { }

	// RVA: 0x284D7D8 Offset: 0x284D7D8 VA: 0x284D7D8 Slot: 92
	public bool get_IsPointer() { }

	// RVA: 0x284D7E8 Offset: 0x284D7E8 VA: 0x284D7E8 Slot: 93
	public bool get_IsPrimitive() { }

	// RVA: 0x284D7F8 Offset: 0x284D7F8 VA: 0x284D7F8 Slot: 94
	public bool get_IsCOMObject() { }

	// RVA: 0x284CFF8 Offset: 0x284CFF8 VA: 0x284CFF8 Slot: 95
	public bool get_HasElementType() { }

	// RVA: 0x284D808 Offset: 0x284D808 VA: 0x284D808 Slot: 96
	public bool get_IsContextful() { }

	// RVA: 0x284D818 Offset: 0x284D818 VA: 0x284D818 Slot: 97
	public bool get_IsMarshalByRef() { }

	// RVA: 0x284D828 Offset: 0x284D828 VA: 0x284D828 Slot: 98
	protected virtual bool IsValueTypeImpl() { }

	// RVA: -1 Offset: -1 Slot: 99
	protected abstract TypeAttributes GetAttributeFlagsImpl();

	// RVA: -1 Offset: -1 Slot: 100
	protected abstract bool IsArrayImpl();

	// RVA: -1 Offset: -1 Slot: 101
	protected abstract bool IsByRefImpl();

	// RVA: -1 Offset: -1 Slot: 102
	protected abstract bool IsPointerImpl();

	// RVA: -1 Offset: -1 Slot: 103
	protected abstract bool IsPrimitiveImpl();

	// RVA: -1 Offset: -1 Slot: 104
	protected abstract bool IsCOMObjectImpl();

	// RVA: 0x284D8A4 Offset: 0x284D8A4 VA: 0x284D8A4 Slot: 105
	public virtual Type MakeGenericType(Type[] typeArguments) { }

	// RVA: 0x284D924 Offset: 0x284D924 VA: 0x284D924 Slot: 106
	protected virtual bool IsContextfulImpl() { }

	// RVA: 0x284D9B0 Offset: 0x284D9B0 VA: 0x284D9B0 Slot: 107
	protected virtual bool IsMarshalByRefImpl() { }

	// RVA: -1 Offset: -1 Slot: 108
	public abstract Type GetElementType();

	// RVA: 0x284DA3C Offset: 0x284DA3C VA: 0x284DA3C Slot: 109
	public virtual Type[] GetGenericArguments() { }

	// RVA: 0x284DABC Offset: 0x284DABC VA: 0x284DABC Slot: 110
	public virtual Type[] get_GenericTypeArguments() { }

	// RVA: 0x284DB74 Offset: 0x284DB74 VA: 0x284DB74 Slot: 111
	public virtual Type GetGenericTypeDefinition() { }

	// RVA: -1 Offset: -1 Slot: 112
	protected abstract bool HasElementTypeImpl();

	// RVA: 0x284D6A0 Offset: 0x284D6A0 VA: 0x284D6A0
	internal Type GetRootElementType() { }

	// RVA: 0x284DBF4 Offset: 0x284DBF4 VA: 0x284DBF4 Slot: 113
	public virtual string[] GetEnumNames() { }

	// RVA: 0x284E0AC Offset: 0x284E0AC VA: 0x284E0AC Slot: 114
	public virtual Array GetEnumValues() { }

	// RVA: 0x284E184 Offset: 0x284E184 VA: 0x284E184
	private Array GetEnumRawConstantValues() { }

	// RVA: 0x284DCC8 Offset: 0x284DCC8 VA: 0x284DCC8
	private void GetEnumData(out string[] enumNames, out Array enumValues) { }

	// RVA: 0x284E1B0 Offset: 0x284E1B0 VA: 0x284E1B0 Slot: 115
	public virtual Type GetEnumUnderlyingType() { }

	// RVA: 0x284E2B0 Offset: 0x284E2B0 VA: 0x284E2B0 Slot: 116
	public virtual bool IsEnumDefined(object value) { }

	// RVA: 0x284EB7C Offset: 0x284EB7C VA: 0x284EB7C Slot: 117
	public virtual string GetEnumName(object value) { }

	// RVA: 0x284EA18 Offset: 0x284EA18 VA: 0x284EA18
	private static int BinarySearch(Array array, object value) { }

	// RVA: 0x284E7B8 Offset: 0x284E7B8 VA: 0x284E7B8
	internal static bool IsIntegerType(Type t) { }

	// RVA: -1 Offset: -1 Slot: 118
	public abstract Type get_UnderlyingSystemType();

	[ComVisibleAttribute] // RVA: 0xD985E4 Offset: 0xD985E4 VA: 0xD985E4
	// RVA: 0x284EDA8 Offset: 0x284EDA8 VA: 0x284EDA8 Slot: 119
	public virtual bool IsSubclassOf(Type c) { }

	// RVA: 0x284EE80 Offset: 0x284EE80 VA: 0x284EE80 Slot: 120
	public virtual bool IsInstanceOfType(object o) { }

	// RVA: 0x284EEC8 Offset: 0x284EEC8 VA: 0x284EEC8 Slot: 121
	public virtual bool IsAssignableFrom(Type c) { }

	// RVA: 0x284F268 Offset: 0x284F268 VA: 0x284F268 Slot: 122
	public virtual bool IsEquivalentTo(Type other) { }

	// RVA: 0x284F0EC Offset: 0x284F0EC VA: 0x284F0EC
	internal bool ImplementInterface(Type ifaceType) { }

	// RVA: 0x284F2DC Offset: 0x284F2DC VA: 0x284F2DC
	internal string FormatTypeName() { }

	// RVA: 0x284F2F0 Offset: 0x284F2F0 VA: 0x284F2F0 Slot: 123
	internal virtual string FormatTypeName(bool serialization) { }

	// RVA: 0x284F350 Offset: 0x284F350 VA: 0x284F350 Slot: 3
	public override string ToString() { }

	// RVA: 0x284F3B8 Offset: 0x284F3B8 VA: 0x284F3B8 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x284F468 Offset: 0x284F468 VA: 0x284F468 Slot: 124
	public virtual bool Equals(Type o) { }

	// RVA: 0x284BD24 Offset: 0x284BD24 VA: 0x284BD24
	public static bool op_Equality(Type left, Type right) { }

	// RVA: 0x284BE44 Offset: 0x284BE44 VA: 0x284BE44
	public static bool op_Inequality(Type left, Type right) { }

	// RVA: 0x284F4C0 Offset: 0x284F4C0 VA: 0x284F4C0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x284F518 Offset: 0x284F518 VA: 0x284F518 Slot: 125
	public Type GetType() { }

	// RVA: 0x284F520 Offset: 0x284F520 VA: 0x284F520 Slot: 126
	public virtual bool get_IsSZArray() { }

	// RVA: 0x284F580 Offset: 0x284F580 VA: 0x284F580
	private static Type internal_from_name(string name, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x284F58C Offset: 0x284F58C VA: 0x284F58C
	public static Type GetType(string typeName) { }

	// RVA: 0x284F7C8 Offset: 0x284F7C8 VA: 0x284F7C8
	public static Type GetType(string typeName, bool throwOnError) { }

	// RVA: 0x284F62C Offset: 0x284F62C VA: 0x284F62C
	public static Type GetType(string typeName, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x284ADA0 Offset: 0x284ADA0 VA: 0x284ADA0
	public static Type GetTypeFromHandle(RuntimeTypeHandle handle) { }

	// RVA: 0x284F8B0 Offset: 0x284F8B0 VA: 0x284F8B0
	private static Type internal_from_handle(IntPtr handle) { }

	// RVA: 0x284F8B4 Offset: 0x284F8B4 VA: 0x284F8B4
	private static void .cctor() { }
}

// Namespace: System
[CLSCompliantAttribute] // RVA: 0xD8E504 Offset: 0xD8E504 VA: 0xD8E504
[ComVisibleAttribute] // RVA: 0xD8E504 Offset: 0xD8E504 VA: 0xD8E504
