// namespace: System.Runtime.Remoting.Messaging
// kind: interface
// source: dump.cs lines 93838-93860

public interface IMethodReturnMessage : IMethodMessage, IMessage // TypeDefIndex: 1286
{
	// Properties
	public abstract Exception Exception { get; }
	public abstract object[] OutArgs { get; }
	public abstract object ReturnValue { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract Exception get_Exception();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract object[] get_OutArgs();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract object get_ReturnValue();
}

// Namespace: System.Runtime.Remoting.Messaging
[CLSCompliantAttribute] // RVA: 0xD92284 Offset: 0xD92284 VA: 0xD92284
[ComVisibleAttribute] // RVA: 0xD92284 Offset: 0xD92284 VA: 0xD92284
[Serializable]
