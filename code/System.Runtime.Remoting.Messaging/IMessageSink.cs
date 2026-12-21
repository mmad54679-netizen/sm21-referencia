// namespace: System.Runtime.Remoting.Messaging
// kind: interface
// source: dump.cs lines 93776-93788

public interface IMessageSink // TypeDefIndex: 1283
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract IMessage SyncProcessMessage(IMessage msg);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink);
}

// Namespace: System.Runtime.Remoting.Messaging
[ComVisibleAttribute] // RVA: 0xD92248 Offset: 0xD92248 VA: 0xD92248
