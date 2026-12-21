// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 94574-94592

internal class ServerObjectReplySink : IMessageSink // TypeDefIndex: 1302
{
	// Fields
	private IMessageSink _replySink; // 0x10
	private ServerIdentity _identity; // 0x18

	// Methods

	// RVA: 0x1EDDD68 Offset: 0x1EDDD68 VA: 0x1EDDD68
	public void .ctor(ServerIdentity identity, IMessageSink replySink) { }

	// RVA: 0x1EDDDA0 Offset: 0x1EDDDA0 VA: 0x1EDDDA0 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x1EDDE80 Offset: 0x1EDDE80 VA: 0x1EDDE80 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}

// Namespace: System.Runtime.Remoting.Messaging
