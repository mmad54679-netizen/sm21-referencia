// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91299-91325

internal class ClientActivatedIdentity : ServerIdentity // TypeDefIndex: 1187
{
	// Fields
	private MarshalByRefObject _targetThis; // 0x70

	// Methods

	// RVA: 0x19FDE58 Offset: 0x19FDE58 VA: 0x19FDE58
	public void .ctor(string objectUri, Type objectType) { }

	// RVA: 0x19FDE68 Offset: 0x19FDE68 VA: 0x19FDE68
	public MarshalByRefObject GetServerObject() { }

	// RVA: 0x19FDE70 Offset: 0x19FDE70 VA: 0x19FDE70
	public void SetClientProxy(MarshalByRefObject obj) { }

	// RVA: 0x19FDE78 Offset: 0x19FDE78 VA: 0x19FDE78 Slot: 5
	public override void OnLifetimeExpired() { }

	// RVA: 0x19FDEEC Offset: 0x19FDEEC VA: 0x19FDEEC Slot: 6
	public override IMessage SyncObjectProcessMessage(IMessage msg) { }

	// RVA: 0x19FE16C Offset: 0x19FE16C VA: 0x19FE16C Slot: 7
	public override IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink) { }
}

// Namespace: System.Runtime.Remoting
