// namespace: System.Reflection.Emit
// kind: class
// source: dump.cs lines 65644-65706

public abstract class PropertyBuilder : PropertyInfo // TypeDefIndex: 608
{
	// Properties
	public override PropertyAttributes Attributes { get; }
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override Type PropertyType { get; }
	public override Type ReflectedType { get; }

	// Methods

	// RVA: 0x23D9238 Offset: 0x23D9238 VA: 0x23D9238 Slot: 17
	public override PropertyAttributes get_Attributes() { }

	// RVA: 0x23D9298 Offset: 0x23D9298 VA: 0x23D9298 Slot: 18
	public override bool get_CanRead() { }

	// RVA: 0x23D92F8 Offset: 0x23D92F8 VA: 0x23D92F8 Slot: 19
	public override bool get_CanWrite() { }

	// RVA: 0x23D9358 Offset: 0x23D9358 VA: 0x23D9358 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23D93B8 Offset: 0x23D93B8 VA: 0x23D93B8 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23D9418 Offset: 0x23D9418 VA: 0x23D9418 Slot: 22
	public override Type get_PropertyType() { }

	// RVA: 0x23D9478 Offset: 0x23D9478 VA: 0x23D9478 Slot: 26
	public override ParameterInfo[] GetIndexParameters() { }

	// RVA: 0x23D94D8 Offset: 0x23D94D8 VA: 0x23D94D8 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23D9518 Offset: 0x23D9518 VA: 0x23D9518 Slot: 23
	public override MethodInfo[] GetAccessors(bool nonPublic) { }

	// RVA: 0x23D9558 Offset: 0x23D9558 VA: 0x23D9558 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23D9598 Offset: 0x23D9598 VA: 0x23D9598 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23D95D8 Offset: 0x23D95D8 VA: 0x23D95D8 Slot: 25
	public override MethodInfo GetGetMethod(bool nonPublic) { }

	// RVA: 0x23D9618 Offset: 0x23D9618 VA: 0x23D9618 Slot: 28
	public override MethodInfo GetSetMethod(bool nonPublic) { }

	// RVA: 0x23D9658 Offset: 0x23D9658 VA: 0x23D9658 Slot: 30
	public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	// RVA: 0x23D9698 Offset: 0x23D9698 VA: 0x23D9698 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23D96D8 Offset: 0x23D96D8 VA: 0x23D96D8 Slot: 32
	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }
}

// Namespace: System.Reflection.Emit
