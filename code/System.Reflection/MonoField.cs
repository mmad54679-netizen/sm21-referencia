// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64190-64273

internal class MonoField : RtFieldInfo // TypeDefIndex: 576
{
	// Fields
	internal IntPtr klass; // 0x10
	internal RuntimeFieldHandle fhandle; // 0x18
	private string name; // 0x20
	private Type type; // 0x28
	private FieldAttributes attrs; // 0x30

	// Properties
	public override FieldAttributes Attributes { get; }
	public override RuntimeFieldHandle FieldHandle { get; }
	public override Type FieldType { get; }
	public override Type ReflectedType { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x23DF950 Offset: 0x23DF950 VA: 0x23DF950 Slot: 17
	public override FieldAttributes get_Attributes() { }

	// RVA: 0x23DF958 Offset: 0x23DF958 VA: 0x23DF958 Slot: 18
	public override RuntimeFieldHandle get_FieldHandle() { }

	// RVA: 0x23DF960 Offset: 0x23DF960 VA: 0x23DF960
	private Type ResolveType() { }

	// RVA: 0x23DF964 Offset: 0x23DF964 VA: 0x23DF964 Slot: 19
	public override Type get_FieldType() { }

	// RVA: 0x23DF9F0 Offset: 0x23DF9F0 VA: 0x23DF9F0
	private Type GetParentType(bool declaring) { }

	// RVA: 0x23DF9F8 Offset: 0x23DF9F8 VA: 0x23DF9F8 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23DFA00 Offset: 0x23DFA00 VA: 0x23DFA00 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23DFA08 Offset: 0x23DFA08 VA: 0x23DFA08 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23DFA10 Offset: 0x23DFA10 VA: 0x23DFA10 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23DFA90 Offset: 0x23DFA90 VA: 0x23DFA90 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23DFB08 Offset: 0x23DFB08 VA: 0x23DFB08 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23DFB88 Offset: 0x23DFB88 VA: 0x23DFB88 Slot: 32
	internal override int GetFieldOffset() { }

	// RVA: 0x23DFB8C Offset: 0x23DFB8C VA: 0x23DFB8C
	private object GetValueInternal(object obj) { }

	// RVA: 0x23DFB90 Offset: 0x23DFB90 VA: 0x23DFB90 Slot: 20
	public override object GetValue(object obj) { }

	// RVA: 0x23DFDEC Offset: 0x23DFDEC VA: 0x23DFDEC Slot: 3
	public override string ToString() { }

	// RVA: 0x23DFE5C Offset: 0x23DFE5C VA: 0x23DFE5C
	private static void SetValueInternal(FieldInfo fi, object obj, object value) { }

	// RVA: 0x23DFE60 Offset: 0x23DFE60 VA: 0x23DFE60 Slot: 30
	public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	// RVA: 0x23E0108 Offset: 0x23E0108 VA: 0x23E0108 Slot: 34
	public override object GetRawConstantValue() { }

	// RVA: 0x23E010C Offset: 0x23E010C VA: 0x23E010C Slot: 14
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x23DFD44 Offset: 0x23DFD44 VA: 0x23DFD44
	private void CheckGeneric() { }

	// RVA: 0x23E0110 Offset: 0x23E0110 VA: 0x23E0110
	public void .ctor() { }
}

// Namespace: System.Reflection
