// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64081-64131

internal sealed class MonoEvent : RuntimeEventInfo // TypeDefIndex: 573
{
	// Fields
	private IntPtr klass; // 0x18
	private IntPtr handle; // 0x20

	// Properties
	public override Type DeclaringType { get; }
	public override Type ReflectedType { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x23DF4B8 Offset: 0x23DF4B8 VA: 0x23DF4B8 Slot: 20
	public override MethodInfo GetAddMethod(bool nonPublic) { }

	// RVA: 0x23DF590 Offset: 0x23DF590 VA: 0x23DF590 Slot: 21
	public override MethodInfo GetRaiseMethod(bool nonPublic) { }

	// RVA: 0x23DF620 Offset: 0x23DF620 VA: 0x23DF620 Slot: 23
	public override MethodInfo GetRemoveMethod(bool nonPublic) { }

	// RVA: 0x23DF6B0 Offset: 0x23DF6B0 VA: 0x23DF6B0 Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23DF6E0 Offset: 0x23DF6E0 VA: 0x23DF6E0 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23DF710 Offset: 0x23DF710 VA: 0x23DF710 Slot: 8
	public override string get_Name() { }

	// RVA: 0x23DF740 Offset: 0x23DF740 VA: 0x23DF740 Slot: 3
	public override string ToString() { }

	// RVA: 0x23DF7C0 Offset: 0x23DF7C0 VA: 0x23DF7C0 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23DF840 Offset: 0x23DF840 VA: 0x23DF840 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23DF8B8 Offset: 0x23DF8B8 VA: 0x23DF8B8 Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23DF938 Offset: 0x23DF938 VA: 0x23DF938 Slot: 14
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x23DF93C Offset: 0x23DF93C VA: 0x23DF93C
	public void .ctor() { }
}

// Namespace: System.Reflection
