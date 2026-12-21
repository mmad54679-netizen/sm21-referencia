// namespace: System
// kind: class
// source: dump.cs lines 55342-55368

public abstract class MarshalByRefObject // TypeDefIndex: 371
{
	// Fields
	private object _identity; // 0x10

	// Properties
	internal ServerIdentity ObjectIdentity { get; set; }

	// Methods

	// RVA: 0x1FD6FC8 Offset: 0x1FD6FC8 VA: 0x1FD6FC8
	protected void .ctor() { }

	// RVA: 0x1FD6FCC Offset: 0x1FD6FCC VA: 0x1FD6FCC
	internal ServerIdentity get_ObjectIdentity() { }

	// RVA: 0x1FD709C Offset: 0x1FD709C VA: 0x1FD709C
	internal void set_ObjectIdentity(ServerIdentity value) { }

	// RVA: 0x1FD70F8 Offset: 0x1FD70F8 VA: 0x1FD70F8 Slot: 4
	public virtual ObjRef CreateObjRef(Type requestedType) { }

	// RVA: 0x1FD7154 Offset: 0x1FD7154 VA: 0x1FD7154 Slot: 5
	public virtual object InitializeLifetimeService() { }
}

// Namespace: System
