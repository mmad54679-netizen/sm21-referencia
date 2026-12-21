// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 213948-213984

internal sealed class DelegatingTypeDescriptionProvider : TypeDescriptionProvider // TypeDefIndex: 2655
{
	// Fields
	private Type _type; // 0x20

	// Properties
	internal TypeDescriptionProvider Provider { get; }

	// Methods

	// RVA: 0x226D228 Offset: 0x226D228 VA: 0x226D228
	internal void .ctor(Type type) { }

	// RVA: 0x226D254 Offset: 0x226D254 VA: 0x226D254
	internal TypeDescriptionProvider get_Provider() { }

	// RVA: 0x226D2C0 Offset: 0x226D2C0 VA: 0x226D2C0 Slot: 4
	public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args) { }

	// RVA: 0x226D314 Offset: 0x226D314 VA: 0x226D314 Slot: 5
	public override IDictionary GetCache(object instance) { }

	// RVA: 0x226D348 Offset: 0x226D348 VA: 0x226D348 Slot: 6
	public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	// RVA: 0x226D37C Offset: 0x226D37C VA: 0x226D37C Slot: 7
	protected internal override IExtenderProvider[] GetExtenderProviders(object instance) { }

	// RVA: 0x226D3B0 Offset: 0x226D3B0 VA: 0x226D3B0 Slot: 8
	public override Type GetReflectionType(Type objectType, object instance) { }

	// RVA: 0x226D3EC Offset: 0x226D3EC VA: 0x226D3EC Slot: 9
	public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }
}

// Namespace: System.ComponentModel
[AttributeUsageAttribute] // RVA: 0xDA3198 Offset: 0xDA3198 VA: 0xDA3198
