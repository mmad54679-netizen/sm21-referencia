// namespace: System.Data
// kind: class
// source: dump.cs lines 320675-320725

internal sealed class DataColumnPropertyDescriptor : PropertyDescriptor // TypeDefIndex: 5309
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF917C Offset: 0xDF917C VA: 0xDF917C
	private readonly DataColumn <Column>k__BackingField; // 0x88

	// Properties
	public override AttributeCollection Attributes { get; }
	internal DataColumn Column { get; }
	public override Type ComponentType { get; }
	public override bool IsReadOnly { get; }
	public override Type PropertyType { get; }

	// Methods

	// RVA: 0x223ED98 Offset: 0x223ED98 VA: 0x223ED98
	internal void .ctor(DataColumn dataColumn) { }

	// RVA: 0x223EDD4 Offset: 0x223EDD4 VA: 0x223EDD4 Slot: 6
	public override AttributeCollection get_Attributes() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF930C Offset: 0xDF930C VA: 0xDF930C
	// RVA: 0x223EF80 Offset: 0x223EF80 VA: 0x223EF80
	internal DataColumn get_Column() { }

	// RVA: 0x223EF88 Offset: 0x223EF88 VA: 0x223EF88 Slot: 13
	public override Type get_ComponentType() { }

	// RVA: 0x223EFF8 Offset: 0x223EFF8 VA: 0x223EFF8 Slot: 15
	public override bool get_IsReadOnly() { }

	// RVA: 0x223F014 Offset: 0x223F014 VA: 0x223F014 Slot: 16
	public override Type get_PropertyType() { }

	// RVA: 0x223F030 Offset: 0x223F030 VA: 0x223F030 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x223F0B0 Offset: 0x223F0B0 VA: 0x223F0B0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x223F0D0 Offset: 0x223F0D0 VA: 0x223F0D0 Slot: 17
	public override object GetValue(object component) { }

	// RVA: 0x223F16C Offset: 0x223F16C VA: 0x223F16C Slot: 19
	public override void SetValue(object component, object value) { }

	// RVA: 0x223F254 Offset: 0x223F254 VA: 0x223F254 Slot: 20
	public override bool ShouldSerializeValue(object component) { }
}

// Namespace: System.Data
