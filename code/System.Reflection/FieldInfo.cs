// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63751-63863

public abstract class FieldInfo : MemberInfo, _FieldInfo // TypeDefIndex: 565
{
	// Properties
	public abstract FieldAttributes Attributes { get; }
	public abstract RuntimeFieldHandle FieldHandle { get; }
	public abstract Type FieldType { get; }
	public override MemberTypes MemberType { get; }
	public bool IsLiteral { get; }
	public bool IsStatic { get; }
	public bool IsInitOnly { get; }
	public bool IsPublic { get; }
	public bool IsPrivate { get; }
	public bool IsFamily { get; }
	public bool IsAssembly { get; }
	public bool IsFamilyAndAssembly { get; }
	public bool IsNotSerialized { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 17
	public abstract FieldAttributes get_Attributes();

	// RVA: -1 Offset: -1 Slot: 18
	public abstract RuntimeFieldHandle get_FieldHandle();

	// RVA: 0x23DAE4C Offset: 0x23DAE4C VA: 0x23DAE4C
	protected void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 19
	public abstract Type get_FieldType();

	// RVA: -1 Offset: -1 Slot: 20
	public abstract object GetValue(object obj);

	// RVA: 0x23DAE54 Offset: 0x23DAE54 VA: 0x23DAE54 Slot: 7
	public override MemberTypes get_MemberType() { }

	// RVA: 0x23DAE5C Offset: 0x23DAE5C VA: 0x23DAE5C Slot: 21
	public bool get_IsLiteral() { }

	// RVA: 0x23DAE80 Offset: 0x23DAE80 VA: 0x23DAE80 Slot: 22
	public bool get_IsStatic() { }

	// RVA: 0x23DAEA4 Offset: 0x23DAEA4 VA: 0x23DAEA4 Slot: 23
	public bool get_IsInitOnly() { }

	// RVA: 0x23DAEC8 Offset: 0x23DAEC8 VA: 0x23DAEC8 Slot: 24
	public bool get_IsPublic() { }

	// RVA: 0x23DAEF4 Offset: 0x23DAEF4 VA: 0x23DAEF4 Slot: 25
	public bool get_IsPrivate() { }

	// RVA: 0x23DAF20 Offset: 0x23DAF20 VA: 0x23DAF20 Slot: 26
	public bool get_IsFamily() { }

	// RVA: 0x23DAF4C Offset: 0x23DAF4C VA: 0x23DAF4C Slot: 27
	public bool get_IsAssembly() { }

	// RVA: 0x23DAF78 Offset: 0x23DAF78 VA: 0x23DAF78 Slot: 28
	public bool get_IsFamilyAndAssembly() { }

	// RVA: 0x23DAFA4 Offset: 0x23DAFA4 VA: 0x23DAFA4 Slot: 29
	public bool get_IsNotSerialized() { }

	// RVA: -1 Offset: -1 Slot: 30
	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

	[DebuggerHiddenAttribute] // RVA: 0xD9951C Offset: 0xD9951C VA: 0xD9951C
	[DebuggerStepThroughAttribute] // RVA: 0xD9951C Offset: 0xD9951C VA: 0xD9951C
	// RVA: 0x23DAFC8 Offset: 0x23DAFC8 VA: 0x23DAFC8 Slot: 31
	public void SetValue(object obj, object value) { }

	// RVA: 0x23DAFE4 Offset: 0x23DAFE4 VA: 0x23DAFE4
	private static FieldInfo internal_from_handle_type(IntPtr field_handle, IntPtr type_handle) { }

	// RVA: 0x23DAFE8 Offset: 0x23DAFE8 VA: 0x23DAFE8
	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle) { }

	[ComVisibleAttribute] // RVA: 0xD99554 Offset: 0xD99554 VA: 0xD99554
	// RVA: 0x23DB080 Offset: 0x23DB080 VA: 0x23DB080
	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle, RuntimeTypeHandle declaringType) { }

	// RVA: 0x23DB1A4 Offset: 0x23DB1A4 VA: 0x23DB1A4 Slot: 32
	internal virtual int GetFieldOffset() { }

	[CLSCompliantAttribute] // RVA: 0xD99568 Offset: 0xD99568 VA: 0xD99568
	// RVA: 0x23DB210 Offset: 0x23DB210 VA: 0x23DB210 Slot: 33
	public virtual void SetValueDirect(TypedReference obj, object value) { }

	// RVA: 0x23DB290 Offset: 0x23DB290 VA: 0x23DB290
	private MarshalAsAttribute get_marshal_info() { }

	// RVA: 0x23DB294 Offset: 0x23DB294 VA: 0x23DB294
	internal object[] GetPseudoCustomAttributes() { }

	// RVA: 0x23DB4A0 Offset: 0x23DB4A0 VA: 0x23DB4A0 Slot: 34
	public virtual object GetRawConstantValue() { }

	// RVA: 0x23DB50C Offset: 0x23DB50C VA: 0x23DB50C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x23DB518 Offset: 0x23DB518 VA: 0x23DB518 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x23DB158 Offset: 0x23DB158 VA: 0x23DB158
	public static bool op_Equality(FieldInfo left, FieldInfo right) { }

	// RVA: 0x23DB520 Offset: 0x23DB520 VA: 0x23DB520
	public static bool op_Inequality(FieldInfo left, FieldInfo right) { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8F984 Offset: 0xD8F984 VA: 0xD8F984
