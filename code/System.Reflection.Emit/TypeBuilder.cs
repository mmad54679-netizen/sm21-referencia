// namespace: System.Reflection.Emit
// kind: class
// source: dump.cs lines 65711-65826

public abstract class TypeBuilder : TypeInfo // TypeDefIndex: 610
{
	// Fields
	public const int UnspecifiedTypeSize = 0;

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

	// RVA: 0x23D9718 Offset: 0x23D9718 VA: 0x23D9718 Slot: 24
	public override Assembly get_Assembly() { }

	// RVA: 0x23D9778 Offset: 0x23D9778 VA: 0x23D9778 Slot: 28
	public override string get_AssemblyQualifiedName() { }

	// RVA: 0x23D97D8 Offset: 0x23D97D8 VA: 0x23D97D8 Slot: 30
	public override Type get_BaseType() { }

	// RVA: 0x23D9838 Offset: 0x23D9838 VA: 0x23D9838 Slot: 26
	public override string get_FullName() { }

	// RVA: 0x23D9898 Offset: 0x23D9898 VA: 0x23D9898 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x23D98F8 Offset: 0x23D98F8 VA: 0x23D98F8 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23D9958 Offset: 0x23D9958 VA: 0x23D9958 Slot: 27
	public override string get_Namespace() { }

	// RVA: 0x23D99B8 Offset: 0x23D99B8 VA: 0x23D99B8 Slot: 108
	public override Type GetElementType() { }

	// RVA: 0x23D9A18 Offset: 0x23D9A18 VA: 0x23D9A18 Slot: 118
	public override Type get_UnderlyingSystemType() { }

	// RVA: 0x23D9A58 Offset: 0x23D9A58 VA: 0x23D9A58 Slot: 99
	protected override TypeAttributes GetAttributeFlagsImpl() { }

	// RVA: 0x23D9A98 Offset: 0x23D9A98 VA: 0x23D9A98 Slot: 34
	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisibleAttribute] // RVA: 0xD9979C Offset: 0xD9979C VA: 0xD9979C
	// RVA: 0x23D9AD8 Offset: 0x23D9AD8 VA: 0x23D9AD8 Slot: 36
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	// RVA: 0x23D9B18 Offset: 0x23D9B18 VA: 0x23D9B18 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23D9B58 Offset: 0x23D9B58 VA: 0x23D9B58 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23D9B98 Offset: 0x23D9B98 VA: 0x23D9B98 Slot: 50
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D9BD8 Offset: 0x23D9BD8 VA: 0x23D9BD8 Slot: 44
	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D9C18 Offset: 0x23D9C18 VA: 0x23D9C18 Slot: 47
	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	// RVA: 0x23D9C58 Offset: 0x23D9C58 VA: 0x23D9C58 Slot: 48
	public override Type[] GetInterfaces() { }

	// RVA: 0x23D9C98 Offset: 0x23D9C98 VA: 0x23D9C98 Slot: 63
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	// RVA: 0x23D9CD8 Offset: 0x23D9CD8 VA: 0x23D9CD8 Slot: 41
	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x23D9D18 Offset: 0x23D9D18 VA: 0x23D9D18 Slot: 43
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	// RVA: 0x23D9D58 Offset: 0x23D9D58 VA: 0x23D9D58 Slot: 59
	public override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	// RVA: 0x23D9D98 Offset: 0x23D9D98 VA: 0x23D9D98 Slot: 57
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	// RVA: 0x23D9DD8 Offset: 0x23D9DD8 VA: 0x23D9DD8 Slot: 56
	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x23D9E18 Offset: 0x23D9E18 VA: 0x23D9E18 Slot: 112
	protected override bool HasElementTypeImpl() { }

	// RVA: 0x23D9E58 Offset: 0x23D9E58 VA: 0x23D9E58 Slot: 23
	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	// RVA: 0x23D9E98 Offset: 0x23D9E98 VA: 0x23D9E98 Slot: 100
	protected override bool IsArrayImpl() { }

	// RVA: 0x23D9ED8 Offset: 0x23D9ED8 VA: 0x23D9ED8 Slot: 101
	protected override bool IsByRefImpl() { }

	// RVA: 0x23D9F18 Offset: 0x23D9F18 VA: 0x23D9F18 Slot: 104
	protected override bool IsCOMObjectImpl() { }

	// RVA: 0x23D9F58 Offset: 0x23D9F58 VA: 0x23D9F58 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23D9F98 Offset: 0x23D9F98 VA: 0x23D9F98 Slot: 102
	protected override bool IsPointerImpl() { }

	// RVA: 0x23D9FD8 Offset: 0x23D9FD8 VA: 0x23D9FD8 Slot: 103
	protected override bool IsPrimitiveImpl() { }
}

// Namespace: System.Reflection.Emit
