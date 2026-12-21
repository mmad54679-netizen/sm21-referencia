// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64796-64908

internal class MonoProperty : RuntimePropertyInfo // TypeDefIndex: 589
{
	// Fields
	internal IntPtr klass; // 0x10
	internal IntPtr prop; // 0x18
	private MonoPropertyInfo info; // 0x20
	private PInfo cached; // 0x50
	private MonoProperty.GetterAdapter cached_getter; // 0x58

	// Properties
	public override PropertyAttributes Attributes { get; }
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override Type PropertyType { get; }
	public override Type ReflectedType { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x23E15B4 Offset: 0x23E15B4 VA: 0x23E15B4
	private void CachePropertyInfo(PInfo flags) { }

	// RVA: 0x23E15FC Offset: 0x23E15FC VA: 0x23E15FC Slot: 17
	public override PropertyAttributes get_Attributes() { }

	// RVA: 0x23E1640 Offset: 0x23E1640 VA: 0x23E1640 Slot: 18
	public override bool get_CanRead() { }

	// RVA: 0x23E16B0 Offset: 0x23E16B0 VA: 0x23E16B0 Slot: 19
	public override bool get_CanWrite() { }

	// RVA: 0x23E1720 Offset: 0x23E1720 VA: 0x23E1720 Slot: 22
	public override Type get_PropertyType() { }

	// RVA: 0x23E1804 Offset: 0x23E1804 VA: 0x23E1804 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23E1848 Offset: 0x23E1848 VA: 0x23E1848 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23E188C Offset: 0x23E188C VA: 0x23E188C Slot: 8
	public override string get_Name() { }

	// RVA: 0x23E18D0 Offset: 0x23E18D0 VA: 0x23E18D0 Slot: 23
	public override MethodInfo[] GetAccessors(bool nonPublic) { }

	// RVA: 0x23E1AB0 Offset: 0x23E1AB0 VA: 0x23E1AB0 Slot: 25
	public override MethodInfo GetGetMethod(bool nonPublic) { }

	// RVA: 0x23E1B60 Offset: 0x23E1B60 VA: 0x23E1B60 Slot: 26
	public override ParameterInfo[] GetIndexParameters() { }

	// RVA: 0x23E1DA4 Offset: 0x23E1DA4 VA: 0x23E1DA4 Slot: 28
	public override MethodInfo GetSetMethod(bool nonPublic) { }

	// RVA: 0x23E1E54 Offset: 0x23E1E54 VA: 0x23E1E54 Slot: 35
	public override object GetConstantValue() { }

	// RVA: 0x23E1E5C Offset: 0x23E1E5C VA: 0x23E1E5C Slot: 36
	public override object GetRawConstantValue() { }

	// RVA: 0x23E1E60 Offset: 0x23E1E60 VA: 0x23E1E60 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23E1EDC Offset: 0x23E1EDC VA: 0x23E1EDC Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23E1F48 Offset: 0x23E1F48 VA: 0x23E1F48 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: -1 Offset: -1
	private static object GetterAdapterFrame<T, R>(MonoProperty.Getter<T, R> getter, object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191FBE0 Offset: 0x191FBE0 VA: 0x191FBE0
	|-MonoProperty.GetterAdapterFrame<object, object>
	*/

	// RVA: -1 Offset: -1
	private static object StaticGetterAdapterFrame<R>(MonoProperty.StaticGetter<R> getter, object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191FC74 Offset: 0x191FC74 VA: 0x191FC74
	|-MonoProperty.StaticGetterAdapterFrame<object>
	*/

	// RVA: 0x23E1FC4 Offset: 0x23E1FC4 VA: 0x23E1FC4
	private static MonoProperty.GetterAdapter CreateGetterDelegate(MethodInfo method) { }

	// RVA: 0x23E22BC Offset: 0x23E22BC VA: 0x23E22BC Slot: 29
	public override object GetValue(object obj, object[] index) { }

	// RVA: 0x23E22DC Offset: 0x23E22DC VA: 0x23E22DC Slot: 30
	public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	// RVA: 0x23E24F8 Offset: 0x23E24F8 VA: 0x23E24F8 Slot: 32
	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	// RVA: 0x23E271C Offset: 0x23E271C VA: 0x23E271C Slot: 33
	public override Type[] GetOptionalCustomModifiers() { }

	// RVA: 0x23E27A0 Offset: 0x23E27A0 VA: 0x23E27A0 Slot: 34
	public override Type[] GetRequiredCustomModifiers() { }

	// RVA: 0x23E281C Offset: 0x23E281C VA: 0x23E281C Slot: 14
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x23E2820 Offset: 0x23E2820 VA: 0x23E2820
	public void .ctor() { }
}

// Namespace: 
