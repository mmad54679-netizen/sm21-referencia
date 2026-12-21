// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91359-91378

internal class DisposerReplySink : IMessageSink // TypeDefIndex: 1190
{
	// Fields
	private IMessageSink _next; // 0x10
	private IDisposable _disposable; // 0x18

	// Methods

	// RVA: 0x1A04398 Offset: 0x1A04398 VA: 0x1A04398
	public void .ctor(IMessageSink next, IDisposable disposable) { }

	// RVA: 0x1A043D0 Offset: 0x1A043D0 VA: 0x1A043D0 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x1A04500 Offset: 0x1A04500 VA: 0x1A04500 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}

// Namespace: System.Runtime.Remoting
[ComVisibleAttribute] // RVA: 0xD91CB8 Offset: 0xD91CB8 VA: 0xD91CB8
