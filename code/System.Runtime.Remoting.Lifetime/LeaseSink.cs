// namespace: System.Runtime.Remoting.Lifetime
// kind: class
// source: dump.cs lines 91920-91942

internal class LeaseSink : IMessageSink // TypeDefIndex: 1209
{
	// Fields
	private IMessageSink _nextSink; // 0x10

	// Methods

	// RVA: 0x1A0316C Offset: 0x1A0316C VA: 0x1A0316C
	public void .ctor(IMessageSink nextSink) { }

	// RVA: 0x1A05F60 Offset: 0x1A05F60 VA: 0x1A05F60 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x1A062CC Offset: 0x1A062CC VA: 0x1A062CC Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	// RVA: 0x1A06028 Offset: 0x1A06028 VA: 0x1A06028
	private void RenewLease(IMessage msg) { }
}

// Namespace: System.Runtime.Remoting.Lifetime
[ComVisibleAttribute] // RVA: 0xD91DC0 Offset: 0xD91DC0 VA: 0xD91DC0
[Serializable]
