// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87955-88027

internal sealed class SerializationFieldInfo : FieldInfo // TypeDefIndex: 1098
{
	// Fields
	private RuntimeFieldInfo m_field; // 0x10
	private string m_serializationName; // 0x18

	// Properties
	public override Module Module { get; }
	public override int MetadataToken { get; }
	public override string Name { get; }
	public override Type DeclaringType { get; }
	public override Type ReflectedType { get; }
	public override Type FieldType { get; }
	internal RuntimeFieldInfo FieldInfo { get; }
	public override RuntimeFieldHandle FieldHandle { get; }
	public override FieldAttributes Attributes { get; }

	// Methods

	// RVA: 0x1EBF458 Offset: 0x1EBF458 VA: 0x1EBF458 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x1EBF47C Offset: 0x1EBF47C VA: 0x1EBF47C Slot: 15
	public override int get_MetadataToken() { }

	// RVA: 0x1EBF4A0 Offset: 0x1EBF4A0 VA: 0x1EBF4A0
	internal void .ctor(RuntimeFieldInfo field, string namePrefix) { }

	// RVA: 0x1EBF538 Offset: 0x1EBF538 VA: 0x1EBF538 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1EBF540 Offset: 0x1EBF540 VA: 0x1EBF540 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x1EBF560 Offset: 0x1EBF560 VA: 0x1EBF560 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x1EBF580 Offset: 0x1EBF580 VA: 0x1EBF580 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x1EBF5A4 Offset: 0x1EBF5A4 VA: 0x1EBF5A4 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x1EBF5C8 Offset: 0x1EBF5C8 VA: 0x1EBF5C8 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x1EBF5F0 Offset: 0x1EBF5F0 VA: 0x1EBF5F0 Slot: 19
	public override Type get_FieldType() { }

	// RVA: 0x1EBF614 Offset: 0x1EBF614 VA: 0x1EBF614 Slot: 20
	public override object GetValue(object obj) { }

	// RVA: 0x1EBF638 Offset: 0x1EBF638 VA: 0x1EBF638
	internal object InternalGetValue(object obj) { }

	// RVA: 0x1EBF728 Offset: 0x1EBF728 VA: 0x1EBF728 Slot: 30
	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	// RVA: 0x1EBF74C Offset: 0x1EBF74C VA: 0x1EBF74C
	internal void InternalSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	// RVA: 0x1EBF884 Offset: 0x1EBF884 VA: 0x1EBF884
	internal RuntimeFieldInfo get_FieldInfo() { }

	// RVA: 0x1EBF88C Offset: 0x1EBF88C VA: 0x1EBF88C Slot: 18
	public override RuntimeFieldHandle get_FieldHandle() { }

	// RVA: 0x1EBF8B0 Offset: 0x1EBF8B0 VA: 0x1EBF8B0 Slot: 17
	public override FieldAttributes get_Attributes() { }
}

// Namespace: System.Runtime.Serialization
[ComVisibleAttribute] // RVA: 0xD91A94 Offset: 0xD91A94 VA: 0xD91A94
