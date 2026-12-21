// namespace: System.Reflection.Emit
// kind: class
// source: dump.cs lines 65411-65457

public abstract class FieldBuilder : FieldInfo // TypeDefIndex: 601
{
	// Properties
	public override FieldAttributes Attributes { get; }
	public override Type DeclaringType { get; }
	public override Type FieldType { get; }
	public override string Name { get; }
	public override RuntimeFieldHandle FieldHandle { get; }
	public override Type ReflectedType { get; }

	// Methods

	// RVA: 0x23D8258 Offset: 0x23D8258 VA: 0x23D8258 Slot: 17
	public override FieldAttributes get_Attributes() { }

	// RVA: 0x23D82B8 Offset: 0x23D82B8 VA: 0x23D82B8 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23D8318 Offset: 0x23D8318 VA: 0x23D8318 Slot: 19
	public override Type get_FieldType() { }

	// RVA: 0x23D8378 Offset: 0x23D8378 VA: 0x23D8378 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23D83D8 Offset: 0x23D83D8 VA: 0x23D83D8 Slot: 20
	public override object GetValue(object obj) { }

	// RVA: 0x23D8438 Offset: 0x23D8438 VA: 0x23D8438 Slot: 18
	public override RuntimeFieldHandle get_FieldHandle() { }

	// RVA: 0x23D8478 Offset: 0x23D8478 VA: 0x23D8478 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23D84B8 Offset: 0x23D84B8 VA: 0x23D84B8 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23D84F8 Offset: 0x23D84F8 VA: 0x23D84F8 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23D8538 Offset: 0x23D8538 VA: 0x23D8538 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23D8578 Offset: 0x23D8578 VA: 0x23D8578 Slot: 30
	public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }
}

// Namespace: System.Reflection.Emit
