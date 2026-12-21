// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 213784-213810

public abstract class CustomTypeDescriptor : ICustomTypeDescriptor // TypeDefIndex: 2648
{
	// Fields
	private ICustomTypeDescriptor _parent; // 0x10

	// Methods

	// RVA: 0x226C204 Offset: 0x226C204 VA: 0x226C204
	protected void .ctor() { }

	// RVA: 0x226C20C Offset: 0x226C20C VA: 0x226C20C Slot: 9
	public virtual AttributeCollection GetAttributes() { }

	// RVA: 0x226C2F0 Offset: 0x226C2F0 VA: 0x226C2F0 Slot: 10
	public virtual TypeConverter GetConverter() { }

	// RVA: 0x226C3CC Offset: 0x226C3CC VA: 0x226C3CC Slot: 11
	public virtual PropertyDescriptorCollection GetProperties() { }

	// RVA: 0x226C4B4 Offset: 0x226C4B4 VA: 0x226C4B4 Slot: 12
	public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes) { }

	// RVA: 0x226C5B0 Offset: 0x226C5B0 VA: 0x226C5B0 Slot: 13
	public virtual object GetPropertyOwner(PropertyDescriptor pd) { }
}

// Namespace: System.ComponentModel
