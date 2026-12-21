// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214450-214490

internal sealed class ExtendedPropertyDescriptor : PropertyDescriptor // TypeDefIndex: 2672
{
	// Fields
	private readonly ReflectPropertyDescriptor extenderInfo; // 0x88
	private readonly IExtenderProvider provider; // 0x90

	// Properties
	public override Type ComponentType { get; }
	public override bool IsReadOnly { get; }
	public override Type PropertyType { get; }
	public override string DisplayName { get; }

	// Methods

	// RVA: 0x22716FC Offset: 0x22716FC VA: 0x22716FC
	public void .ctor(ReflectPropertyDescriptor extenderInfo, Type receiverType, IExtenderProvider provider, Attribute[] attributes) { }

	// RVA: 0x2271918 Offset: 0x2271918 VA: 0x2271918 Slot: 13
	public override Type get_ComponentType() { }

	// RVA: 0x227193C Offset: 0x227193C VA: 0x227193C Slot: 15
	public override bool get_IsReadOnly() { }

	// RVA: 0x2271A2C Offset: 0x2271A2C VA: 0x2271A2C Slot: 16
	public override Type get_PropertyType() { }

	// RVA: 0x2271A60 Offset: 0x2271A60 VA: 0x2271A60 Slot: 9
	public override string get_DisplayName() { }

	// RVA: 0x2271ECC Offset: 0x2271ECC VA: 0x2271ECC Slot: 17
	public override object GetValue(object comp) { }

	// RVA: 0x2272030 Offset: 0x2272030 VA: 0x2272030 Slot: 19
	public override void SetValue(object component, object value) { }

	// RVA: 0x22724A8 Offset: 0x22724A8 VA: 0x22724A8 Slot: 20
	public override bool ShouldSerializeValue(object comp) { }
}

// Namespace: System.ComponentModel
[AttributeUsageAttribute] // RVA: 0xDA331C Offset: 0xDA331C VA: 0xDA331C
