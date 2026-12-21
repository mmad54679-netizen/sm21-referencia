// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215835-215874

public abstract class TypeDescriptionProvider // TypeDefIndex: 2718
{
	// Fields
	private TypeDescriptionProvider _parent; // 0x10
	private TypeDescriptionProvider.EmptyCustomTypeDescriptor _emptyDescriptor; // 0x18

	// Methods

	// RVA: 0x238B120 Offset: 0x238B120 VA: 0x238B120
	protected void .ctor() { }

	// RVA: 0x2393B4C Offset: 0x2393B4C VA: 0x2393B4C Slot: 4
	public virtual object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args) { }

	// RVA: 0x2393C5C Offset: 0x2393C5C VA: 0x2393C5C Slot: 5
	public virtual IDictionary GetCache(object instance) { }

	// RVA: 0x2393C74 Offset: 0x2393C74 VA: 0x2393C74 Slot: 6
	public virtual ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	// RVA: 0x2393D18 Offset: 0x2393D18 VA: 0x2393D18 Slot: 7
	protected internal virtual IExtenderProvider[] GetExtenderProviders(object instance) { }

	// RVA: 0x2393DD8 Offset: 0x2393DD8 VA: 0x2393DD8
	public Type GetReflectionType(Type objectType) { }

	// RVA: 0x2393DE8 Offset: 0x2393DE8 VA: 0x2393DE8 Slot: 8
	public virtual Type GetReflectionType(Type objectType, object instance) { }

	// RVA: 0x2393E04 Offset: 0x2393E04 VA: 0x2393E04
	public ICustomTypeDescriptor GetTypeDescriptor(Type objectType) { }

	// RVA: 0x2393E14 Offset: 0x2393E14 VA: 0x2393E14
	public ICustomTypeDescriptor GetTypeDescriptor(object instance) { }

	// RVA: 0x2393EC0 Offset: 0x2393EC0 VA: 0x2393EC0 Slot: 9
	public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }
}

// Namespace: 
