// namespace: System.Runtime.Remoting.Channels
// kind: class
// source: dump.cs lines 92488-92529

internal class CrossAppDomainSink : IMessageSink // TypeDefIndex: 1231
{
	// Fields
	private static Hashtable s_sinks; // 0x0
	private static MethodInfo processMessageMethod; // 0x8
	private int _domainID; // 0x10

	// Properties
	internal int TargetDomainId { get; }

	// Methods

	// RVA: 0x19FD44C Offset: 0x19FD44C VA: 0x19FD44C
	internal void .ctor(int domainID) { }

	// RVA: 0x19FD14C Offset: 0x19FD14C VA: 0x19FD14C
	internal static CrossAppDomainSink GetSink(int domainID) { }

	// RVA: 0x19FD478 Offset: 0x19FD478 VA: 0x19FD478
	internal int get_TargetDomainId() { }

	// RVA: 0x19FD480 Offset: 0x19FD480 VA: 0x19FD480
	private static CrossAppDomainSink.ProcessMessageRes ProcessMessageInDomain(byte[] arrRequest, CADMethodCallMessage cadMsg) { }

	// RVA: 0x19FD5F0 Offset: 0x19FD5F0 VA: 0x19FD5F0 Slot: 6
	public virtual IMessage SyncProcessMessage(IMessage msgRequest) { }

	// RVA: 0x19FDA44 Offset: 0x19FDA44 VA: 0x19FDA44 Slot: 7
	public virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink) { }

	// RVA: 0x19FDAF4 Offset: 0x19FDAF4 VA: 0x19FDAF4
	public void SendAsyncMessage(object data) { }

	// RVA: 0x19FDC0C Offset: 0x19FDC0C VA: 0x19FDC0C
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9AAE8 Offset: 0xD9AAE8 VA: 0xD9AAE8
	// RVA: 0x19FDCDC Offset: 0x19FDCDC VA: 0x19FDCDC
	private void <AsyncProcessMessage>b__10_0(object data) { }
}

// Namespace: 
