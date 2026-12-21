// namespace: System.Runtime.Remoting.Proxies
// kind: class
// source: dump.cs lines 91746-91789

internal class RemotingProxy : RealProxy, IRemotingTypeInfo // TypeDefIndex: 1203
{
	// Fields
	private static MethodInfo _cache_GetTypeMethod; // 0x0
	private static MethodInfo _cache_GetHashCodeMethod; // 0x8
	private IMessageSink _sink; // 0x50
	private bool _hasEnvoySink; // 0x58
	private ConstructionCall _ctorCall; // 0x60

	// Properties
	public string TypeName { get; }

	// Methods

	// RVA: 0x1EE311C Offset: 0x1EE311C VA: 0x1EE311C
	internal void .ctor(Type type, ClientIdentity identity) { }

	// RVA: 0x1EE1578 Offset: 0x1EE1578 VA: 0x1EE1578
	internal void .ctor(Type type, string activationUrl, object[] activationAttributes) { }

	// RVA: 0x1EE3164 Offset: 0x1EE3164 VA: 0x1EE3164 Slot: 5
	public override IMessage Invoke(IMessage request) { }

	// RVA: 0x1EE3724 Offset: 0x1EE3724 VA: 0x1EE3724
	internal void AttachIdentity(Identity identity) { }

	// RVA: 0x1EE2308 Offset: 0x1EE2308 VA: 0x1EE2308
	internal IMessage ActivateRemoteObject(IMethodMessage request) { }

	// RVA: 0x1EE3950 Offset: 0x1EE3950 VA: 0x1EE3950 Slot: 8
	public string get_TypeName() { }

	// RVA: 0x1EE3A8C Offset: 0x1EE3A8C VA: 0x1EE3A8C Slot: 9
	public bool CanCastTo(Type fromType, object o) { }

	// RVA: 0x1EE3C98 Offset: 0x1EE3C98 VA: 0x1EE3C98 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1EE3F54 Offset: 0x1EE3F54 VA: 0x1EE3F54
	private static void .cctor() { }
}

// Namespace: System.Runtime.Remoting.Lifetime
[ComVisibleAttribute] // RVA: 0xD91D98 Offset: 0xD91D98 VA: 0xD91D98
