// namespace: System.Reflection.Emit
// kind: class
// source: dump.cs lines 65241-65289

public abstract class ConstructorBuilder : ConstructorInfo // TypeDefIndex: 597
{
	// Properties
	public override MethodAttributes Attributes { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override RuntimeMethodHandle MethodHandle { get; }
	public override Type ReflectedType { get; }

	// Methods

	// RVA: 0x23D72D8 Offset: 0x23D72D8 VA: 0x23D72D8 Slot: 21
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x23D7338 Offset: 0x23D7338 VA: 0x23D7338 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23D7398 Offset: 0x23D7398 VA: 0x23D7398 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23D73F8 Offset: 0x23D73F8 VA: 0x23D73F8 Slot: 18
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x23D7458 Offset: 0x23D7458 VA: 0x23D7458 Slot: 20
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x23D7498 Offset: 0x23D7498 VA: 0x23D7498 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23D74D8 Offset: 0x23D74D8 VA: 0x23D74D8 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23D7518 Offset: 0x23D7518 VA: 0x23D7518 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23D7558 Offset: 0x23D7558 VA: 0x23D7558 Slot: 19
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x23D7598 Offset: 0x23D7598 VA: 0x23D7598 Slot: 22
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x23D75D8 Offset: 0x23D75D8 VA: 0x23D75D8 Slot: 44
	public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x23D7618 Offset: 0x23D7618 VA: 0x23D7618 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }
}

// Namespace: System.Reflection.Emit
