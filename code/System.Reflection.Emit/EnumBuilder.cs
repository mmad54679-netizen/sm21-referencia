// namespace: System.Reflection.Emit
// kind: class
// source: dump.cs lines 65294-65406

public abstract class EnumBuilder : TypeInfo // TypeDefIndex: 599
{
	// Properties
	public override Assembly Assembly { get; }
	public override string AssemblyQualifiedName { get; }
	public override Type BaseType { get; }
	public override string FullName { get; }
	public override Module Module { get; }
	public override string Name { get; }
	public override string Namespace { get; }
	public override Type UnderlyingSystemType { get; }

	// Methods

	// RVA: 0x23D7958 Offset: 0x23D7958 VA: 0x23D7958 Slot: 24
	public override Assembly get_Assembly() { }

	// RVA: 0x23D79B8 Offset: 0x23D79B8 VA: 0x23D79B8 Slot: 28
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x23D7A18 Offset: 0x23D7A18 VA: 0x23D7A18 Slot: 30
	public override Type get_BaseType() { }

	// RVA: 0x23D7A78 Offset: 0x23D7A78 VA: 0x23D7A78 Slot: 26
	public override string get_FullName() { }

	// RVA: 0x23D7AD8 Offset: 0x23D7AD8 VA: 0x23D7AD8 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x23D7B38 Offset: 0x23D7B38 VA: 0x23D7B38 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23D7B98 Offset: 0x23D7B98 VA: 0x23D7B98 Slot: 27
	public override string get_Namespace() { }

	// RVA: 0x23D7BF8 Offset: 0x23D7BF8 VA: 0x23D7BF8 Slot: 108
	public override Type GetElementType() { }

	// RVA: 0x23D7C58 Offset: 0x23D7C58 VA: 0x23D7C58 Slot: 118
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x23D7C98 Offset: 0x23D7C98 VA: 0x23D7C98 Slot: 99
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x23D7CD8 Offset: 0x23D7CD8 VA: 0x23D7CD8 Slot: 34
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisibleAttribute] // RVA: 0xD99774 Offset: 0xD99774 VA: 0xD99774
	// RVA: 0x23D7D18 Offset: 0x23D7D18 VA: 0x23D7D18 Slot: 36
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x23D7D58 Offset: 0x23D7D58 VA: 0x23D7D58 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23D7D98 Offset: 0x23D7D98 VA: 0x23D7D98 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23D7DD8 Offset: 0x23D7DD8 VA: 0x23D7DD8 Slot: 50
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D7E18 Offset: 0x23D7E18 VA: 0x23D7E18 Slot: 44
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D7E58 Offset: 0x23D7E58 VA: 0x23D7E58 Slot: 47
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x23D7E98 Offset: 0x23D7E98 VA: 0x23D7E98 Slot: 48
	public override Type[] GetInterfaces() { }

	// RVA: 0x23D7ED8 Offset: 0x23D7ED8 VA: 0x23D7ED8 Slot: 63
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x23D7F18 Offset: 0x23D7F18 VA: 0x23D7F18 Slot: 41
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x23D7F58 Offset: 0x23D7F58 VA: 0x23D7F58 Slot: 43
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	// RVA: 0x23D7F98 Offset: 0x23D7F98 VA: 0x23D7F98 Slot: 59
	public override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D7FD8 Offset: 0x23D7FD8 VA: 0x23D7FD8 Slot: 57
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x23D8018 Offset: 0x23D8018 VA: 0x23D8018 Slot: 56
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x23D8058 Offset: 0x23D8058 VA: 0x23D8058 Slot: 112
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x23D8098 Offset: 0x23D8098 VA: 0x23D8098 Slot: 23
	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	// RVA: 0x23D80D8 Offset: 0x23D80D8 VA: 0x23D80D8 Slot: 100
	protected override bool IsArrayImpl() { }

	// RVA: 0x23D8118 Offset: 0x23D8118 VA: 0x23D8118 Slot: 101
	protected override bool IsByRefImpl() { }

	// RVA: 0x23D8158 Offset: 0x23D8158 VA: 0x23D8158 Slot: 104
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x23D8198 Offset: 0x23D8198 VA: 0x23D8198 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23D81D8 Offset: 0x23D81D8 VA: 0x23D81D8 Slot: 102
	protected override bool IsPointerImpl() { }

	// RVA: 0x23D8218 Offset: 0x23D8218 VA: 0x23D8218 Slot: 103
	protected override bool IsPrimitiveImpl() { }
}

// Namespace: System.Reflection.Emit
