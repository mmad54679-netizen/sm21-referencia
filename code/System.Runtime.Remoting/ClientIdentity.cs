// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 90706-90734

internal class ClientIdentity : Identity // TypeDefIndex: 1175
{
	// Fields
	private WeakReference _proxyReference; // 0x48

	// Properties
	public MarshalByRefObject ClientProxy { get; set; }
	public string TargetUri { get; }

	// Methods

	// RVA: 0x19FE268 Offset: 0x19FE268 VA: 0x19FE268
	public void .ctor(string objectUri, ObjRef objRef) { }

	// RVA: 0x19FE3AC Offset: 0x19FE3AC VA: 0x19FE3AC
	public MarshalByRefObject get_ClientProxy() { }

	// RVA: 0x19FE440 Offset: 0x19FE440 VA: 0x19FE440
	public void set_ClientProxy(MarshalByRefObject value) { }

	// RVA: 0x19FE4B0 Offset: 0x19FE4B0 VA: 0x19FE4B0 Slot: 4
	public override ObjRef CreateObjRef(Type requestedType) { }

	// RVA: 0x19FE4B8 Offset: 0x19FE4B8 VA: 0x19FE4B8
	public string get_TargetUri() { }
}

// Namespace: System.Runtime.Remoting
[ComVisibleAttribute] // RVA: 0xD91C54 Offset: 0xD91C54 VA: 0xD91C54
