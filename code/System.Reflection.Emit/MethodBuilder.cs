// namespace: System.Reflection.Emit
// kind: class
// source: dump.cs lines 65587-65635

public abstract class MethodBuilder : MethodInfo // TypeDefIndex: 605
{
	// Properties
	public override MethodAttributes Attributes { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override RuntimeMethodHandle MethodHandle { get; }
	public override Type ReflectedType { get; }

	// Methods

	// RVA: 0x23D8EB8 Offset: 0x23D8EB8 VA: 0x23D8EB8 Slot: 21
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x23D8F18 Offset: 0x23D8F18 VA: 0x23D8F18 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23D8F78 Offset: 0x23D8F78 VA: 0x23D8F78 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23D8FD8 Offset: 0x23D8FD8 VA: 0x23D8FD8 Slot: 18
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x23D9038 Offset: 0x23D9038 VA: 0x23D9038 Slot: 20
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x23D9078 Offset: 0x23D9078 VA: 0x23D9078 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23D90B8 Offset: 0x23D90B8 VA: 0x23D90B8 Slot: 45
	public override MethodInfo GetBaseDefinition() { }

	// RVA: 0x23D90F8 Offset: 0x23D90F8 VA: 0x23D90F8 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23D9138 Offset: 0x23D9138 VA: 0x23D9138 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23D9178 Offset: 0x23D9178 VA: 0x23D9178 Slot: 19
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x23D91B8 Offset: 0x23D91B8 VA: 0x23D91B8 Slot: 22
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x23D91F8 Offset: 0x23D91F8 VA: 0x23D91F8 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }
}

// Namespace: System.Reflection.Emit
