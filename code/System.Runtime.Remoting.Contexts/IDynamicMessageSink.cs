// namespace: System.Runtime.Remoting.Contexts
// kind: interface
// source: dump.cs lines 92341-92353

public interface IDynamicMessageSink // TypeDefIndex: 1226
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void ProcessMessageFinish(IMessage replyMsg, bool bCliSide, bool bAsync);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void ProcessMessageStart(IMessage reqMsg, bool bCliSide, bool bAsync);
}

// Namespace: System.Runtime.Remoting.Contexts
[ComVisibleAttribute] // RVA: 0xD91EB0 Offset: 0xD91EB0 VA: 0xD91EB0
