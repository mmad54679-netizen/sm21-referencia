// namespace: System.Reflection.Emit
// kind: class
// source: dump.cs lines 170186-170235

public sealed class DynamicMethod : MethodInfo // TypeDefIndex: 1602
{
	// Properties
	public override MethodAttributes Attributes { get; }
	public override Type DeclaringType { get; }
	public override RuntimeMethodHandle MethodHandle { get; }
	public override string Name { get; }
	public override Type ReflectedType { get; }

	// Methods

	// RVA: 0x23D7658 Offset: 0x23D7658 VA: 0x23D7658 Slot: 21
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x23D7698 Offset: 0x23D7698 VA: 0x23D7698 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23D76D8 Offset: 0x23D76D8 VA: 0x23D76D8 Slot: 20
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x23D7718 Offset: 0x23D7718 VA: 0x23D7718 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23D7758 Offset: 0x23D7758 VA: 0x23D7758 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23D7798 Offset: 0x23D7798 VA: 0x23D7798 Slot: 45
	public override MethodInfo GetBaseDefinition() { }

	// RVA: 0x23D77D8 Offset: 0x23D77D8 VA: 0x23D77D8 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23D7818 Offset: 0x23D7818 VA: 0x23D7818 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23D7858 Offset: 0x23D7858 VA: 0x23D7858 Slot: 19
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x23D7898 Offset: 0x23D7898 VA: 0x23D7898 Slot: 18
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x23D78D8 Offset: 0x23D78D8 VA: 0x23D78D8 Slot: 22
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x23D7918 Offset: 0x23D7918 VA: 0x23D7918 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }
}

// Namespace: System.Globalization
[ExtensionAttribute] // RVA: 0xD95B48 Offset: 0xD95B48 VA: 0xD95B48
