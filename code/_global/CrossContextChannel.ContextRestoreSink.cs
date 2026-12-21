// namespace: (global)
// kind: class
// source: dump.cs lines 92219-92239

private class CrossContextChannel.ContextRestoreSink : IMessageSink // TypeDefIndex: 1217
{
	// Fields
	private IMessageSink _next; // 0x10
	private Context _context; // 0x18
	private IMessage _call; // 0x20

	// Methods

	// RVA: 0x1A03CB0 Offset: 0x1A03CB0 VA: 0x1A03CB0
	public void .ctor(IMessageSink next, Context context, IMessage call) { }

	// RVA: 0x1A03CF0 Offset: 0x1A03CF0 VA: 0x1A03CF0 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x1A03F74 Offset: 0x1A03F74 VA: 0x1A03F74 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}

// Namespace: System.Runtime.Remoting.Contexts
[ComVisibleAttribute] // RVA: 0xD91DFC Offset: 0xD91DFC VA: 0xD91DFC
