// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64529-64625

internal class MonoCMethod : RuntimeConstructorInfo // TypeDefIndex: 581
{
	// Fields
	internal IntPtr mhandle; // 0x10
	private string name; // 0x18
	private Type reftype; // 0x20

	// Properties
	public override RuntimeMethodHandle MethodHandle { get; }
	public override MethodAttributes Attributes { get; }
	public override CallingConventions CallingConvention { get; }
	public override bool ContainsGenericParameters { get; }
	public override Type ReflectedType { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override bool IsSecurityCritical { get; }

	// Methods

	// RVA: 0x23DE798 Offset: 0x23DE798 VA: 0x23DE798 Slot: 19
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x23DE7F4 Offset: 0x23DE7F4 VA: 0x23DE7F4 Slot: 18
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x23DE804 Offset: 0x23DE804 VA: 0x23DE804 Slot: 42
	internal override ParameterInfo[] GetParametersInternal() { }

	// RVA: 0x23DE810 Offset: 0x23DE810 VA: 0x23DE810 Slot: 43
	internal override int GetParametersCount() { }

	// RVA: 0x23DE834 Offset: 0x23DE834 VA: 0x23DE834
	internal object InternalInvoke(object obj, object[] parameters, out Exception exc) { }

	[DebuggerHiddenAttribute] // RVA: 0xD99624 Offset: 0xD99624 VA: 0xD99624
	[DebuggerStepThroughAttribute] // RVA: 0xD99624 Offset: 0xD99624 VA: 0xD99624
	// RVA: 0x23DE838 Offset: 0x23DE838 VA: 0x23DE838 Slot: 22
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x23DE958 Offset: 0x23DE958 VA: 0x23DE958
	private object DoInvoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x23DEDCC Offset: 0x23DEDCC VA: 0x23DEDCC
	public object InternalInvoke(object obj, object[] parameters) { }

	[DebuggerStepThroughAttribute] // RVA: 0xD9965C Offset: 0xD9965C VA: 0xD9965C
	[DebuggerHiddenAttribute] // RVA: 0xD9965C Offset: 0xD9965C VA: 0xD9965C
	// RVA: 0x23DEFB4 Offset: 0x23DEFB4 VA: 0x23DEFB4 Slot: 44
	public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x23DEFCC Offset: 0x23DEFCC VA: 0x23DEFCC Slot: 20
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x23DEFD4 Offset: 0x23DEFD4 VA: 0x23DEFD4 Slot: 21
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x23DEFE0 Offset: 0x23DEFE0 VA: 0x23DEFE0 Slot: 23
	public override CallingConventions get_CallingConvention() { }

	// RVA: 0x23DF03C Offset: 0x23DF03C VA: 0x23DF03C Slot: 26
	public override bool get_ContainsGenericParameters() { }

	// RVA: 0x23DF06C Offset: 0x23DF06C VA: 0x23DF06C Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23DF074 Offset: 0x23DF074 VA: 0x23DF074 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23DF0D0 Offset: 0x23DF0D0 VA: 0x23DF0D0 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23DF0FC Offset: 0x23DF0FC VA: 0x23DF0FC Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23DF17C Offset: 0x23DF17C VA: 0x23DF17C Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23DF1F4 Offset: 0x23DF1F4 VA: 0x23DF1F4 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23DF274 Offset: 0x23DF274 VA: 0x23DF274 Slot: 3
	public override string ToString() { }

	// RVA: 0x23DF438 Offset: 0x23DF438 VA: 0x23DF438 Slot: 14
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x23DF43C Offset: 0x23DF43C VA: 0x23DF43C
	private static int get_core_clr_security_level() { }

	// RVA: 0x23DF444 Offset: 0x23DF444 VA: 0x23DF444 Slot: 28
	public override bool get_IsSecurityCritical() { }

	// RVA: 0x23DF44C Offset: 0x23DF44C VA: 0x23DF44C
	public void .ctor() { }
}

// Namespace: System.Reflection
