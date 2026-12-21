// namespace: System.Reflection.Emit
// kind: class
// source: dump.cs lines 65458-65570

public abstract class GenericTypeParameterBuilder : TypeInfo // TypeDefIndex: 602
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

	// RVA: 0x23D85B8 Offset: 0x23D85B8 VA: 0x23D85B8 Slot: 24
	public override Assembly get_Assembly() { }

	// RVA: 0x23D8618 Offset: 0x23D8618 VA: 0x23D8618 Slot: 28
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x23D8678 Offset: 0x23D8678 VA: 0x23D8678 Slot: 30
	public override Type get_BaseType() { }

	// RVA: 0x23D86D8 Offset: 0x23D86D8 VA: 0x23D86D8 Slot: 26
	public override string get_FullName() { }

	// RVA: 0x23D8738 Offset: 0x23D8738 VA: 0x23D8738 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x23D8798 Offset: 0x23D8798 VA: 0x23D8798 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23D87F8 Offset: 0x23D87F8 VA: 0x23D87F8 Slot: 27
	public override string get_Namespace() { }

	// RVA: 0x23D8858 Offset: 0x23D8858 VA: 0x23D8858 Slot: 108
	public override Type GetElementType() { }

	// RVA: 0x23D88B8 Offset: 0x23D88B8 VA: 0x23D88B8 Slot: 118
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x23D88F8 Offset: 0x23D88F8 VA: 0x23D88F8 Slot: 99
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x23D8938 Offset: 0x23D8938 VA: 0x23D8938 Slot: 34
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisibleAttribute] // RVA: 0xD99788 Offset: 0xD99788 VA: 0xD99788
	// RVA: 0x23D8978 Offset: 0x23D8978 VA: 0x23D8978 Slot: 36
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x23D89B8 Offset: 0x23D89B8 VA: 0x23D89B8 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23D89F8 Offset: 0x23D89F8 VA: 0x23D89F8 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23D8A38 Offset: 0x23D8A38 VA: 0x23D8A38 Slot: 50
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D8A78 Offset: 0x23D8A78 VA: 0x23D8A78 Slot: 44
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D8AB8 Offset: 0x23D8AB8 VA: 0x23D8AB8 Slot: 47
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x23D8AF8 Offset: 0x23D8AF8 VA: 0x23D8AF8 Slot: 48
	public override Type[] GetInterfaces() { }

	// RVA: 0x23D8B38 Offset: 0x23D8B38 VA: 0x23D8B38 Slot: 63
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x23D8B78 Offset: 0x23D8B78 VA: 0x23D8B78 Slot: 41
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x23D8BB8 Offset: 0x23D8BB8 VA: 0x23D8BB8 Slot: 43
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	// RVA: 0x23D8BF8 Offset: 0x23D8BF8 VA: 0x23D8BF8 Slot: 59
	public override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D8C38 Offset: 0x23D8C38 VA: 0x23D8C38 Slot: 57
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x23D8C78 Offset: 0x23D8C78 VA: 0x23D8C78 Slot: 56
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x23D8CB8 Offset: 0x23D8CB8 VA: 0x23D8CB8 Slot: 112
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x23D8CF8 Offset: 0x23D8CF8 VA: 0x23D8CF8 Slot: 23
	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	// RVA: 0x23D8D38 Offset: 0x23D8D38 VA: 0x23D8D38 Slot: 100
	protected override bool IsArrayImpl() { }

	// RVA: 0x23D8D78 Offset: 0x23D8D78 VA: 0x23D8D78 Slot: 101
	protected override bool IsByRefImpl() { }

	// RVA: 0x23D8DB8 Offset: 0x23D8DB8 VA: 0x23D8DB8 Slot: 104
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x23D8DF8 Offset: 0x23D8DF8 VA: 0x23D8DF8 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23D8E38 Offset: 0x23D8E38 VA: 0x23D8E38 Slot: 102
	protected override bool IsPointerImpl() { }

	// RVA: 0x23D8E78 Offset: 0x23D8E78 VA: 0x23D8E78 Slot: 103
	protected override bool IsPrimitiveImpl() { }
}

// Namespace: System.Reflection.Emit
