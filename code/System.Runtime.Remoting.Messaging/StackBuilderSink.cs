// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 94593-94622

internal class StackBuilderSink : IMessageSink // TypeDefIndex: 1303
{
	// Fields
	private MarshalByRefObject _target; // 0x10
	private RealProxy _rp; // 0x18

	// Methods

	// RVA: 0x1EDE23C Offset: 0x1EDE23C VA: 0x1EDE23C
	public void .ctor(MarshalByRefObject obj, bool forceInternalExecute) { }

	// RVA: 0x1EDE2C4 Offset: 0x1EDE2C4 VA: 0x1EDE2C4 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x1EDF224 Offset: 0x1EDF224 VA: 0x1EDF224 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	// RVA: 0x1EDF338 Offset: 0x1EDF338 VA: 0x1EDF338
	private void ExecuteAsyncMessage(object ob) { }

	// RVA: 0x1EDE39C Offset: 0x1EDE39C VA: 0x1EDE39C
	private void CheckParameters(IMessage msg) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9AB08 Offset: 0xD9AB08 VA: 0xD9AB08
	// RVA: 0x1EDF538 Offset: 0x1EDF538 VA: 0x1EDF538
	private void <AsyncProcessMessage>b__4_0(object data) { }
}

// Namespace: System.Runtime.ExceptionServices
[AttributeUsageAttribute] // RVA: 0xD923A4 Offset: 0xD923A4 VA: 0xD923A4
