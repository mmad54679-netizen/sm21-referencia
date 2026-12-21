// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 94556-94573

internal class ServerObjectTerminatorSink : IMessageSink // TypeDefIndex: 1301
{
	// Fields
	private IMessageSink _nextSink; // 0x10

	// Methods

	// RVA: 0x1EDDEE0 Offset: 0x1EDDEE0 VA: 0x1EDDEE0
	public void .ctor(IMessageSink nextSink) { }

	// RVA: 0x1EDDF0C Offset: 0x1EDDF0C VA: 0x1EDDF0C Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x1EDE07C Offset: 0x1EDE07C VA: 0x1EDE07C Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}

// Namespace: System.Runtime.Remoting.Messaging
