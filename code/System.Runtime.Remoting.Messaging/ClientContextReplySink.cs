// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93485-93506

internal class ClientContextReplySink : IMessageSink // TypeDefIndex: 1272
{
	// Fields
	private IMessageSink _replySink; // 0x10
	private Context _context; // 0x18

	// Methods

	// RVA: 0x1A09C9C Offset: 0x1A09C9C VA: 0x1A09C9C
	public void .ctor(Context ctx, IMessageSink replySink) { }

	// RVA: 0x1A09CD4 Offset: 0x1A09CD4 VA: 0x1A09CD4 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x1A09DE4 Offset: 0x1A09DE4 VA: 0x1A09DE4 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}

// Namespace: System.Runtime.Remoting.Messaging
[ComVisibleAttribute] // RVA: 0xD92164 Offset: 0xD92164 VA: 0xD92164
[CLSCompliantAttribute] // RVA: 0xD92164 Offset: 0xD92164 VA: 0xD92164
[Serializable]
