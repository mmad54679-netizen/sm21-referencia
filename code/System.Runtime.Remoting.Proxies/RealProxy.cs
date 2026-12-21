// namespace: System.Runtime.Remoting.Proxies
// kind: class
// source: dump.cs lines 91676-91745

public abstract class RealProxy // TypeDefIndex: 1202
{
	// Fields
	private Type class_to_proxy; // 0x10
	internal Context _targetContext; // 0x18
	internal MarshalByRefObject _server; // 0x20
	private int _targetDomainId; // 0x28
	internal string _targetUri; // 0x30
	internal Identity _objectIdentity; // 0x38
	private object _objTP; // 0x40
	private object _stubData; // 0x48

	// Properties
	internal Identity ObjectIdentity { get; set; }

	// Methods

	// RVA: 0x1EE1734 Offset: 0x1EE1734 VA: 0x1EE1734
	protected void .ctor() { }

	// RVA: 0x1EE1744 Offset: 0x1EE1744 VA: 0x1EE1744
	protected void .ctor(Type classToProxy) { }

	// RVA: 0x1EE18A8 Offset: 0x1EE18A8 VA: 0x1EE18A8
	internal void .ctor(Type classToProxy, ClientIdentity identity) { }

	// RVA: 0x1EE179C Offset: 0x1EE179C VA: 0x1EE179C
	protected void .ctor(Type classToProxy, IntPtr stub, object stubData) { }

	// RVA: 0x1EE190C Offset: 0x1EE190C VA: 0x1EE190C
	private static Type InternalGetProxyType(object transparentProxy) { }

	// RVA: 0x1EE1910 Offset: 0x1EE1910 VA: 0x1EE1910
	public Type GetProxiedType() { }

	// RVA: 0x1EE19BC Offset: 0x1EE19BC VA: 0x1EE19BC Slot: 4
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EE1A60 Offset: 0x1EE1A60 VA: 0x1EE1A60
	internal Identity get_ObjectIdentity() { }

	// RVA: 0x1EE1A68 Offset: 0x1EE1A68 VA: 0x1EE1A68
	internal void set_ObjectIdentity(Identity value) { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract IMessage Invoke(IMessage msg);

	// RVA: 0x1EE1A70 Offset: 0x1EE1A70 VA: 0x1EE1A70
	internal static object PrivateInvoke(RealProxy rp, IMessage msg, out Exception exc, out object[] out_args) { }

	// RVA: 0x1EE2ABC Offset: 0x1EE2ABC VA: 0x1EE2ABC Slot: 6
	internal virtual object InternalGetTransparentProxy(string className) { }

	// RVA: 0x1EE2AC0 Offset: 0x1EE2AC0 VA: 0x1EE2AC0 Slot: 7
	public virtual object GetTransparentProxy() { }

	// RVA: 0x1EE2C2C Offset: 0x1EE2C2C VA: 0x1EE2C2C
	protected void AttachServer(MarshalByRefObject s) { }

	// RVA: 0x1EE2C34 Offset: 0x1EE2C34 VA: 0x1EE2C34
	internal void SetTargetDomain(int domainId) { }

	// RVA: 0x1EE2C3C Offset: 0x1EE2C3C VA: 0x1EE2C3C
	internal object GetAppDomainTarget() { }

	// RVA: 0x1EE23DC Offset: 0x1EE23DC VA: 0x1EE23DC
	private static object[] ProcessResponse(IMethodReturnMessage mrm, MonoMethodMessage call) { }
}

// Namespace: System.Runtime.Remoting.Proxies
