// namespace: System.Runtime.Remoting.Proxies
// kind: class
// source: dump.cs lines 91639-91675

internal class TransparentProxy // TypeDefIndex: 1201
{
	// Fields
	public RealProxy _rp; // 0x10
	private RuntimeRemoteClassHandle _class; // 0x18
	private bool _custom_type_info; // 0x20

	// Properties
	private bool IsContextBoundObject { get; }
	private Context TargetContext { get; }

	// Methods

	// RVA: 0x1EE4028 Offset: 0x1EE4028 VA: 0x1EE4028
	internal RuntimeType GetProxyType() { }

	// RVA: 0x1EE40FC Offset: 0x1EE40FC VA: 0x1EE40FC
	private bool get_IsContextBoundObject() { }

	// RVA: 0x1EE411C Offset: 0x1EE411C VA: 0x1EE411C
	private Context get_TargetContext() { }

	// RVA: 0x1EE4138 Offset: 0x1EE4138 VA: 0x1EE4138
	private bool InCurrentContext() { }

	// RVA: 0x1EE4184 Offset: 0x1EE4184 VA: 0x1EE4184
	internal object LoadRemoteFieldNew(IntPtr classPtr, IntPtr fieldPtr) { }

	// RVA: 0x1EE4430 Offset: 0x1EE4430 VA: 0x1EE4430
	internal void StoreRemoteField(IntPtr classPtr, IntPtr fieldPtr, object arg) { }

	// RVA: 0x1EE46DC Offset: 0x1EE46DC VA: 0x1EE46DC
	public void .ctor() { }
}

// Namespace: System.Runtime.Remoting.Proxies
[ComVisibleAttribute] // RVA: 0xD91D84 Offset: 0xD91D84 VA: 0xD91D84
