// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214491-214526

public sealed class ExtenderProvidedPropertyAttribute : Attribute // TypeDefIndex: 2673
{
	// Fields
	private PropertyDescriptor extenderProperty; // 0x10
	private IExtenderProvider provider; // 0x18
	private Type receiverType; // 0x20

	// Properties
	public IExtenderProvider Provider { get; }
	public Type ReceiverType { get; }

	// Methods

	// RVA: 0x2271898 Offset: 0x2271898 VA: 0x2271898
	internal static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider) { }

	// RVA: 0x2272900 Offset: 0x2272900 VA: 0x2272900
	public void .ctor() { }

	// RVA: 0x2272908 Offset: 0x2272908 VA: 0x2272908
	public IExtenderProvider get_Provider() { }

	// RVA: 0x2272910 Offset: 0x2272910 VA: 0x2272910
	public Type get_ReceiverType() { }

	// RVA: 0x2272918 Offset: 0x2272918 VA: 0x2272918 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2272A00 Offset: 0x2272A00 VA: 0x2272A00 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2272A08 Offset: 0x2272A08 VA: 0x2272A08 Slot: 6
	public override bool IsDefaultAttribute() { }
}

// Namespace: System.ComponentModel
