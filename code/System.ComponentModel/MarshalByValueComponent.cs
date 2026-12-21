// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214850-214890

public class MarshalByValueComponent : IComponent, IDisposable, IServiceProvider // TypeDefIndex: 2693
{
	// Fields
	private static readonly object EventDisposed; // 0x0
	private ISite site; // 0x10
	private EventHandlerList events; // 0x18

	// Properties
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDA4F64 Offset: 0xDA4F64 VA: 0xDA4F64
	[BrowsableAttribute] // RVA: 0xDA4F64 Offset: 0xDA4F64 VA: 0xDA4F64
	public virtual ISite Site { get; }

	// Methods

	// RVA: 0x22738EC Offset: 0x22738EC VA: 0x22738EC
	public void .ctor() { }

	// RVA: 0x22738F4 Offset: 0x22738F4 VA: 0x22738F4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2273968 Offset: 0x2273968 VA: 0x2273968 Slot: 7
	public virtual ISite get_Site() { }

	// RVA: 0x2273970 Offset: 0x2273970 VA: 0x2273970 Slot: 5
	public void Dispose() { }

	// RVA: 0x22739EC Offset: 0x22739EC VA: 0x22739EC Slot: 8
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x2273CB0 Offset: 0x2273CB0 VA: 0x2273CB0 Slot: 9
	public virtual object GetService(Type service) { }

	// RVA: 0x2273D80 Offset: 0x2273D80 VA: 0x2273D80 Slot: 3
	public override string ToString() { }

	// RVA: 0x2273EA8 Offset: 0x2273EA8 VA: 0x2273EA8
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
[ComVisibleAttribute] // RVA: 0xDA3598 Offset: 0xDA3598 VA: 0xDA3598
