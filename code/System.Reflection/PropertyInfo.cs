// namespace: System.Reflection
// kind: class
// source: dump.cs lines 65098-65215

public abstract class PropertyInfo : MemberInfo, _PropertyInfo // TypeDefIndex: 594
{
	// Properties
	public abstract PropertyAttributes Attributes { get; }
	public abstract bool CanRead { get; }
	public abstract bool CanWrite { get; }
	public virtual MethodInfo GetMethod { get; }
	public virtual MethodInfo SetMethod { get; }
	public override MemberTypes MemberType { get; }
	public abstract Type PropertyType { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 17
	public abstract PropertyAttributes get_Attributes();

	// RVA: -1 Offset: -1 Slot: 18
	public abstract bool get_CanRead();

	// RVA: -1 Offset: -1 Slot: 19
	public abstract bool get_CanWrite();

	// RVA: 0x23E37E0 Offset: 0x23E37E0 VA: 0x23E37E0 Slot: 20
	public virtual MethodInfo get_GetMethod() { }

	// RVA: 0x23E37F4 Offset: 0x23E37F4 VA: 0x23E37F4 Slot: 21
	public virtual MethodInfo get_SetMethod() { }

	// RVA: 0x23E3808 Offset: 0x23E3808 VA: 0x23E3808 Slot: 7
	public override MemberTypes get_MemberType() { }

	// RVA: -1 Offset: -1 Slot: 22
	public abstract Type get_PropertyType();

	// RVA: 0x23E3810 Offset: 0x23E3810 VA: 0x23E3810
	protected void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 23
	public abstract MethodInfo[] GetAccessors(bool nonPublic);

	// RVA: 0x23E3818 Offset: 0x23E3818 VA: 0x23E3818 Slot: 24
	public MethodInfo GetGetMethod() { }

	// RVA: -1 Offset: -1 Slot: 25
	public abstract MethodInfo GetGetMethod(bool nonPublic);

	// RVA: -1 Offset: -1 Slot: 26
	public abstract ParameterInfo[] GetIndexParameters();

	// RVA: 0x23E382C Offset: 0x23E382C VA: 0x23E382C Slot: 27
	public MethodInfo GetSetMethod() { }

	// RVA: -1 Offset: -1 Slot: 28
	public abstract MethodInfo GetSetMethod(bool nonPublic);

	[DebuggerStepThroughAttribute] // RVA: 0xD99694 Offset: 0xD99694 VA: 0xD99694
	[DebuggerHiddenAttribute] // RVA: 0xD99694 Offset: 0xD99694 VA: 0xD99694
	// RVA: 0x23E3840 Offset: 0x23E3840 VA: 0x23E3840 Slot: 29
	public virtual object GetValue(object obj, object[] index) { }

	[DebuggerHiddenAttribute] // RVA: 0xD996CC Offset: 0xD996CC VA: 0xD996CC
	[DebuggerStepThroughAttribute] // RVA: 0xD996CC Offset: 0xD996CC VA: 0xD996CC
	// RVA: 0x23E3860 Offset: 0x23E3860 VA: 0x23E3860
	public object GetValue(object obj) { }

	// RVA: -1 Offset: -1 Slot: 30
	public abstract object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

	[DebuggerStepThroughAttribute] // RVA: 0xD99704 Offset: 0xD99704 VA: 0xD99704
	[DebuggerHiddenAttribute] // RVA: 0xD99704 Offset: 0xD99704 VA: 0xD99704
	// RVA: 0x23E3880 Offset: 0x23E3880 VA: 0x23E3880 Slot: 31
	public virtual void SetValue(object obj, object value, object[] index) { }

	[DebuggerHiddenAttribute] // RVA: 0xD9973C Offset: 0xD9973C VA: 0xD9973C
	[DebuggerStepThroughAttribute] // RVA: 0xD9973C Offset: 0xD9973C VA: 0xD9973C
	// RVA: 0x23E38A0 Offset: 0x23E38A0 VA: 0x23E38A0
	public void SetValue(object obj, object value) { }

	// RVA: -1 Offset: -1 Slot: 32
	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

	// RVA: 0x23E38C0 Offset: 0x23E38C0 VA: 0x23E38C0 Slot: 33
	public virtual Type[] GetOptionalCustomModifiers() { }

	// RVA: 0x23E3928 Offset: 0x23E3928 VA: 0x23E3928 Slot: 34
	public virtual Type[] GetRequiredCustomModifiers() { }

	// RVA: 0x23E3990 Offset: 0x23E3990 VA: 0x23E3990
	private static NotImplementedException CreateNIE() { }

	// RVA: 0x23E39EC Offset: 0x23E39EC VA: 0x23E39EC Slot: 35
	public virtual object GetConstantValue() { }

	// RVA: 0x23E3A30 Offset: 0x23E3A30 VA: 0x23E3A30 Slot: 36
	public virtual object GetRawConstantValue() { }

	// RVA: 0x23E3A74 Offset: 0x23E3A74 VA: 0x23E3A74 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x23E3A80 Offset: 0x23E3A80 VA: 0x23E3A80 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x23DC098 Offset: 0x23DC098 VA: 0x23DC098
	public static bool op_Equality(PropertyInfo left, PropertyInfo right) { }

	// RVA: 0x23DC03C Offset: 0x23DC03C VA: 0x23DC03C
	public static bool op_Inequality(PropertyInfo left, PropertyInfo right) { }

	// RVA: 0x23E3A88 Offset: 0x23E3A88 VA: 0x23E3A88
	private static PropertyInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle) { }

	// RVA: 0x23E3A8C Offset: 0x23E3A8C VA: 0x23E3A8C
	internal static PropertyInfo GetPropertyFromHandle(RuntimePropertyHandle handle, RuntimeTypeHandle reflectedType) { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8FD04 Offset: 0xD8FD04 VA: 0xD8FD04
[Serializable]
